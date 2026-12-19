using EF_Project.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Project.Data
{
	internal class AndriaClausDbContext : DbContext
	{

		public AndriaClausDbContext()
		{
		}

		public AndriaClausDbContext(DbContextOptions<AndriaClausDbContext> options) : base(options)
		{
		}


		public DbSet<Santa> Santas { get; set; }
		public DbSet<Elf> Elfs { get; set; }


		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder);
			optionsBuilder.UseSqlServer("Server=LAPTOP-HE9JLDVE; Integrated Security = True; Database=AndriaClaus; TrustServerCertificate=True;");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
