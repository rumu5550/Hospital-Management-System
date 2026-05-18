using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DepartmentService
    {
        private readonly DepartmentRepo repo;
        private readonly Mapper mapper;

        public DepartmentService(DepartmentRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public List<DepartmentDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<DepartmentDTO>>(data);
        }

        public DepartmentDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<DepartmentDTO>(data);
        }

        public bool Create(DepartmentDTO dto) => repo.Create(mapper.Map<Department>(dto));

        public bool Update(DepartmentDTO dto) => repo.Update(mapper.Map<Department>(dto));

        public bool Delete(int id) => repo.Delete(id);
    }
}
