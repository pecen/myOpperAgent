using myOpperAgent.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace myOpperAgent
{
	public class OpperAgent
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiKey;

		public OpperAgent(string apiKey)
		{
			_apiKey = apiKey;
			_httpClient = new HttpClient();
			_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
		}

		public async Task<AgentResult> PlanAndExecuteAsync(string query)
		{
			var maxIterations = 10;
			var iteration = 0;
			double totalCost = 0.0;
			string conversationContext = query;

			while (iteration < maxIterations)
			{
				iteration++;

				var response = await CallOpperApiAsync(conversationContext);

				if (response == null || response.Message == null)
				{
					return new AgentResult
					{
						Error = true,
						FinalThoughts = "Failed to get response from API",
						Cost = totalCost
					};
				}

				totalCost += EstimateCost(response);

				// Check if tools were called
				if (response.ToolCalls != null && response.ToolCalls.Any())
				{
					// Execute each tool call
					var toolResults = new StringBuilder();
					foreach (var toolCall in response.ToolCalls)
					{
						var result = ExecuteTool(toolCall);
						toolResults.AppendLine($"Tool: {toolCall.Name}");
						toolResults.AppendLine($"Result: {result}");
					}

					// Build context for next iteration
					conversationContext = $@"
Previous query: {conversationContext}
Assistant thought: {response.Message}

Tool results:
{toolResults}

Please provide a final answer based on these tool results.";
				}
				else
				{
					// No more tool calls, we have the final answer
					return new AgentResult
					{
						Error = false,
						FinalThoughts = response.Message,
						Cost = totalCost
					};
				}
			}

			return new AgentResult
			{
				Error = true,
				FinalThoughts = "Max iterations reached",
				Cost = totalCost
			};
		}

		private async Task<OpperCallResponse> CallOpperApiAsync(string input)
		{
			try
			{
				// Define tools in Opper's format
				var tools = new[]
				{
					new
					{
						name = "get_local_time",
						description = "Get the local time in a human readable format",
						parameters = new
						{
							type = "object",
							properties = new Dictionary<string, object>
							{
								["city"] = new { type = "string", description = "The city name" },
								["country"] = new { type = "string", description = "The country name" }
							},
							required = new[] { "city", "country" }
						}
					},
					new
					{
						name = "get_weather",
						description = "Get the weather, given a location and a unix timestamp",
						parameters = new
						{
							type = "object",
							properties = new Dictionary<string, object>
							{
								["city"] = new { type = "string", description = "The city name" },
								["country"] = new { type = "string", description = "The country name" },
								["unixtimestamp"] = new { type = "integer", description = "Unix timestamp for the weather query" }
							},
							required = new[] { "city", "country", "unixtimestamp" }
						}
					}
				};

				var requestBody = new
				{
					name = "weather_agent",
					instructions = "You are a helpful assistant that can check local time and weather. Use the provided tools to answer user questions.",
					input = input,
					tools = tools
				};

				var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
				{
					DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
				});

				Console.WriteLine($"Request: {json}");

				var content = new StringContent(json, Encoding.UTF8, "application/json");

				var response = await _httpClient.PostAsync(
					"https://api.opper.ai/v2/call",
					content
				);

				var responseContent = await response.Content.ReadAsStringAsync();

				if (!response.IsSuccessStatusCode)
				{
					Console.WriteLine($"API Error {response.StatusCode}: {responseContent}");
					return null;
				}

				Console.WriteLine($"Response: {responseContent}");

				var opperResponse = JsonSerializer.Deserialize<OpperCallResponse>(
					responseContent,
					new JsonSerializerOptions
					{
						PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
						PropertyNameCaseInsensitive = true
					}
				);

				return opperResponse;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Exception: {ex.Message}");
				Console.WriteLine($"Stack trace: {ex.StackTrace}");
				return null;
			}
		}

		private string ExecuteTool(ToolCallInfo toolCall)
		{
			try
			{
				var argsDict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
					JsonSerializer.Serialize(toolCall.Arguments)
				);

				return toolCall.Name switch
				{
					"get_local_time" => GetLocalTime(
						argsDict["city"].GetString(),
						argsDict["country"].GetString()
					),
					"get_weather" => GetWeather(
						argsDict["city"].GetString(),
						argsDict["country"].GetString(),
						argsDict["unixtimestamp"].GetInt64()
					),
					_ => "Unknown function"
				};
			}
			catch (Exception ex)
			{
				return $"Error executing tool: {ex.Message}";
			}
		}

		private string GetLocalTime(string city, string country)
		{
			Console.WriteLine($"Called GetLocalTime({city}, {country})");
			return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		}

		private string GetWeather(string city, string country, long unixtimestamp)
		{
			Console.WriteLine($"Called GetWeather({city}, {country}, {unixtimestamp})");

			// Convert timestamp to datetime for display
			var dateTime = DateTimeOffset.FromUnixTimeSeconds(unixtimestamp).DateTime;
			Console.WriteLine($"Timestamp corresponds to: {dateTime}");

			return "{\"weather\": \"snowy\", \"temp\": 4, \"precipitation\": " +
				"}";
		}

		private double EstimateCost(OpperCallResponse response)
		{
			// Opper tracks costs, you may get this from response metadata if available
			return 0.001; // Placeholder
		}
	}
}


