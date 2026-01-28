 Phobia System 

Hệ thống quản lý “Hội những người sợ Deadline”

“Deadline đáng sợ hơn người yêu cũ, nhưng DPS sẽ giúp bạn sống sót.”

👨‍🎓 Thông tin sinh viên

Họ và tên: Đào Quang Việt Anh

MSSV: 1871020044

Môn học: Lập trình ứng dụng Backend

Hình thức: Bài kiểm tra thực hành

🎯 Mục tiêu hệ thống

Deadline Phobia System (DPS) được xây dựng nhằm:

Quản lý các đầu việc (Deadline) của nhóm

Phân công công việc hợp lý dựa trên mức độ hoảng loạn (PanicLevel) của thành viên

Tự động tìm “anh hùng gánh team” khi deadline quá căng

Tạo áp lực tâm lý vừa đủ để… không ai dám trễ hạn 😨

🏗️ Công nghệ sử dụng

Backend:

ASP.NET Core

Entity Framework Core (Code First)

Database: SQL Server

Frontend: Razor Pages / MVC / Web API + Client (tùy chọn)

Khác:

Dependency Injection

LINQ

Data Annotations / Fluent Validation

CSS Animation

🗄️ Thiết kế Cơ sở dữ liệu
📘 Bảng 044_Members – Thành viên
Cột	Kiểu dữ liệu	Mô tả
Id	int (PK)	Khóa chính
FullName	nvarchar(100)	Họ tên
Email	nvarchar(100)	Email
PanicLevel	int	Mức hoảng loạn (1–100)
Role	string	Leader / Member
📙 Bảng 044_Deadlines – Công việc
Cột	Kiểu dữ liệu	Mô tả
Id	int (PK)	Khóa chính
TaskName	nvarchar(200)	Tên công việc
Description	nvarchar(max)	Mô tả
DueDate	DateTime	Hạn chót
Complexity	int	Độ phức tạp (1–5)
📕 Bảng 044_Assignments – Phân công
Cột	Kiểu dữ liệu	Mô tả
Id	int (PK)	Khóa chính
MemberId	int (FK)	Thành viên
DeadlineId	int (FK)	Công việc
Status	int	0–3 (Chưa làm → Bỏ cuộc)
Comment	nvarchar	Lời trăng trối (Optional)
🧠 Kiến trúc & Nguyên tắc

Áp dụng MVC / Web API

Controller không làm logic

Mọi xử lý nghiệp vụ đều nằm trong Service

Controller chỉ gọi Service, không gọi DbContext trực tiếp

Sử dụng Dependency Injection cho Service & DbContext

📌 Mục tiêu: chống copy – hiểu bản chất

⚙️ Chức năng chính
1️⃣ Quản lý Deadline (CRUD)

Thêm / sửa / xóa / xem danh sách Deadline

Validate:

DueDate < DateTime.Now ❌
→ “Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!”

Complexity chỉ từ 1 đến 5

2️⃣ Triệu hồi “Hero gánh team”

Hàm nghiệp vụ:

SuggestHero(int deadlineId)


Logic:

Nếu Deadline có Complexity = 5 (Khóc thét)

Lấy các thành viên có PanicLevel < 30

Tìm người có ít task nhất

Tự động thêm vào bảng Assignments

📌 Sử dụng LINQ thuần, có thể dùng SelectMany, GroupBy, Count

3️⃣ Giao diện gây áp lực (UI)

Tại trang danh sách Deadline:

⏰ Còn < 24h → nền đỏ nhạt

❌ Quá hạn → Rung liên tục (CSS Animation)

⏳ Hiển thị thời gian còn lại (đếm ngược)

4️⃣ Báo cáo & Thống kê

🥇 Top 3 “Gánh team”
→ Hoàn thành nhiều task nhất

💣 Top 3 “Bom mìn”
→ Bỏ cuộc nhiều nhất

5️⃣ Cá nhân hóa (Bắt buộc)

Footer của tất cả các trang hiển thị:

Hệ thống DPS phát triển bởi Đào quang VIệt Anh - MSSV: 1871020044- Thời gian nộp 28/1/2026


🚀 Hướng dẫn chạy project
# Restore package
dotnet restore

# Tạo database
dotnet ef database update

# Chạy project
dotnet run

🧪 Ghi chú cho vấn đáp

Hiểu rõ:

Vì sao dùng Service

LINQ trong SuggestHero

Khác nhau giữa .Include() và .SelectMany()

Không copy mù, code phải giải thích được


Deadline Phobia System không chỉ là bài kiểm tra backend,
mà còn là một cuộc chiến sinh tồn trước Deadline 💀

“Không phải code dở, mà là deadline quá gắt.”
