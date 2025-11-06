namespace myOpperAgent
{
	internal class Program
	{
		static async Task Main(string[] args)
		{
			string apiKey = Environment.GetEnvironmentVariable("OPPER_API_KEY");

			if (string.IsNullOrEmpty(apiKey))
			{
				Console.WriteLine("Error: OPPER_API_KEY environment variable not set");
				return;
			}

			var agent = new OpperAgent(apiKey);

			Console.WriteLine("Doing agent stuff...");
			var result = await agent.PlanAndExecuteAsync(
				"What was the temperature in Stockholm 2 hours ago?"
			);
			Console.WriteLine("Done");

			if (result.Error)
			{
				Console.WriteLine("It failed.");
			}
			else
			{
				Console.WriteLine(result.FinalThoughts);
				Console.WriteLine($"Cost: ${result.Cost:F4}");
			}
		}
	}
}

