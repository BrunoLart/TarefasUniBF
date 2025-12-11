using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("priority")]
    [Description("Define uma prioridade para uma tarefa.")]
    public async ValueTask TaskPriorityCommand(
        SlashCommandContext context,
        [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task,
        [SlashChoiceProvider<PriorityChoiceProvider>] int priority)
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
        
        if (taskItem.Priority == (Priority)priority)
        {
            var notFoundEmbed = new DiscordEmbedBuilder()
                .WithDefaultColor()
                .WithDescription(
                    string.Format(Strings.TaskPriorityAlreadySet, ((Priority)priority).ToLocalizedString()));
            
            await context.RespondAsync(notFoundEmbed);
            return;
        }
        
        var fromPriority = taskItem.Priority;
        
        taskItem.Priority = (Priority)priority;
        taskItem.LastUpdatedAt = DateTime.UtcNow;
        
        await _taskItemRepository.UpdateTaskItemAsync(taskItem);
        
        embed.WithDescription(
                string.Format(Strings.TaskPrioritySuccess, taskItem.Title, fromPriority.ToLocalizedString(), ((Priority)priority).ToLocalizedString()));
        
        await context.RespondAsync(embed);
    }
}