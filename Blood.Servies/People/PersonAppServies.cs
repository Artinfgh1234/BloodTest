using Blood.Entities.People;
using Blood.Servies.Commna;
using Blood.Servies.People.Contract;
using Blood.Servies.People.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.People
{
    public class PersonAppServies : PersonServies
    {
        private readonly PersonRepostory _repostory;
        private readonly UnitOfwork _unitofwork;

        public PersonAppServies(PersonRepostory repostory,UnitOfwork unitOfwork)
        {
            _repostory = repostory;
            _unitofwork = unitOfwork;   

            
        }
        public void Add(AddPersonDto dto,string pasword)
        {
          if(pasword!="1212hh")
            {
                throw new Exception("The Pasword is not correct");

            }
          if(dto.age>=80)
            {
                throw new Exception("you cant test");  
            }

            Person person = new Person()
            { Name= dto.Name,
            LastName= dto.LastName, 
            NationalId= dto.NationalId, 
            age=dto.age,
            TestId= dto.TestId, 


           
            };
            _repostory.Add(person);
            _unitofwork.Compelet();



        }
    }
}
