namespace KanbanCord.Core.Models;

public enum Priority
{
    Low,
    Medium,
    High,
}

public static class PriorityExtensions
{
    public static string ToLocalizedString(this Priority priority)
    {
        return priority switch
        {
            Priority.Low => "Baixa",
            Priority.Medium => "Média",
            Priority.High => "Alta",
            _ => priority.ToString()
        };
    }
}