namespace KanbanCord.Core.Resources;

public static class Strings
{
    // Nome do sistema
    public const string SystemName = "Tarefas UniBF";
    
    // Mensagens gerais
    public const string TaskNotFound = "A tarefa selecionada não foi encontrada, tente novamente.";
    public const string BoardAlreadyUpToDate = "Quadro já está atualizado.";
    
    // Comandos - Board
    public const string BoardAuthor = "Quadro Tarefas UniBF";
    
    // Comandos - Archive
    public const string ArchiveAuthor = "Arquivo Tarefas UniBF";
    
    // Comandos - Help
    public const string HelpAuthor = "Comandos Tarefas UniBF";
    public const string InviteButton = "Convidar";
    public const string SupportButton = "Suporte";
    
    // Comandos - Repository
    public const string RepositoryAuthor = "Repositório Tarefas UniBF";
    public const string RepositoryWhatIs = "**Tarefas UniBF** é um poderoso bot Discord de código aberto que integra quadros Kanban ao seu servidor para gerenciamento eficiente de tarefas e colaboração suave em equipe. Seja você gerenciando um projeto, organizando tarefas ou planejando eventos, o Tarefas UniBF facilita o acompanhamento do progresso e a organização. Tudo dentro do Discord!";
    public const string RepositoryOpenSource = "Licenciado sob a [GPL-3.0]({0}), você é livre para hospedá-lo você mesmo, explorar o código e até contribuir para seu desenvolvimento adicionando novos recursos ou corrigindo bugs. Confira o repositório GitHub abaixo para começar.";
    public const string RepositoryGithubButton = "Repositório Github";
    public const string RepositoryInviteButton = "Convidar Bot";
    
    // Comandos - Stats
    public const string StatsLatency = "Latência:";
    public const string StatsLatencyWaiting = "aguardando heartbeat...";
    public const string StatsLatencyMs = "{0} ms";
    public const string StatsServers = "Servidores:";
    public const string StatsMemoryUsage = "Uso de Memória:";
    public const string StatsUptime = "Tempo de Atividade:";
    public const string StatsUptimeDays = "{0} dias, {1} horas";
    public const string StatsBotVersion = "Versão do Bot:";
    
    // Comandos - Clear
    public const string ClearAuthor = "Limpar Quadro";
    public const string ClearConfirm = "Tem certeza de que deseja limpar o quadro?";
    public const string ClearButton = "Limpar";
    public const string ClearSuccess = "O quadro foi limpo.";
    
    // Comandos - Reset
    public const string ResetAuthor = "Resetar Quadro";
    public const string ResetConfirm = "Tem certeza de que deseja resetar o quadro? Isso não pode ser desfeito!";
    public const string ResetButton = "Resetar";
    public const string ResetSuccess = "O quadro foi resetado.";
    
    // Comandos - Task Add
    public const string TaskAddModalTitle = "Adicionar uma nova Tarefa";
    public const string TaskAddTitleLabel = "Título:";
    public const string TaskAddTitlePlaceholder = "Título da tarefa";
    public const string TaskAddDescriptionLabel = "Descrição:";
    public const string TaskAddDescriptionPlaceholder = "Descrição da tarefa";
    public const string TaskAddSuccess = "A tarefa \"{0}\" foi adicionada ao backlog. Visualize usando {1}.";
    
    // Comandos - Task Edit
    public const string TaskEditModalTitle = "Editar uma Tarefa";
    public const string TaskEditSuccess = "A tarefa \"{0}\" foi editada. Visualize usando {1}.";
    
    // Comandos - Task Delete
    public const string TaskDeleteAuthor = "Excluir Tarefa";
    public const string TaskDeleteConfirm = "Tem certeza de que deseja excluir esta tarefa?";
    public const string TaskDeleteButton = "Excluir";
    public const string TaskDeleteSuccess = "A tarefa \"{0}\" foi excluída.";
    public const string TaskDeleteTitleLabel = "Título:";
    public const string TaskDeleteDescriptionLabel = "Descrição:";
    public const string TaskDeleteAuthorLabel = "Autor:";
    
    // Comandos - Task View
    public const string TaskViewTitleLabel = "Título:";
    public const string TaskViewDescriptionLabel = "Descrição:";
    public const string TaskViewAuthorLabel = "Autor:";
    public const string TaskViewAssignedToLabel = "Atribuído a:";
    public const string TaskViewAssignedToNone = "Nenhum";
    public const string TaskViewCurrentColumnLabel = "Coluna Atual:";
    public const string TaskViewPriorityLabel = "Prioridade:";
    public const string TaskViewCreatedAtLabel = "Criado em:";
    public const string TaskViewLastUpdatedAtLabel = "Última Atualização:";
    public const string TaskViewAddCommentButton = "Adicionar Comentário";
    public const string TaskViewCommentsFooter = "Visualize os comentários nas páginas seguintes";
    public const string TaskViewCommentAddedLabel = "Comentário Adicionado:";
    
    // Comandos - Task Start
    public const string TaskStartSuccess = "A tarefa \"{0}\" foi iniciada e movida para a coluna **Em Progresso**. Visualize usando {1}.";
    
    // Comandos - Task Complete
    public const string TaskCompleteSuccess = "A tarefa \"{0}\" foi concluída e movida para a coluna **Concluída**. Visualize usando {1}.";
    
    // Comandos - Task Archive
    public const string TaskArchiveSuccess = "A tarefa \"{0}\" foi movida de **{1}** para **{2}**. Visualize usando {3}.";
    
    // Comandos - Task Move
    public const string TaskMoveAlreadyInColumn = "A tarefa selecionada já está na coluna **{0}**.";
    public const string TaskMoveSuccess = "A tarefa \"{0}\" foi movida de **{1}** para **{2}**.";
    
    // Comandos - Task Assign
    public const string TaskAssignNoAssignee = "A tarefa selecionada não tem usuário atribuído.";
    public const string TaskAssignRemoved = "A tarefa \"{0}\" não está mais atribuída a {1}.";
    public const string TaskAssignSuccess = "A tarefa \"{0}\" foi atribuída a {1}.";
    public const string TaskAssignDMTitle = "Você foi atribuído a uma Tarefa!";
    public const string TaskAssignDMTaskName = "Nome da Tarefa";
    public const string TaskAssignDMTaskDescription = "Descrição da Tarefa";
    
    // Comandos - Task Comment
    public const string TaskCommentModalTitle = "Adicionar um comentário a uma tarefa";
    public const string TaskCommentLabel = "Comentário:";
    public const string TaskCommentPlaceholder = "Coloque seu comentário aqui";
    public const string TaskCommentSuccess = "Um comentário foi adicionado à tarefa \"{0}\". Visualize usando {1}.";
    
    // Comandos - Task Priority
    public const string TaskPriorityAlreadySet = "A tarefa selecionada já tem a prioridade **{0}**.";
    public const string TaskPrioritySuccess = "A prioridade da tarefa \"{0}\" foi atualizada de **{1}** para **{2}**.";
    
    // Comandos - Task User
    public const string TaskUserAuthor = "Quadro Tarefas UniBF";
    public const string TaskUserDescription = "Tarefas atribuídas a {0}";
    
    // Board Helper
    public const string BoardFieldBacklog = "Backlog";
    public const string BoardFieldInProgress = "Em Progresso";
    public const string BoardFieldCompleted = "Concluída";
    
    // Task Helper
    public const string TaskHelperAddedBy = "adicionado por:";
    
    // Botões
    public const string ButtonRefresh = "Atualizar";
    
    // Status do Bot
    public const string BotStatusWatching = "trabalhando";
}

