using b34test.Interfaces;
using b34test.Model;
using Microsoft.EntityFrameworkCore;

namespace b34test.Services
{
    public class UserService: IUserService
    {
        private readonly EmployeeDbContext _context;

        public UserService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<UserModel> login(LogineModel obj)
        {
            var isExist = await _context.UserModels.SingleOrDefaultAsync(m=>m.Email == obj.Email && m.Password == obj.Password);
            return isExist; 
        }

        public async Task<UserModel> updatePassword(UpdatePasswordModel obj)
        {
            var currentUser = await _context.UserModels.FindAsync(obj.UserId);
            if (currentUser == null) {
                return null;
            } else
            {
                if( currentUser.Password == obj.Password)
                {
                    currentUser.Password = obj.NewPassword;
                    await _context.SaveChangesAsync();
                    return currentUser;
                } else
                {
                    return null;
                }
            } 
        }
    }
}
