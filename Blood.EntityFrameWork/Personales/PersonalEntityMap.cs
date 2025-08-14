using Blood.Entities.People;
using Blood.Entities.Personales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.Personales
{
    public class PersonalEntityMap : IEntityTypeConfiguration<Personal>
    {
        public void Configure(EntityTypeBuilder<Personal> builder)
        {
            builder.ToTable("Personales");
           builder.HasKey(x => x.Id);
            builder.Property(_ => _.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(_ => _.Name).IsRequired() ;
            builder.Property(_ => _. LastName).IsRequired();
            builder.Property(_ => _.PhoneNumber).IsRequired();


        }
    }
}
