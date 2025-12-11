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
    [Command("move")]
    [Description("Move uma tarefa de uma coluna para outra.")]
    public async ValueTask TaskMoveCommand(
        SlashCommandContext context,
        [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task,
        [SlashChoiceProvider<ColumnChoiceProvider>] int to)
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
        
        if (taskItem.Status == (BoardStatus)to)
        {
            embed.WithDescription(string.Format(Strings.TaskMoveAlreadyInColumn, ((BoardStatus)to).ToFormattedString()));
            
            await context.RespondAsync(embed);
            return;
        }
        
        var fromColumn = taskItem.Status;
        
        taskItem.Status = (BoardStatus)to;
        taskItem.LastUpdatedAt = DateTime.UtcNow;
        
        await _taskItemRepository.UpdateTaskItemAsync(taskItem);
        
        embed.WithDescription(
                string.Format(Strings.TaskMoveSuccess, taskItem.Title, fromColumn.ToFormattedString(), ((BoardStatus)to).ToFormattedString()));
        
        await context.RespondAsync(embed);
    }
}