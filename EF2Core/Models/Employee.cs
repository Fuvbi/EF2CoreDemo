using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2Core.Models
{
    internal class Employee
    {
       
        public int EmpId { get; set; }

     

        public string? EmpName { get; set; }

   
        public decimal Salary { get; set; }
     
        public int Age { get; set; }

    

        [Required]
        //dateannotation rquired  
        //mabbeing in database
        //error at mappint in database if null
        public required string Email { get; set; }
        //       
        //required ->c# keyword to make non nullable reference
        //type mandatory during object creation 
        //error at compile time if not initialized

        #region [Required] Attribute vs required Keyword

        // =======================
        // 1️⃣ [Required] Attribute (Data Annotation)
        // =======================
        // - Namespace: System.ComponentModel.DataAnnotations
        // - الغرض: للتحقق من القيم أثناء runtime & Validation
        // - Works with EF Core: يجعل العمود NOT NULL في DB عند عمل Migration
        // - Example / مثال:

        public class User
        {
            [Required(ErrorMessage = "Email is required")]
            public string Email { get; set; }
        }

        // ✅ Key Point:
        // Validation happens at runtime (قبل حفظ البيانات)
        // EF Core migration respects it => NOT NULL in DB

        // =======================
        // 2️⃣ required Keyword (C# 11+)
        // =======================
        // - Compile-time check: property must be set during object initialization
        // - No runtime validation
        // - No effect on DB directly
        // - Example / مثال:
        public class UserInit
        {
            public required string Email { get; set; }
        }

            // ✅ Key Point:
            // Compile-time enforcement
            // Must assign value when creating object
            // E.g. var u = new UserInit { Email = "abc@xyz.com" }; // OK
            // var u2 = new UserInit(); // ❌ Compile-time error

            // =======================
            // 3️⃣ الفرق الأساسي / Main Difference
            // =======================
            // [Required] = Validation at runtime + EF Core NOT NULL
            // required = Compile-time enforcement during initialization
            // 💡 Best Practice: For EF Core entities, use BOTH to ensure safety

        #endregion

        public string Password { get; set; }
     

        public string? Phonenumber { get; set; }

       
        public string Username => Email.Split('@')[0];//computed column


        // Navigation Property
        public Department? MangedDepartment { get; set; }


        //foreign key property
        public int? DeptId { get; set; }
    }

}

