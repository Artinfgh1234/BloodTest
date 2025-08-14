using Blood.Entities.People;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Entities.Testes
{
    public class Test
    {
        public int Id { get; set; }
        public string NationalId { get; set; } = default!;




        public double RBC {  get; set; }   
        public double WBC { get; set; }    
        public double HB {  get; set; } 
        public double HCT {  get; set; }
        public double PLT { get; set; }
        public  double FBS {  get; set; }   
        public int  PersonId {  get; set; } 
        public Person person { get; set; }  

     

    }
}
