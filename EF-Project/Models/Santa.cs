using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Project.Models
{
	internal class Santa
	{
		public int Id { get; set; }
		public string Desccription { get; set; }
		public decimal Salary { get; set; }
		public List<Elf> Elfs { get; set; }
	}
}
