# Bài tập thực hành: Clean Code & Code Quality

> Tài liệu tham chiếu: [BASE.md](./BASE.md)  
> Ngôn ngữ gợi ý: **C#** (bạn có thể làm bằng Java/TypeScript tương đương).

---

## Phần 1: Khởi động (Nhận diện & sửa nhanh từng nguyên tắc)

### Bài 1A — Meaningful Names & Consistency
Đoạn code sau đang vi phạm quy tắc **Consistency** và **Meaningful Names**. Hãy viết lại cho sạch:

```csharp
class handle_data
{
    public List<string> uArray = new();
    public int d; // số ngày hết hạn

    public void get_user(string s1, string s2) { /* copy từ nguồn sang đích */ }
    public string RetrieveOrder(int id) => "";
    public string FetchProduct(int id) => "";
}
```

**Yêu cầu:**
- Thống nhất quy tắc đặt tên (PascalCase cho class/method, camelCase cho biến/tham số).
- Sửa tên class thành danh từ, tên method thành động từ thống nhất (không dùng lẫn `get`, `Retrieve`, `Fetch`).
- Bỏ tên kiểu dữ liệu khỏi tên biến (`uArray`), đặt tên rõ nghĩa thay cho `d`, `s1`, `s2`.

---

### Bài 1B — KISS, DRY & YAGNI
Hãy refactor đoạn code sau để tuân thủ **KISS**, **DRY** và **YAGNI**:

```csharp
public class PriceHelper
{
    // Tính tổng tiền sau thuế VAT 10% cho đơn hàng thường
    public decimal CalcNormal(decimal p) => p + (p * 0.1m);

    // Tính tổng tiền sau thuế VAT 10% cho đơn hàng doanh nghiệp
    public decimal CalcBusiness(decimal p) => p + (p * 0.1m);

    // Kiểm tra đơn hàng có miễn phí ship không (đơn >= 500k)
    public bool IsFreeShip(decimal total)
    {
        bool result = false;
        if (total >= 500000m)
        {
            result = true;
        }
        else
        {
            result = false;
        }
        return result;
    }

    // Dự phòng nếu năm sau hỗ trợ thanh toán bằng Bitcoin
    public decimal ConvertToBitcoinFuture(decimal vnd) => 0;
}
```

---

### Bài 1C — Comment & Error Handling
Đoạn code dưới đây có vấn đề về **Comment** và **Xử lý lỗi**. Hãy chỉ ra lỗi và viết lại:

```csharp
public class AccountService
{
    // Hàm lấy danh sách tài khoản theo trạng thái
    public List<string> GetAccounts(string status)
    {
        try
        {
            // Kiểm tra nếu status bị rỗng
            if (string.IsNullOrEmpty(status))
            {
                // return new List<string>();
                return null;
            }

            // Gọi repository lấy dữ liệu
            var data = _repo.FindByStatus(status);
            return data.Count == 0 ? null : data;
        }
        catch (Exception)
        {
            // Bỏ qua lỗi
            return null;
        }
    }
}
```

**Gợi ý:**
- Xóa comment thừa & code bị comment-out.
- Không trả về `null` cho danh sách, không nuốt exception; ném exception có thông tin ngữ cảnh (ví dụ kèm `status`).

---

### Bài 1D — Unit Test (AAA & F.I.R.S.T)
Đoạn unit test sau đang vi phạm nguyên tắc viết Unit Test. Hãy sửa lại thành các test case **độc lập**, **đơn giản (AAA)** và **đặt tên theo ngôn ngữ nghiệp vụ**:

```csharp
public class CartTests
{
    private static Cart _cart = new Cart();

    [Fact]
    public void Test1()
    {
        _cart.AddItem("Laptop", 1000);
        Assert.Equal(1000, _cart.GetTotal());
    }

    [Fact]
    public void Test2()
    {
        // Phụ thuộc vào Test1 chạy trước mới có 1000!
        _cart.ApplyDiscount(100);
        Assert.Equal(900, _cart.GetTotal());
    }
}
```

**Yêu cầu thêm:** Viết thêm 1 test case kiểm tra trường hợp nhập số tiền giảm giá âm (hoặc lớn hơn tổng đơn hàng) thì phải ném ra `ArgumentException`.

---

## Phần 2: Bài tập tổng hợp (Clean Code + Code Quality)

Đoạn code C# dưới đây xử lý việc **tính tiền & tìm kiếm đơn hàng**, nhưng đang vi phạm đồng thời rất nhiều nguyên tắc về **Clean Code** và **Code Quality** (*Readability, Maintainability, Reliability, Testability, Performance, Security*):

```csharp
public class OrderMgr
{
    // Hàm xử lý đơn hàng và lưu
    public int do_work(List<OrderItem> itemArray, string cType, string uName)
    {
        // Kiểm tra rỗng
        if (itemArray == null || itemArray.Count == 0) return -1;

        // Tính tổng tiền
        decimal t = 0;
        for (int i = 0; i < itemArray.Count; i++)
        {
            t += itemArray[i].Price * itemArray[i].Qty;
        }

        // Tính thuế và giảm giá
        if (cType == "VIP")
        {
            t = t - t * 0.2m;
            t = t + t * 0.1m; // VAT 10%
        }
        else
        {
            t = t + t * 0.1m; // VAT 10%
        }

        // Lưu lịch sử bằng SQL thuần
        try
        {
            var conn = new SqlConnection("Server=localhost;Database=Shop;User Id=sa;Password=123456;");
            conn.Open();
            var cmd = new SqlCommand($"INSERT INTO Orders(UserName, Total) VALUES ('{uName}', {t})", conn);
            cmd.ExecuteNonQuery();
            // SendSms(uName);
            return 1;
        }
        catch (Exception)
        {
            return -2;
        }
    }

    // Dự phòng xuất báo cáo sang định dạng XML sau này
    public void ExportXmlForLater() { }
}
```

### Yêu cầu thực hiện
1. **Phân tích lỗi:** Liệt kê ít nhất **8 lỗi** trong đoạn code trên, gắn nhãn mỗi lỗi thuộc nguyên tắc nào (ví dụ: *Meaningful Names, SLAP, DRY, YAGNI, Error Handling, Security, Testability, Performance...*).
2. **Refactor:** Viết lại đoạn code theo chuẩn **Clean Code & Code Quality**:
   - Đổi tên class, method, biến rõ nghĩa và nhất quán.
   - Tách hàm theo **SLAP** (mỗi hàm < 20 dòng, làm 1 việc duy nhất).
   - Loại bỏ code lặp (**DRY**), code thừa (**YAGNI**), comment thừa/code chết.
   - Xử lý lỗi bằng **Exception có ngữ cảnh** thay cho mã lỗi `-1`, `-2`, `1`.
   - Khắc phục lỗ hổng **Security** (chống SQL Injection bằng parameter, không hardcode password).
   - Dùng `using` để tự động đóng kết nối (**Reliability / Performance**).
   - Tách phần lưu DB ra interface (`IOrderRepository`) và inject qua constructor để đạt **Testability**.
3. **Viết Unit Test:** Viết ít nhất **3 Unit Test** độc lập (mô hình **AAA**) cho phần tính tổng tiền đơn hàng:
   - Khách thường (có VAT 10%).
   - Khách VIP (giảm 20% + VAT 10%).
   - Giỏ hàng rỗng → ném `ArgumentException`.

---

## Checklist tự kiểm tra sau khi làm xong

- [ ] **Consistency:** Toàn bộ tên class, method, biến tuân theo đúng 1 chuẩn duy nhất.
- [ ] **KISS / DRY / YAGNI:** Không có logic rườm rà, không lặp công thức VAT, không còn hàm phòng hờ.
- [ ] **Meaningful Names:** Không còn tên viết tắt (`t`, `d`, `s1`, `uName`), không gắn tên kiểu (`itemArray`).
- [ ] **Functions & SLAP:** Hàm chính đọc như văn xuôi, mỗi hàm chỉ làm 1 việc và ngắn gọn.
- [ ] **Comments:** Đã xóa comment thừa và code bị comment-out; chỉ giữ comment giải thích *tại sao* (nếu cần).
- [ ] **Error Handling:** Không trả mã lỗi `-1/-2`, không trả `null` cho list, không nuốt exception.
- [ ] **Unit Test:** Các test độc lập, không dùng biến `static` chung, tên mô tả đúng hành vi nghiệp vụ.
- [ ] **Code Quality:** Đã chống SQL Injection, tự động giải phóng tài nguyên (`using`), dễ mock để test (DI).
