using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using KanbanCord.Bot.Extensions;
using KanbanCord.Bot.Helpers;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("user")]
    [Description("Exibe todas as tarefas atribuídas a um usuário especificado.")]
    [RequirePermissions(userPermissions: [], botPermissions: [])]
    public async ValueTask TaskUserCommand(SlashCommandContext context, DiscordUser user)
    {
        var boardItems = await _taskItemRepository.GetAllTaskItemsByGuildIdAsync(context.Guild!.Id);
        
        var embed = new DiscordEmbedBuilder()
            .WithDefaultColor()
            .WithAuthor(Strings.TaskUserAuthor)
            .WithDescription(string.Format(Strings.TaskUserDescription, user.Mention));
        
        var backlogString = await boardItems.GetBoardTaskString(context.Client, BoardStatus.Backlog, user.Id);
        embed.AddField(Strings.BoardFieldBacklog, backlogString);
        
        var inProgressString = await boardItems.GetBoardTaskString(context.Client, BoardStatus.InProgress, user.Id);
        embed.AddField(Strings.BoardFieldInProgress, inProgressString);
        
        var compltedString = await boardItems.GetBoardTaskString(context.Client, BoardStatus.Completed, user.Id);
        embed.AddField(Strings.BoardFieldCompleted, compltedString);

        await context.RespondAsync(embed);
    }
}