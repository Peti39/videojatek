using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace videojatek
{
	public class Jatekok
	{
		public Jatekok(int id, string name, int ar, string kategoria, bool felnot)
		{
			Id = id;
			Name = name;
			Ar = ar;
			Kategoria = kategoria;
			Felnot = felnot;
		}

		public int Id { get; set; }
		public string Name { get; set; }
		public int Ar { get; set; }
		public string Kategoria { get; set; }
		public bool Felnot {  get; set; }
	}
}
