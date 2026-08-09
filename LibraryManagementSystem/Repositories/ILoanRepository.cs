using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<Loan?> GetByIdAsync(int id);
        Task AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
        Task<bool> DeleteAsync(int id);
    }
}
