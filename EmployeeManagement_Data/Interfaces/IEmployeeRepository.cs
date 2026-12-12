using EmployeeManagement_Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement_Data.Interfaces
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee? GetById(int id);
        int Add(Employee employee);
        bool Update(Employee employee);
        bool Delete(int id);
    }
}
