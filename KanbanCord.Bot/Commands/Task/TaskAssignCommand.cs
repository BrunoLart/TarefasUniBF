using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Resources;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("assign")]
    [Description("Atribui uma tarefa a um usuário.")]
    public async ValueTask TaskAssignCommand(
        SlashCommandContext context,
        [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task,
        [Description("O usuário para atribuir esta tarefa, deixe vazio para remover atribuição")] DiscordUser? assignee = null)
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

        if (assignee is null)
        {
            if (taskItem.AssigneeId is null)
            {
                embed.WithDescription(Strings.TaskAssignNoAssignee);
            
                await context.RespondAsync(embed);
                return;
            }
            
            var assignedUser = await context.Client.GetUserAsync(taskItem.AssigneeId!.Value);
            
            taskItem.AssigneeId = null;
            taskItem.LastUpdatedAt = DateTime.UtcNow;
            
            await _taskItemRepository.UpdateTaskItemAsync(taskItem);
            
            embed.WithDescription(string.Format(Strings.TaskAssignRemoved, taskItem.Title, assignedUser.Mention));
            
            await context.RespondAsync(embed);
        }
        else
        {
            taskItem.AssigneeId = assignee.Id;
            taskItem.LastUpdatedAt = DateTime.UtcNow;
        
            await _taskItemRepository.UpdateTaskItemAsync(taskItem);

            bool directMessageSentToAssignee;

            try
            {
                var assigneeEmbed = new DiscordEmbedBuilder()
                    .WithDefaultColor()
                    .WithAuthor(context.Guild!.Name, iconUrl: context.Guild.IconUrl)
                    .WithTitle(Strings.TaskAssignDMTitle)
                    .AddField(Strings.TaskAssignDMTaskName, taskItem.Title)
                    .AddField(Strings.TaskAssignDMTaskDescription, taskItem.Description);
            
                await assignee.SendMessageAsync(assigneeEmbed);

                directMessageSentToAssignee = true;
            }
            catch (Exception)
            {
                directMessageSentToAssignee = false;
            }

            embed.WithDescription(string.Format(Strings.TaskAssignSuccess, taskItem.Title, assignee.Mention));
        
            var response = new DiscordInteractionResponseBuilder()
                .AddMention(new UserMention(assignee))
                .AddEmbed(embed);
        
            if (!directMessageSentToAssignee)
                response.WithContent(assignee.Mention);
        
            await context.Interaction.CreateResponseAsync(DiscordInteractionResponseType.ChannelMessageWithSource, response);
        }
    }
}