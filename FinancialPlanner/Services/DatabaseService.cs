using FinancialPlanner.Models;
using SQLite;

namespace FinancialPlanner.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _initializeLock = new(1, 1);
    private bool _initialized;

    public DatabaseService()
    {
        var databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "financialplanner.db");
        _connection = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        await _initializeLock.WaitAsync();
        try
        {
            if (_initialized)
            {
                return;
            }

            await _connection.CreateTableAsync<Account>();
            await _connection.CreateTableAsync<TaxBracket>();
            _initialized = true;
        }
        finally
        {
            _initializeLock.Release();
        }
    }

    public async Task<List<Account>> GetAccountsAsync()
    {
        await InitializeAsync();
        return await _connection.Table<Account>().ToListAsync();
    }

    public async Task<Account?> GetAccountByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection.GetAsync<Account>(id);
    }

    public async Task<int> SaveAccountAsync(Account account)
    {
        await InitializeAsync();
        return account.Id == 0
            ? await _connection.InsertAsync(account)
            : await _connection.UpdateAsync(account);
    }

    public async Task<int> DeleteAccountAsync(Account account)
    {
        await InitializeAsync();
        return await _connection.DeleteAsync(account);
    }

    public async Task<List<TaxBracket>> GetTaxBracketsAsync()
    {
        await InitializeAsync();
        return await _connection.Table<TaxBracket>().ToListAsync();
    }

    public async Task<TaxBracket?> GetTaxBracketByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection.GetAsync<TaxBracket>(id);
    }

    public async Task<int> SaveTaxBracketAsync(TaxBracket taxBracket)
    {
        await InitializeAsync();
        return taxBracket.Id == 0
            ? await _connection.InsertAsync(taxBracket)
            : await _connection.UpdateAsync(taxBracket);
    }

    public async Task<int> DeleteTaxBracketAsync(TaxBracket taxBracket)
    {
        await InitializeAsync();
        return await _connection.DeleteAsync(taxBracket);
    }
}
