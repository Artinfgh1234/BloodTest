using Blood.Entities.Testes;
using Blood.Servies.Testes.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.Testes.Contract
{
    public interface TestRepostory
    {
        void Add(Test test);
        GetTestPersonDto Get(string NationalId);


    }
}
