using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1labor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var context = new CoursesContext())
            {
                var courses = 
                    (from c in context.Courses 
               
                    select new
                    {
                        ID = c.Id,
                        Название = c.Name,
                        Часы = c.DurationHours,
                        Стоимость = c.Price,
                        Преподаватель = c.Teacher.FullName,
                        Специализация = c.Teacher.Specialization,
                        Учеников = c.Students.Count()
                    }).ToList();

                dataGridView1.DataSource = courses;
            }
        }

        
        private void btnShowStudents_Click(object sender, EventArgs e)
        {
            using (var context = new CoursesContext())
            {

                var data =
                    (from s in context.Students
                     select new
                     {
                         ID = s.Id,
                         ФИО = s.FullName,
                         Телефон = s.Phone,
                         Дата_зачисления = s.EnrollmentDate,
                         Курсы = (from c in s.Courses select c.Name)//список для каждого курса c в курсах студента 

                     }
                     ).ToList();
                   
                dataGridView1.DataSource = data;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
