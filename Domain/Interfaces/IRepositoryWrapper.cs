
using Domain.Interfaces;
namespace DataAccess.Wrapper
{
    public interface IRepositoryWrapper
    {
        IUserRepository User {  get; }
        Task Save();
    }
}
