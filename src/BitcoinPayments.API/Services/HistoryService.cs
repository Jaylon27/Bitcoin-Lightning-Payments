public class HistoryService
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUserRepository _userRepository;

    public HistoryService(ILedgerRepository ledgerRepository, IUserRepository userRepository)
    {
        _ledgerRepository = ledgerRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<TransactionLedger>> GetLedgerEntriesForUserAsync(Guid userId)
    {
        return await _ledgerRepository.GetEntriesByUserAsync(userId);
    }

    
}