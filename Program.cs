using ConsoleAgent;
using dotenv.net;
using Microsoft.Extensions.Hosting;

DotEnv.Load(new DotEnvOptions(probeForEnv: true));

string provider = "gemini";
string model = "gemini-2.5-flash-lite";

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--provider" && i + 1 < args.Length)
        provider = args[i + 1].ToLower();
    if (args[i] == "--model" && i + 1 < args.Length)
        model = args[i + 1];
}

var builder = Host.CreateApplicationBuilder(args);
Startup.ConfigureServices(builder, provider, model);
var host = builder.Build();

await ChatAgent.RunAsync(host.Services);