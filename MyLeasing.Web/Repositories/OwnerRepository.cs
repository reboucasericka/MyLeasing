using MyLeasing.Web.Data;
using MyLeasing.Web.Data.Entities;

namespace MyLeasing.Web.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly ApplicationDbContext _context;

        public OwnerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Owner> GetAll() => _context.Owners.OrderBy(o => o.FirstName);

        public Owner? GetById(int id) => _context.Owners.FirstOrDefault(o => o.Id == id);

        public void Add(Owner owner) => _context.Owners.Add(owner);

        public void Update(Owner owner) => _context.Owners.Update(owner);

        public void Delete(Owner owner) => _context.Owners.Remove(owner);

        public async Task<bool> SaveAllAsync() => await _context.SaveChangesAsync() > 0;
    }
}
