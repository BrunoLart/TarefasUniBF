using System.ComponentModel;
using System.Diagnostics;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using KanbanCord.Bot.Extensions;
using KanbanCord.Core.Helpers;
using KanbanCord.Core.Resources;

namespace KanbanCord.Bot.Commands;

public class StatsCommand
{
    [Command("stats")]
    [Description("Exibe algumas estatísticas do bot.")]
    public async ValueTask ExecuteAsync(SlashCommandContext context)
    {
        var botVersion = EnvironmentHelpers.GetApplicationVersion();
        
        var guildCount = context.Client.Guilds.Count;
        
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
        var heapMemory = $"{GC.GetTotalMemory(true) / 1024 / 1024:n0} MB";

        using var process  = Process.GetCurrentProcess();
        var uptime = DateTimeOffset.UtcNow.Subtract(process.StartTime);
        var uptimeDays = uptime.Days;
        var remainingHours = uptime.Hours % 24;
        
        var latency = context.Client.GetConnectionLatency(context.Guild!.Id).Milliseconds;
        
        var embed = new DiscordEmbedBuilder()
            .WithDefaultColor()
            .WithThumbnail(context.Client.CurrentUser.AvatarUrl)
            .AddField(Strings.StatsLatency, latency == 0 ? Strings.StatsLatencyWaiting : string.Format(Strings.StatsLatencyMs, latency))
            .AddField(Strings.StatsServers, guildCount.ToString())
            .AddField(Strings.StatsMemoryUsage, heapMemory)
            .AddField(Strings.StatsUptime, string.Format(Strings.StatsUptimeDays, uptimeDays, remainingHours))
            .AddField(Strings.StatsBotVersion, botVersion);
        
        await context.RespondAsync(embed);
    }
}