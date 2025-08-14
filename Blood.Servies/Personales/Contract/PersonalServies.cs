using Blood.Entities.Personales;
using Blood.Servies.Personales.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.Personales.Contract
{
    public interface PersonalServies
    {
          
        void Add(AddPersonalDto dto, string pasword );
    }
}
