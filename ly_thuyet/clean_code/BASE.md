### 1. Clean Code

**Clean Code (Mã sạch)** là cách viết mã nguồn sao cho dễ đọc, dễ hiểu, dễ sửa đổi và dễ bảo trì. Theo Robert C. Martin (*Uncle Bob*), code sạch có cấu trúc rõ ràng, ít trùng lặp, xử lý lỗi mạch lạc và có thể đọc trôi chảy như văn xuôi.

---

#### Các nguyên tắc chung

1. **Consistency (Tính nhất quán)**
   - Toàn bộ dự án cần tuân theo cùng một phong cách viết code: quy tắc đặt tên (naming convention), định dạng (formatting), cấu trúc thư mục, cách xử lý lỗi và cách tổ chức hàm/lớp.
   - Giúp bất kỳ thành viên nào trong nhóm cũng có thể đọc hiểu code của người khác nhanh chóng.

   **Ví dụ:**
   ```java
   // [X] Không nhất quán: trộn lẫn camelCase, snake_case và cách đặt tên khác nhau
   int user_age = 20;
   String UserName = "An";
   void get_user_info() {}
   void fetchOrderData() {}

   // [V] Nhất quán: dùng chuẩn camelCase và thống nhất tiền tố động từ
   int userAge = 20;
   String userName = "An";
   void getUserInfo() {}
   void getOrderData() {}
   ```

2. **KISS (Keep It Simple, Stupid)**
   - Giữ giải pháp đơn giản nhất có thể.
   - Không sử dụng design pattern, kỹ thuật hay thuật toán phức tạp khi không thực sự cần thiết.

   **Ví dụ:**
   ```java
   // [X] Quá phức tạp cho một yêu cầu đơn giản
   public String getDayName(int day) {
       Map<Integer, Supplier<String>> dayMap = new HashMap<>();
       dayMap.put(1, () -> "Monday");
       dayMap.put(2, () -> "Tuesday");
       // ...
       return dayMap.getOrDefault(day, () -> { throw new IllegalArgumentException(); }).get();
   }

   // [V] Đơn giản, trực quan, dễ đọc
   public String getDayName(int day) {
       String[] days = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"};
       if (day < 1 || day > 7) {
           throw new IllegalArgumentException("Day must be between 1 and 7");
       }
       return days[day - 1];
   }
   ```

3. **DRY (Don't Repeat Yourself)**
   - Không viết lặp lại cùng một đoạn logic ở nhiều nơi.
   - Khi có logic dùng chung, hãy tách ra thành hàm, lớp hoặc hằng số để chỉ cần sửa ở một chỗ khi nghiệp vụ thay đổi.

   **Ví dụ:**
   ```java
   // [X] Lặp lại logic tính thuế VAT 10% ở nhiều nơi
   double orderTotal = orderPrice + orderPrice * 0.1;
   double invoiceTotal = invoicePrice + invoicePrice * 0.1;

   // [V] Tách thành hàm dùng chung
   private static final double VAT_RATE = 0.1;

   public double calculateTotalWithVat(double price) {
       return price * (1 + VAT_RATE);
   }

   double orderTotal = calculateTotalWithVat(orderPrice);
   double invoiceTotal = calculateTotalWithVat(invoicePrice);
   ```

4. **YAGNI (You Aren't Gonna Need It)**
   - Không viết trước code "phòng hờ" cho những tính năng chưa có trong yêu cầu hiện tại.
   - Code thừa làm tăng độ phức tạp, tốn thời gian viết, test và bảo trì mà có thể không bao giờ được dùng đến.

   **Ví dụ:**
   ```java
   // [X] Yêu cầu hiện tại chỉ cần lưu User vào database, nhưng viết sẵn hỗ trợ XML, Cloud, Cache...
   public class UserRepository {
       public void saveToDatabase(User user) { /* ... */ }
       public void saveToXmlForFuture(User user) { /* chưa dùng */ }
       public void syncToMultiCloud(User user) { /* chưa dùng */ }
   }

   // [V] Chỉ implement đúng những gì hiện tại cần
   public class UserRepository {
       public void save(User user) { /* ... */ }
   }
   ```

---

#### Các nguyên tắc trong lập trình

##### 1. Đặt tên có ý nghĩa (Meaningful Names)
- **Tên đầy đủ, có nghĩa:** Tránh viết tắt khó hiểu.
  - [X] `bl` | [V] `beerList`
- **Tạo sự phân biệt rõ ràng:** Không dùng tên chung chung kèm số thứ tự.
  - [X] `String s1, String s2` | [V] `String source, String target`
- **Sử dụng tên theo nghiệp vụ, không gắn tên kiểu dữ liệu/ngôn ngữ lập trình:**
  - [X] `accountArray`, `userListMap` | [V] `accounts`, `usersById`
- **Thống nhất một cách dùng từ, không dùng lẫn các từ đồng nghĩa cho cùng một hành động:**
  - [X] `getData()`, `retrieveData()`, `fetchData()` | [V] `getUsers()`, `getOrders()`, `getProducts()`
- **Quy tắc đặt tên theo loại:**
  - **Class / Biến:** Dùng danh từ hoặc cụm danh từ (`OrderService`, `Customer`, `totalAmount`).
  - **Method / Hàm:** Dùng động từ hoặc cụm động từ (`calculateTotal()`, `sendEmail()`, `isValid()`).

**Ví dụ:**
```java
// [X] Tên mơ hồ, sai quy tắc
class Process {
    int d; // số ngày quá hạn
    void data(String s1, String s2) { /* ... */ }
}

// [V] Tên rõ nghĩa, phản ánh đúng nghiệp vụ
class InvoiceService {
    int overdueDays;
    void copyContent(String sourcePath, String targetPath) { /* ... */ }
}
```

---

##### 2. Nguyên tắc viết hàm (Functions)
- **Đơn nhiệm & ngắn gọn:** Mỗi hàm chỉ làm **1 việc duy nhất**, lý tưởng không quá **20 dòng** (tối đa không quá 100 dòng), mỗi dòng không quá **120 ký tự**.
- **Nguyên tắc SLAP (Single Level of Abstraction Principle):** Khi tách hàm, các câu lệnh bên trong một hàm phải có **cùng một mức trừu tượng** (không trộn lẫn bước nghiệp vụ tổng quát với chi tiết xử lý cấp thấp trong cùng một hàm).
- **Ít tham số:** Nên giữ số tham số từ 0–3; nếu nhiều hơn, hãy gom thành một object.

**Ví dụ:**
```java
// [X] Vi phạm SLAP và làm quá nhiều việc trong 1 hàm
public void processOrder(Order order) {
    // Chi tiết cấp thấp: validate từng trường
    if (order == null || order.getItems().isEmpty()) {
        throw new IllegalArgumentException("Invalid order");
    }
    // Chi tiết cấp thấp: tính tổng tiền
    double total = 0;
    for (Item item : order.getItems()) {
        total += item.getPrice() * item.getQuantity();
    }
    order.setTotal(total);
    // Mức trừu tượng cao hơn: lưu và gửi mail
    orderRepository.save(order);
    emailService.sendConfirmation(order);
}

// [V] Tách hàm rõ ràng, cùng mức trừu tượng (SLAP)
public void processOrder(Order order) {
    validateOrder(order);
    double total = calculateTotal(order);
    order.setTotal(total);
    orderRepository.save(order);
    emailService.sendConfirmation(order);
}
```

---

##### 3. Nguyên tắc comment
- **Không dùng comment nếu có thể:** Ưu tiên viết code tự diễn đạt (*self-documenting code*). Không comment giải thích lại những gì code đã thể hiện rõ, và không giữ lại các đoạn code đã bị comment-out.
- **Bổ sung thông tin cho logic phức tạp:** Dùng comment để giải thích **"tại sao" (Why)** thay vì **"làm gì" (What)** — ví dụ: quy tắc nghiệp vụ đặc thù, biểu thức chính quy (regex), hoặc lý do phải xử lý ngoại lệ.
- **Bổ sung thông tin cho công việc:** Dùng các thẻ như `TODO`, `FIXME` hoặc cảnh báo tác động để người đọc biết công việc cần làm tiếp hoặc rủi ro cần lưu ý.

**Ví dụ:**
```java
// [X] Comment thừa thãi (lặp lại code) và để lại code chết
// Kiểm tra tuổi lớn hơn hoặc bằng 18
if (user.getAge() >= 18) {
    // grantAccess(user);
    allowPurchase(user);
}

// [V] Code tự diễn đạt + chỉ comment giải thích lý do nghiệp vụ/cảnh báo
if (user.isEligibleToPurchase()) {
    // Theo quy định cổng thanh toán X, giao dịch > 50 triệu phải tách bước xác thực OTP
    verifyHighValueTransaction(order);
}

// TODO: Chuyển sang gọi PaymentGatewayV2 sau khi API V1 ngừng hỗ trợ vào Q3
```

---

##### 4. Nguyên tắc xử lý lỗi (Error Handling)
- **Dùng Exception thay vì trả về mã lỗi:** Tránh các mã lỗi kiểu `-1`, `0`, `1` làm rối luồng nghiệp vụ bằng nhiều câu lệnh `if-else`.
- **Sử dụng `try-catch-finally` ngay đầu hàm (hoặc bao bọc gọn luồng xử lý):** Tách biệt rõ ràng giữa luồng logic chính và luồng xử lý lỗi.
- **Thêm thông tin ngữ cảnh cho Exception:** Nêu rõ hành động nào bị lỗi và dữ liệu liên quan để dễ debug.
- **Không trả về `null`, không bỏ qua (nuốt) Exception:** Thay vì trả về `null`, hãy trả về danh sách rỗng (`Collections.emptyList()`), `Optional`, hoặc ném exception rõ ràng; không để khối `catch` rỗng.

**Ví dụ:**
```java
// [X] Trả về mã lỗi, trả về null và nuốt exception
public List<Order> getOrders(String userId) {
    try {
        List<Order> orders = orderRepo.findByUserId(userId);
        return orders.isEmpty() ? null : orders;
    } catch (Exception e) {
        // bỏ qua lỗi -> rất khó truy vết khi hệ thống gặp sự cố
        return null;
    }
}

// [V] Ném exception có ngữ cảnh, không trả về null, try-catch gọn gàng
public List<Order> getOrders(String userId) {
    try {
        List<Order> orders = orderRepo.findByUserId(userId);
        return orders != null ? orders : Collections.emptyList();
    } catch (DatabaseException e) {
        throw new OrderServiceException("Failed to load orders for userId=" + userId, e);
    }
}
```

---

##### 5. Nguyên tắc viết Unit Test
- **Sử dụng logic đơn giản:** Mỗi test case chỉ kiểm tra 1 hành vi cụ thể, tránh dùng vòng lặp hoặc câu lệnh `if-else` phức tạp trong test. Tuân theo cấu trúc **AAA (Arrange - Act - Assert)**.
- **Không để các test case phụ thuộc vào nhau:** Mỗi test phải độc lập, tự khởi tạo và dọn dẹp dữ liệu riêng để chạy theo bất kỳ thứ tự nào cũng cho kết quả giống nhau.
- **Diễn đạt theo ngôn ngữ nghiệp vụ:** Tên test cần đọc lên là hiểu ngay kịch bản nghiệp vụ đang kiểm thử (tuân theo nguyên tắc **F.I.R.S.T**: *Fast, Independent, Repeatable, Self-Validating, Timely*).

**Ví dụ:**
```java
// [X] Tên khó hiểu, phụ thuộc biến dùng chung giữa các test
static Order sharedOrder;

@Test
void test1() {
    sharedOrder = new Order(100);
    sharedOrder.applyDiscount(10);
    assertEquals(90, sharedOrder.getTotal());
}

@Test
void test2() {
    // Phụ thuộc vào test1 chạy trước!
    sharedOrder.applyDiscount(10);
    assertEquals(80, sharedOrder.getTotal());
}

// [V] Độc lập, đơn giản (AAA), tên diễn đạt đúng nghiệp vụ
@Test
void shouldApplyDiscount_WhenCouponIsValid() {
    // Arrange
    Order order = new Order(100);
    Coupon coupon = new Coupon("SALE10", 10);

    // Act
    order.applyCoupon(coupon);

    // Assert
    assertEquals(90, order.getTotal());
}

@Test
void shouldThrowException_WhenCouponIsExpired() {
    // Arrange
    Order order = new Order(100);
    Coupon expiredCoupon = new Coupon("OLD10", 10, LocalDate.of(2020, 1, 1));

    // Act & Assert
    assertThrows(ExpiredCouponException.class, () -> order.applyCoupon(expiredCoupon));
}
```

---

### 2. Code Quality

**Code Quality (Chất lượng mã nguồn)** là thước đo đánh giá mức độ tốt của mã nguồn trong việc đáp ứng cả **yêu cầu nghiệp vụ** (chạy đúng) lẫn **yêu cầu kỹ thuật** (dễ đọc, dễ bảo trì, ít lỗi, an toàn và hiệu năng tốt). Clean Code là nền tảng quan trọng nhất tạo nên Code Quality cao.

#### Các tiêu chí đánh giá Code Quality

1. **Readability (Tính dễ đọc):** Code rõ ràng, nhất quán, người mới vào dự án có thể hiểu nhanh mà không cần hỏi lại tác giả.
2. **Maintainability (Tính dễ bảo trì & mở rộng):** Khi cần sửa lỗi hoặc thêm tính năng mới, chỉ phải chỉnh sửa ở phạm vi nhỏ, ít gây ảnh hưởng dây chuyền (low coupling, high cohesion).
3. **Reliability (Độ tin cậy):** Code chạy ổn định, ít bug, xử lý tốt các trường hợp biên (edge cases) và lỗi ngoại lệ.
4. **Testability (Khả năng kiểm thử):** Cấu trúc code tách bạch (ví dụ dùng Dependency Injection), dễ viết Unit Test và đạt độ phủ test (code coverage) hợp lý.
5. **Performance / Efficiency (Hiệu năng):** Sử dụng hợp lý CPU, bộ nhớ và tài nguyên I/O (tránh vòng lặp lồng nhau không cần thiết, tránh lỗi N+1 query, đóng tài nguyên sau khi dùng).
6. **Security (Tính bảo mật):** Không để lộ thông tin nhạy cảm (mật khẩu, API key), validate dữ liệu đầu vào, phòng tránh lỗ hổng phổ biến (SQL Injection, XSS...).

#### Các thực hành & công cụ đảm bảo Code Quality

- **Coding Convention & Linter/Formatter:** Tự động kiểm tra và chuẩn hóa format (ESLint, Prettier, Checkstyle, Ruff...).
- **Static Code Analysis (Phân tích mã tĩnh):** Phát hiện sớm code smell, bug tiềm ẩn, lỗ hổng bảo mật, độ phức tạp vòng (Cyclomatic Complexity) bằng SonarQube, SonarLint.
- **Code Review:** Duyệt Pull Request theo checklist trước khi merge để phát hiện vấn đề sớm và chia sẻ kiến thức trong team.
- **Automated Testing & CI/CD:** Chạy tự động Unit Test, Integration Test và quality gate trên pipeline mỗi khi push code.

#### Ví dụ minh họa Code Quality

```java
// [X] Code Quality thấp:
// - Dễ dính SQL Injection (Security)
// - Không đóng kết nối / không xử lý lỗi rõ ràng (Reliability)
// - Hardcode kết nối DB nên không thể viết Unit Test (Testability)
// - Tên biến tối nghĩa (Readability)
public User f(String n) {
    try {
        Connection c = DriverManager.getConnection("jdbc:mysql://localhost/app", "root", "123456");
        Statement st = c.createStatement();
        ResultSet rs = st.executeQuery("SELECT * FROM users WHERE username = '" + n + "'");
        if (rs.next()) {
            return new User(rs.getInt(1), rs.getString(2));
        }
    } catch (Exception e) {
    }
    return null;
}

// [V] Code Quality cao:
// - Dùng PreparedStatement chống SQL Injection (Security)
// - Dùng try-with-resources tự động đóng tài nguyên (Reliability / Performance)
// - Inject DataSource để dễ mock khi viết Unit Test (Testability)
// - Trả về Optional, tên hàm rõ nghĩa, có ngữ cảnh khi lỗi (Readability / Maintainability)
public class UserRepository {
    private static final String FIND_BY_USERNAME_SQL =
            "SELECT id, username FROM users WHERE username = ?";

    private final DataSource dataSource;

    public UserRepository(DataSource dataSource) {
        this.dataSource = dataSource;
    }

    public Optional<User> findByUsername(String username) {
        if (username == null || username.isBlank()) {
            throw new IllegalArgumentException("Username must not be blank");
        }

        try (Connection conn = dataSource.getConnection();
             PreparedStatement stmt = conn.prepareStatement(FIND_BY_USERNAME_SQL)) {

            stmt.setString(1, username);
            try (ResultSet rs = stmt.executeQuery()) {
                if (rs.next()) {
                    return Optional.of(new User(rs.getInt("id"), rs.getString("username")));
                }
                return Optional.empty();
            }
        } catch (SQLException e) {
            throw new DataAccessException("Failed to find user by username=" + username, e);
        }
    }
}
```
