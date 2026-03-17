using Newtonsoft.Json;
using System.Text.Json;

namespace _02_JSONSerialization
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var e1 = new Employee
			{
				Id = 1001,
				Fname = "Saif",
				Lname = "Amer",
				Benefits = { "Pension", "Health Insurance" }
			};

			// Using Newtonsoft.Json Package
			//var jsonContent = SerializeToJsonStringUsingNewtonSoft(e1);
			//Console.WriteLine(jsonContent);

			//var e2 = DeserializeFromJsonStringUsingNewtonSoft(jsonContent);
			//Console.WriteLine(e2.Fname);

			// Using Json.Net
			var jsonContent = SerializeToJsonStringUsingJsonNet(e1);
			Console.WriteLine(jsonContent);

			var e2 = DeserializeFromJsonStringUsingJsonNet(jsonContent);
			Console.WriteLine(e2.Fname);

			Console.ReadKey();
		}

		static string SerializeToJsonStringUsingNewtonSoft(Employee employee)
		{
			var result = "";
			result = JsonConvert.SerializeObject(employee, Formatting.Indented);
			return result;
		}

		static Employee DeserializeFromJsonStringUsingNewtonSoft(string jsonContent)
		{
			Employee? employee = null;
			employee = JsonConvert.DeserializeObject<Employee>(jsonContent);
			return employee;
		}

		static string SerializeToJsonStringUsingJsonNet(Employee employee)
		{
			var result = "";
			result = System.Text.Json.JsonSerializer.Serialize(employee, new JsonSerializerOptions { WriteIndented = true });
			return result;
		}

		static Employee DeserializeFromJsonStringUsingJsonNet(string jsonContent)
		{
			Employee? employee = null;
			employee = System.Text.Json.JsonSerializer.Deserialize<Employee>(jsonContent);
			return employee;
		}
	}

	public class Employee
	{
		public int Id { get; set; }
		public string Fname { get; set; }
		public string Lname { get; set; }
		public List<string> Benefits { get; set; } = new List<string>();
	}
}