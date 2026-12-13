using RepositoryServicePattern.Entities;

namespace RepositoryServicePattern.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee> CreateAsync(Employee employee);
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> UpdateAsync(Employee employee);
        Task<Employee?> DeleteAsync(Employee employee);
    }
}
