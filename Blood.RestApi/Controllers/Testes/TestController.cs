using Blood.Servies.Testes.Contract;
using Blood.Servies.Testes.Contract.Dto;

using Microsoft.AspNetCore.Mvc;


namespace Blood.RestApi.Controllers.Testes
{
    [Route("test")]
    public class TestController : Controller
    {
        private readonly TestServies _servies;
        public TestController(TestServies _servies)
        {
            this._servies = _servies;   
            
        }

        [HttpPost]
        public void AddTest([FromBody] AddTestDto dto)
        {
            _servies.Add(dto);  


        }
        [HttpGet("{nationalId}")]
        public GetTestPersonDto GetTestPerson([FromRoute] string nationalId)
        
=>
             _servies.Get(nationalId);   
        

    }
}
