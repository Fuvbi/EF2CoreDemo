using EF2Core.ModelConfigrations;
using EF2Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF2Core.DatabaseContext
{
    internal class CompanyDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=DateBase1;Trusted_Connection=True;TrustServerCertificate=true");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            //طريقه الاولي
            #region Employee
            /*
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Employee>().HasKey(e => e.EmpId);// Primary Key(seft  by default if property name is Id or <ClassName>Id)
            modelBuilder.Entity<Employee>().Property(e => e.EmpId).UseIdentityColumn(10, 10);//Auto Increment/Identity Column starting from 10 and increment by 10
            modelBuilder.Entity<Employee>().Property(e => e.EmpName)
                .HasColumnName("EmployeeName")// custom column name
                .HasColumnType("varchar")// having sql data type varchar
                .HasMaxLength(50)// setting max length at db level
                .IsRequired(false);//making nullable
            modelBuilder.Entity<Employee>().Property(e => e.Salary)
            .HasPrecision(10, 2) // Sets decimal precision (total digits = 10, decimal places = 2)//=>1234567890.12
                                 // تحديد الدقة: إجمالي الأرقام 10، منهم 2 بعد العلامة العشرية
            //.HasColumnType("decimal(10,2)");// setting precision and scale at db

            modelBuilder.Entity<Employee>().ToTable(T => T.HasCheckConstraint("Ck_Employee_Age", "Age>=22 AND Age<=40"));//table level check constraint
            //application level  validation
            //modelBuilder.Entity<Employee>().ToTable(t => 
                                                t.HasCheckConstraint(
                                                    name: "CK_Employee_Age",
                                                    sql: "Age >= 22 AND Age <= 40"
                                                )
                                            ); 
                                        // CHECK Constraint (Table-Level):
                                        // Ensures valid age range for employees (22–40). 
                                        // يمنع إدخال أي موظف عمره أقل من 22 أو أكبر من 40
                                        // حماية لقاعدة البيانات من البيانات غير الصحيحة حتى لو حصل خطأ في التطبيق
                                        //Constraint age between 22 and 40 (الافصل تعملها ايه بقا  )  dateannotation 

            modelBuilder.Entity<Employee>().Property(e => e.Email).IsRequired();// making not null
            modelBuilder.Entity<Employee>().Ignore(e => e.Username);//ignoring the property so that it will not be mapped to database column

            */
            #endregion
            //تاني 
            #region Department

            /*
            modelBuilder.Entity<Department>(D =>
            {
                            //nametable,schema
                D.ToTable("Departments", "Sales"name sschem);//table name and schema --> Sales.Departments
                                                                 //schema not found-> created automatically 
                D.HasKey(d => d.DeptId);
                D.Property(d => d.DeptId).UseIdentityColumn(10,10 );
                D.Property(d => d.DeptName)
                 .HasColumnType("varchar")// sql data type
                 .HasMaxLength(50)// max length
                 .IsRequired(false)// nullable
                 .HasDefaultValue("HR");// default value
                D.Property(d => d.Budget)
                 .HasPrecision(18, 2);
                D.Property(d => d.DateOfCreation)
                .HasAnnotation("Datatype","Datetime")//HasAnnotation --> to add custom annotation
                  //// إضافة Metadata فقط - EF مش بيستخدمها
                .HasDefaultValueSql("GETDATE()");// default value as current date time

                D.Ignore(d => d.Serial);//ignoring Serial property
                // No constraints here



            });
            */

            #endregion

            /*
             * طب انا لو عندي حاجه عايز اعملها علي مستوي اكتر من جدول ازاي
             * هنا استخدم ال modelBuilder.Model
             * و لو اكتر من جدول و عايز اعمل حاجه مشتركه بينهم مثلا
             * انا هنا هعم 
             * configuration  class  و هعمل class جديده مثلا  EmployeeConfiguration
             * iemplement  IEntityTypeConfiguration<Employee>
             * 
             */


            #region OnModelCreating & Fluent API Configurations (Full Explanation)

            /*
                OnModelCreating():
                -------------------
                • The main method used to configure the EF Core model using Fluent API.
                • بنستخدمه في ضبط إعدادات الجداول — Constraints, Keys, Relations, Precision, Indexes ...etc.
            */


            // -----------------------------------------------------------------------------
            // 1) Manual Configuration (Applying configuration class per entity)
            // -----------------------------------------------------------------------------
            //
            // ApplyConfiguration<T>:
            // • Used to apply configuration for ONE entity.
            // • Useful in small projects, but not practical if you have many entities.
            //
            // بنستخدم ApplyConfiguration عشان نطبق الإعدادات الخاصة بكل Entity manual.
            // مثال:
            // modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            // modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            //
            // المشكلة؟
            // لو عندك 10 Entities هتضطر تعمل ApplyConfiguration لكل واحد — ممكن تنسى واحد.
            // -----------------------------------------------------------------------------

            // Example (commented because we rely on ApplyConfigurationsFromAssembly):
            // modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            // modelBuilder.ApplyConfiguration(new DepartmentConfiguration());


            // -----------------------------------------------------------------------------
            // 2) Automatic Configuration Loader
            //     ApplyConfigurationsFromAssembly()
            // -----------------------------------------------------------------------------
            //
            // What it does:
            // • Automatically scans the assembly
            // • Finds all classes implementing IEntityTypeConfiguration<T>
            // • Applies all configurations at once.
            //
            // بتدور في الـ Assembly كله على كل الـ Configuration classes اللي عاملة
            // IEntityTypeConfiguration<T>  وتطبقها كلها مرة واحدة.
            //
            // ده الأفضل في المشاريع المتوسطة والكبيرة.
            // -----------------------------------------------------------------------------

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            // -----------------------------------------------------------------------------
            // IMPORTANT REQUIREMENT (شرط مهم جدًا)
            // -----------------------------------------------------------------------------
            //
            // Any configuration class MUST implement:
            //     IEntityTypeConfiguration<T>
            //
            // ليه؟
            // • عشان EF Core يعرف إن الكلاس دا خاص بتكوين Entity معيّنة.
            // • ومن غيره ApplyConfigurationsFromAssembly مش هيتعرف عليه.
            //
            // Example:
            // public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
            // {
            //     public void Configure(EntityTypeBuilder<Employee> builder)
            //     {
            //         // Fluent API rules here
            //     }
            // }
            //
            // -----------------------------------------------------------------------------

            /*
            SUMMARY (للمذاكرة السريعة):
            ---------------------------

            • OnModelCreating:
                → المكان الرئيسي لكتابة Fluent API.

            • ApplyConfiguration<T>:
                → يستخدم لتطبيق ملف Configuration واحد.
                → مناسب لمشاريع صغيرة.

            • ApplyConfigurationsFromAssembly():
                → يبحث عن كل Configuration classes ويطبقها كلها.
                → الأفضل في المشاريع المتوسطة والكبيرة.
                → لازم كل Configuration class يعمل implement لـ IEntityTypeConfiguration<T>.

            • ليه نقسم Configurations؟
                → تنظيم أفضل.
                → سهولة الإدارة.
                → عزل مسؤوليات كل Entity في ملف مستقل.
            */

            #endregion







        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
