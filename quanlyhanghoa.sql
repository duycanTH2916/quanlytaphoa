create database quanlybanhang

CREATE TABLE Dangky (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL
);

CREATE TABLE HangHoa (
    MaHangHoa INT PRIMARY KEY IDENTITY(1,1), -- Mã hàng hóa tự tăng
    TenHangHoa NVARCHAR(100) NOT NULL,       -- Tên hàng hóa
    DonViTinh NVARCHAR(50),                  -- Đơn vị tính (ví dụ: cái, hộp, kg...)
    SoLuong INT DEFAULT 0,                   -- Số lượng hiện có
    DonGiaNhap DECIMAL(18,2),                -- Giá nhập
    DonGiaBan DECIMAL(18,2),                 -- Giá bán
    MaNhaCungCap INT,                        -- Mã nhà cung cấp (liên kết với bảng Nhà cung cấp)
    NgayNhapHang DATE,                       -- Ngày nhập hàng
    GhiChu NVARCHAR(255)                     -- Ghi chú thêm nếu có
);
INSERT INTO HangHoa (TenHangHoa, DonViTinh, SoLuong, DonGiaNhap, DonGiaBan, MaNhaCungCap, NgayNhapHang, GhiChu)
VALUES
(N'Gạo ST25', N'Kg', 100, 18000, 22000, 1, '2025-05-01', N'Gạo ngon đạt giải quốc tế'),
(N'Mì tôm Hảo Hảo', N'Gói', 500, 3000, 4500, 2, '2025-05-01', NULL),
(N'Nước mắm Nam Ngư 500ml', N'Chai', 80, 12000, 18000, 3, '2025-05-02', NULL),
(N'Dầu ăn Tường An 1L', N'Chai', 60, 32000, 42000, 3, '2025-05-02', NULL),
(N'Trứng gà công nghiệp', N'Vỉ', 90, 22000, 29000, 2, '2025-05-03', NULL),
(N'Sữa tươi Vinamilk 1L', N'Hộp', 70, 23000, 29000, 1, '2025-05-03', NULL),
(N'Nước suối Lavie 500ml', N'Chai', 300, 4000, 6000, 2, '2025-05-03', NULL),
(N'Bánh Oreo', N'Gói', 150, 7000, 10000, 1, '2025-05-04', NULL),
(N'Cà phê G7 hòa tan', N'Hộp', 50, 28000, 36000, 3, '2025-05-04', NULL),
(N'Kem đánh răng P/S 180g', N'Tuýp', 100, 15000, 21000, 2, '2025-05-05', NULL),
(N'Nước rửa chén Sunlight 750ml', N'Chai', 80, 18000, 25000, 2, '2025-05-05', NULL),
(N'Giấy vệ sinh Bless You (10 cuộn)', N'Bịch', 60, 28000, 35000, 1, '2025-05-06', NULL),
(N'Nước giặt OMO 3.8kg', N'Chai', 40, 88000, 115000, 3, '2025-05-06', NULL),
(N'Xà bông Lifebuoy 90g', N'Bánh', 200, 5000, 8000, 1, '2025-05-07', NULL),
(N'Khăn giấy rút Pulppy', N'Hộp', 90, 10000, 15000, 2, '2025-05-07', NULL),
(N'Bột ngọt Ajinomoto 400g', N'Gói', 70, 14000, 19000, 2, '2025-05-08', NULL),
(N'Thịt heo xay (đóng gói)', N'Kg', 40, 85000, 110000, 3, '2025-05-08', NULL),
(N'Cá basa phi lê (đóng gói)', N'Kg', 30, 75000, 98000, 1, '2025-05-09', NULL),
(N'Rau muống (gói)', N'Gói', 100, 6000, 9000, 1, '2025-05-09', NULL),
(N'Cà chua (Kg)', N'Kg', 80, 12000, 16000, 1, '2025-05-10', NULL);

CREATE TABLE DonDatHang (
    MaDonDatHang INT PRIMARY KEY IDENTITY(1,1),   -- Mã đơn tự tăng
    TenKhachHang NVARCHAR(100) NOT NULL,          -- Tên khách hàng
    SoDienThoai NVARCHAR(20),                     -- SĐT khách hàng
    DiaChiGiaoHang NVARCHAR(255),                 -- Địa chỉ giao hàng
    
    MaHangHoa INT NOT NULL,                       -- Mã hàng hóa đặt
    TenHangHoa NVARCHAR(100),                     -- Tên hàng hóa (lưu để truy vết)
    SoLuongDat INT NOT NULL,                      -- Số lượng đặt
    DonGiaBan DECIMAL(18,2) NOT NULL,             -- Giá bán tại thời điểm đặt
    ThanhTien AS (SoLuongDat * DonGiaBan) PERSISTED, -- Tổng tiền (tính tự động)
    
    NgayDatHang DATE NOT NULL DEFAULT GETDATE(),  -- Ngày đặt hàng
    GhiChu NVARCHAR(255)                          -- Ghi chú nếu có
);
