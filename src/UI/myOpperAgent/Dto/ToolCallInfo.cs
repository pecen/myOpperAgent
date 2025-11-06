using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace myOpperAgent.Dto
{
	public class ToolCallInfo
	{
		[JsonPropertyName("name")]
		public string Name { get; set; }

		[JsonPropertyName("arguments")]
		public Dictionary<string, object> Arguments { get; set; }
	}
}
