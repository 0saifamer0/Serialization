using System.Xml;
using System.Xml.Serialization;

namespace _01_XMLSerialization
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

			// XML Serialization
			string xmlContent1 = SerializeToXmlString(e1);
			File.WriteAllText("xmlDocument.xml", xmlContent1);
			Console.WriteLine(xmlContent1);

			// XML Deserialization
			string xmlContent2 = File.ReadAllText("xmlDocument.xml");
			Employee e2 = DeserializeFromXmlString(xmlContent2);
			Console.WriteLine(e2.Fname);

			Console.ReadKey();
		}

		static string SerializeToXmlString(Employee e1)
		{
			var result = "";

			var xmlSerializer = new XmlSerializer(e1.GetType());

			using(var sw = new StringWriter())
			{
				using (var writer = XmlWriter.Create(sw, new XmlWriterSettings { Indent = true }))
				{
					xmlSerializer.Serialize(writer, e1);

					result = sw.ToString();
				}
			}

			return result;
		}

		static Employee DeserializeFromXmlString(string xmlContent)
		{
			Employee? employee = null;

			var xmlSerializer = new XmlSerializer(typeof(Employee));

			using(var reader = new StringReader(xmlContent))
			{
				employee = xmlSerializer.Deserialize(reader) as Employee;
			}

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


