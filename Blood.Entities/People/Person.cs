using Blood.Entities.Testes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Entities.People
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string LastName {  get; set; }   
        public string NationalId {  get; set; } 
        public int age {  get; set; }
        public int TestId {  get; set; }  
        public Test test {  get; set; } 




      ///  public List<Test> tests { get; set; } = new();



       

            


    }
}
