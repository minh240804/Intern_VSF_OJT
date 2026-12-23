// 1A — Consistency & Meaningful Names

class DataHandler
{
    public List<string> Users = new();
    public int ExpirationDays; // số ngày hết hạn

    public void CopyUser(string source, string destination) { /* copy từ nguồn sang đích */ }
    public string GetOrder(int orderId) => "";
    public string GetProduct(int productId) => "";
}

// 1B — KISS, DRY & YAGNI

public class PriceHelper
{
    private const decimal baseVatRate = 0.1m; // Thuế VAT 10%
    private const decimal baseFreeShipThreshold = 500000; // Ngưỡng miễn phí ship

    public decimal CalculatePriceWithVAT(decimal price)
    {
        decimal totalPrice = price + (price * baseVatRate);
        return totalPrice;
    }
    public bool IsFreeShip(decimal total) => total >= baseFreeShipThreshold;
}

// 1C — comment & error handling
public class AccountService
{
    public List<string> GetAccountsByStatus(string status)
    {
        try
        {
            if (string.IsNullOrEmpty(status))
            {
                return new List<string>();
            }

            var data = _repo.FindByStatus(status);
            return data.Count == 0 ? new List<string>() : data;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving accounts by status '{status}'.", ex);
        }
    }
}

// 1D — testability & maintainability
public class CartTests
{

    [Fact]
    public void GetTotal_ShouldReturnItemSum_WhenItemIsAdded()
    {
        var cart = new Cart();
        cart.AddItem("Laptop", 1000);
        Assert.Equal(1000, cart.GetTotal());
    }

    [Fact]
    public void ApplyDiscount_ShouldReduceTotal_WhenDiscountIsValid()
    {
        var cart = new Cart();
        cart.AddItem("Laptop", 1000);
        cart.ApplyDiscount(100);
        Assert.Equal(900, cart.GetTotal());
    }

    [Fact]
    public void ApplyDiscount_ShouldThrowArgumentException_WhenDiscountExceedsTotal()
    {
        var cart = new Cart();
        cart.AddItem("Laptop", 1000);
        Assert.Throws<ArgumentException>(() => cart.ApplyDiscount(10000));
        cart.GetTotal();
    }
}

// 2 - summary


public class OrderManager
{
    public decimal ProcessOrder(List<OrderItem> itemArray, string customerType, string userName)
    {
        // Kiểm tra rỗng
        if (!HasItems(itemArray)) throw new ArgumentException("Order item array is empty.");

        decimal total = CalculateTotal(itemArray, customerType);
        SaveDatabase(itemArray, userName);
        return total;
    }

    public decimal CalculateTotal(List<OrderItem> itemArray, string customerType)
    {
        if (!HasItems(itemArray)) return 0;

        decimal total = 0;
        foreach (var item in itemArray)
        {
            total += item.Price * item.Qty;
        }

        decimal vatRate = 0.1m; // Thuế VAT 10%
        decimal discountRate = customerType == "VIP" ? 0.2m : 0m; // Giảm giá 20% cho khách VIP
        total = total - total * discountRate;
        total = total + total * vatRate;
        return total;
    }

    public void SaveDatabase(List<OrderItem> items, string userName)
    {
        if (!HasItems(items)) throw new ArgumentException("Order item array is empty.");

        var password = ...; // Lấy mật khẩu từ cấu hình hoặc biến môi trường
        try
        {
            var conn = new SqlConnection($"Server=localhost;Database=Shop;User Id=sa;Password={password};");
            conn.Open();
            foreach (var item in items)
            {
                using var cmd = new SqlCommand(
                    "INSERT INTO OrderItems(UserName, ProductId, Qty, Price) VALUES (@UserName, @ProductId, @Qty, @Price)",
                    conn);
                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                cmd.Parameters.AddWithValue("@Qty", item.Qty);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.ExecuteNonQuery();
            }
            conn.Close();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error saving order items to the database '{userName}'.", ex );
        }
    }

    private bool HasItems(List<T> itemArray)
    {
        return itemArray != null && itemArray.Count > 0;
    }

}