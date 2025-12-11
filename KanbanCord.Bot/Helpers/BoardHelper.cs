using DSharpPlus;
using DSharpPlus.Entities;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;

namespace KanbanCord.Bot.Helpers;

public static class BoardHelper
{
    public static async Task<DiscordEmbed> GetBoardEmbed(DiscordClient client, IReadOnlyList<TaskItem> boardItems)
    {
        var embed = new DiscordEmbedBuilder()
            .WithDefaultColor()
            .WithAuthor(Strings.BoardAuthor);
        
        var backlogString = await boardItems.GetBoardTaskString(client, BoardStatus.Backlog);
        embed.AddField(Strings.BoardFieldBacklog, backlogString);
        
        var inProgressString = await boardItems.GetBoardTaskString(client, BoardStatus.InProgress);
        embed.AddField(Strings.BoardFieldInProgress, inProgressString);
        
        var compltedString = await boardItems.GetBoardTaskString(client, BoardStatus.Completed);
        embed.AddField(Strings.BoardFieldCompleted, compltedString);
        
        return embed;
    }
}