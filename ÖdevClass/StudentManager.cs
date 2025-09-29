using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ÖdevClass
{
    internal class StudentManager
    {
        public StudentManager()
        {
            students = new List<Student>()
            {
                new Student{StudentId = 1, Id = 11223344556, Class = "12/A", FirstName = "Tuğçe", LastName = "Taşkın", Gender = "Girl" },
                new Student{StudentId = 2, Id = 11223344557, Class = "11/A", FirstName = "Dilaranur", LastName = "Taşkın", Gender = "Girl" },
                new Student{StudentId = 3, Id = 77889944556, Class = "9/C", FirstName = "Ebrar", LastName = "Tellioğlu", Gender = "Girl"},
                new Student{StudentId = 4, Id = 55667799113, Class = "10/D", FirstName = "Tugay", LastName = "Demir", Gender = "Boy" },
                new Student{StudentId = 5, Id = 66958433786, Class = "10/D", FirstName = "Ali", LastName = "Saracı", Gender = "Boy" }
            };
        }
        public List<Student> GetAll()
        {
            return students;
        }
        List<Student> students;
        public void Add(Student student)
        {
            students.Add(student);
        }

       
    }
}
