using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Constants;
using KanbanCord.Core.Resources;

namespace KanbanCord.Bot.Commands;

public class RepositoryCommand
{
    [Command("repository")]
    [Description("Obtenha a URL do repositório deste bot e outras informações.")]
    public async ValueTask ExecuteAsync(SlashCommandContext context)
    {
        var embed = new DiscordEmbedBuilder()
            .WithDefaultColor()
            .WithAuthor(Strings.RepositoryAuthor)
            .AddField("O que é Tarefas UniBF?",
                Strings.RepositoryWhatIs)
            .AddField("Projeto de Código Aberto",
                string.Format(Strings.RepositoryOpenSource, Source.LicenseUrl));
        
        var response = new DiscordMessageBuilder()
            .AddEmbed(embed)
            .AddComponents(
                new DiscordLinkButtonComponent(Source.RepositoryUrl, Strings.RepositoryGithubButton),
                new DiscordLinkButtonComponent($"https://discord.com/oauth2/authorize?client_id={context.Client.CurrentUser.Id}", Strings.RepositoryInviteButton));
        
        await context.RespondAsync(response);
    }
}