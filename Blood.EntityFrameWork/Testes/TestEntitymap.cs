using Blood.Entities.Testes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blood.EntityFrameWork.Testes
{
    public class TestEntitymap : IEntityTypeConfiguration<Test>

    {
        public void Configure(EntityTypeBuilder<Test> builder)
        {
            builder.ToTable("Testes");
             builder.HasKey(x => x.Id);
            builder.Property(_ => _.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(_ => _.HCT).IsRequired();
            builder.Property(_ => _.FBS).IsRequired();
            builder.Property(_ => _.PLT).IsRequired();
            builder.Property(_ => _.HB).IsRequired();
            builder.Property(_ => _.RBC).IsRequired();
            builder.Property(_ => _.WBC).IsRequired();
            builder.Property(_=>_.NationalId).IsRequired();     


            builder.HasOne(_=>_.person).WithOne(_=>_.test).HasForeignKey<Test>(_=>_.PersonId);   




        }
    }
}
