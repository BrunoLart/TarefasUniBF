using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity;
using KanbanCord.Bot.Extensions;
using KanbanCord.Bot.Helpers;
using KanbanCord.Core.Constants;
using KanbanCord.Core.Models;
using KanbanCord.Core.Resources;
using Microsoft.Extensions.DependencyInjection;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("add")]
    [Description("Adiciona uma tarefa ao backlog")]
    public async ValueTask TaskAddCommand(SlashCommandContext context)
    {
        var modal = new DiscordInteractionResponseBuilder()
            .WithCustomId(Guid.NewGuid().ToString())
            .WithTitle(Strings.TaskAddModalTitle)
            .AddComponents(new DiscordTextInputComponent(
                Strings.TaskAddTitleLabel,
                "titleField",
                Strings.TaskAddTitlePlaceholder,
                max_length: Limits.TaskTitleMaxLength))
            .AddComponents(new DiscordTextInputComponent(
                Strings.TaskAddDescriptionLabel,
                "descriptionField",
                Strings.TaskAddDescriptionPlaceholder,
                max_length: Limits.TaskDescriptionMaxLength,
                style: DiscordTextInputStyle.Paragraph));
        
        await context.Interaction.CreateResponseAsync(DiscordInteractionResponseType.Modal, modal);
        
        var interaction = context.Client.ServiceProvider.GetRequiredService<InteractivityExtension>();

        var response = await interaction.WaitForModalAsync(modal.CustomId, TimeSpan.FromMinutes(5));
        
        if (!response.TimedOut)
        {
            var modalInteraction = response.Result.Values;
            
            var newTask = new TaskItem
            {
                GuildId = context.Guild!.Id,
                Title = modalInteraction["titleField"],
                Description = modalInteraction["descriptionField"],
                AuthorId = context.User.Id,
            };
            
            await _taskItemRepository.AddTaskItemAsync(newTask);

            var commands = await context.Client.GetGlobalApplicationCommandsAsync();
            
            var embed = new DiscordEmbedBuilder()
                .WithDefaultColor()
                .WithDescription(
                    string.Format(Strings.TaskAddSuccess, newTask.Title, commands.GetMention(["board"])));
            
            await response.Result.Interaction.CreateResponseAsync(
                DiscordInteractionResponseType.ChannelMessageWithSource,
                new DiscordInteractionResponseBuilder()
                    .AddEmbed(embed));
        }
    }
}