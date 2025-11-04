using MyLeasing.Web.Data.Entities;

namespace MyLeasing.Web.Data
{
    public class SeedDb
    {
        private readonly ApplicationDbContext _context;

        public SeedDb(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();

            if (!_context.Owners.Any())
            {
                for (int i = 1; i <= 10; i++)
                {
                    _context.Owners.Add(new Owner
                    {
                        Document = $"DOC{i:D3}",
                        FirstName = $"Owner{i}",
                        LastName = $"Last{i}",
                        Address = $"Rua {i}",
                        PhoneNumber = $"9999{i:D3}",
                        Email = $"owner{i}@myleasing.com"
                    });
                }
                await _context.SaveChangesAsync();
            }
        }
    }
}
