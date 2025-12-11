using System.ComponentModel;
using DSharpPlus;
using DSharpPlus.BetterPagination.Extensions;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ContextChecks;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("view")]
    [Description("Visualiza os detalhes de uma tarefa, como descrição, autor e comentários.")]
    [RequirePermissions(userPermissions: [], botPermissions: [])]
    public async ValueTask TaskViewCommand(SlashCommandContext context, [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task)
    {
        var taskItem = await _taskItemRepository.GetTaskItemByObjectIdOrDefaultAsync(new ObjectId(task));

        var embed = new DiscordEmbedBuilder()
            .WithDefaultColor();
        
        if (taskItem is null)
        {
            embed.WithDescription(Strings.TaskNotFound);
            
            await context.RespondAsync(embed);
            return;
        }
        
        var author = await context.Client.GetUserAsync(taskItem.AuthorId);
        
        var assignee = taskItem.AssigneeId is not null
            ? await context.Client.GetUserAsync(taskItem.AssigneeId.Value)
            : null;

        var priorityString = taskItem.Priority switch
        {
            Priority.Low => ":yellow_circle: Baixa",
            Priority.High => ":red_circle: Alta",
            _ => ":orange_circle: Média"
        };
        
        embed
            .WithAuthor(author.Username, iconUrl: author.AvatarUrl)
            .AddField(Strings.TaskViewTitleLabel, taskItem.Title)
            .AddField(Strings.TaskViewDescriptionLabel, taskItem.Description)
            .AddField(Strings.TaskViewAuthorLabel, author.Mention)
            .AddField(Strings.TaskViewAssignedToLabel, assignee is not null ? assignee.Mention : Strings.TaskViewAssignedToNone)
            .AddField(Strings.TaskViewCurrentColumnLabel, taskItem.Status.ToFormattedString())
            .AddField(Strings.TaskViewPriorityLabel, priorityString)
            .AddField(Strings.TaskViewCreatedAtLabel, Formatter.Timestamp(taskItem.CreatedAt, TimestampFormat.LongDateTime))
            .AddField(Strings.TaskViewLastUpdatedAtLabel, Formatter.Timestamp(taskItem.LastUpdatedAt, TimestampFormat.LongDateTime));
        
        var addCommentButton = new DiscordButtonComponent(
            DiscordButtonStyle.Secondary,
            $"{taskItem.Id.ToString()}.add-comment",
            Strings.TaskViewAddCommentButton,
            false,
            new DiscordComponentEmoji(DiscordEmoji.FromName(context.Client, ":speech_balloon:")));
        
        if (!taskItem.Comments.Any())
        {
            var response = new DiscordMessageBuilder()
                .AddEmbed(embed)
                .AddComponents(addCommentButton);
            
            await context.RespondAsync(response);
            return;
        }

        embed.WithFooter(Strings.TaskViewCommentsFooter);
        
        List<Page> pages = [new() { Embed = embed }];

        foreach (var comment in taskItem.Comments)
        {
            var commenter = await context.Client.GetUserAsync(comment.AuthorId);

            var commentEmbed = new DiscordEmbedBuilder()
                .WithDefaultColor()
                .WithAuthor(commenter.Username, iconUrl: commenter.AvatarUrl)
                .WithDescription(comment.Text)
                .AddField(Strings.TaskViewCommentAddedLabel, Formatter.Timestamp(comment.CreatedAt, TimestampFormat.LongDateTime));
            
            pages.Add(new Page { Embed = commentEmbed });
        }

        await context.SendBetterPaginatedMessageAsync(pages, [addCommentButton], allowUsageByAnyone: true);
    }
}