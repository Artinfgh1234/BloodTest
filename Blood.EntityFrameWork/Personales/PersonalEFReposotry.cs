using Blood.Entities.Personales;
using Blood.Servies.Personales.Contract;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.Personales
{
    public class PersonalEFReposotry : PersonalRepostory
    {
        private readonly EFDataContext _context;
        public PersonalEFReposotry(EFDataContext context)
        {
            this._context = context;    
             
        }
        public void AddPersonal(Personal personal)
        {
            _context.Set<Personal>().Add(personal);     

          
        }
    }
}
