using EF_Project.Data;
using EF_Project.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Project.Repositories
{
	internal class SantaRepository
	{
		private readonly AndriaClausDbContext _context;

		public SantaRepository(AndriaClausDbContext context)
		{
			_context = context;
		}


		public void AddSanta(Santa santa)
		{
			_context.Santas.Add(santa);
			_context.SaveChanges();
		}


		public Santa GetSantaById(int id)
		{
			return _context.Santas.Find(id);
		}


		public List<Santa> GetAllSantas()
		{
			return _context.Santas.ToList();
		}

		public void UpdateSanta(Santa santa)
		{
			_context.Santas.Update(santa);
			_context.SaveChanges();
		}

		public void DeleteSanta(int id)
		{
			var santa = _context.Santas.Find(id);
			if (santa != null)
			{
				_context.Santas.Remove(santa);
				_context.SaveChanges();
			}
		}
	}
}
