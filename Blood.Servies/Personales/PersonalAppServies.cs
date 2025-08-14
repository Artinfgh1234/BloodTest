using Blood.Entities.Personales;
using Blood.Servies.Commna;
using Blood.Servies.Personales.Contract;
using Blood.Servies.Personales.Contract.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.Servies.Personales
{
    public class PersonalAppServies : PersonalServies
    {
        private readonly PersonalRepostory _repostory;
        private readonly UnitOfwork unitOfwork1;  
        public PersonalAppServies(PersonalRepostory _repostory,UnitOfwork unitOfwork)
        {
            this._repostory = _repostory;   
           this.unitOfwork1 = unitOfwork;   


        }
        public void Add(AddPersonalDto dto,string pasword)
        {
            if(pasword!="1212h")
            {
                throw new Exception("the pasword is not corect");
            }
            Personal personal = new Personal()
            { 
                Name = dto.Name,        
                LastName = dto.LastName,    
                PhoneNumber = dto.PhoneNumber,  
            };
            _repostory.AddPersonal(personal);
            unitOfwork1.Compelet();


        }
    }
}
