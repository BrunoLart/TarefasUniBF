using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.SlashCommands.ArgumentModifiers;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity.Extensions;
using KanbanCord.Bot.Providers;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Resources;
using MongoDB.Bson;

namespace KanbanCord.Bot.Commands.Task;

partial class TaskCommandGroup
{
    [Command("delete")]
    [Description("Exclui uma tarefa completamente, isso ignorará o arquivo e nunca mais será acessível.")]
    public async ValueTask TaskDeleteCommand(SlashCommandContext context, [Description("Pesquise pela tarefa para selecionar")] [SlashAutoCompleteProvider<AllTaskItemsAutoCompleteProvider>] string task)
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
        
        var deleteButton = new DiscordButtonComponent(DiscordButtonStyle.Danger, Guid.NewGuid().ToString(), Strings.TaskDeleteButton);
        
        var author = await context.Client.GetUserAsync(taskItem.AuthorId);

        embed
            .WithAuthor(Strings.TaskDeleteAuthor)
            .WithDescription(Strings.TaskDeleteConfirm)
            .AddField(Strings.TaskDeleteTitleLabel, taskItem.Title)
            .AddField(Strings.TaskDeleteDescriptionLabel, taskItem.Description)
            .AddField(Strings.TaskDeleteAuthorLabel, author.Mention);
        
        var responseMessage = new DiscordMessageBuilder()
            .AddEmbed(embed)
            .AddComponents(deleteButton);
        
        await context.RespondAsync(responseMessage);
        
        var message = await context.Interaction.GetOriginalResponseAsync();

        var response = await message.WaitForButtonAsync();

        switch (response.TimedOut)
        {
            case false when response.Result.Id == deleteButton.CustomId && response.Result.User.Id == context.User.Id:
            {
                await _taskItemRepository.RemoveTaskItemAsync(taskItem);
            
                var deletedEmbed = new DiscordEmbedBuilder()
                    .WithDefaultColor()
                    .WithDescription(string.Format(Strings.TaskDeleteSuccess, taskItem.Title));
            
                await response.Result.Interaction.CreateResponseAsync(
                    DiscordInteractionResponseType.UpdateMessage,
                    new DiscordInteractionResponseBuilder()
                        .AddEmbed(deletedEmbed));

                return;
            }
            case true:
            {
                deleteButton.Disable();
            
                var timedOutMessage = new DiscordMessageBuilder()
                    .AddEmbed(embed)
                    .AddComponents(deleteButton);
            
                await message.ModifyAsync(timedOutMessage);
                break;
            }
        }
    }
}