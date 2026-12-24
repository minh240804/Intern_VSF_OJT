### Singleton Pattern

**Singleton** là một mẫu thiết kế thuộc nhóm **Creational Pattern (Nhóm khởi tạo)**.

- **Mục đích cốt lõi:**
  1. Đảm bảo một class **chỉ có duy nhất một thể hiện (instance)** trong suốt vòng đời của ứng dụng.
  2. Cung cấp một **điểm truy cập toàn cục (global access point)** để lấy thể hiện duy nhất đó.

---

#### 1. Bài toán và Giải pháp

- **Vấn đề:** Trong một hệ thống, có những tài nguyên hoặc thành phần chỉ nên tồn tại một bản duy nhất để tránh lãng phí bộ nhớ hoặc xung đột dữ liệu, ví dụ: cấu hình hệ thống (`AppConfig`), trình ghi log (`Logger`), bộ quản lý kết nối DB (`ConnectionPool`), bộ nhớ đệm (`Cache`). Nếu cho phép khởi tạo tự do bằng `new`, mỗi nơi tạo một object khác nhau sẽ dẫn đến trạng thái không đồng nhất hoặc tốn tài nguyên.
- **Giải pháp:** Tự class đó kiểm soát việc khởi tạo của chính mình thay vì để bên ngoài tạo mới.

**Cấu trúc 3 thành phần cơ bản của Singleton:**
1. **`private` Constructor:** Ngăn không cho các class bên ngoài gọi `new` để tạo thêm instance mới.
2. **Biến `private static`:** Lưu trữ tham chiếu đến instance duy nhất của class.
3. **Phương thức `public static` (thường là `getInstance()`):** Trả về instance duy nhất đó; nếu chưa tồn tại thì khởi tạo rồi trả về.

```text
+---------------------------------------+
|              Singleton                |
+---------------------------------------+
| - instance: Singleton                 |
+---------------------------------------+
| - Singleton()                         |
| + getInstance(): Singleton            |
| + doSomething(): void                 |
+---------------------------------------+
```

---

#### 2. Các cách triển khai phổ biến

##### 2.1. Eager Initialization (Khởi tạo sớm)

Instance được tạo ngay khi class được nạp vào bộ nhớ (class loading), dù chương trình có dùng đến nó hay không.

- **Ưu điểm:** Đơn giản, tự động an toàn đa luồng (thread-safe).
- **Nhược điểm:** Tốn tài nguyên nếu instance khởi tạo nặng nhưng không bao giờ được gọi; khó xử lý ngoại lệ khi khởi tạo.

```java
public class EagerSingleton {
    private static final EagerSingleton INSTANCE = new EagerSingleton();

    private EagerSingleton() {}

    public static EagerSingleton getInstance() {
        return INSTANCE;
    }
}
```

---

##### 2.2. Lazy Initialization (Khởi tạo muộn — Không an toàn đa luồng)

Chỉ khởi tạo instance ở lần gọi `getInstance()` đầu tiên.

- **Dấu hiệu rủi ro:** Nếu hai thread cùng gọi `getInstance()` tại thời điểm `instance == null`, cả hai đều có thể tạo ra 2 instance khác nhau.

```java
// [X] Không an toàn trong môi trường đa luồng (Multi-threading)
public class LazySingleton {
    private static LazySingleton instance;

    private LazySingleton() {}

    public static LazySingleton getInstance() {
        if (instance == null) {
            instance = new LazySingleton();
        }
        return instance;
    }
}
```

---

##### 2.3. Thread-Safe Singleton (`synchronized` method)

Thêm từ khóa `synchronized` vào phương thức `getInstance()` để đảm bảo tại một thời điểm chỉ có 1 thread được truy cập.

- **Ưu điểm:** Đảm bảo an toàn đa luồng.
- **Nhược điểm:** Giảm hiệu năng vì **mỗi lần gọi** `getInstance()` đều phải khóa (lock), ngay cả khi `instance` đã được tạo xong từ trước.

```java
public class ThreadSafeSingleton {
    private static ThreadSafeSingleton instance;

    private ThreadSafeSingleton() {}

    public static synchronized ThreadSafeSingleton getInstance() {
        if (instance == null) {
            instance = new ThreadSafeSingleton();
        }
        return instance;
    }
}
```

---

##### 2.4. Double-Checked Locking (Khuyến dùng khi cần Lazy + Thread-Safe)

Chỉ khóa `synchronized` ở lần khởi tạo đầu tiên. Từ khóa `volatile` rất quan trọng để tránh lỗi đọc phải một object chưa khởi tạo hoàn chỉnh do tối ưu hóa lệnh (instruction reordering) của CPU/JVM.

```java
// [V] An toàn đa luồng và tối ưu hiệu năng
public class DoubleCheckedSingleton {
    private static volatile DoubleCheckedSingleton instance;

    private DoubleCheckedSingleton() {}

    public static DoubleCheckedSingleton getInstance() {
        if (instance == null) { // Kiểm tra lần 1 (không lock)
            synchronized (DoubleCheckedSingleton.class) {
                if (instance == null) { // Kiểm tra lần 2 (có lock)
                    instance = new DoubleCheckedSingleton();
                }
            }
        }
        return instance;
    }
}
```

---

##### 2.5. Bill Pugh Singleton (Static Inner Class)

Tận dụng cơ chế nạp class của ngôn ngữ: lớp tĩnh bên trong (`Holder`) chỉ được nạp vào bộ nhớ khi `getInstance()` được gọi lần đầu.

- **Ưu điểm:** Khởi tạo muộn (lazy), an toàn đa luồng, không cần `synchronized`, code rất gọn.

```java
// [V] Gọn, sạch, lazy và thread-safe
public class BillPughSingleton {
    private BillPughSingleton() {}

    private static class Holder {
        private static final BillPughSingleton INSTANCE = new BillPughSingleton();
    }

    public static BillPughSingleton getInstance() {
        return Holder.INSTANCE;
    }
}
```

---

##### 2.6. Enum Singleton (Trong Java)

Được Joshua Bloch (*Effective Java*) khuyến nghị vì ngắn gọn và tự động chống lại các cách phá vỡ Singleton như Reflection hay Serialization.

- **Nhược điểm:** Không hỗ trợ lazy initialization hoàn toàn và không thể kế thừa class khác.

```java
public enum AppConfig {
    INSTANCE;

    private String environment = "PRODUCTION";

    public String getEnvironment() {
        return environment;
    }
}
```

---

#### 3. Ưu điểm và Nhược điểm

| Ưu điểm | Nhược điểm |
| :--- | :--- |
| Đảm bảo chắc chắn chỉ có 1 instance duy nhất trong toàn bộ chương trình. | **Vi phạm SRP:** Class vừa xử lý nghiệp vụ của nó, vừa phải tự quản lý vòng đời khởi tạo. |
| Tiết kiệm tài nguyên cho các đối tượng nặng (DB pool, config, cache). | **Gây phụ thuộc ẩn (Tight Coupling):** Các class gọi trực tiếp `Singleton.getInstance()` bị gắn chặt vào implementation cụ thể, vi phạm DIP. |
| Có thể áp dụng Lazy Initialization để chỉ khởi tạo khi thực sự cần. | **Khó viết Unit Test:** Khó mock/stub khi test và trạng thái toàn cục (global state) có thể rò rỉ giữa các test case. |
| Cung cấp điểm truy cập toàn cục thuận tiện. | Dễ phát sinh lỗi tinh vi trong môi trường đa luồng nếu cài đặt không chuẩn. |

---

#### 4. Khi nào nên dùng và không nên dùng?

- **Nên dùng khi:**
  - Cần kiểm soát nghiêm ngặt tài nguyên dùng chung: **Logger**, **Configuration Manager**, **Cache**, **Thread Pool**, **Database Connection Pool**.
  - Các thành phần trong hệ thống cần truy cập chung một điểm điều phối duy nhất và trạng thái đó mang tính toàn cục thực sự.

- **Không nên dùng (Anti-pattern) khi:**
  - Dùng Singleton chỉ để làm "biến toàn cục" chia sẻ dữ liệu bừa bãi giữa các module.
  - Object mang trạng thái thay đổi theo từng request/người dùng (ví dụ: thông tin giỏ hàng, phiên đăng nhập của user) — dùng Singleton sẽ gây rò rỉ dữ liệu giữa các người dùng.

---

#### 5. Lưu ý thực tế trong dự án hiện đại (Singleton & Dependency Injection)

Trong các framework hiện đại (như **Spring Boot**, **ASP.NET Core**, **NestJS**...), thay vì tự viết tay `private constructor` và `getInstance()`, lập trình viên thường:
1. Viết class như một class bình thường, giao tiếp thông qua `interface`.
2. Đăng ký vòng đời của class đó ở phạm vi **Singleton Scope** trong **DI Container** (ví dụ: `@Service` / `@Component` trong Spring, `AddSingleton<IService, Service>()` trong .NET).

Cách này giữ được lợi ích "duy nhất một instance", đồng thời tránh được các nhược điểm lớn của Singleton truyền thống (dễ mock khi viết Unit Test, không vi phạm SRP và DIP).

---

#### Tóm tắt nhanh các cách triển khai

| Cách triển khai | Lazy Loading | Thread-Safe | Ghi chú sử dụng |
| :--- | :---: | :---: | :--- |
| **Eager Initialization** | Không | Có | Dùng khi object nhẹ và chắc chắn sẽ được sử dụng. |
| **Lazy cơ bản** | Có | Không | Chỉ dùng để minh họa lý thuyết hoặc môi trường đơn luồng. |
| **Synchronized Method** | Có | Có | Dễ hiểu nhưng chậm do lock ở mọi lần gọi. |
| **Double-Checked Locking** | Có | Có | Hiệu năng tốt, nhớ dùng `volatile`. |
| **Bill Pugh (Inner Class)** | Có | Có | Gọn, sạch, nên ưu tiên khi tự cài đặt thủ công. |
| **Enum Singleton** | Không | Có | An toàn nhất trước Reflection & Serialization (đặc thù Java). |
