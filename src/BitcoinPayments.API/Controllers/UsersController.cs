using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly HistoryService _historyService;
    private readonly UserService _userService;  
    private readonly ILogger<UsersController> _logger;

    public UsersController(HistoryService historyService, UserService userService, ILogger<UsersController> logger)
    {
        _historyService = historyService;
        _userService = userService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] User user)
    {
        // Auto-generate ID and timestamps
        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        
        await _userService.CreateUserAsync(user);
        
        // Return 201 Created with Location header
        return Created($"/api/users/{user.Id}", user);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserByIdAsync(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound();
        
        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] User user)
    {
        var existingUser = await _userService.GetUserByIdAsync(id);
        if (existingUser == null)
            return NotFound();
        
        existingUser.Username = user.Username ?? existingUser.Username;
        existingUser.Email = user.Email ?? existingUser.Email;
        existingUser.BalanceBtc = user.BalanceBtc;
        existingUser.UpdatedAt = DateTime.UtcNow;
        
        await _userService.UpdateUserAsync(existingUser);
        
        return Ok(existingUser);
    }

    [HttpGet("{id}/payments")]
    public async Task<IActionResult> GetUserPayments(Guid id)
    {
        try
        {
            var result = await _historyService.GetLedgerEntriesForUserAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve payments for user {UserId}", id);
            return StatusCode(500, new { error = "Internal Server Error" });
        }

    }
}