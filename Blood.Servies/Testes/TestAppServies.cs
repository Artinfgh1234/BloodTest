using Blood.Entities.Testes;
using Blood.Servies.Commna;
using Blood.Servies.Testes.Contract;
using Blood.Servies.Testes.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.Testes
{
    public class TestAppServies : TestServies
    {
        private readonly TestRepostory _repostory;
        private readonly UnitOfwork unitOfwork;
        public TestAppServies(TestRepostory repostory, UnitOfwork unitOfwork)
        {
            this._repostory = repostory;    
            this.unitOfwork = unitOfwork;   
            
        }
        public void Add(AddTestDto dto)
        {
            Test test = new Test()
            {  
                HB = dto.HB,
                FBS = dto.FBS,  
                WBC = dto.WBC,  
                RBC = dto.RBC,  
                PLT = dto.Plt,  
                HCT = dto.Hct, 
                PersonId= dto.PersonId, 
                NationalId= dto.NationalId, 


                

            };
           _repostory.Add(test);
            unitOfwork.Compelet();




        }

        public GetTestPersonDto Get(string nationalId)
        =>
          _repostory.Get(nationalId);   
        
    }
}
