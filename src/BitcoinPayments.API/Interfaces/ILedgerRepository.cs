public interface ILedgerRepository
{
    Task AddEntryAsync(TransactionLedger entry);
    Task<IEnumerable<TransactionLedger>> GetEntriesByUserAsync(Guid userId);
    Task SaveChangesAsync();
}
