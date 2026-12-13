using static RepositoryServicePattern.DTOs.EmployeeDto;

namespace RepositoryServicePattern.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employeeDto);
        Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
        Task<EmployeeResponseDto?> UpdateEmployeeAync(EmployeeRequestDto employeeDto, int id);
        Task<EmployeeResponseDto?> DeleteEmployeeAsync(int id);
    }
}
