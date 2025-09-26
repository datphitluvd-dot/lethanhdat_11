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
