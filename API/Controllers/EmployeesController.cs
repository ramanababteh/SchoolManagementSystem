using Core.Common.Pagination;
using Core.DTOs.Employees;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto, CancellationToken cancellationToken)
        {
            EmployeeDto employee = await _employeeService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id, CancellationToken cancellationToken)
        {
            EmployeeDto employee = await _employeeService.GetByIdAsync(id, cancellationToken);

            return Ok(employee);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<EmployeeDto>>> GetPaged([FromQuery] EmployeeQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<EmployeeDto> result = await _employeeService.GetPagedAsync(parameters, cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeDto dto, CancellationToken cancellationToken)
        {
            EmployeeDto employee = await _employeeService.UpdateAsync(id, dto, cancellationToken);

            return Ok(employee);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<ActionResult<EmployeeDto>> Deactivate(int id, CancellationToken cancellationToken)
        {
            EmployeeDto employee = await _employeeService.DeactivateAsync(id, cancellationToken);

            return Ok(employee);
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<ActionResult<EmployeeDto>> Activate(int id, CancellationToken cancellationToken)
        {
            EmployeeDto employee = await _employeeService.ActivateAsync(id, cancellationToken);

            return Ok(employee);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _employeeService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
