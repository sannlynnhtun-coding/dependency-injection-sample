namespace DependencyInjectionSample.Services;

public class FakeCoreBankingService : ICoreBankingService
{
    public AccountInformationResponse AccountInformation(AccountInformationRequest request)
    {
        // Simulate fetching account information from a core banking system
        return new AccountInformationResponse
        {
            AccountNumber = request.AccountNumber,
            AccountHolderName = "John Doe",
            Balance = 1000.00m
        };
    }
}

public class CoreBankingService : ICoreBankingService
{
    public AccountInformationResponse AccountInformation(AccountInformationRequest request)
    {
        // Simulate fetching account information from a core banking system
        return new AccountInformationResponse
        {
            AccountNumber = request.AccountNumber,
            AccountHolderName = "Jane Smith",
            Balance = 5000.00m
        };
    }
}

public interface ICoreBankingService
{
    AccountInformationResponse AccountInformation(AccountInformationRequest request);
}

public class AccountInformationRequest
{
    public string AccountNumber { get; set; }
}

public class AccountInformationResponse
{
    public string AccountNumber { get; set; }
    public string AccountHolderName { get; set; }
    public decimal Balance { get; set; }
}