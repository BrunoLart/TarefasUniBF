<p align="center">
  <img width="150" src=".github/images/logo.png"/>
</p>

<h1 align="center">Tarefas UniBF</h1>

<p align="center">
  Um simples quadro Kanban, mas no Discord. A ideia veio de <a href="https://github.com/seansylee" target="_blank">seansylee</a> que fez <a href="https://github.com/seansylee/kanban-board-bot" target="_blank">kanban-board-bot</a> que não é mais mantido.
</p>

[![Publish Docker Image](https://github.com/j4asper/KanbanCord/actions/workflows/build-and-publish-docker-image.yml/badge.svg)](https://github.com/j4asper/KanbanCord/actions/workflows/build-and-publish-docker-image.yml)

[![Invite Bot](https://img.shields.io/badge/Convidar%20Bot-7289DA?style=for-the-badge&logo=discord&logoColor=white)](https://discord.com/oauth2/authorize?client_id=1448646393110728901&permissions=8192&scope=bot%20applications.commands)

![Example](.github/images/example.png)

## Índice

<!-- TOC -->
* [O que é um Quadro Kanban](#o-que-é-um-quadro-kanban)
* [Configuração](#configuração)
  * [Docker](#docker)
    * [Imagem](#imagem)
    * [Variáveis](#variáveis)
    * [Banco de Dados](#banco-de-dados)
  * [Docker Compose](#docker-compose)
  * [Compilar a partir do código-fonte](#compilar-a-partir-do-código-fonte)
* [Comandos](#comandos)
  * [Comandos Gerais](#comandos-gerais)
  * [Gerenciamento de Tarefas](#gerenciamento-de-tarefas)
<!-- TOC -->

## O que é um Quadro Kanban

Um quadro Kanban é uma ferramenta visual usada para organizar tarefas e fluxos de trabalho. Normalmente consiste em colunas que representam diferentes estágios de um processo (por exemplo, "A Fazer", "Em Progresso", "Concluído"). As tarefas são representadas como cartões que podem ser movidos entre colunas conforme progridem. O bot Discord Tarefas UniBF traz esse conceito para o Discord, permitindo que os usuários criem e gerenciem quadros Kanban diretamente em seus servidores para gerenciamento eficiente de tarefas e colaboração em equipe.

## Configuração

### Docker

#### Imagem

A imagem Docker para Tarefas UniBF está disponível no docker hub aqui: https://hub.docker.com/r/jazper/kanbancord

#### Variáveis

Essas variáveis são variáveis de ambiente

| Variável                    | Descrição                                                             | Obrigatório | Valor padrão |
|-----------------------------|-------------------------------------------------------------------------|----------|---------------|
| `TOKEN`                     | Seu token de aplicação do discord (token do bot).                             | Sim      | Nenhum          |
| `MONGODB_CONNECTION_STRING` | String de Conexão MongoDB ex. `mongodb://localhost:27017`.              | Sim      | Nenhum          |
| `MONGODB_DATABASE_NAME`     | Nome do Banco de Dados MongoDB, se você quiser alterá-lo do valor padrão. | Não       | `TarefasUniBF`  |
| `SUPPORT_INVITE`            | Link de convite do servidor de suporte do discord. Não necessário ao auto-hospedar.       | Não       | Nenhum          |


#### Banco de Dados

Um [MongoDB](https://www.mongodb.com/) é necessário para este bot funcionar. [Uma imagem Docker está disponível aqui](https://hub.docker.com/r/mongodb/mongodb-community-server).

O Tarefas UniBF criará automaticamente as coleções necessárias na inicialização, se estiverem faltando.

| Nome da Coleção |
|-----------------|
| Tasks           |
| Settings        |

### Docker Compose

Um arquivo docker-compose está disponível aqui: [docker-compose.yml](docker-compose.yml). Isso configurará o bot e um banco de dados MongoDB, a única coisa que você precisa fazer é atualizar o token do bot.

### Compilar a partir do código-fonte

Você precisará clonar o repositório primeiro:

```console
git clone https://github.com/j4asper/KanbanCord
```

Então você precisa compilar a imagem docker, você precisa estar no mesmo diretório do [Dockerfile](Dockerfile):

```console
docker build -t tarefas-unibf .
```

Agora você pode executar o bot e adicionar as variáveis de ambiente necessárias:

```console
docker run -d -e TOKEN=seu-token-do-bot -e MONGODB_CONNECTION_STRING=sua-string-de-conexao-mongodb tarefas-unibf
```

## Comandos

Comandos com um asterisco (*) após o nome exigem que o usuário tenha a permissão **Gerenciar Mensagens** no servidor Discord.

Você também pode personalizar a acessibilidade dos comandos nas configurações do seu servidor. Para fazer isso, vá em **Configurações do Servidor** > **Integrações** > **Tarefas UniBF**. Aqui, você pode escolher comandos específicos e restringi-los a certas funções ou canais conforme necessário.

### Comandos Gerais

- `/board`  
  Exibe o quadro Kanban com todas as tarefas.
  
- `/archive`  
  Exibe todas as tarefas arquivadas.

- `/repository`  
  Obtenha a URL do repositório e informações adicionais sobre o bot.

- `/stats`  
  Exibe estatísticas do bot (por exemplo, contagem de tarefas, usuários ativos, etc.).

### Gerenciamento de Tarefas

- `/clear` *  
  Limpa o quadro Kanban completamente, arquivando todas as tarefas atuais.

- `/reset` *  
  Reseta o quadro Kanban, excluindo todas as tarefas atuais e arquivadas.

- `/task add` *  
  Adiciona uma nova tarefa ao backlog.

- `/task edit` *  
  Edita o título e/ou descrição de uma tarefa.

- `/task delete` *  
  Exclui completamente uma tarefa, ignorando o arquivo e tornando-a irrecuperável.

- `/task view`  
  Visualiza informações detalhadas sobre uma tarefa, incluindo descrição, autor e comentários.

- `/task start` *  
  Move uma tarefa do Backlog para Em Progresso.

- `/task complete` *  
  Move uma tarefa de Em Progresso para Concluída.

- `/task archive` *  
  Arquiva uma tarefa e a move para a lista de tarefas arquivadas.

- `/task move` *  
  Move uma tarefa entre colunas (por exemplo, Backlog, Em Progresso, Concluída).

- `/task assign` *  
  Atribui uma tarefa a um usuário específico.

- `/task me` *  
  Visualiza todas as tarefas atribuídas a você.

- `/task user`  
  Visualiza todas as tarefas atribuídas a um usuário especificado.

- `/task priority` *  
  Define ou ajusta o nível de prioridade de uma tarefa.

- `/task comment` *  
  Adiciona um comentário a uma tarefa.
