using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HostellManagementt.Entity;
using Microsoft.EntityFrameworkCore;


namespace HostellManagementt.DataAccessObject
{
  public class StudentDAO
    {
        
        
       public static List<Student> getAllStudent()
        {
            using (var _context = new ProjecttContext())
            {
               return _context.Students.ToList();
            }

        }
        public static Student getStudentById(int id)
        {
            using (var _context = new ProjecttContext())
            {
                return _context.Students.FirstOrDefault(x=>x.StudentId == id);
            }

        }
        public static  void editStudentById(Student s)
        {
            
            using (var _context = new ProjecttContext())
            {
                var existing = _context.Students.FirstOrDefault(x => x.StudentId == s.StudentId);
                if (existing != null)
                {
                    // Copy tất cả giá trị từ p sang existing
                    _context.Entry(existing).CurrentValues.SetValues(s);
                    _context.SaveChanges();
                }
            }

        }
        public static void deleteStudentById(Student s)
        {
            using (var _context = new ProjecttContext())
            {
               var student=  _context.Students.FirstOrDefault(x => x.StudentId == s.StudentId);
                _context.Students.Remove(student);
                _context.SaveChanges();
            }

        }
    }
}
