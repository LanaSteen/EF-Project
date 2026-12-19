using EF_Project.Models;
using EF_Project.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Project.Services
{
	internal class SantaService
	{
		private readonly SantaRepository _santaRepository;

		public SantaService(SantaRepository santaRepository)
		{
			_santaRepository = santaRepository;
		}



		public void AddSanta(Santa santa)
		{
			_santaRepository.AddSanta(santa);
		}
		public Santa GetSantaById(int id)
		{
			if (id <= 0)
			{
				throw new ArgumentException("Santa's wrong ID");
			}
			return _santaRepository.GetSantaById(id);
		}

		public List<Santa> GetAllSantas()
		{
			return _santaRepository.GetAllSantas();
		}
		
		public void UpdateSanta(Santa santa)
		{
			_santaRepository.UpdateSanta(santa);
		}

		public void DeleteSanta(int id)
		{
			_santaRepository.DeleteSanta(id);
		}	


	}
}
