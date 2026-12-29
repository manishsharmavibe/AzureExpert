using EmployeeManage.Model;
using EmployeeManage.Repository;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EmployeeManage.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]

    public class EmployeeController : ControllerBase
    {

        private readonly IEmployeeRepository _repository;

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        [HttpGet("{Code}")]
        public ActionResult<Employee> GetEmployee(int Code)
        {
            var employee = _repository.GetEmployeeById(Code);

            if (employee is null)
                return NotFound();             // 404

            return Ok(employee);               // 200 with JSON
        }

    }
}
