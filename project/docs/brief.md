# AI-powered ELT & Data Trust Platform: Brief

Dự án cá nhân — Nền tảng hợp nhất dữ liệu đa nguồn (Database, Excel/CSV, PDF/Ảnh) theo kiến trúc Medallion (Bronze – Silver – Gold).

## Vấn đề

Doanh nghiệp đang vận hành trên hai thế giới dữ liệu bị đứt gãy: dữ liệu giao dịch nằm trong **Database/ERP**, còn thông tin đối chiếu quan trọng lại nằm rải rác trong hàng nghìn file **Excel lệch chuẩn** (ô gộp, nhiều tầng tiêu đề) và **tài liệu phi cấu trúc** (hợp đồng, hóa đơn, phiếu giao hàng dạng PDF/ảnh).

Khi muốn gộp các nguồn này thành dữ liệu sạch để làm báo cáo BI hoặc đưa vào AI, đội kỹ thuật rơi vào hai thái cực: viết code ETL tay thì chậm và dễ hỏng mỗi khi đối tác đổi mẫu; còn đẩy hết qua LLM thì chi phí token nổ tung và AI dễ tự tin điền sai số (`confident-wrong`), làm bẩn âm thầm cơ sở dữ liệu đích.

Các tình huống minh họa trong doanh nghiệp:

- **Đối tác đổi mẫu Excel:** Nhà cung cấp gửi bảng giá mới thêm 2 dòng ghi chú ở đầu và gộp ô đơn vị. Script ETL cũ chạy lỗi hoặc nạp thiếu dòng, kỹ sư mất nửa ngày sửa tay.
- **Cùng một thực thể nhưng nhiều tên gọi:** Trong DB là `NCC_042 - CTY TNHH Minh Anh`, trên bảng giá Excel là `Minh Anh Trading`, trên hóa đơn PDF là `Công ty TNHH TM DV Minh Anh`. Báo cáo chi tiêu bị tách làm nhiều dòng, không thể cộng dồn công nợ hay thương lượng chiết khấu.
- **AI tự tin làm sai số:** Một pipeline dùng LLM đọc 5.000 hóa đơn rồi ghi thẳng vào DB đích; 2% bị đọc lệch một chữ số ở tổng tiền nhưng không có cơ chế cách ly, khiến báo cáo cuối tháng lệch hàng trăm triệu và kế toán phải rà lại từ đầu.
- **Không lần ra nguồn gốc:** Lãnh đạo hỏi con số chênh lệch trên dashboard lấy từ đâu, đội dữ liệu mất cả buổi mở từng file Excel và PDF để đối chiếu vì không có truy vết đến từng ô dữ liệu (cell-level lineage).

*(Đây là kịch bản minh họa, sẽ được kiểm chứng lại qua phỏng vấn người dùng thực tế.)*

## Người dùng

Doanh nghiệp quy mô vừa và lớn (Mid-market / SME tăng trưởng) có dữ liệu phân mảnh giữa DB nội bộ và file Excel/PDF từ đối tác, muốn chuẩn hóa dữ liệu cho BI/AI nhưng không đủ nguồn lực nuôi đội Data lớn hay mua trọn bộ nền tảng Enterprise nước ngoài.

MVP tập trung trước vào miền dữ liệu **Mua sắm & Đối soát Nhà cung cấp (Procurement & Vendor Spend)** để chứng minh trọn vẹn luồng xử lý hỗn tạp (DB + Excel + PDF), sau đó mở rộng sang các miền khác bằng cách thay đổi Data Contract.

- **Data Engineer:** Kết nối nguồn (DB, CSV/Excel, PDF), duyệt code biến đổi do AI sinh ra (`AI-to-Code`), cấu hình Data Contract và theo dõi pipeline Bronze → Silver → Gold.
- **Chuyên viên nghiệp vụ / Data Steward (Kế toán, Mua sắm):** Chỉ xử lý hàng đợi **Quarantine** (duyệt/sửa các bản ghi dưới ngưỡng tin cậy, bản ghi lệch số học hoặc cặp thực thể nghi trùng) thay vì rà 100% file.
- **Quản lý / Người khai thác (CFO, BI Analyst, AI Team):** Khai thác trực tiếp bảng dữ liệu tầng **Gold** cho dashboard BI hoặc làm nguồn tri thức chuẩn cho AI, bấm vào bất kỳ chỉ số nào cũng truy ngược được về file/dòng gốc ở tầng Bronze.

## Dữ liệu mức GOLD cho MVP

Để tầng Gold thực sự tạo ra **dữ liệu có giá trị lớn hơn** (không chỉ là `GROUP BY` cơ bản) và chứng minh được ROI đo bằng tiền ngay ở bản MVP, hệ thống xuất ra **1 cặp Data Product tầng Gold cho miền Mua sắm – Nhà cung cấp**:

1. **`gold_vendor_360` (Hồ sơ Nhà cung cấp 360° – Golden Record):**
   - Hợp nhất bản ghi nhà cung cấp từ DB + Excel bảng giá + Hóa đơn/Hợp đồng PDF qua **Entity Resolution** thành 1 mã định danh duy nhất (`vendor_golden_id`).
   - Gắn kèm điều khoản giá/chiết khấu hiệu lực, tổng chi tiêu lũy kế, tỷ lệ hóa đơn sai lệch và lịch sử giao hàng.
2. **`gold_spend_reconciliation` (Sổ cái Đối soát 3 chiều & Cảnh báo Lệch giá):**
   - Khớp tự động *Đơn đặt hàng (DB) ↔ Bảng giá chuẩn (Excel) ↔ Hóa đơn/Phiếu giao (PDF)* bằng code xác định (`Decimal`, tuyệt đối không để LLM cộng trừ).
   - Tự động gắn cờ: **đội giá vượt hợp đồng/bảng giá**, **trùng hóa đơn**, **sai số học thuế/tổng tiền**, kèm cột `source_lineage` trỏ ngược chính xác về bảng/file/trang gốc.

**Lý do chọn cặp dữ liệu Gold này cho MVP:**

- Chứng minh đủ cả 4 năng lực lõi (`AI-to-Code` cho Excel/CSV, `Entity Resolution` cho tên NCC đa nguồn, `Quarantine HITL` cho ca lệch số/mờ, `Lineage` cho kiểm toán).
- Tạo ra giá trị không một nguồn đơn lẻ nào có được (phát hiện tiền thất thoát do đội giá/trùng hóa đơn) và sẵn sàng cấp dữ liệu sạch cho cả Power BI/Metabase lẫn AI hỏi-đáp tài chính.

## Tính năng chính của MVP

Phạm vi được tinh gọn cho giai đoạn khởi tạo cá nhân (solo builder), tập trung dồn lực vào lõi xử lý dữ liệu và kiểm chứng định lượng:

- **Giao diện gọn nhẹ 2 chế độ:** `Engineer View` (nạp nguồn, duyệt code AI sinh ra, theo dõi pipeline) và `Steward View` (duyệt hàng đợi Quarantine, xem Lineage và bảng Gold).
- **3 nguồn đầu vào đại diện (Tầng Bronze bất biến):** 1 bảng **Database** (đơn đặt hàng `PO`), 1 loại **Excel** (bảng giá NCC nhiều bố cục) và 1 loại **PDF** (hóa đơn GTGT); lưu nguyên bản kèm `content_hash` và phiên bản, hỗ trợ chạy lại (replay) khi đổi luật mà không mất dữ liệu gốc.
- **AI-to-Code Compiler (Tầng Silver):** AI chỉ đọc mẫu (sample) của nguồn bảng mới (Excel/CSV/DB) để sinh ra code biến đổi xác định (SQL/Python) + unit test; người dùng duyệt diff → chạy toàn bộ tập dữ liệu bằng code với chi phí LLM gần như 0đ.
- **Định tuyến chi phí cho tài liệu phi cấu trúc:** PDF có text layer chạy đường parser rẻ, chỉ trang scan/ảnh mới gọi OCR/VLM; AI chỉ chỉ ra vị trí giá trị, code sao chép từ văn bản gốc và kiểm tra số học xác định.
- **Entity Resolution đa nguồn:** Tự động gộp các bản ghi nhà cung cấp/hàng hóa trùng lặp giữa DB, Excel và PDF (blocking + fuzzy/embedding matching) kèm điểm tin cậy.
- **Quarantine HITL (Zero-Trust Write):** Bản ghi vi phạm Data Contract, lệch số học hoặc dưới ngưỡng tin cậy bị đẩy sang bảng `quarantine` chờ người duyệt/sửa — tuyệt đối không ghi bẩn vào bảng Silver/Gold.
- **Data Lineage & Xuất tầng Gold:** Bấm vào bất kỳ ô dữ liệu nào ở bảng Gold đều truy ngược được về file/dòng/trang gốc ở Bronze; xuất bảng Gold ra DB đích (PostgreSQL/DuckDB) sẵn sàng cho BI & AI.

## Khác gì so với công cụ đang có

Các công cụ hiện nay giải tốt từng khúc riêng lẻ (đồng bộ DB, đọc PDF, hoặc quản trị Master Data) nhưng bị đứt gãy khi doanh nghiệp cần nối **DB + Excel bẩn + PDF** vào một quy trình Medallion gọn nhẹ, kiểm soát được chi phí và chống AI làm bẩn DB đích.

| Công cụ | Làm tốt | Khoảng trống hệ thống lấp |
|---|---|---|
| **Airbyte / Fivetran** | Đồng bộ dữ liệu từ DB/API có cấu trúc rất ổn định | Không xử lý được Excel lệch chuẩn và tài liệu phi cấu trúc (PDF/ảnh), không có Entity Resolution hay Quarantine HITL |
| **dbt** | Biến đổi dữ liệu SQL theo tầng Silver/Gold, có lineage và test | Kỹ sư phải tự viết tay toàn bộ SQL khi nguồn đổi mẫu; không đọc được file phi cấu trúc |
| **Unstructured / LlamaParse / Docling** | Trích xuất PDF/ảnh sang JSON/Markdown tốt | Dừng ở mức đọc file lẻ; không có kiến trúc Medallion, không khớp thực thể với DB hiện có, không biên dịch ra code cho dữ liệu bảng |
| **Databricks / Microsoft Fabric** | Lakehouse Medallion hoàn chỉnh ở quy mô Big Data | Quá đắt và nặng vận hành cho Mid-market/SME; thiếu sẵn luồng AI-to-Code cho Excel bẩn và màn hình Quarantine thân thiện cho nhân viên nghiệp vụ |
| **Splink / Great Expectations** | Khớp thực thể và kiểm tra quy tắc chất lượng mạnh | Là thư viện rời cho kỹ sư tự cấu hình phức tạp; thiếu lớp AI thích ứng nguồn mới và giao diện duyệt nghiệp vụ |

Hệ thống nối các mảnh ghép trên bằng kiến trúc **Medallion gọn nhẹ** với 3 điểm khác biệt: **AI-to-Code** (chỉ tốn token ở bước đọc mẫu, chạy thật bằng code), **Zero-Trust Quarantine** (chặn tuyệt đối dữ liệu sai ghi vào DB đích) và **Entity Resolution + Cell Lineage** xuyên cả dữ liệu cấu trúc lẫn phi cấu trúc.

## Key result

| Key result | Mục tiêu | Cách đo |
|---|---|---|
| **Độ chính xác AI-to-Code & Chống sai âm thầm** | 100% phép tính số học đúng; tỷ lệ `confident-wrong` lọt vào Gold < 1% | Tập golden set 100 file hỗn hợp (Excel lệch bố cục + PDF hóa đơn có cài lỗi số học) + tập held-out riêng |
| **Chất lượng Entity Resolution** | Precision ≥ 92%, Recall ≥ 88% khi gộp thực thể xuyên DB–Excel–PDF | Đối chiếu trên 500 bản ghi đa nguồn có gán nhãn trùng lặp thực tế |
| **Tối ưu chi phí & Tốc độ (AI-to-Code vs gọi LLM từng dòng)** | Giảm ≥ 85% chi phí token trên dữ liệu bảng; xử lý 10.000 dòng + 100 PDF trong ≤ 5 phút | Log thời gian chạy, tổng token và chi phí thực (US$/10.000 dòng & US$/trang) |
| **Khả năng truy vết & Tái lập (Lineage & Replay)** | 100% dòng ở tầng Gold truy ngược được về `source_id` + vị trí gốc ở Bronze; replay không sinh bản ghi trùng | Bộ kiểm thử tự động (idempotency test & lineage coverage check) |

*(Đây là mục tiêu thiết kế cho MVP, sẽ được cập nhật bằng số đo thực nghiệm sau giai đoạn kiểm thử.)*
