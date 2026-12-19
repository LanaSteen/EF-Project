using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Project.Models
{
	internal class Elf
	{
		public int Id { get; set; }
		public int SantaId { get; set; }
		public Santa Santa { get; set; }
	}
}
