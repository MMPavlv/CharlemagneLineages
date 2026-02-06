using ExampleWork.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExampleWork.DB
{
    public interface IDatabaseService
    {
        Task<PersonPayload?> GetPersonByIdAsync(int id);
        Task<List<Person>> GetAncestry(List<int> ids);
        Task<int> AddPersonAsync(AddPersonRequest request);
        Task<bool> DeletePersonAsync(int id);
        Task<IActionResult> UpdatePersonAsync(UpdatePersonRequest request);

    }
}
