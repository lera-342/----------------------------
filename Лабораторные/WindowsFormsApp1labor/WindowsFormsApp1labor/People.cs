using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsApp1labor
{
    
    public abstract class People
    {
        //[Key]

        public int Id { get; set; }
        //[Required]
        //[StringLength(100)]
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
    }

   
    public class Teacher : People
    {
        //[Required] 
        //[StringLength(100)]
        public string Specialization { get; set; }
        
        public decimal Salary { get; set; }        
        public virtual ICollection<Course> Courses { get; set; }//преподав к курсам 1 ко мн

        public Teacher()
        {
            Courses = new HashSet<Course>();// от кого 
        }
    }

    
    public class Student : People
    {
        public string Phone { get; set; }             
        public DateTime EnrollmentDate { get; set; }  
        public virtual ICollection<Course> Courses { get; set; }//ученик к курс мн ко мн 

        public Student()
        {
            Courses = new HashSet<Course>();
        }
    }

    
    public class Course
    {
        //[Key]
        public int Id { get; set; }
        public int Active { get; set; }
        //[Required]
        //[StringLength(150)]
        public string Name { get; set; }          
        public int DurationHours { get; set; }     
        public decimal Price { get; set; }
        //[ForeignKey("Teacher")]
        public int TeacherId { get; set; }

        // у каждоо курса один преподав
        public virtual Teacher Teacher { get; set; }

        // на каждом курсе мн уеник 
        public virtual ICollection<Student> Students { get; set; }

        public Course()
        {
            Students = new HashSet<Student>();
        }
    }
}