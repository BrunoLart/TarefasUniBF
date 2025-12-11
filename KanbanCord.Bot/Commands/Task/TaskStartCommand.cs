using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Bot.Helpers;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("start")]
    [Description("Inicia uma tarefa e a move do Backlog para a coluna Em Progresso.")]
    public async ValueTask TaskStartCommand(SlashCommandContext context, [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<BacklogTaskItemsAutoCompleteProvider>] string task)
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

        taskItem.Status = BoardStatus.InProgress;
        taskItem.LastUpdatedAt = DateTime.UtcNow;
        
        await _taskItemRepository.UpdateTaskItemAsync(taskItem);

        var commands = await context.Client.GetGlobalApplicationCommandsAsync();
        
        embed.WithDescription(
                string.Format(Strings.TaskStartSuccess, taskItem.Title, commands.GetMention(["board"])));
        
        await context.RespondAsync(embed);
    }
}