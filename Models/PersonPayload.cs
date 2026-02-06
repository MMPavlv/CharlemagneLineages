using System.Text.Json.Serialization;

namespace ExampleWork.Models
{
    public class PersonPayload
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? MotherId { get; set; }
        public PersonPayload? Mother { get; set; }
        public int? FatherId { get; set; }
        public PersonPayload? Father { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Sex Sex { get; set; }
        public string? Description { get; set; }
    }
}
