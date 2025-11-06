using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace myOpperAgent.Dto
{
	public class OpperCallResponse
	{
		[JsonPropertyName("message")]
		public string? Message { get; set; }

		[JsonPropertyName("tool_calls")]
		public List<ToolCallInfo>? ToolCalls { get; set; }

		[JsonPropertyName("span_id")]
		public string? SpanId { get; set; }

		[JsonPropertyName("duration_ms")]
		public int? DurationMs { get; set; }

		[JsonPropertyName("model")]
		public string? Model { get; set; }
	}
}
