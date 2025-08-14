using Blood.Servies.People.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.People.Contract
{
    public interface PersonServies
    {
        void Add(AddPersonDto dto,string pasword);


    }
}
