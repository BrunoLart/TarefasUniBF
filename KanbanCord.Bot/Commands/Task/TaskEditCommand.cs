using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Bot.Helpers;
using KanbanCord.Core.Constants;
using KanbanCord.Core.Resources;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("edit")]
    [Description("Edita o título e/ou descrição de uma tarefa.")]
    public async ValueTask TaskEditCommand(SlashCommandContext context, [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task)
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
        
        var modalId = Guid.NewGuid().ToString();
        
        var modal = new DiscordInteractionResponseBuilder()
            .WithCustomId(modalId)
            .WithTitle(Strings.TaskEditModalTitle)
            .AddComponents(new DiscordTextInputComponent(
                Strings.TaskAddTitleLabel,
                "titleField",
                Strings.TaskAddTitlePlaceholder,
                taskItem.Title,
                max_length: Limits.TaskTitleMaxLength))
            .AddComponents(new DiscordTextInputComponent(
                Strings.TaskAddDescriptionLabel,
                "descriptionField",
                Strings.TaskAddDescriptionPlaceholder,
                taskItem.Description,
                max_length: Limits.TaskDescriptionMaxLength,
                style: DiscordTextInputStyle.Paragraph));
        
        await context.Interaction.CreateResponseAsync(DiscordInteractionResponseType.Modal, modal);
        
        var interaction = context.Client.ServiceProvider.GetRequiredService<InteractivityExtension>();

        var response = await interaction.WaitForModalAsync(modal.CustomId, TimeSpan.FromMinutes(10));
        
        if (!response.TimedOut)
        {
            var modalInteraction = response.Result.Values;
            
            taskItem.Title = modalInteraction["titleField"];
            taskItem.Description = modalInteraction["descriptionField"];
            taskItem.LastUpdatedAt = DateTime.UtcNow;
            
            await _taskItemRepository.UpdateTaskItemAsync(taskItem);

            var commands = await context.Client.GetGlobalApplicationCommandsAsync();
            
            embed.WithDescription(
                    string.Format(Strings.TaskEditSuccess, taskItem.Title, commands.GetMention(["board"])));
            
            await response.Result.Interaction.CreateResponseAsync(
                DiscordInteractionResponseType.ChannelMessageWithSource,
                new DiscordInteractionResponseBuilder()
                    .AddEmbed(embed));
        }
    }
}