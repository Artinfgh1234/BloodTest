using Blood.Servies.Commna;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork
{
    public class EFUnitOfwork : UnitOfwork
    {
        private readonly EFDataContext _context;
        public EFUnitOfwork(EFDataContext context)
        {
            this._context = context;       
        }
        public void Compelet()
        {
            _context.SaveChanges();

        }
    }
}
