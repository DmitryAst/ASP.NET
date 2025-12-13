using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain.Administration;
using PromoCodeFactory.DataAccess.Data;
using PromoCodeFactory.WebHost.Models;
using YamlDotNet.Core.Tokens;

namespace PromoCodeFactory.WebHost.Controllers
{
    /// <summary>
    /// Сотрудники
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IRepository<Employee> _employeeRepository;

        public EmployeesController(IRepository<Employee> employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        /// <summary>
        /// Получить данные всех сотрудников
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<List<EmployeeShortResponse>> GetEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();

            var employeesModelList = employees.Select(x =>
                new EmployeeShortResponse()
                {
                    Id = x.Id,
                    Email = x.Email,
                    FullName = x.FullName,
                }).ToList();

            return employeesModelList;
        }

        /// <summary>
        /// Получить данные сотрудника по Id
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EmployeeResponse>> GetEmployeeByIdAsync(Guid id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            var employeeModel = new EmployeeResponse()
            {
                Id = employee.Id,
                Email = employee.Email,
                Roles = employee.Roles.Select(x => new RoleItemResponse()
                {
                    Name = x.Name,
                    Description = x.Description
                }).ToList(),
                FullName = employee.FullName,
                AppliedPromocodesCount = employee.AppliedPromocodesCount
            };

            return employeeModel;
        }
        
        /// <summary>
        /// Создать нового сотдудника
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Create")]
        public async Task<ActionResult<CreateEmployeeResponse>> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {            
            (bool isValid, string errorMsg) = await ValidateEmployeeRequest(request);

            if (!isValid)
                return BadRequest(errorMsg);

            var newEmployee = new Employee()
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Roles = request.Roles.Select(name => FakeDataFactory.Roles.FirstOrDefault(dbRole => dbRole.Name == name)).ToList()
            };

            await _employeeRepository.AddAsync(newEmployee);                
            
            return new CreateEmployeeResponse() { Id = newEmployee.Id };
        }


        /// <summary>
        /// Удалить сотрудника по Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("Delete/{id:guid}")]
        public async Task<ActionResult> DeleteEmployee(Guid id)
        {                        
            bool success = await _employeeRepository.RemoveByIdAsync(id);
            if (!success)
                return NotFound();

            return Ok();
        }

        /// <summary>
        /// Обновить пользователя
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("Update")]
        public async Task<ActionResult> UpdateEmployee([FromBody] UpdateEmployeeRequest request)
        {            
            (bool isValid, string errorMsg) = await ValidateEmployeeRequest(request);

            if(!isValid)
                return BadRequest(errorMsg);

            var employee = await _employeeRepository.GetByIdAsync(request.Id);

            if (employee == null)
                return NotFound();
            
            employee.Email = request.Email.Trim();
            employee.FirstName = request.FirstName.Trim();
            employee.LastName = request.LastName.Trim();
            employee.Roles = request.Roles.Select(name => FakeDataFactory.Roles.FirstOrDefault(dbRole => dbRole.Name == name)).ToList();
            employee.AppliedPromocodesCount = request.AppliedPromocodesCount;

            await _employeeRepository.UpdateAsync(employee);

            return Ok();
        }

        private async Task<(bool success, string msg)> ValidateEmployeeRequest(CreateEmployeeRequest request)
        {          
            if (string.IsNullOrEmpty(request.Email))
                return (false,"Не указан email");

            try { var addr = new MailAddress(request.Email); } catch { return (false, "Не валидный emial"); }
                        
            if (string.IsNullOrEmpty(request.LastName))
                return (false, "Не указана фамилия");

            if (request.Roles == null || request.Roles.Count == 0)
                return (false, "Не указана роль");

            foreach (var roleName in request.Roles)
                if (FakeDataFactory.Roles.All(dbRole => dbRole.Name != roleName))
                    return (false, $"Роли \"{roleName}\" не существует в системе");

            var employees = await _employeeRepository.GetAllAsync();
            var existingEmployee = employees.FirstOrDefault(x => x.Email == request.Email);
            if (existingEmployee != null && existingEmployee != default)
                return (false, $"Сотрудник с почтой {request.Email} уже существует.");

            return (true, "");   
        }        

    }
}