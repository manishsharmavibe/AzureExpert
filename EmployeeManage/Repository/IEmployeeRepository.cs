using EmployeeManage.Model;
namespace EmployeeManage.Repository
{
    public interface IEmployeeRepository
    {
        public Employee GetEmployeeById(int Code);
    }
}
