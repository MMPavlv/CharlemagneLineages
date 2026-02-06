using ExampleWork.DB;
using ExampleWork.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ExampleWork.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AncestryController : ControllerBase
    {
        private readonly ILogger<AncestryController> _logger;
        private readonly IDatabaseService _databaseService;

        public AncestryController(ILogger<AncestryController> logger, IDatabaseService databaseService)
        {
            _logger = logger;
            _databaseService = databaseService;
        }

        [HttpGet]
        public async Task<PersonPayload?> GetPersonById(int id)
        {
            return await _databaseService.GetPersonByIdAsync(id);
        }

        [HttpPost]
        public async Task<GetLineagesResponse> GetLineages(GetLineagesRequest request)
        {
            return new GetLineagesResponse()
            {
                Lineages = await _databaseService.GetAncestry(request.Ids)
            };
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<AddPersonResponse> AddPerson(AddPersonRequest request)
        {
            return new AddPersonResponse{Id = await _databaseService.AddPersonAsync(request)};
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeletePerson(DeletePersonRequest request)
        {
            var result = await _databaseService.DeletePersonAsync(request.Id);

            return result switch
            {
                true => Ok(new
                {
                    result = "Person was deleted"
                }),
                false => NotFound()
            };
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdatePerson(UpdatePersonRequest request)
        {
            return await _databaseService.UpdatePersonAsync(request);
        }
    }
}
