# Guia de Self-Hosting - Tarefas UniBF

Este guia vai te ajudar a hospedar o bot Tarefas UniBF na sua VPS.

## Pré-requisitos

- Uma VPS com Linux (Ubuntu/Debian recomendado)
- Acesso SSH à VPS
- Docker e Docker Compose instalados
- Um bot Discord criado (veja como criar abaixo)

## Passo 1: Obter o Token do Bot

Se você já tem o bot criado:

1. Acesse https://discord.com/developers/applications/1448646393110728901
2. Vá em **"Bot"** no menu lateral
3. Em **"Token"**, clique em **"Reset Token"** e copie o token (você vai precisar dele)
4. Em **"Privileged Gateway Intents"**, ative:
   - ✅ **MESSAGE CONTENT INTENT** (se disponível)

**Link de convite rápido:**
```
https://discord.com/oauth2/authorize?client_id=1448646393110728901&permissions=10240&scope=bot%20applications.commands
```

Se você ainda não tem o bot criado:

1. Acesse https://discord.com/developers/applications
2. Clique em **"New Application"**
3. Dê um nome (ex: "Tarefas UniBF") e clique em **"Create"**
4. Vá em **"Bot"** no menu lateral
5. Clique em **"Add Bot"** e confirme
6. Em **"Token"**, clique em **"Reset Token"** e copie o token (você vai precisar dele)
7. Em **"Privileged Gateway Intents"**, ative:
   - ✅ **MESSAGE CONTENT INTENT** (se disponível)
8. Vá em **"OAuth2" > "URL Generator"**
9. Selecione:
   - **Scopes**: `bot` e `applications.commands`
   - **Bot Permissions**: 
     - ✅ Read Messages/View Channels
     - ✅ Send Messages
     - ✅ Manage Messages
     - ✅ Embed Links
     - ✅ Read Message History
     - ✅ Use Slash Commands
10. Copie a URL gerada e abra no navegador para adicionar o bot ao seu servidor

## Passo 2: Conectar na VPS

```bash
ssh usuario@seu-ip-vps
```

## Passo 3: Instalar Docker e Docker Compose

### Ubuntu/Debian:

```bash
# Atualizar o sistema
sudo apt update && sudo apt upgrade -y

# Instalar dependências
sudo apt install -y apt-transport-https ca-certificates curl gnupg lsb-release

# Adicionar repositório Docker
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg

echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Instalar Docker
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin

# Adicionar seu usuário ao grupo docker (para não precisar usar sudo)
sudo usermod -aG docker $USER

# Verificar instalação
docker --version
docker compose version
```

**Nota**: Você pode precisar fazer logout e login novamente para o grupo docker funcionar.

## Passo 4: Baixar o Código

```bash
# Instalar Git (se não tiver)
sudo apt install -y git

# Clonar o repositório (ou fazer upload do código)
git clone https://github.com/seu-usuario/KanbanCord.git
# OU se você já tem o código localmente, faça upload via SCP ou SFTP

# Entrar na pasta
cd KanbanCord
```

## Passo 5: Configurar o docker-compose.yml

Edite o arquivo `docker-compose.yml`:

```bash
nano docker-compose.yml
```

Altere a linha do `TOKEN`:

```yaml
- TOKEN=SEU_TOKEN_DO_BOT_AQUI  # Cole seu token aqui
```

Salve com `Ctrl+O`, depois `Enter`, e saia com `Ctrl+X`.

## Passo 6: Construir e Iniciar os Containers

```bash
# Construir e iniciar os containers
docker compose up -d --build

# Verificar se estão rodando
docker compose ps

# Ver os logs do bot
docker compose logs -f tarefas-unibf
```

## Passo 7: Verificar se Está Funcionando

1. No Discord, vá ao servidor onde você adicionou o bot
2. Digite `/help` em um canal
3. Se o bot responder, está funcionando! 🎉

## Comandos Úteis

### Ver logs do bot:
```bash
docker compose logs -f tarefas-unibf
```

### Parar o bot:
```bash
docker compose down
```

### Reiniciar o bot:
```bash
docker compose restart tarefas-unibf
```

### Atualizar o bot (após fazer alterações no código):
```bash
docker compose down
docker compose up -d --build
```

### Ver status dos containers:
```bash
docker compose ps
```

### Ver uso de recursos:
```bash
docker stats
```

## Backup do Banco de Dados

Para fazer backup do MongoDB:

```bash
# Criar backup
docker exec mongodb-tarefas-unibf mongodump --out /data/backup --db TarefasUniBF

# Copiar backup para fora do container
docker cp mongodb-tarefas-unibf:/data/backup ./backup-$(date +%Y%m%d)

# Restaurar backup (se necessário)
docker exec -i mongodb-tarefas-unibf mongorestore --db TarefasUniBF /data/backup/TarefasUniBF
```

## Configuração Avançada

### Variáveis de Ambiente Opcionais

Você pode adicionar estas variáveis no `docker-compose.yml`:

```yaml
environment:
  - TOKEN=seu-token
  - MONGODB_CONNECTION_STRING=mongodb://mongo:27017
  - MONGODB_DATABASE_NAME=TarefasUniBF
  - SUPPORT_INVITE=https://discord.gg/seu-servidor  # Link do servidor de suporte (opcional)
```

### Usar MongoDB Externo

Se você já tem um MongoDB em outro servidor:

```yaml
environment:
  - TOKEN=seu-token
  - MONGODB_CONNECTION_STRING=mongodb://usuario:senha@seu-servidor:27017
  - MONGODB_DATABASE_NAME=TarefasUniBF
```

E remova a seção `mongo` e `depends_on` do docker-compose.yml.

## Solução de Problemas

### Bot não responde:
1. Verifique os logs: `docker compose logs tarefas-unibf`
2. Verifique se o token está correto
3. Verifique se o bot foi adicionado ao servidor com as permissões corretas

### Erro de conexão com MongoDB:
1. Verifique se o MongoDB está rodando: `docker compose ps`
2. Verifique os logs do MongoDB: `docker compose logs mongo`
3. Verifique se o nome do banco está correto

### Bot desconecta frequentemente:
1. Verifique a conexão de internet da VPS
2. Verifique os recursos da VPS (RAM, CPU)
3. Verifique os logs para erros

## Segurança

⚠️ **IMPORTANTE**:
- **NUNCA** compartilhe seu token do bot
- Use um firewall (UFW) na VPS
- Mantenha o sistema atualizado
- Faça backups regulares do banco de dados
- Use senhas fortes

### Configurar Firewall (UFW):

```bash
# Instalar UFW
sudo apt install -y ufw

# Permitir SSH (IMPORTANTE - faça isso primeiro!)
sudo ufw allow 22/tcp

# Permitir outras portas se necessário
# sudo ufw allow 80/tcp   # HTTP
# sudo ufw allow 443/tcp   # HTTPS

# Ativar firewall
sudo ufw enable

# Verificar status
sudo ufw status
```

## Suporte

Se tiver problemas, verifique:
1. Os logs do bot: `docker compose logs tarefas-unibf`
2. Os logs do MongoDB: `docker compose logs mongo`
3. Se todos os containers estão rodando: `docker compose ps`

Boa sorte com seu self-hosting! 🚀

