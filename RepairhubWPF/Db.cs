using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace RepairhubWPF
{
	public static class Db
	{
		private const string ConnStr = "Server=localhost;Port=3306;Database=repairhub;User Id=root;Password=;";

		public static void EnsureConnection()
		{
			using var conn = new MySqlConnection(ConnStr);
			conn.Open();
		}

		public static List<WordOrder> GetWorkOrders()
		{
			string sql = "SELECT w.id, w.customer_name, d.type, w.issue, w.priority, w.due_date FROM workorders w JOIN devices d ON d.id = w.device_id ORDER BY w.id;";

			List<WordOrder> list = new List<WordOrder>();
			using var conn = new MySqlConnection(ConnStr);
			conn.Open();

			using var cmd = new MySqlCommand(sql, conn);
			using var reader = cmd.ExecuteReader();
			
			while (reader.Read())
			{
				list.Add(new WordOrder
				{
					Id = reader.GetInt32(0),
					CustomerName = reader.GetString(1),
					DeviceType = reader.GetString(2),
					Issue = reader.GetString(3),
					Priority = reader.GetString(4),
					DueDate = reader.GetDateTime(5)
				});
			}
			return list;
		}

		public static int DeleteWorkOrder(long id)
		{
			string sql = "DELETE FROM WorkOrders WHERE id = @id";
			using var conn = new MySqlConnection(ConnStr);
			conn.Open();

			using var cmd = new MySqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@id", id);

			return cmd.ExecuteNonQuery();
		}
	}	
}
