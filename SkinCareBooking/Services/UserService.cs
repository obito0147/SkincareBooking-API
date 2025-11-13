using SkinCareBooking.Repository;
using SkinCareBooking.Models;

namespace SkinCareBooking.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepo;
        public UserService(UserRepository userRepo) 
        {
            _userRepo = userRepo;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _userRepo.GetAllAsync();
        }
        public async Task<User> GetUserById(int id)
        {
            return await _userRepo.GetByIdAsync(id);
        }

        public async Task<(bool Success, string Message)> AddUser(User user)
        {
            bool exists = await _userRepo.ExistsByEmailOrPhone(user.Email, user.Phone);
            if (exists)
            {
                return(false, "Tài khoản đã tồn tại");
            }
            await _userRepo.AddAsync(user);
            return (true,"Tạo tài khoản thành công");
        }
    }
}
