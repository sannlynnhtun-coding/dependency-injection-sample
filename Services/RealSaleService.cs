namespace DependencyInjectionSample.Services;

public class RealSaleService : ISaleService
{
    public SaleResponse Order(SalRequest request)
    {
        // Processing the order logic here (e.g., checking inventory, processing payment, etc.)

        return new SaleResponse
        {
            OrderId = Guid.NewGuid().ToString(),
            Status = "Success"
        };
    }
}

public class FakeSaleService : ISaleService
{
    public SaleResponse Order(SalRequest request)
    {
        // Processing the order logic here (e.g., checking inventory, processing payment, etc.)

        return new SaleResponse
        {
            OrderId = Guid.NewGuid().ToString(),
            Status = "Failed"
        };
    }
}

public interface ISaleService
{
    SaleResponse Order(SalRequest request);
}

public class SaleResponse
{
    public string OrderId { get; set; }
    public string Status { get; set; }
}

public class SalRequest
{
    public string ProductId { get; set; }
    public int Quantity { get; set; }
}
