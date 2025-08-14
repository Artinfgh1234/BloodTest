using Blood.Entities.People;
using Blood.Entities.Testes;
using Blood.Servies.Testes.Contract;
using Blood.Servies.Testes.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.Testes
{
    public class TestEFreposotry : TestRepostory
    {
        private readonly EFDataContext _context;
        public TestEFreposotry(EFDataContext _context)
        {
           this._context = _context;    

            
        }

        public void Add(Test test)
        {
            _context.Set<Test>().Add(test); 

            
        }

        public GetTestPersonDto? Get(string NationalId)
       =>
           (from test in _context.Set<Test>()
            .Where(_ => _.NationalId == NationalId)
            join person in _context.Set<Person>()
            on test.NationalId equals NationalId
            select new GetTestPersonDto
            {
                Name = person.Name,
                LastName = person.LastName,
                HB = test.HB,
                FBS = test.FBS,
                HCT = test.HCT,
                PLT = test.PLT,
                RBC = test.RBC,
                WBC = test.WBC,
                nationalId= NationalId  



            }).FirstOrDefault();


            

             
           
            
           
            

             
    }
}
