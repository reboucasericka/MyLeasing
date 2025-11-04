using MyLeasing.Web.Data.Entities;

namespace MyLeasing.Web.Repositories
{
    public interface IOwnerRepository
    {
        IEnumerable<Owner> GetAll();
        Owner? GetById(int id);
        void Add(Owner owner);
        void Update(Owner owner);
        void Delete(Owner owner);
        Task<bool> SaveAllAsync();
    }
}
