using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleAgent;

public static class ChatAgent
{
    public static async Task RunAsync(IServiceProvider sp)
    {
        var client = sp.GetRequiredService<IChatClient>();

        var chatOptions = sp.GetRequiredService<ChatOptions>();

        var history = new List<ChatMessage>
        {
            new(ChatRole.System, "You are a helpful CLI assistant. Use the provided functions when appropriate.")
        };
        
        Console.WriteLine("Ask me anything (empty = exit)");

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;
            Console.ResetColor();

            history.Add(new ChatMessage(ChatRole.User, input));

            try
            {
                var response = await client.GetResponseAsync(history, chatOptions);
                Console.WriteLine(response.Text);
                history.AddRange(response.Messages);
            }
            catch (Exception)
            {
                Console.WriteLine("There is no enough quota, please try again later or use another model.");
            }
        }
    }
}