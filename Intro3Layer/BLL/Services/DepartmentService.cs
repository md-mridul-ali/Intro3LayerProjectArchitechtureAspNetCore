using BLL.DTOs;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace BLL.Services
{
    public class DepartmentService
    {
        DepartmentRepo repo;
        public DepartmentService(DepartmentRepo repo)
        {
            this.repo = repo;
        }
        public List<DepartmentDTO> All()
        {
            var data = repo.GetAll();
            var dto = MapperConfig.GetMapper().Map<List<DepartmentDTO>>(data);
            return dto;
        }
    }
}
