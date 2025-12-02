using EF2Core.DatabaseContext;
using EF2Core.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EF2Core
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using CompanyDbContext db = new CompanyDbContext();// open connection to database
                                                               //using--> dispose object after use

            // var emp01 = db.Employees.FirstOrDefault();//mabbing--> Top 1            

            //linq to entities query to get first employee from Employees table
            //linq to database 
            //  var emp02 = db.Employees.SingleOrDefault();//mabbing--> (top 2)expect only one record
            // if more than one record-> exception






            #region Entity State Example (Detached, Added, Unchanged, Modified, Deleted)

            /*
             * مثال عملي لكل Entity State.
             * الكود ده يوضح حركة Object من جديد → إضافة → تعديل → حذف.
             */









            #endregion



            //Employee emp03 = new Employee
            //{

            //    //Email = null,// will throw error -> not null column
            //    Email = "moahmedhasd@gmail.com"

            //};

            //Employee employee = new Employee()
            //{
            //    EmpName = "omar",
            //    Age = 25,
            //    Email = "omar@gmail.com",
            //    Password = "Omar@123",
            //    Phonenumber = "9876543210",
            //    Salary = 9000
            //};

            //// Check the state of the entity before adding it to the context
            //var emstate = db.Entry(employee).State; 
            //// Get the state of the entity (Detached)
            //Console.WriteLine($"Entity State before adding: {emstate}");

            #region Add


            /*
             * EN:
             *  When we create a new object, its state is Detached.
             *  After Add(), state becomes Added.
             *  After SaveChanges(), state becomes Unchanged.
             *
             * AR:
             *  أول ما نعمل Object جديد → بيكون Detached.
             *  لما نعمل Add() → بيبقى Added.
             *  بعد SaveChanges() → بيبقى Unchanged لأنه اتحفظ خلاص.
             */

            //Console.WriteLine("Before Add: " + db.Entry(employee).State); // Detached

            //db.Employees.Add(employee);
            //Console.WriteLine("After Add: " + db.Entry(employee).State);  // Added

            //db.SaveChanges();
            //Console.WriteLine("After SaveChanges: " + db.Entry(employee).State); // Unchanged


            ////db.ChangeTracker.QueryTrackingBehavior=Microsoft.EntityFrameworkCore.QueryTrackingBehavior.NoTracking;
            //// Set the tracking behavior to NoTracking
            //db.Employees.Add(employee);
            ////add the new employee to the context
            // emstate=db.Entry(employee).State;


            //Console.WriteLine($"Entity State before adding: {emstate}");

            ////هنا انا ضفت بس مسمعتش في داتا بيز
            // // Save changes to the database --> sevechanges()
            // db.SaveChanges();
            // emstate = db.Entry(employee).State;
            // Console.WriteLine($"Entity State before adding: {emstate}");

            #endregion


            #region Retrieve Data (Read-Only Query)

            // AsNoTracking():
            // - Improves performance by disabling EF Core change tracking.
            // - Use it for read-only queries when you don't plan to update the returned entity.
            // بتحسن الأداء لأنها بتلغي الـ Tracking
            // وبتستخدمها لما تكون عايز تقرأ بيانات فقط ومش هتعمل Update أو Delete.

            // Example: Retrieve employee data without tracking.


            //var employee = db.Set<Employee>()
            //                 .AsNoTracking()
            //                 .FirstOrDefault(e => e.EmpName == "omre");

            //if (employee is not null)
            //{
            //    Console.WriteLine($"Employee Found: {employee.EmpName}, Email: {employee.Email}");
            //}
            #endregion


            #region Modify Data (Update Entity)

            // Retrieve employee by ID
            //var emp01 = db.Employees.FirstOrDefault(e => e.EmpId == 10);

            //if (emp01 is not null)
            //{
            //    // State BEFORE modification
            //    Console.WriteLine("Before modification: " + db.Entry(emp01).State); // Unchanged
            //    Console.WriteLine($"Employee Found: {emp01.EmpName}, Email: {emp01.Email}, Salary: {emp01.Salary}");

            //    // ---- Modify entity properties ----
            //    emp01.Salary += 5000;         // Increase salary by 5000
            //    emp01.EmpName = "Updated Name";

            //    // State AFTER modification (still not saved)
            //    Console.WriteLine("After modification: " + db.Entry(emp01).State); // Modified
            //    Console.WriteLine($"Updated Values (Not saved yet): {emp01.EmpName}, Salary: {emp01.Salary}");

            //    // ---- Save changes to the database ----
            //    // SaveChanges(): applies tracked changes to the database
            //    db.SaveChanges();

            //    Console.WriteLine("After SaveChanges: " + db.Entry(emp01).State);  // Unchanged (EF resets tracking)

            //    // Additional modification to show EF tracking continues after SaveChanges
            //    emp01.Salary += 5000;
            //    emp01.EmpName = "SavedAgain";

            //    Console.WriteLine("After second modification:");
            //    Console.WriteLine($"Employee Now: {emp01.EmpName}, Salary: {emp01.Salary}");

            //    // Save second update (if needed)
            //    // db.SaveChanges();
            //}
            //else
            //{
            //    Console.WriteLine("Employee not found.");
            //}

            #endregion


            #region Delete Entity

            /*
             * EN:
             *  After calling Remove() → state becomes Deleted.
             *  After SaveChanges() → entity is removed from database.
             *
             * AR:
             *  لما تعمل Remove() → الحالة بتبقى Deleted.
             *  بعد SaveChanges() → بيتشال فعلاً من الداتا.
             */

            //var empDel = db.Employees.FirstOrDefault(e => e.EmpId == 8);

            //if (empDel != null)
            //{
            //    db.Remove(empDel);
            //    Console.WriteLine("After Remove: " + db.Entry(empDel).State); // Deleted

            //    db.SaveChanges();
            //}

            #endregion



            #region 🔹 EF Core Entity States & CRUD - أفضل Region للمذاكرة

            /*
             * هذا Region هو أفضل مكان للمذاكرة.
             * يغطي:
             * 1️⃣ Entity States: Detached, Added, Unchanged, Modified, Deleted
             * 2️⃣ CRUD Operations: Add, Retrieve, Modify, Delete
             * 3️⃣ Console Outputs لتوضيح كل حالة عمليًا
             * 4️⃣ شروحات بالعربي والإنجليزي لكل خطوة
             */

            /*
            * مثال عملي لكل Entity State.
            * الكود ده يوضح حركة Object من جديد → إضافة → تعديل → حذف.
            */

            // فتح الاتصال بالداتا

            // =====================
            // 1️⃣ Detached - Object جديد في الذاكرة
            // =====================
            // 1️⃣ Detached – الموظف الجديد لسه ما اتسجلش

            Employee empDetached = new Employee
            {
                EmpName = "Ali",
                Email = "ali@gmail.com",
                Salary = 5000,
                Password = "Ali@123" , // مهم
                    Age = 25 // لازم يكون ضمن القيد المسموح


            };
            Console.WriteLine($"Detached state: {db.Entry(empDetached).State}"); // Detached

            // =====================
            // 2️⃣ Added - Object جديد سجلناه في Context
            // =====================
            // 2️⃣ Added – الموظف الجديد اتسجل في الـ Context

            db.Employees.Add(empDetached);
            Console.WriteLine($"After Add: {db.Entry(empDetached).State}"); // Added

            // =====================
            // 3️⃣ SaveChanges → Unchanged
            // =====================
            db.SaveChanges();
            Console.WriteLine($"After SaveChanges: {db.Entry(empDetached).State}"); // Unchanged

            // =====================
            // 4️⃣ Unchanged - جلب كائن موجود من الداتا
            // =====================

            var empUnchanged = db.Employees.FirstOrDefault(e => e.EmpName == "Ali");
            Console.WriteLine($"Fetched from DB: {db.Entry(empUnchanged).State}"); // Unchanged

            // =====================
            // 5️⃣ Modified - تعديل بيانات الكائن
            // =====================
            if (empUnchanged != null)
            {
                empUnchanged.Salary += 2000;
                empUnchanged.EmpName = "Ali Updated";
                Console.WriteLine($"After Modification: {db.Entry(empUnchanged).State}"); // Modified

                db.SaveChanges();
                Console.WriteLine($"After SaveChanges: {db.Entry(empUnchanged).State}"); // Unchanged
            }

            // =====================
            // 6️⃣ Deleted - مسح الكائن
            // =====================
            if (empUnchanged != null)
            {
                db.Employees.Remove(empUnchanged);
                Console.WriteLine($"After Remove: {db.Entry(empUnchanged).State}"); // Deleted

                db.SaveChanges();
                // بعد SaveChanges الكائن يتم حذفه فعليًا من الداتا
            }

            // =====================
            // 7️⃣ إضافة كائن جديد + التحقق من Entity State
            // =====================
            Employee employee = new Employee()
            {
                EmpName = "Omar",
                Age = 25,
                Email = "omar@gmail.com",
                Password = "Omar@123",
                Phonenumber = "9876543210",
                Salary = 9000
            };

            Console.WriteLine($"Entity State before adding: {db.Entry(employee).State}"); // Detached
            db.Employees.Add(employee);
            Console.WriteLine($"Entity State after Add: {db.Entry(employee).State}"); // Added
            db.SaveChanges();
            Console.WriteLine($"Entity State after SaveChanges: {db.Entry(employee).State}"); // Unchanged

            // =====================
            // 8️⃣ Retrieve Data - قراءة بيانات بدون تتبع (AsNoTracking)
            // =====================
            var empRead = db.Employees
                            .AsNoTracking()
                            .FirstOrDefault(e => e.EmpName == "Omar");
            if (empRead != null)
            {
                Console.WriteLine($"Employee Found: {empRead.EmpName}, Email: {empRead.Email}");
                Console.WriteLine($"State: {db.Entry(empRead).State}"); // Detached بسبب AsNoTracking
            }

            // =====================
            // 9️⃣ Modify Data - تعديل كائن موجود
            // =====================
            var emp01 = db.Employees.FirstOrDefault(e => e.EmpId == 10);
            if (emp01 != null)
            {
                Console.WriteLine("Before modification: " + db.Entry(emp01).State); // Unchanged
                emp01.Salary += 5000;
                emp01.EmpName = "Updated Name";
                Console.WriteLine("After modification: " + db.Entry(emp01).State); // Modified
                db.SaveChanges();
                Console.WriteLine("After SaveChanges: " + db.Entry(emp01).State); // Unchanged
            }

            // =====================
            // 🔹 Delete Entity - حذف كائن موجود
            // =====================
            var empDel = db.Employees.FirstOrDefault(e => e.EmpId == 8);
            if (empDel != null)
            {
                db.Remove(empDel);
                Console.WriteLine("After Remove: " + db.Entry(empDel).State); // Deleted
                db.SaveChanges();
            }

            /*
             * 🔹 نصائح للمذاكرة:
             * 1. ركز على رحلة الكائن من Detached → Added → Unchanged → Modified → Deleted
             * 2. جرب Console Outputs لكل Object جديد لتفهم Entity State عمليًا
             * 3. استخدم AsNoTracking للقراءة فقط لتحسين الأداء
             * 4. Navigation Properties مهمة لو هتشتغل على علاقات بين الجداول
             * 5. SaveChanges() ضروري لتطبيق أي تعديل في الداتا
             */

            #endregion




        }
    }
}
