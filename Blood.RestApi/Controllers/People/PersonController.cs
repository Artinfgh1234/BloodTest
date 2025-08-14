using Blood.Servies.People.Contract;
using Blood.Servies.People.Contract.Dto;
using Blood.Servies.Personales.Contract.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Blood.RestApi.Controllers.People
{
    [Route("Person")]    
    public class PersonController : Controller
    {
        private readonly PersonServies _Servies;
        public PersonController(PersonServies servies)
        {
            this._Servies = servies;    

            
        }
        [HttpPost("{pasword}")]
        public void AddPerson([FromBody] AddPersonDto dto, [FromRoute] string pasword)
        {
            _Servies.Add(dto,pasword);


            
        }
    }
}
