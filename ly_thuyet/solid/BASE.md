### SOLID

- **S — Single Responsibility Principle (SRP):** Mỗi class/module chỉ có **một lý do duy nhất để thay đổi** (gắn với một actor/nhóm nghiệp vụ). Không trộn lẫn nhiều trách nhiệm độc lập trong cùng một class.
- **O — Open/Closed Principle (OCP):** Thiết kế **mở cho việc mở rộng** hành vi mới (thêm class/strategy/handler mới qua abstraction) và **đóng với việc sửa đổi** code cũ đã ổn định.
- **L — Liskov Substitution Principle (LSP):** Class con phải thay thế được class cha mà **không phá vỡ hợp đồng (contract)** hành vi: không ném ngoại lệ bất ngờ mà class cha không định nghĩa, không làm sai lệch ý nghĩa giá trị trả về.
- **I — Interface Segregation Principle (ISP):** Chia nhỏ interface theo đúng nhu cầu sử dụng; **không ép** class/client phải cài đặt hoặc phụ thuộc vào các phương thức nó không dùng.
- **D — Dependency Inversion Principle (DIP):** Cả module cấp cao và module cấp thấp **cùng phụ thuộc vào abstraction (interface/contract)**; không để logic nghiệp vụ phụ thuộc trực tiếp vào chi tiết cài đặt (DB driver, SDK bên thứ ba, HTTP client cụ thể).

---

#### 1. S — Single Responsibility Principle (SRP)

- **Dấu hiệu vi phạm:** Một class quá lớn ("God Class"), khi thay đổi giao diện báo cáo, đổi thư viện gửi mail hay đổi cấu trúc DB đều phải mở cùng một file ra sửa.

**Ví dụ:**
```java
// [X] Vi phạm SRP: OrderManager ôm đồm 3 trách nhiệm (tính tiền, lưu DB, gửi email)
// -> Đổi cách lưu DB hay đổi mẫu email đều phải sửa class này
public class OrderManager {
    public double calculateTotal(Order order) {
        return order.getItems().stream()
                .mapToDouble(item -> item.getPrice() * item.getQuantity())
                .sum();
    }

    public void saveToDatabase(Order order) {
        // Code JDBC / SQL lưu đơn hàng
    }

    public void sendConfirmationEmail(Order order) {
        // Code cấu hình SMTP và gửi email
    }
}

// [V] Tuân thủ SRP: Tách mỗi trách nhiệm vào một class riêng biệt
public class OrderCalculator {
    public double calculateTotal(Order order) {
        return order.getItems().stream()
                .mapToDouble(item -> item.getPrice() * item.getQuantity())
                .sum();
    }
}

public class OrderRepository {
    public void save(Order order) {
        // Chỉ lo việc lưu trữ dữ liệu
    }
}

public class OrderNotifier {
    public void sendConfirmationEmail(Order order) {
        // Chỉ lo việc gửi thông báo
    }
}
```

---

#### 2. O — Open/Closed Principle (OCP)

- **Dấu hiệu vi phạm:** Liên tục phải thêm nhánh `if-else` hoặc `switch-case` vào một hàm cũ mỗi khi có loại nghiệp vụ mới (loại thanh toán, loại giảm giá, định dạng xuất file...).

**Ví dụ:**
```java
// [X] Vi phạm OCP: Mỗi khi thêm hạng khách hàng mới phải sửa trực tiếp class này
public class DiscountCalculator {
    public double calculate(String customerType, double amount) {
        if ("VIP".equals(customerType)) {
            return amount * 0.2;
        } else if ("MEMBER".equals(customerType)) {
            return amount * 0.1;
        }
        return 0;
    }
}

// [V] Tuân thủ OCP: Mở rộng bằng cách tạo class mới implement interface, không sửa code cũ
public interface DiscountPolicy {
    double calculateDiscount(double amount);
}

public class VipDiscount implements DiscountPolicy {
    @Override
    public double calculateDiscount(double amount) {
        return amount * 0.2;
    }
}

public class MemberDiscount implements DiscountPolicy {
    @Override
    public double calculateDiscount(double amount) {
        return amount * 0.1;
    }
}

// Thêm chương trình giảm giá mới mà không chạm vào DiscountCalculator
public class SeasonalDiscount implements DiscountPolicy {
    @Override
    public double calculateDiscount(double amount) {
        return amount * 0.15;
    }
}

public class DiscountCalculator {
    public double calculate(DiscountPolicy policy, double amount) {
        return policy.calculateDiscount(amount);
    }
}
```

---

#### 3. L — Liskov Substitution Principle (LSP)

- **Dấu hiệu vi phạm:** Class con override phương thức của class cha rồi ném `UnsupportedOperationException`, để thân hàm rỗng, hoặc phải dùng `instanceof` kiểm tra kiểu class con trước khi gọi hàm.

**Ví dụ:**
```java
// [X] Vi phạm LSP: ReadOnlyDocument kế thừa Document nhưng không hỗ trợ save()
public class Document {
    public String read() { return "content"; }
    public void save(String content) { /* lưu file */ }
}

public class ReadOnlyDocument extends Document {
    @Override
    public void save(String content) {
        // Phá vỡ hợp đồng của class cha -> gây lỗi runtime khi thay thế
        throw new UnsupportedOperationException("Cannot save a read-only document");
    }
}

// Code dùng class cha bị crash khi truyền ReadOnlyDocument vào
public void saveAll(List<Document> docs) {
    for (Document doc : docs) {
        doc.save("new content"); // 💥 Ném ngoại lệ bất ngờ với ReadOnlyDocument
    }
}

// [V] Tuân thủ LSP: Tách hợp đồng theo đúng khả năng thực tế
public interface ReadableDocument {
    String read();
}

public interface WritableDocument extends ReadableDocument {
    void save(String content);
}

public class ReadOnlyDocument implements ReadableDocument {
    @Override
    public String read() { return "content"; }
}

public class EditableDocument implements WritableDocument {
    @Override
    public String read() { return "content"; }

    @Override
    public void save(String content) { /* lưu file */ }
}

// Chỉ nhận các tài liệu có thể ghi -> an toàn tuyệt đối
public void saveAll(List<WritableDocument> docs) {
    for (WritableDocument doc : docs) {
        doc.save("new content");
    }
}
```

---

#### 4. I — Interface Segregation Principle (ISP)

- **Dấu hiệu vi phạm:** Một interface "béo" (fat interface) chứa quá nhiều phương thức; các class implement phải viết nhiều hàm rỗng hoặc ném `UnsupportedOperationException`.

**Ví dụ:**
```java
// [X] Vi phạm ISP: Ép máy in thường phải cài đặt cả scan() và fax()
public interface MultiFunctionDevice {
    void print(Document doc);
    void scan(Document doc);
    void fax(Document doc);
}

public class SimplePrinter implements MultiFunctionDevice {
    @Override
    public void print(Document doc) { /* in tài liệu */ }

    @Override
    public void scan(Document doc) {
        throw new UnsupportedOperationException("Not supported");
    }

    @Override
    public void fax(Document doc) {
        throw new UnsupportedOperationException("Not supported");
    }
}

// [V] Tuân thủ ISP: Chia nhỏ interface theo từng nhóm chức năng
public interface Printable {
    void print(Document doc);
}

public interface Scannable {
    void scan(Document doc);
}

public interface Faxable {
    void fax(Document doc);
}

public class SimplePrinter implements Printable {
    @Override
    public void print(Document doc) { /* in tài liệu */ }
}

public class OfficeAllInOneMachine implements Printable, Scannable, Faxable {
    @Override
    public void print(Document doc) { /* in tài liệu */ }

    @Override
    public void scan(Document doc) { /* quét tài liệu */ }

    @Override
    public void fax(Document doc) { /* gửi fax */ }
}
```

---

#### 5. D — Dependency Inversion Principle (DIP)

- **Dấu hiệu vi phạm:** Class nghiệp vụ dùng từ khóa `new` để khởi tạo trực tiếp class hạ tầng cụ thể (MySQL, Gmail SMTP, VNPay SDK...). Rất khó đổi nhà cung cấp và gần như không thể mock khi viết Unit Test.

**Ví dụ:**
```java
// [X] Vi phạm DIP: OrderService phụ thuộc trực tiếp vào GmailSmtpSender cụ thể
public class GmailSmtpSender {
    public void sendEmail(String to, String message) {
        // Gửi mail qua Gmail SMTP
    }
}

public class OrderService {
    // Khởi tạo cứng -> muốn đổi sang SendGrid hoặc mock để test đều phải sửa OrderService
    private final GmailSmtpSender emailSender = new GmailSmtpSender();

    public void placeOrder(Order order) {
        // xử lý đặt hàng...
        emailSender.sendEmail(order.getCustomerEmail(), "Order confirmed!");
    }
}

// [V] Tuân thủ DIP: Cả module cấp cao và cấp thấp đều phụ thuộc vào interface EmailSender
public interface EmailSender {
    void send(String to, String message);
}

public class GmailSmtpSender implements EmailSender {
    @Override
    public void send(String to, String message) {
        // Gửi mail qua Gmail SMTP
    }
}

public class SendGridSender implements EmailSender {
    @Override
    public void send(String to, String message) {
        // Gửi mail qua SendGrid API
    }
}

public class OrderService {
    private final EmailSender emailSender;

    // Dependency Injection qua constructor
    public OrderService(EmailSender emailSender) {
        this.emailSender = emailSender;
    }

    public void placeOrder(Order order) {
        // xử lý đặt hàng...
        emailSender.send(order.getCustomerEmail(), "Order confirmed!");
    }
}
```

---

#### Tóm tắt nhanh khi áp dụng

| Nguyên tắc | Câu hỏi kiểm tra nhanh | Cách xử lý khi vi phạm |
| :--- | :--- | :--- |
| **SRP** | Class này có nhiều hơn 1 lý do để thay đổi không? | Tách thành các class nhỏ theo từng trách nhiệm độc lập. |
| **OCP** | Thêm tính năng mới có phải sửa chuỗi `if-else` cũ không? | Dùng interface / polymorphism / Strategy pattern để mở rộng. |
| **LSP** | Thay class cha bằng class con có làm hỏng chương trình không? | Thiết kế lại cây kế thừa hoặc tách interface theo đúng khả năng. |
| **ISP** | Class có bị ép implement method không dùng đến không? | Chia nhỏ interface theo từng nhu cầu của client. |
| **DIP** | Logic nghiệp vụ có đang gọi `new` trực tiếp vào thư viện/DB cụ thể không? | Đưa interface vào giữa và truyền dependency từ bên ngoài (DI). |
