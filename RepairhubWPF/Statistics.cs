using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace RepairhubWPF
{
	public class Statistics
	{
		private const string ConnStr = "Server=localhost;Port=3306;Database=repairhub;User Id=root;Password=;";

		public void Run()
		{
			try
			{
				using var conn = new MySqlConnection(ConnStr);
				conn.Open();

				ElsoFeladat(conn);
				MasodikFeladat(conn);
				HarmadikFeladat(conn);
			}
			catch (MySqlException ex)
			{
				Console.WriteLine("Adatbázis hiba. NEm érhető el az adtbázis vagy hibás a kapcsolat!");
				Console.WriteLine(ex.Message);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Váratlan hiba történt!");
				Console.WriteLine(ex.Message);
			}
		}

		public void ElsoFeladat(MySqlConnection connection)
		{
			using var cmd = new MySqlCommand("SELECT COUNT(*) FROM workorders WHERE priority = 'high'", connection);

			var count = Convert.ToInt32(cmd.ExecuteScalar());
			Console.WriteLine($"Sűrgős munkanapok száma: {count}");
		}

		public void MasodikFeladat(MySqlConnection connection)
		{
			string sql = "SELECT w.customer_name, d.type, w.issue, w.priority, w.due_date FROM workorders w JOIN devices d ON d.id = w.device_id ORDER BY w.created_at ASC LIMIT 1";
			
			using var cmd = new MySqlCommand(sql, connection);
			using var reader = cmd.ExecuteReader();

			if (reader.Read())
			{
				string customer = reader.GetString(0);
				string type = reader.GetString(1);
				string issue = reader.GetString(2);
				string priority = reader.GetString(3);
				string dueDate = reader.GetDateTime(4).ToString("yyyy.MM.dd");
				Console.WriteLine("Legrégebbi munkalap adatai:");
				Console.WriteLine($"{customer} | {type} | {issue} | {priority} | Határidő: {dueDate}");

			}
			else
			{
				Console.WriteLine("Nincs adat.");
			}
		}

		public void HarmadikFeladat(MySqlConnection connection)
		{
			Console.Write("Adjon meg egy ügyfélnevet: ");
			var name = Console.ReadLine() ?? "";

			var cmd = new MySqlCommand("SELECT COUNT(*) FROM workorders WHERE customer_name = @name;", connection);
			cmd.Parameters.AddWithValue("@name", name);

			int count = Convert.ToInt32(cmd.ExecuteScalar());
			if (count > 0)
			{
				Console.WriteLine("Van ilyen ügyfél munkalapja.");
			}
			else
			{
				Console.WriteLine("Nincs ilyen ügyfél muknalapja.");
			}
		}
	}
}
