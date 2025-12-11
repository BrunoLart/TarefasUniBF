#!/bin/bash

# Script de instalação rápida do Tarefas UniBF
# Para Ubuntu/Debian

echo "=========================================="
echo "Instalação do Tarefas UniBF"
echo "=========================================="

# Verificar se está rodando como root
if [ "$EUID" -eq 0 ]; then 
   echo "Por favor, não execute como root. Use um usuário normal."
   exit 1
fi

# Atualizar sistema
echo "Atualizando sistema..."
sudo apt update && sudo apt upgrade -y

# Instalar dependências
echo "Instalando dependências..."
sudo apt install -y apt-transport-https ca-certificates curl gnupg lsb-release git

# Instalar Docker
if ! command -v docker &> /dev/null; then
    echo "Instalando Docker..."
    curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg
    
    echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
    
    sudo apt update
    sudo apt install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin
    
    # Adicionar usuário ao grupo docker
    sudo usermod -aG docker $USER
    echo "Docker instalado! Você precisa fazer logout e login novamente."
else
    echo "Docker já está instalado."
fi

# Verificar instalação
echo ""
echo "=========================================="
echo "Verificando instalação..."
echo "=========================================="
docker --version
docker compose version

echo ""
echo "=========================================="
echo "Próximos passos:"
echo "=========================================="
echo "1. Faça logout e login novamente (para o grupo docker funcionar)"
echo "2. Configure o docker-compose.yml com seu token do bot"
echo "3. Execute: docker compose up -d --build"
echo ""
echo "Para mais informações, consulte o GUIA_SELF_HOSTING.md"

