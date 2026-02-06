using ExampleWork.DB.DBModels;
using Microsoft.EntityFrameworkCore;

namespace ExampleWork.DB
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Person> People { get; set; }

        public ApplicationContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Mother)
                .WithMany()
                .HasForeignKey(p => p.MotherId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Person>()
                .HasOne(p => p.Father)
                .WithMany()
                .HasForeignKey(p => p.FatherId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Person>()
                .Property(p => p.Sex)
                .HasConversion<string>();

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 1,
                    Name = "Charlemagne",
                    Sex = Sex.Male,
                    MotherId = null,
                    FatherId = null,
                    Description = "Charlemagne was King of the Franks from 768, King of the Lombards from 774, and Emperor of what is now known as the Carolingian Empire from 800."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 2,
                    Name = "Hildegard ",
                    Sex = Sex.Female,
                    MotherId = null,
                    FatherId = null,
                    Description = "Hildegard was a Frankish queen and the wife of Charlemagne from c. 771 until her death. Hildegard was a noblewoman of Frankish and Alemannian heritage."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 3,
                    Name = "Fastrada ",
                    Sex = Sex.Female,
                    MotherId = null,
                    FatherId = null,
                    Description = "Fastrada was the third wife of Charles the Great."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 4,
                    Name = "Charles the Younger",
                    Sex = Sex.Male,
                    MotherId = 2,
                    FatherId = 1,
                    Description = "Charles the Younger was the second son of Charlemagne and the first by his second wife, Hildegard of Swabia."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 5,
                    Name = "Louis the Pious",
                    Sex = Sex.Male,
                    MotherId = 2,
                    FatherId = 1,
                    Description = "King of the Franks and co-emperor with his father, Charlemagne, from 813. He was also King of Aquitaine from 781."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 6,
                    Name = "Theodrada",
                    Sex = Sex.Female,
                    MotherId = 3,
                    FatherId = 1,
                    Description = "Theodrada was a daughter of Charlemagne from his marriage to Fastrada. She became Abbess of the monastery of Argenteuil."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 7,
                    Name = "Ermengarde of Hesbaye",
                    Sex = Sex.Female,
                    MotherId = null,
                    FatherId = null,
                    Description = "She was Queen of the Franks and Holy Roman Empress as the wife of Emperor Louis I."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 8,
                    Name = "Judith of Bavaria",
                    Sex = Sex.Female,
                    MotherId = null,
                    FatherId = null,
                    Description = "Judith of Bavaria was the Carolingian empress as the second wife of Louis the Pious."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 9,
                    Name = "Lothair I",
                    Sex = Sex.Male,
                    MotherId = 7,
                    FatherId = 5,
                    Description = "Lothair I was the eldest son of the Carolingian emperor Louis I and his wife Ermengarde of Hesbaye, daughter of Ingerman the duke of Hesbaye"
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 10,
                    Name = "Pepin I of Aquitaine",
                    Sex = Sex.Male,
                    MotherId = 7,
                    FatherId = 5,
                    Description = "Pepin I or Pepin I of Aquitaine was King of Aquitaine and Duke of Maine."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 11,
                    Name = "Louis the German",
                    Sex = Sex.Male,
                    MotherId = 7,
                    FatherId = 5,
                    Description = "Louis the German, also known as Louis II of Germany, was the first king of East Francia."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 12,
                    Name = "Gisela",
                    Sex = Sex.Female,
                    MotherId = 8,
                    FatherId = 5,
                    Description = "Gisela was the only daughter of Louis the Pious and his second wife, Judith of Bavaria."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 13,
                    Name = "Charles the Bald",
                    Sex = Sex.Male,
                    MotherId = 8,
                    FatherId = 5,
                    Description = "Charles the Bald was a king of West Francia, king of Italy and emperor of the Carolingian Empire."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 14,
                    Name = "Carloman",
                    Sex = Sex.Male,
                    MotherId = 22,
                    FatherId = 9,
                    Description = "Son of Lothair I and Ermengarde of Tours."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 15,
                    Name = "Pippin of Italy",
                    Sex = Sex.Male,
                    MotherId = 2,
                    FatherId = 1,
                    Description = "Pippin (also called Carloman) was king of Italy (781–810) and the second son of Charlemagne and Hildegard."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 16,
                    Name = "Bertha (daughter of Charlemagne)",
                    Sex = Sex.Female,
                    MotherId = 2,
                    FatherId = 1,
                    Description = "Bertha was a daughter of Charlemagne by his second wife, Hildegard."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 17,
                    Name = "Bernard of Italy",
                    Sex = Sex.Male,
                    MotherId = null,
                    FatherId = 15,
                    Description = "Bernard succeeded his father Pippin as king of Italy."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 18,
                    Name = "Nithard",
                    Sex = Sex.Male,
                    MotherId = 16,
                    FatherId = null,
                    Description = "Nithard was a Frankish historian and a son of Charlemagne’s daughter Bertha."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 19,
                    Name = "Carloman of Bavaria",
                    Sex = Sex.Male,
                    MotherId = 22,
                    FatherId = 11,
                    Description = "Carloman was the eldest son of Louis the German and later king of Bavaria."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 20,
                    Name = "Louis the Younger",
                    Sex = Sex.Male,
                    MotherId = 22,
                    FatherId = 11,
                    Description = "Louis the Younger (Louis III) was a son of Louis the German and king in East Francia."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 21,
                    Name = "Charles the Fat",
                    Sex = Sex.Male,
                    MotherId = 22,
                    FatherId = 11,
                    Description = "Charles the Fat (Charles III) was the youngest son of Louis the German and later emperor."
                }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 22,
                    Name = "Emma of Altdorf",
                    Sex = Sex.Female,
                    MotherId = null,
                    FatherId = null,
                    Description = "Hemma of Altdorf was the Queen of East Francia with Louis the German."
                }
            );
        }
    }
}
