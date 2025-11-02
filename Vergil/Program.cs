using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Processors.TextCommands.Parsing;
using DSharpPlus.Entities;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;



namespace Vergil
{
    class Program
    {
        static async Task Main(string[] args)
        {

            //Pra configurar uma variável de ambiente no Visual Studio 2022:
            //- Depurar > Propriedades de depuração de [Nome_do_projeto] > Variáveis de ambiente

            string token = Environment.GetEnvironmentVariable("DISCORD_TOKEN"); //E você acessa ela assim
            
            Console.WriteLine("Vergil V1.0");

            DiscordClientBuilder builder = DiscordClientBuilder.CreateDefault
            (
                token,
                DiscordIntents.AllUnprivileged
                    | DiscordIntents.MessageContents
            );

            builder.UseCommands((_, config) =>
            {
                var prefixResolver = new DefaultPrefixResolver(true, "v!");
                var textCommandProcessor = new TextCommandProcessor(new TextCommandConfiguration()

                {
                    PrefixResolver = prefixResolver.ResolvePrefixAsync
                });
                config.AddProcessor(textCommandProcessor);
                config.AddProcessor<SlashCommandProcessor>();

                config.AddCommands(typeof(VergilCommands));


            });


            DiscordClient client = builder.Build();

            
            await client.ConnectAsync();
            await Task.Delay(-1);

        }
    }
}



