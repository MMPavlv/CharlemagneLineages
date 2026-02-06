using System.Text.Json.Serialization;

namespace ExampleWork.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Sex Sex { get; set; }
        public string? Description { get; set; }
        public List<Person> Children { get; set; } = [];
    }
}
