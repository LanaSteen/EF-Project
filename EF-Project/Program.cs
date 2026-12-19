using EF_Project.Data;
using EF_Project.Models;
using EF_Project.Repositories;
using EF_Project.Services;

namespace EF_Project
{
	internal class Program
	{
		static void Main(string[] args)
		{

			AndriaClausDbContext context = new AndriaClausDbContext();
			SantaRepository santaRepository = new SantaRepository(context);

			SantaService santaService = new SantaService(santaRepository);

			santaService.AddSanta(new Santa { Desccription = "The jolly man in red who brings gifts to children on Christmas Eve.", Salary = 100000 });


		}
	}
}
