Quản Lý Sinh Viên

Giới thiệu
Đây là phần mềm quản lý sinh viên được xây dựng bằng **VB.NET WinForms (.NET Framework 4.8)**.  
Phần mềm kết nối với **SQL Server** để thực hiện các chức năng cơ bản:

- Thêm sinh viên
- Sửa thông tin sinh viên
- Xóa sinh viên
- Hiển thị danh sách sinh viên

Yêu cầu hệ thống
- Visual Studio 2019 hoặc 2022
- SQL Server (Express hoặc Developer)

Cấu trúc project
```
QuanLySinhVienVB/
│
├── QuanLySinhVienVB.sln           # Solution file
├── QuanLySinhVienVB.vbproj        # Project file
├── Form1.vb                       # Code xử lý chính
├── Form1.Designer.vb              # Giao diện form
├── SinhVien.vb                    # Class SinhVien
├── CreateDB.sql                   # Script SQL tạo CSDL
└── My Project/                    # File cấu hình project
```

Hướng dẫn cài đặt và chạy

1. Tạo cơ sở dữ liệu
Mở SQL Server Management Studio (SSMS), chạy script sau (có sẵn trong file `CreateDB.sql`):

```sql
CREATE DATABASE QLSinhVien;
GO
USE QLSinhVien;
GO

CREATE TABLE SinhVien (
    MaSV NVARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100),
    Tuoi INT,
    Lop NVARCHAR(50),
    Diem FLOAT
);
```

2. Mở project
- Giải nén project.
- Mở file `QuanLySinhVienVB.sln` bằng Visual Studio.

3. Chạy ứng dụng
- Nhấn **Start (F5)** trong Visual Studio.
- Giao diện sẽ hiển thị gồm các ô nhập liệu và bảng DataGridView.

4. Các chức năng chính
- **Thêm**: nhập thông tin và bấm nút *Thêm*.
- **Sửa**: chọn sinh viên cần sửa (theo Mã SV), chỉnh thông tin rồi bấm *Sửa*.
- **Xóa**: nhập Mã SV và bấm *Xóa*.
- **Load**: tải lại dữ liệu từ database.
