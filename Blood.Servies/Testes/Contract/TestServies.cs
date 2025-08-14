using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blood.Servies.Testes.Contract.Dto;

namespace Blood.Servies.Testes.Contract
{
    public interface TestServies
    {
        void Add(AddTestDto dto);
        GetTestPersonDto Get(string nationalId);


    }
}
