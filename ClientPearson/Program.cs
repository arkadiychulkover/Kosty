using System.Net.Http.Json;

namespace ClientPearson
{
    internal class Program
    {
        static HttpClient client = new HttpClient { BaseAddress = new Uri("https://localhost:7057/") };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Pearson CRUD ===");
            Console.WriteLine("1 - Create");
            Console.WriteLine("2 - Get");
            Console.WriteLine("3 - Update");
            Console.WriteLine("4 - Delete");

            while (true)
            {
                Console.Write("Select option: ");
                switch (Console.ReadLine())
                {
                    case "1": CreatePerson().GetAwaiter().GetResult(); break;
                    case "2": GetPerson().GetAwaiter().GetResult(); break;
                    case "3": UpdatePerson().GetAwaiter().GetResult(); break;
                    case "4": DeletePerson().GetAwaiter().GetResult(); break;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static async Task CreatePerson()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter BirthDate (yyyy-MM-dd): ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter Salary: ");
            decimal salary = decimal.Parse(Console.ReadLine());

            var newPerson = new Person { Name = name, BirthDate = birthDate, Salary = salary };
            var response = await client.PostAsJsonAsync("/", newPerson);

            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<Person>();
                Console.WriteLine($"Created person with ID: {created.Id}");
            }
            else
            {
                Console.WriteLine("Error creating person.");
            }
        }

        static async Task GetPerson()
        {
            Console.Write("Enter Person ID: ");
            string id = Console.ReadLine();
            var response = await client.GetAsync(id);

            if (response.IsSuccessStatusCode)
            {
                var person = await response.Content.ReadFromJsonAsync<Person>();
                Console.WriteLine($"ID: {person.Id}\nName: {person.Name}\nBirthDate: {person.BirthDate:d}\nSalary: {person.Salary}");
            }
            else
            {
                Console.WriteLine("Person not found.");
            }
        }

        static async Task UpdatePerson()
        {
            Console.Write("Enter ID to update: ");
            string id = Console.ReadLine();
            Console.Write("Enter new Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter new BirthDate (yyyy-MM-dd): ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter new Salary: ");
            decimal salary = decimal.Parse(Console.ReadLine());

            var updated = new Person { Id = id, Name = name, BirthDate = birthDate, Salary = salary };
            var response = await client.PutAsJsonAsync(id, updated);

            Console.WriteLine(response.IsSuccessStatusCode ? "Updated successfully." : "Update failed.");
        }

        static async Task DeletePerson()
        {
            Console.Write("Enter ID to delete: ");
            string id = Console.ReadLine();
            var response = await client.DeleteAsync(id);
            Console.WriteLine(response.IsSuccessStatusCode ? "Deleted successfully." : "Delete failed.");
        }
    }

    public record class Person
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public decimal Salary { get; set; }
    }
}
