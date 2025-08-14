using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Migraion.Migrationes
{
    [Migration(220509081246)]
    public class _220509081246_AddTable : Migration
    {
        public override void Down()
        {
            throw new NotImplementedException();
        }

        public override void Up()
        {
            Create.Table("Testes").
             WithColumn("Id").AsInt32().Identity().PrimaryKey().
             WithColumn("RBC").AsDouble().NotNullable().
           WithColumn("WBC").AsDouble().NotNullable().
              WithColumn("HB").AsDouble().NotNullable().
              WithColumn("HCT").AsDouble().NotNullable().
              WithColumn("PLT").AsDouble().NotNullable().
               WithColumn("FBS").AsDouble().NotNullable().
               WithColumn("NationalId").AsDouble().NotNullable().   
               WithColumn("PersonId").AsDouble().NotNullable();
             
         

            Create.Table("People").
                WithColumn("Id").AsInt32().Identity().PrimaryKey().
                WithColumn("Name").AsString().NotNullable().
                WithColumn("lastName").AsString().NotNullable().
                WithColumn("NationalId").AsString().NotNullable().
                WithColumn("age").AsInt32().NotNullable().
                WithColumn("TestId").AsInt32().NotNullable().
              ForeignKey("Fk_People_Testes", "Testes", "Id");


            Create.Table("Personales").
                WithColumn("Id").AsInt32().Identity().PrimaryKey().
                WithColumn("Name").AsString().NotNullable().
                WithColumn("LastName").AsString().NotNullable().
                WithColumn("PhoneNumber").AsString().NotNullable();



         















        }
}
}
