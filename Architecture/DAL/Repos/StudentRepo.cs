using DAL.EF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class StudentRepo
    {
        public List<Student> GetAll()
        {
            var data = new List<Student>();
            for(int i = 1; i <= 5; i++)
            {
                data.Add(new Student
                {
                    Id = i,
                    FirstName = "MD. Mridul" + i,
                    LastName = "Ali" + i,
                    DateOfBirth = new DateTime(2000, 1, i)
                });
            }
            return data;
        }
    }
}
