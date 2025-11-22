public interface IUserRepository
{
    Task<User> GetUserByIdAsync(Guid userId);
    Task<User> GetUserByUsernameAsync(string username);

    Task CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task SaveChangesAsync();
}