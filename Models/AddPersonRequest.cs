namespace ExampleWork.Models
{
    public class AddPersonRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Sex Sex { get; set; } = Sex.Unknown;
        public int? MotherId { get; set; }
        public int? FatherId { get; set; }
    }
}
