using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Commands.Trees;
using DSharpPlus.Entities;
using KanbanCord.Core.Models;

namespace KanbanCord.Bot.Providers;

public class PriorityChoiceProvider : IChoiceProvider
{
    private static readonly IReadOnlyList<DiscordApplicationCommandOptionChoice> Priorities =
    [
        new(Priority.Low.ToLocalizedString(), (int)Priority.Low),
        new(Priority.Medium.ToLocalizedString(), (int)Priority.Medium),
        new(Priority.High.ToLocalizedString(), (int)Priority.High)
    ];

    public ValueTask<IEnumerable<DiscordApplicationCommandOptionChoice>> ProvideAsync(CommandParameter parameter) =>
        ValueTask.FromResult(Priorities.AsEnumerable());
}