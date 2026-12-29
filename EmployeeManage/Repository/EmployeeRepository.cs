using EmployeeManage.Model;

namespace EmployeeManage.Repository
{
    public class EmployeeRepository: IEmployeeRepository
    {
        List<Employee> employeeList = new()
{
    new Employee { Id = 1,EmployeeCode=101, FirstName = "Manish", LastName = "Sharma", Email = "manishkumarsharma0911@gmail.com" },
    new Employee { Id = 2,EmployeeCode=102, FirstName = "Asha", LastName = "Patil", Email = "asha12.patil@example.com" },
    new Employee { Id = 3,EmployeeCode=103, FirstName = "Ravi", LastName = "Kumar", Email = "raviTeja.kumar@example.com" }
};
        public Employee GetEmployeeById(int Code)
        {
            Employee emp1 = null;
            foreach(Employee emp in employeeList)
            {
                if(emp.EmployeeCode == Code)
                {
                    emp1 = emp; break;
                }
            }
            return emp1;

            
        }


    }
}
