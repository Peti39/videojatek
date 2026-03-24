using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace videojatek
{
	
	public class Statisztika
	{
		public List<Jatekok> jatekok;
		public Statisztika() 
		{
			jatekok = new List<Jatekok>();
			try
			{
				Db db = new Db();
				jatekok = db.JatekokLekerdezes();
			}
			catch (Exception ex)
			{
				Console.WriteLine("No adatbázis: " + ex.Message);
			}
			
				Run();
			
			

		}

		public void Run()
		{
			f1();
			f2();
			f3();
			f4();
		}

		public void f1()
		{
			var legd = jatekok.MaxBy(j => j.Ar);
			Console.WriteLine("Legdrágább játék:\n"+legd.Name);
		}

		public void f2()
		{
			Console.WriteLine("Akció játékok száma:\n"+jatekok.Count(j=> j.Kategoria == "Akció"));
		}

		public void f3()
		{
			var beadot = Console.ReadLine();
			Console.WriteLine(jatekok.Any(j=>j.Name == beadot)?"van":"nincs");
		}

		public void f4()
		{
			Console.WriteLine("Felnőtt: "+jatekok.Count(j=>j.Felnot == true)+"\nNem felnőtt: "+ jatekok.Count(j => j.Felnot == false));
		}
	}
}
