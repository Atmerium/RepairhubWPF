using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepairhubWPF
{
	public class WordOrder
	{
		public long Id { get; set; }
		public string CustomerName { get; set; }
		public string DeviceType { get; set; }
		public string Issue {  get; set; }
		public string Priority { get; set; }
		public DateTime DueDate { get; set; }		
	}
}
