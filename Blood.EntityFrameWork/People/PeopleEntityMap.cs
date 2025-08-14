using Blood.Entities.People;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.People
{
    public class PeopleEntityMap : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("People");
           builder.HasKey(x => x.Id);
            builder.Property(_ => _.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(_ => _.Name).IsRequired();
            builder.Property(_ => _.LastName).IsRequired();
            builder.Property(_ => _.age).IsRequired();
            builder.Property(_ => _.NationalId).IsRequired();
            builder.HasOne(_ => _.test).WithOne(_ => _.person).HasForeignKey<Person>(_ => _.TestId);

        

        }
    }
}
