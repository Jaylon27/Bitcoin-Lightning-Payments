using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly DBContext _context;

    public UserRepository(DBContext context) => _context = context;

    public async Task<User> GetUserByIdAsync(Guid userId) => await _context.Users.FindAsync(userId);
    public async Task<User> GetUserByUsernameAsync(string username) => await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    public async Task CreateUserAsync(User user) => await _context.Users.AddAsync(user);
    public async Task UpdateUserAsync(User user) => _context.Users.Update(user);
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}