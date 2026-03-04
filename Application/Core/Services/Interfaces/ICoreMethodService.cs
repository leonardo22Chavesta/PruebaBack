namespace Application.Core.Services.Interfaces
{
    public interface ICoreMethodService
    {
        decimal CalculateFinalPrice(decimal price, int discount);
        Task<int> GetDiscountAsync(int productId);
        string GetStatusName(int status);
    }
}
