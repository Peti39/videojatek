using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace videojatek
{
	public class Db
	{
		public string ConnString =
			"server=localhost;port=3306;database=videojatek_bolt;user id=root;password=;";
		

		public List<Jatekok> JatekokLekerdezes()
		{
			MySqlConnection conn = new MySqlConnection(ConnString);
			conn.Open();
			List<Jatekok> result = new List<Jatekok>();

			string sql = "SELECT * FROM jatekok";
			MySqlCommand cmd = new MySqlCommand(sql,conn);

			MySqlDataReader reader = cmd.ExecuteReader();

			while (reader.Read())
			{
				int Id = reader.GetInt32("id");
				string Name = reader.GetString("nev");
				int Ar = reader.GetInt32("ar");
				string Kategoria = reader.GetString("kategoria");
				bool Felnot = reader.GetBoolean("felnott");

				Jatekok jatek = new Jatekok(Id, Name, Ar, Kategoria, Felnot);
				result.Add(jatek);

			}
			return result;

		}
	}
}
