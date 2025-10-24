using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    internal interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department> GetDepartmentById(string id);
        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(string id, Department department);
        Task<bool> DeleteDepartment(string id);
    }
}
