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
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {

            builder.ToTable("Departments", "Sales");
            builder.HasKey(d => d.DeptId);
            builder.Property(d => d.DeptId).UseIdentityColumn(10, 10);
            builder.Property(d => d.DeptName)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .HasDefaultValue("HR");// making nullable by default
            builder.Property(d => d.Budget)
                .HasPrecision(18, 2);
            builder.Property(d => d.DateOfCreation)
                .HasDefaultValueSql("GETDATE()").IsRequired();

            #region Default Values (HasDefaultValue vs HasDefaultValueSql)

            /*
             * HasDefaultValue:
             *  - يستخدم قيمة ثابتة (Constant Value) من C#.
             *  - مناسب للحاجات اللي مش بتتغير.
             *  - مثال: true, 0, "Admin"
             */

            //builder.Property(p => p.IsActive)
            //       .HasDefaultValue(true);

            /*
             * HasDefaultValueSql:
             *  - يستخدم تعبير SQL (SQL Expression).
             *  - مناسب للقيم الديناميكية اللي SQL بيحسبها.
             *  - مثال: GETDATE(), NEWID()
             */

            //builder.Property(p => p.DateCreated)
            //       .HasDefaultValueSql("GETDATE()");

            #endregion


        }
    }
}
