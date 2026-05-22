#!/bin/bash
# ─────────────────────────────────────────────────────────────────────────────
# Script de setup — Oracle Cloud Always Free (Ubuntu 22.04 ARM)
# Uso: bash setup-oracle.sh
# ─────────────────────────────────────────────────────────────────────────────
set -e

REPO="https://github.com/marceloberenguer/agenda-de-contatos.git"
APP_DIR="$HOME/agenda-de-contatos"

echo ""
echo "╔══════════════════════════════════════════════╗"
echo "║   Agenda de Contatos — Setup Oracle Cloud    ║"
echo "╚══════════════════════════════════════════════╝"
echo ""

# ── 1. Atualizar sistema ──────────────────────────────────────
echo "▶ Atualizando sistema..."
sudo apt-get update -qq && sudo apt-get upgrade -y -qq

# ── 2. Instalar dependências básicas ─────────────────────────
echo "▶ Instalando dependências..."
sudo apt-get install -y -qq curl git openssl

# ── 3. Instalar Docker ───────────────────────────────────────
echo "▶ Instalando Docker..."
if ! command -v docker &> /dev/null; then
    curl -fsSL https://get.docker.com | sudo sh
    sudo usermod -aG docker "$USER"
    echo "   Docker instalado. ATENÇÃO: faça logout e login novamente se não conseguir rodar docker sem sudo."
else
    echo "   Docker já instalado."
fi

# ── 4. Instalar Docker Compose plugin ────────────────────────
echo "▶ Verificando Docker Compose..."
if ! docker compose version &> /dev/null; then
    sudo apt-get install -y -qq docker-compose-plugin
fi
echo "   $(docker compose version)"

# ── 5. Abrir portas no firewall do SO (iptables) ─────────────
# Oracle Cloud bloqueia por padrão via iptables — precisa liberar
echo "▶ Abrindo porta 80 no firewall do sistema..."
sudo iptables -I INPUT 6 -m state --state NEW -p tcp --dport 80 -j ACCEPT
sudo iptables -I INPUT 6 -m state --state NEW -p tcp --dport 443 -j ACCEPT

# Salvar regras para persistir após reboot
if command -v netfilter-persistent &> /dev/null; then
    sudo netfilter-persistent save
else
    sudo apt-get install -y -qq iptables-persistent
    sudo netfilter-persistent save
fi
echo "   Portas 80 e 443 abertas."

# ── 6. Clonar repositório ────────────────────────────────────
echo "▶ Clonando repositório..."
if [ -d "$APP_DIR" ]; then
    echo "   Diretório já existe, atualizando..."
    cd "$APP_DIR" && git pull
else
    git clone "$REPO" "$APP_DIR"
    cd "$APP_DIR"
fi

# ── 7. Criar arquivo .env de produção ───────────────────────
echo ""
echo "▶ Configurando variáveis de ambiente..."
if [ ! -f "$APP_DIR/.env" ]; then
    cp "$APP_DIR/.env.prod.example" "$APP_DIR/.env"

    # Gera senhas e JWT secret automaticamente
    MYSQL_ROOT=$(openssl rand -base64 24 | tr -d '/+=' | head -c 32)
    MYSQL_PASS=$(openssl rand -base64 24 | tr -d '/+=' | head -c 32)
    JWT_SECRET=$(openssl rand -base64 64 | tr -d '\n')
    RABBIT_PASS=$(openssl rand -base64 16 | tr -d '/+=' | head -c 20)
    SERVER_IP=$(curl -s ifconfig.me 2>/dev/null || hostname -I | awk '{print $1}')

    sed -i "s|TrocaAquiSenhaRoot@2024!|${MYSQL_ROOT}|g" "$APP_DIR/.env"
    sed -i "s|TrocaAquiSenhaUser@2024!|${MYSQL_PASS}|g" "$APP_DIR/.env"
    sed -i "s|SUBSTITUA_POR_CHAVE_FORTE_COM_64_CHARS_MINIMO|${JWT_SECRET}|g" "$APP_DIR/.env"
    sed -i "s|TrocaAquiRabbit@2024!|${RABBIT_PASS}|g" "$APP_DIR/.env"
    sed -i "s|http://SEU_IP_ORACLE_AQUI|http://${SERVER_IP}|g" "$APP_DIR/.env"

    echo ""
    echo "   ✅ Arquivo .env criado com senhas geradas automaticamente."
    echo "   ⚠️  Edite .env para configurar o SMTP (e-mail) antes de subir:"
    echo "      nano $APP_DIR/.env"
else
    echo "   .env já existe, mantendo configuração atual."
fi

# ── 8. Fazer build e subir containers ───────────────────────
echo ""
echo "▶ Fazendo build e subindo containers (pode demorar alguns minutos)..."
cd "$APP_DIR"
sudo docker compose -f docker-compose.prod.yml --env-file .env up -d --build

# ── 9. Resultado final ───────────────────────────────────────
SERVER_IP=$(curl -s ifconfig.me 2>/dev/null || hostname -I | awk '{print $1}')
echo ""
echo "╔══════════════════════════════════════════════════════════╗"
echo "║                  ✅ Setup concluído!                     ║"
echo "╠══════════════════════════════════════════════════════════╣"
echo "║                                                          ║"
echo "║  Acesse: http://${SERVER_IP}                        "
echo "║                                                          ║"
echo "║  Login demo:  demo@agenda.com  /  Demo@123              ║"
echo "║                                                          ║"
echo "║  ⚠️  Lembre de abrir a porta 80 na Security List        ║"
echo "║     do Oracle Cloud Console (passo manual).             ║"
echo "║                                                          ║"
echo "║  Comandos úteis:                                         ║"
echo "║  Ver logs:    docker compose -f docker-compose.prod.yml logs -f  ║"
echo "║  Parar:       docker compose -f docker-compose.prod.yml down     ║"
echo "║  Reiniciar:   docker compose -f docker-compose.prod.yml restart  ║"
echo "╚══════════════════════════════════════════════════════════╝"
echo ""
