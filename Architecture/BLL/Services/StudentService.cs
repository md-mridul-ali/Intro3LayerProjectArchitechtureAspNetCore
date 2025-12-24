using BLL.DTOs;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class StudentService
    {
        StudentRepo repo;
        public StudentService(StudentRepo repo)
        {
            this.repo = repo;
        }
        public List<StudentDTO> All()
        {
            var data = repo.GetAll();
            var dtoData = MapperConfig.GetMapper().Map<List<StudentDTO>>(data);
            return dtoData;
        }
    }
}
