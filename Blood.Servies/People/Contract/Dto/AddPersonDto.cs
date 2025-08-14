using Blood.Entities.Testes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.People.Contract.Dto
{
    public class AddPersonDto
    {
        public string Name { get; set; } = default!;
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public int age { get; set; }
        public int TestId {  get; set; }  





    }
}
