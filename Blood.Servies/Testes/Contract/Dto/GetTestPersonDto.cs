using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.Testes.Contract.Dto
{
    public class GetTestPersonDto

    {
        public string Name {  get; set; }   
        public string LastName {  get; set; }   

        public double RBC { get; set; }
        public double WBC { get; set; }
        public double HB { get; set; }
        public double HCT { get; set; }
        public double PLT { get; set; }
        public double FBS { get; set; }
      
        public string nationalId {  get; set; } 


    }
}
