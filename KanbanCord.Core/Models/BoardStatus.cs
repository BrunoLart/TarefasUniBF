using KanbanCord.Core.Resources;

namespace KanbanCord.Core.Models;

public enum BoardStatus
{
    Backlog,
    InProgress,
    Completed,
    Archived
}

public static class EnumExtensions
{
    public static string ToFormattedString(this BoardStatus status)
    {
        return status switch
        {
            BoardStatus.Backlog => "Backlog",
            BoardStatus.InProgress => "Em Progresso",
            BoardStatus.Completed => "Concluída",
            BoardStatus.Archived => "Arquivada",
            _ => status.ToString()
        };
    }
}