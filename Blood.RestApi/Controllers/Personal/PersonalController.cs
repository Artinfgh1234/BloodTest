using Blood.Servies.Personales.Contract;
using Blood.Servies.Personales.Contract.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Blood.RestApi.Controllers.Personal
{
    [Route("/")]    
    public class PersonalController : Controller
    {
        private readonly PersonalServies _Servies;
        public PersonalController(PersonalServies Servies)
        {
            this._Servies = Servies;    

            
        }
        [HttpPost("{pasword}")]
        public void AddPersonal([FromBody] AddPersonalDto dto,[FromRoute] string pasword)
        {
            _Servies.Add(dto,pasword);


        }
    }
}
