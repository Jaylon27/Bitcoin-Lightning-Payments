using Microsoft.EntityFrameworkCore;

public class LedgerRepository : ILedgerRepository
{
    private readonly DBContext _context;

    public LedgerRepository(DBContext context) => _context = context;

    public async Task AddEntryAsync(TransactionLedger entry) => await _context.TransactionLedgers.AddAsync(entry);
    public async Task<IEnumerable<TransactionLedger>> GetEntriesByUserAsync(Guid userId) => await _context.TransactionLedgers.Where(t => t.UserId == userId).ToListAsync();
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}