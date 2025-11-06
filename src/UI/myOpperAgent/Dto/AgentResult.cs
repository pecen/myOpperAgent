using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myOpperAgent.Dto
{
	public class AgentResult
	{
		public bool Error { get; set; }
		public string? FinalThoughts { get; set; }
		public double Cost { get; set; }
	}
}
