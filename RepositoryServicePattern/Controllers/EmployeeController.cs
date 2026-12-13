using Microsoft.AspNetCore.Mvc;
using RepositoryServicePattern.Common.Models;
using RepositoryServicePattern.Services.Interfaces;
using static RepositoryServicePattern.DTOs.EmployeeDto;

namespace RepositoryServicePattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeRequestDto request)
        {
            var result = await _employeeService.CreateEmployeeAsync(request);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
                result,
                "Employee created successfully",
                StatusCodes.Status201Created);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployee()
        {
            var result = await _employeeService.GetAllEmployeesAsync();

            var response = ApiResponse<List<EmployeeResponseDto>>.SuccessResponse(
                result,
                "Employees retrieved successfully",
                StatusCodes.Status200OK);

            return StatusCode(StatusCodes.Status200OK, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
               result,
               "Employee retrieved successfully",
               StatusCodes.Status200OK);

            return StatusCode(StatusCodes.Status200OK, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(EmployeeRequestDto request, int id)
        {
            var result = await _employeeService.UpdateEmployeeAync(request, id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
              result,
              "Employee updated successfully",
              StatusCodes.Status200OK);

            return StatusCode(StatusCodes.Status200OK, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
              result,
              "Employee deleted successfully",
              StatusCodes.Status200OK);

            return StatusCode(StatusCodes.Status200OK, response);
        }
    }
}
