using b34test.Model;

namespace b34test.Interfaces
{
    public interface IUserService
    {
        Task<UserModel> login(LogineModel obj);

        Task<UserModel> updatePassword(UpdatePasswordModel obj);
    }
}
