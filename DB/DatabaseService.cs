using ExampleWork.DB.DBModels;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using Sex = ExampleWork.Models.Sex;
using ExampleWork.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Person = ExampleWork.Models.Person;

namespace ExampleWork.DB
{
    public class DatabaseService : IDatabaseService
    {
        private readonly IDbContextFactory<ApplicationContext> _contextFactory;

        public DatabaseService(IDbContextFactory<ApplicationContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<PersonPayload?> GetPersonByIdAsync(int id)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync();

            var person = (await dbContext.GetPersonAsync(id))?.ToPersonPayload();

            return person;
        }

        public async Task<List<Person>> GetAncestry(List<int> ids)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync();

            List<Person> persons = new();

            if (ids.Count == 0)
            {
                ids = dbContext.People.Where(p => p.MotherId == null && p.FatherId == null).Select(pr => pr.Id).ToList();
            }

            foreach (int id in ids)
            {
                var newPerson = await dbContext.GetPersonLineage(id);

                if (newPerson is not null)
                {
                    persons.Add(newPerson);
                }
            }

            return persons;
        }

        public async Task<int> AddPersonAsync(AddPersonRequest request)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync();

            var newPerson = new DBModels.Person()
            {
                Name = request.Name,
                Description = request.Description,
                Sex = (DBModels.Sex)request.Sex
            };

            if (request.MotherId is { } motherId 
                && await dbContext.People.Where(p => p.Id == motherId).FirstOrDefaultAsync() is
                {
                    Sex: DBModels.Sex.Female
                })
            {
                newPerson.MotherId = motherId;
            }

            if (request.FatherId is { } fatherId 
                && await dbContext.People.Where(p => p.Id == fatherId).FirstOrDefaultAsync() is
                {
                    Sex: DBModels.Sex.Male
                })
            {
                newPerson.FatherId = fatherId;
            }

            var newEntity = await dbContext.People.AddAsync(newPerson);

            await dbContext.SaveChangesAsync();

            return newEntity.Entity.Id;
        }

        public async Task<bool> DeletePersonAsync(int id)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync();

            var person = await dbContext.People.Where(p => p.Id == id).FirstOrDefaultAsync();

            if (person is null)
            {
                return false;
            }

            dbContext.People.Remove(person);

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IActionResult> UpdatePersonAsync(UpdatePersonRequest request)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync();

            var person = await dbContext.People.Where(p => p.Id == request.Id).FirstOrDefaultAsync();

            if (person is null)
            {
                return new NotFoundResult();
            }

            HashSet<int> topSet = [];
            HashSet<int> bottomSet = [];

            if (request.MotherId is { } motherId && await dbContext.People.Where(p => p.Id == motherId).FirstOrDefaultAsync() is { } mother)
            {
                topSet.Add(motherId);
            }

            if (request.FatherId is { } fatherId && await dbContext.People.Where(p => p.Id == fatherId).FirstOrDefaultAsync() is { } father)
            {
                topSet.Add(fatherId);
            }

            if (dbContext.People.Where(p => p.FatherId == request.Id || p.MotherId == request.Id).Select(c => c.Id).ToList() is
                {
                    Count: > 0
                } children)
            {
                bottomSet.UnionWith(children);
            }

            var additionalTopSet = new HashSet<int>(topSet);
            var additionalBottomSet = new HashSet<int>(bottomSet);

            do
            {
                if (topSet.Overlaps(bottomSet))
                {
                    return new BadRequestObjectResult("Cyclical reference was found while updating the person. Operation was aborted.");
                }

                additionalTopSet = await dbContext.GetParentsIdsByChildrenIdsAsync(additionalTopSet);
                topSet.UnionWith(additionalTopSet);

                additionalBottomSet = dbContext.GetChildrenIdsByParentsIds(additionalBottomSet);
                bottomSet.UnionWith(additionalBottomSet);


            } while (additionalTopSet.Count != 0 && additionalBottomSet.Count != 0);

            person.Name = request.Name;
            person.Description = request.Description;
            person.FatherId = request.FatherId;
            person.MotherId = request.MotherId;
            person.Sex = (DBModels.Sex)request.Sex;

            dbContext.Update(person);

            await dbContext.SaveChangesAsync();

            return new OkResult();
        }
    }

    public static class DatabaseHelper
    {
        public static PersonPayload ToPersonPayload(this DBModels.Person person)
        {
            return new PersonPayload()
            {
                Id = person.Id,
                Name = person.Name,
                MotherId = person.MotherId,
                Mother = person.Mother?.ToPersonPayload(),
                FatherId = person.FatherId,
                Father = person.Father?.ToPersonPayload(),
                Sex = (Sex)person.Sex,
                Description = person.Description
            };
        }

        public static Person ToPerson(this DBModels.Person person)
        {
            return new Person()
            {
                Id = person.Id,
                Name = person.Name,
                Sex = (Sex)person.Sex,
                Description = person.Description
            };
        }

        public static async Task<DBModels.Person?> GetPersonAsync(this ApplicationContext dbContext, int id)
        {
            return await dbContext.People
                .Where(p => p.Id == id)
                .Include(pm => pm.Mother)
                .Include(pf => pf.Father)
                .FirstOrDefaultAsync();
        }

        public static async Task<Person?> GetPersonLineage(this ApplicationContext dbContext, int id)
        {
            var dbPerson = await dbContext.GetPersonAsync(id);

            if (dbPerson is null)
            {
                return null;
            }

            var person = dbPerson.ToPerson();

            person.Children.AddRange(await dbContext.GetChildrenAsync(id));

            return person;
        }

        public static async Task<HashSet<int>> GetParentsIdsByChildrenIdsAsync(this ApplicationContext dbContext, HashSet<int> ids)
        {
            HashSet<int> result = [];
            await dbContext.People.Where(p => ids.Contains(p.Id)).ForEachAsync(async void (c) => result.UnionWith(await dbContext.GetParentsIds(c.Id)));

            return result;
        }

        public static HashSet<int> GetChildrenIdsByParentsIds(this ApplicationContext dbContext, HashSet<int> ids)
        {
            if (ids.Count == 0)
            {
                return [];
            }

            return dbContext.People
                .Where(p => (p.FatherId != null && ids.Contains((int)p.FatherId)) ||
                            (p.MotherId != null && ids.Contains((int)p.MotherId))).Select(c => c.Id).ToHashSet();
        }

        private static async Task<HashSet<int>> GetParentsIds(this ApplicationContext dbContext, int id)
        {
            var person = await dbContext.GetPersonAsync(id);

            if (person is null)
            {
                return [];
            }

            return dbContext.People.Where(p => p.Id == person.FatherId || p.Id == person.MotherId).Select(pr => pr.Id).ToHashSet();
        }

        public static async Task<List<Person>> GetChildrenAsync(this ApplicationContext dbContext, int parentId)
        {
            var childrenQuery = dbContext.People
                .Where(p => p.FatherId == parentId || p.MotherId == parentId)
                .Select(c => c.ToPerson());

            List<Person> result = new List<Person>();

            foreach (var child in childrenQuery)
            {
                child.Children.AddRange(await dbContext.GetChildrenAsync(child.Id));

                result.Add(child);
            }

            return result;
        }
    }
}
