using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class DepartmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string BlockFloor { get; set; } = null!;
    }
}
