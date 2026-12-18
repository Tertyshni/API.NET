namespace ShopApi.Models;

/// <summary>
/// Positive QuantityChange adds stock; negative QuantityChange removes stock.
/// </summary>
public class UpdateStockDto
{
    public int QuantityChange { get; set; }
}
