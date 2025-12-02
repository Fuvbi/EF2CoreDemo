using EF2Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2Core.ModelConfigrations
{
    internal class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
    {
        // Fluent API Configurations for Employee Entity
        // This method configures the Employee entity using the EntityTypeBuilder.
        //
        public void Configure(EntityTypeBuilder<Employee> D)
        {

            D.ToTable("Employees");
            D.HasKey(e => e.EmpId);
            D.Property(e => e.EmpId).UseIdentityColumn(10, 10);
            D.Property(e => e.EmpName)
                .HasColumnName("EmployeeName")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired(false);
            D.Property(e => e.Salary)
                .HasPrecision(10, 2);
            D.ToTable(T => T.HasCheckConstraint("Ck_Employee_Age", "Age>=22 AND Age<=40"));
            D.Property(e => e.Email).IsRequired();
            D.Ignore(e => e.Username);


            /*modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Employee>().HasKey(e => e.EmpId);// Primary Key(seft  by default if property name is Id or <ClassName>Id)
            modelBuilder.Entity<Employee>().Property(e => e.EmpId).UseIdentityColumn(10, 10);//Auto Increment/Identity Column starting from 10 and increment by 10
            modelBuilder.Entity<Employee>().Property(e => e.EmpName)
                .HasColumnName("EmployeeName")// custom column name
                .HasColumnType("varchar")// having sql data type varchar
                .HasMaxLength(50)// setting max length at db level
                .IsRequired(false);//making nullable
            modelBuilder.Entity<Employee>().Property(e => e.Salary)
                .HasPrecision(10, 2);// setting precision and scale at db
                                     //.HasColumnType("decimal(10,2)");// setting precision and scale at db

            modelBuilder.Entity<Employee>().ToTable(T => T.HasCheckConstraint("Ck_Employee_Age", "Age>=22 AND Age<=40"));//table level check constraint
            //application level  validation
            //Constraint age between 22 and 40 (الافصل تعملها ايه بقا  )  dateannotation 
            modelBuilder.Entity<Employee>().Property(e => e.Email).IsRequired();// making not null
            modelBuilder.Entity<Employee>().Ignore(e => e.Username);//ignoring the property so that it will not be mapped to database column*/

        }
    }
}
