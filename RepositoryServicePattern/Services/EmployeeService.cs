using RepositoryServicePattern.Common.Exceptions;
using RepositoryServicePattern.Entities;
using RepositoryServicePattern.Repositories.Interfaces;
using RepositoryServicePattern.Services.Interfaces;
using static RepositoryServicePattern.DTOs.EmployeeDto;

namespace RepositoryServicePattern.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employeeDto)
        {
            var newEmployee = new Employee
            {
                FirstName = employeeDto.FirstName,
                MiddleName = employeeDto.MiddleName,
                LastName = employeeDto.LastName,
                Email = employeeDto.Email,
                BirthDate = employeeDto.BirthDate,
                BirthPlace = employeeDto.BirthPlace,
                Gender = employeeDto.Gender
            };

            var result = await _employeeRepository.CreateAsync(newEmployee);

            var responseDto = new EmployeeResponseDto
            {
                Id = result.Id,
                FirstName = result.FirstName,
                MiddleName = result.MiddleName,
                LastName = result.LastName,
                Email = result.Email,
                BirthDate = result.BirthDate,
                BirthPlace = result.BirthPlace,
                Gender = result.Gender
            };

            return responseDto;
        }

        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();

            var responseDto = employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                MiddleName = e.MiddleName,
                LastName = e.LastName,
                Email = e.Email,
                BirthDate = e.BirthDate,
                BirthPlace = e.BirthPlace,
                Gender = e.Gender
            }).ToList();

            return responseDto;
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with id {id} not found");
            }

            var responseDto = new EmployeeResponseDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                MiddleName = employee.MiddleName,
                LastName = employee.LastName,
                Email = employee.Email,
                BirthDate = employee.BirthDate,
                BirthPlace = employee.BirthPlace,
                Gender = employee.Gender
            };

            return responseDto;
        }

        public async Task<EmployeeResponseDto?> UpdateEmployeeAync(EmployeeRequestDto employeeDto, int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with id {id} not found");
            }

            employee.FirstName = employeeDto.FirstName;
            employee.MiddleName = employeeDto.MiddleName;
            employee.LastName = employeeDto.LastName;
            employee.Email = employeeDto.Email;
            employee.BirthDate = employeeDto.BirthDate;
            employee.BirthPlace = employeeDto.BirthPlace;
            employee.Gender = employee.Gender;

            var updatedEmployee = await _employeeRepository.UpdateAsync(employee);

            var responseDto = new EmployeeResponseDto
            {
                Id = updatedEmployee.Id,
                FirstName = updatedEmployee.FirstName,
                MiddleName = updatedEmployee.MiddleName,
                LastName = updatedEmployee.LastName,
                Email = updatedEmployee.Email,
                BirthDate = updatedEmployee.BirthDate,
                BirthPlace = updatedEmployee.BirthPlace,
                Gender = updatedEmployee.Gender
            };

            return responseDto;
        }

        public async Task<EmployeeResponseDto?> DeleteEmployeeAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with id {id} not found");
            }

            var deletedEmployee = await _employeeRepository.DeleteAsync(employee);

            var responseDto = new EmployeeResponseDto
            {
                Id = deletedEmployee.Id,
                FirstName = deletedEmployee.FirstName,
                MiddleName = deletedEmployee.MiddleName,
                LastName = deletedEmployee.LastName,
                Email = deletedEmployee.Email,
                BirthDate = deletedEmployee.BirthDate,
                BirthPlace = deletedEmployee.BirthPlace,
                Gender = deletedEmployee.Gender
            };

            return responseDto;
        }
    }
}
