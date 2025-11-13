using Microsoft.EntityFrameworkCore;
using SkinCareBooking.Data;
using SkinCareBooking.Models;

namespace SkinCareBooking.Repository
{
    public class UserRepository : Repository<User>
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) : base(context) 
        { 
            _context = context;
        }

        public async Task<bool> ExistsByEmailOrPhone(string email, string phone)
        {
            return await _context.Users.AnyAsync(c => c.Email == email || c.Phone == phone);
        }
    }
}
