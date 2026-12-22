### 1. Clean code

Cách nói một đoạn mã sao cho dễ đọc dễ làm và dễ bảo trì. Theo Robert C. Martin code sạch có cấu trúc rõ ràng, ít trùng lặp, xử lý lỗi mạch lạc và có thể đọc như văn xuôi.

Các Nguyên Tắc chung
 Consistency:
 Các 
 KISS:
 Không sử dụng design patternm, thuật toán phúc tạp không cần thiết
 DRY:
 Không viết lại các đoạn mã logic giống nhau.
 YAGNI: 
 Không viết trước code phòng hờ

Các Nguyên Tắc trong lập trình

1. Đặt tên có ý nghĩa (Meaningful Names)
 - tên đầy đủ có nghĩa:
 vd: (X) bl || (V) beerList
 - Tạo sự phân biệt rõ ràng
 vd: (X) string s1, string s2 || (V) string source, string target
 - Sử dụng tên theo nghiệp vụ, không dùng ngôn ngữ lập trình
 vd: (X) accountArray || (V) accounts
 - Thống nhất một cách dùng từ, không dùng các từ đồng nghĩa
 vd: (X) getData,  retriveDta || (V)
 - quy tác đặt tên: Class nên có danh từ, medthodneen có động từ.

2. Nguyên tắc viết hàm
 - mỗi hàm chỉ làm 1 việc duy nhất không quá 20 dòng. Tôi đa không quá 100, mỗi dòng ko cuqas 120 ký tự
 - Khi tascch hàm, cần tuân theo nguyên tắc SLA lệnh trong hàm phải có cùng mức trừu tượng
  
3. Nguyên tắc comment
 - Bô sung thông tin: với những dòng có logic phức tạp.
 - Bổ sung thông tin cho công việc. Để người đọc biết công việc tác giả sẽ làm gì
 - Không dùng comment nếu có thể

4. Nguyên tắc xử lý lỗi
 - Dùng exception  thay vì trả về mã lỗi.
 - Sử dụng Try-Catch-Finally ngay đầu hàm.
 - Thêm thông tin về ngữ cảnh cho exception
 - Không trả về null, không bỏ qua

5. Nguyên tắc viết unit test
 - Sử dụng logic đơn giản
 - Không để các testcase phụ thược vào nhau 
 - Diễn đạt theo ngôn ngữ của nghiệp vụ
### 2. Code Quality
