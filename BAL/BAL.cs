using EntityLayer;
using DAL;
using Microsoft.Data.SqlClient;
namespace BAL
{
    public class BAL
    {
        DAL.DAL dal = new DAL.DAL();
        public List<Employee> GetEmployees()
        {
            return dal.GetEmployees();
        }

        public Employee GetEmployeeById(int id)
        {
            return dal.GetEmployeeById(id);
        }

        public int AddEmployye(Employee employee)
        {

            return dal.AddEmployee(employee);
        }
        public int GetEmployeesCount()
        {
            return dal.GetEmployeesCount();
        }

        public int EditEmployee(int id, Employee employee)
        {
            return dal.EditEmployee(id, employee);
        }
        public int DeleteEmployee(int id)
        {
            return dal.DeleteEmployee(id);
        }

    }
}
