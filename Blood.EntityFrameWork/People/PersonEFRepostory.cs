using Blood.Entities.People;
using Blood.Servies.People.Contract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.People
{
    public class PersonEFRepostory : PersonRepostory
    {
       private readonly EFDataContext _context;
        public PersonEFRepostory(EFDataContext context)
        {
           this._context = context;

             
        }
        public void Add(Person person)
        {
            _context.Set<Person>().Add(person);     

          
        }
    }
}
