using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.TextCommands;
using System.Threading.Tasks;
using System.ComponentModel;




namespace Vergil
{
    internal class VergilCommands
    {

        [Command("ping")]
        [Description("Responds with 'Pong!' For testing latency")]
        public async Task PingTextCommand(CommandContext ctx)
        {
            await ctx.RespondAsync("🏓 Pong!");
        }

        [Command("hello")]
        [Description("Responds with 'Hello [usuer]!'")]
        public async Task HelloCommand(CommandContext ctx)
        {
            await ctx.RespondAsync($"Hello, {ctx.User.Username}!");
        }


    }
}
