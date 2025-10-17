namespace ServerPearson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            List<Person> people = new List<Person>();

            app.MapGet("/{id}", (string id) =>
            {
                Person? person = people.FirstOrDefault(p => p.Id == id);
                return person is not null ? Results.Ok(person) : Results.NotFound("Person not found");
            });
            app.MapPost("/", (Person person) =>
            {
                people.Add(person);
                return Results.Created($"/{person.Id}", person);
            });
            app.MapPut("/{id}", (string id, Person updatedPerson) =>
            {
                var person = people.FirstOrDefault(p => p.Id == id);
                if (person is null) return Results.NotFound("Person not found");
                person.Name = updatedPerson.Name;
                person.BirthDate = updatedPerson.BirthDate;
                person.Salary = updatedPerson.Salary;
                return Results.Ok(person);
            });
            app.MapDelete("/{id}", (string id) =>
            {
                var person = people.FirstOrDefault(p => p.Id == id);
                if (person is null) return Results.NotFound("Person not found");
                people.Remove(person);
                return Results.Ok("Person deleted");
            });

            app.Run();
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
