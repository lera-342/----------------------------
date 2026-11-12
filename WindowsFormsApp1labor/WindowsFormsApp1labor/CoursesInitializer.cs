using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1labor
{
    public class CoursesInitializer : DropCreateDatabaseIfModelChanges<CoursesContext>
    {
        protected override void Seed(CoursesContext context)
        {
            
            var teacher1 = new Teacher
            {
                FullName = "Иванов Иван Иванович",
                BirthDate = new DateTime(1975, 5, 15),
                Email = "ivanov@school.ru",
                Specialization = "Программирование",
                Salary = 80000
            };

            var teacher2 = new Teacher
            {
                FullName = "Петрова Мария Сергеевна",
                BirthDate = new DateTime(1982, 8, 22),
                Email = "petrova@school.ru",
                Specialization = "Дизайн",
                Salary = 75000
            };

            
            var student1 = new Student
            {
                FullName = "Сидоров Алексей Петрович",
                BirthDate = new DateTime(2000, 3, 10),
                Email = "sidorov@mail.ru",
                Phone = "1234567",
                EnrollmentDate = DateTime.Now
            };

            var student2 = new Student
            {
                FullName = "Кузнецова Анна Ивановна",
                BirthDate = new DateTime(1998, 12, 5),
                Email = "kuznetsova@mail.ru",
                Phone = "9876543",
                EnrollmentDate = DateTime.Now
            };
            var course1 = new Course
            {
                Name = "C# для начинающих",
                
                DurationHours = 40,
                Price = 15000,
                Teacher = teacher1,
                Students = new List<Student> { student1, student2 }
            };

            var course2 = new Course
            {
                Name = "Веб-дизайн",
                
                DurationHours = 30,
                Price = 12000,
                Teacher = teacher2,
                Students = new List<Student> { student2}
            };
            context.Teachers.Add(teacher1);
            context.Teachers.Add(teacher2);
            context.Students.Add(student1);
            context.Students.Add(student2);
            context.Courses.Add(course1);
            context.Courses.Add(course2);



            context.SaveChanges();
        }
    }

        }
