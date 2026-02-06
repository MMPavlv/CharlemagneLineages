using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExampleWork.DB.DBModels
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? MotherId { get; set; }
        [ForeignKey(nameof(MotherId))]
        public Person? Mother { get; set; }
        public int? FatherId { get; set; }
        [ForeignKey(nameof(FatherId))]
        public Person? Father { get; set; }
        public Sex Sex { get; set; }
        public string? Description { get; set; }
    }
}
