create database QLNhaSach
go
use QLNhaSach
go

CREATE TABLE Quyen (
    MaQuyen CHAR(20) PRIMARY KEY,
    TenQuyen NVARCHAR(30) NOT NULL
)

CREATE TABLE TheLoai (
    MaTheLoai CHAR(20) PRIMARY KEY,
    TenTheLoai NVARCHAR(50) NOT NULL
)

CREATE TABLE TacGia (
    MaTacGia CHAR(20) PRIMARY KEY,
    TenTacGia NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(200) DEFAULT N'Chưa xác định'
)

CREATE TABLE NhaXuatBan ( 
    MaNXB CHAR(20) PRIMARY KEY,
    TenNXB NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SDT VARCHAR(15) CHECK (SDT NOT LIKE '%[^0-9]%'),
    Email NVARCHAR(100)
)

CREATE TABLE TaiKhoan (
    MaTK CHAR(20) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(64) NOT NULL,
    MaQuyen CHAR(20) NOT NULL FOREIGN KEY REFERENCES Quyen(MaQuyen)
)

CREATE TABLE NhanVien (
    MaNV CHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50),
    MaTK CHAR(20) NOT NULL FOREIGN KEY REFERENCES TaiKhoan(MaTK),
	MaQuyen CHAR(20) NOT NULL FOREIGN KEY REFERENCES Quyen(MaQuyen)
)

CREATE TABLE Sach (
	MaSach CHAR(20) PRIMARY KEY,
    TenSach NVARCHAR(100) NOT NULL,
    MaTacGia CHAR(20) NOT NULL,
    NamXB INT CHECK (NamXB BETWEEN 1900 AND YEAR(GETDATE())),
    GiaNhap DECIMAL(10,2) CHECK (GiaNhap >= 0),
    GiaBan DECIMAL(10,2) CHECK (GiaBan >= 0),
    SoLuongTon INT DEFAULT 0 CHECK (SoLuongTon >= 0),
    MaTheLoai CHAR(20) NOT NULL,
    MaNXB CHAR(20) NOT NULL,
    MoTa NVARCHAR(MAX),
    AnhBia NVARCHAR(200),
    NgayCapNhat DATE DEFAULT GETDATE(),
    FOREIGN KEY (MaTheLoai) REFERENCES TheLoai(MaTheLoai),
    FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB),
    FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    CONSTRAINT CK_GiaSach CHECK (GiaBan >= GiaNhap)
)

CREATE TABLE HoaDon (
    MaHD CHAR(20) PRIMARY KEY,
    MaNV CHAR(20),
    MaKH CHAR(20),
    NgayLap DATE DEFAULT GETDATE(),
    TongTien DECIMAL(12,2) CHECK (TongTien >= 0),
    TrangThai NVARCHAR(50) DEFAULT N'Hoàn tất'
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
)
ALTER TABLE HoaDon
ADD CONSTRAINT FK_HoaDon_KhachHang
FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH);

CREATE TABLE ChiTietHoaDon (
    MaHD CHAR(20),
    MaSach CHAR(20),
    SoLuong INT CHECK (SoLuong > 0),
    DonGia DECIMAL(10,2) CHECK (DonGia >= 0),
    PRIMARY KEY (MaHD, MaSach),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
)

CREATE TABLE PhieuNhap (
    MaPN CHAR(20) PRIMARY KEY,
    MaNV CHAR(20) NOT NULL,
    NgayNhap DATE DEFAULT GETDATE(),
    TongTien DECIMAL(12,2) CHECK (TongTien >= 0),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
)

CREATE TABLE ChiTietPhieuNhap (
    MaPN CHAR(20),
    MaSach CHAR(20),
    SoLuong INT CHECK (SoLuong > 0),
    DonGia DECIMAL(10,2) CHECK (DonGia >= 0),
    PRIMARY KEY (MaPN, MaSach),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
)
CREATE TABLE PhieuMuon (
    MaPM CHAR(20) PRIMARY KEY,
    MaNV CHAR(20) NOT NULL,
    MaKh CHAR(20) NULL,
    NgayMuon DATE DEFAULT GETDATE(),
    NgayHenTra DATE,
    TrangThai NVARCHAR(50) DEFAULT N'Đang mượn'
        CHECK (TrangThai IN (N'Đang mượn', N'Đã trả', N'Quá hạn')),
    GhiChu NVARCHAR(200),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
CREATE TABLE ChiTietPhieuMuon (
    MaPM CHAR(20),
    MaSach CHAR(20),
    SoLuong INT CHECK (SoLuong > 0),
    NgayTra DATE NULL,
    PRIMARY KEY (MaPM, MaSach),
    FOREIGN KEY (MaPM) REFERENCES PhieuMuon(MaPM) ON DELETE CASCADE,
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);


CREATE TABLE KhachHang (
    MaKH CHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) CHECK (SDT NOT LIKE '%[^0-9]%'),
    DiaChi NVARCHAR(200),
    Email varchar(30)
);


-----------------------------------VALUES
INSERT INTO Quyen (MaQuyen, TenQuyen)
VALUES
('Q1', N'Quản trị viên'),
('Q2', N'Nhân viên');
INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, MaQuyen)
VALUES
('TK01', N'admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '123'), 2), 'Q1'),
('TK02', N'nhanvien1', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '123'), 2), 'Q2'),
('TK03', N'nhanvien2', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '123'), 2), 'Q2');

INSERT INTO NhanVien (MaNV, HoTen, ChucVu, MaTK, MaQuyen)
VALUES
('NV1', N'Nguyễn Văn A', N'Quản lý','TK01','Q2'),
('NV2', N'Lê Thị B', N'Nhân viên','TK02','Q2');

INSERT INTO KhachHang 
VALUES
('KH01',N'Nguyễn Phạm Minh Quân','0347222146','TPHCM','quan@gmail.com'),
('KH02',N'Nguyễn Gia Huy','0903103175','TPHCM','huy@gmail.com')




INSERT INTO TheLoai VALUES
('TL001', N'Truyện tranh'),
('TL002', N'Tiểu thuyết'),
('TL003', N'Sách giáo khoa'),
('TL004', N'Sách tham khảo'),
('TL005', N'Sách thiếu nhi'),
('TL006', N'Sách kỹ năng sống'),
('TL007', N'Sách tâm lý học'),
('TL008', N'Sách kinh tế'),
('TL009', N'Sách khởi nghiệp'),
('TL010', N'Sách quản trị kinh doanh'),
('TL011', N'Sách tài chính – đầu tư'),
('TL012', N'Sách marketing'),
('TL013', N'Sách công nghệ thông tin'),
('TL014', N'Sách thiết kế – đồ họa'),
('TL015', N'Sách lập trình'),
('TL016', N'Sách ngoại ngữ'),
('TL017', N'Sách luyện thi'),
('TL018', N'Sách Phật giáo'),
('TL019', N'Sách tôn giáo – tâm linh'),
('TL020', N'Sách y học – sức khỏe'),
('TL021', N'Sách ẩm thực'),
('TL022', N'Sách du lịch'),
('TL023', N'Sách nghệ thuật'),
('TL024', N'Sách văn hóa – xã hội'),
('TL025', N'Sách lịch sử'),
('TL026', N'Sách chính trị'),
('TL027', N'Sách khoa học – kỹ thuật'),
('TL028', N'Sách môi trường'),
('TL029', N'Sách pháp luật'),
('TL030', N'Sách hướng nghiệp – giáo dục')


INSERT INTO TacGia VALUES
('TG001', N'Tenzin Gyatso - Đức Đạt Lai Lạt Ma 14', N'Tenzin Gyatso, Đức Đạt Lai Lạt Ma thứ 14, là vị lãnh đạo tinh thần của người dân Tây Tạng và nhiều đạo tràng Phật giáo trên thế giới.'),
('TG002', N'Trịnh Xuân Thuận', N'Nhà vật lý thiên văn, triết gia và tác giả nổi tiếng người Việt.'),
('TG003', N'Matthieu Ricard', N'Nhà sư Phật giáo Tây Tạng, dịch giả và nhà văn người Pháp.'),
('TG004', N'Kyabje Khamtrul Rinpoche', N'Lạt ma cao cấp trong truyền thống Drukpa Kagyu của Phật giáo Tây Tạng.'),
('TG005', N'Đức Pháp Vương Gyalwang Drukpa XII', N'Lãnh đạo tinh thần của dòng Drukpa (Rồng Đỏ) thuộc Phật giáo Kim Cang thừa.'),
('TG006', N'Nguyên Phong', N'Dịch giả, tác giả nổi tiếng với các tác phẩm về tâm linh và phát triển bản thân.'),
('TG007', N'Lama Zopa Rinpoche', N'Nhà sư Phật giáo Tây Tạng, sáng lập tổ chức FPMT.'),
('TG008', N'Lama Anagarika Govinda', N'Học giả và hành giả nổi tiếng về Phật giáo Himalaya.'),
('TG009', N'Ni sư Thích Nữ Trí Hải', N'Dịch giả, học giả, và ni sư Việt Nam, Phó Viện trưởng Viện Nghiên cứu Phật học Việt Nam.'),
('TG010', N'Ngọc Bích', N'Tác giả, dịch giả các tác phẩm Phật học.'),
('TG011', N'Quỳnh Nga', N'Dịch giả, biên tập viên xuất bản.'),
('TG012', N'Edward Peppitt', N'Tác giả và huấn luyện viên kỹ năng sống người Anh.'),
('TG013', N'Nhân Văn', N'Bút danh của nhóm tác giả Việt Nam.'),
('TG014', N'Blair T. Spalding', N'Tác giả của bộ sách “Life and Teaching of the Masters of the Far East”.'),
('TG015', N'FPT Polytechnic', N'Đơn vị xuất bản hoặc biên soạn tài liệu học tập.'),
('TG016', N'Upasika Kee Nanayon', N'Nữ cư sĩ nổi tiếng của Phật giáo Thái Lan.'),
('TG017', N'Inamori Kazuo', N'Nhà sáng lập Kyocera, tác giả và triết gia kinh doanh người Nhật.'),
('TG018', N'Robin Lewis', N'Nhà phân tích và tác giả chuyên về xu hướng tiêu dùng.'),
('TG019', N'Michael Dart', N'Nhà nghiên cứu thị trường và tác giả người Mỹ.'),
('TG020', N'Mary T. Browne', N'Tác giả người Mỹ viết về tâm linh và cuộc sống sau khi chết.'),
('TG021', N'Minh Đức', N'Tác giả Việt Nam chuyên viết về văn hóa và đạo Phật.'),
('TG022', N'John C. Maxwell', N'Tác giả nổi tiếng thế giới về lãnh đạo và phát triển bản thân.'),
('TG023', N'Dr. Lin Lougheed', N'Tác giả chuyên viết giáo trình TOEIC, TOEFL.'),
('TG024', N'Đỗ Thái Hòa', N'Chuyên gia quản trị, tác giả Việt Nam về triết lý sống.'),
('TG025', N'Barbara Bazaldua', N'Biên kịch và tác giả người Mỹ.'),
('TG026', N'Th.S Nguyễn Nam Thuận', N'Tác giả, giảng viên tại Việt Nam.'),
('TG027', N'Lê Thuận', N'Tác giả, biên dịch viên.'),
('TG028', N'Trần Tuấn Mẫn', N'Dịch giả và tác giả Việt Nam.'),
('TG029', N'Dr. Prashant Kakode', N'Bác sĩ và giảng viên quốc tế về thiền định Raja Yoga.'),
('TG030', N'John Blofeld', N'Học giả và dịch giả kinh điển Phật giáo.'),
('TG031', N'Nguyễn Bá Tiến', N'Tác giả Việt Nam, chuyên về kỹ năng và giáo dục.'),
('TG032', N'Vô Úy', N'Tác giả viết về Phật pháp ứng dụng.'),
('TG033', N'Quang Hiển', N'Tác giả, dịch giả Phật học.'),
('TG034', N'Tường Thụy', N'Tác giả, dịch giả Việt Nam.'),
('TG035', N'Huyền Cơ', N'Tác giả, nhà nghiên cứu Phật học.'),
('TG036', N'Phương Thảo', N'Tác giả, giảng viên, người viết về triết lý và tâm linh Phật giáo.'),
('TG037', N'Tony Buzan', N'Nhà phát minh sơ đồ tư duy (Mind Map) và tác giả nổi tiếng thế giới về phát triển trí tuệ.'),
('TG038', N'Dale Carnegie', N'Tác giả của “Đắc Nhân Tâm”, chuyên gia đào tạo kỹ năng giao tiếp và lãnh đạo.'),
('TG039', N'Stephen P. Robbins & Timothy A. Judge', N'Tác giả giáo trình kinh điển về hành vi tổ chức và quản trị nguồn nhân lực.'),
('TG040', N'Vương Chí Cương', N'Giảng viên, tác giả các tài liệu nghiên cứu về kinh tế và quản lý.'),
('TG041', N'James Chen & Lê Đạt Chí', N'Chuyên gia tài chính, tác giả nhiều công trình nghiên cứu kinh tế – đầu tư.'),
('TG042', N'Th.S Nguyễn Công Minh', N'Thạc sĩ, giảng viên, tác giả trong lĩnh vực quản trị và kinh doanh.'),
('TG043', N'TS. Phạm Thế Quế', N'Tiến sĩ, giảng viên đại học, tác giả trong lĩnh vực tài chính và quản trị.'),
('TG044', N'Phạm Quang Hiển', N'Tác giả và giảng viên trong lĩnh vực quản lý và phát triển cá nhân.'),
('TG045', N'Phạm Hữu Khang', N'Nhà nghiên cứu, giảng viên, tác giả tài liệu đào tạo đại học.'),
('TG046', N'Laurence J. Brahm', N'Nhà kinh tế, nhà làm phim và tác giả về triết học Phật giáo và kinh doanh bền vững.'),
('TG047', N'Nguyễn Tường Bách', N'Dịch giả, nhà nghiên cứu văn hóa và triết học phương Đông.'),
('TG048', N'Thích Nguyên Tạng', N'Tăng sĩ Phật giáo Việt Nam, trụ trì Tu viện Quảng Đức tại Úc, dịch giả và giảng sư.'),
('TG049', N'Thanh Tâm', N'Tác giả, biên tập viên và dịch giả sách Phật học.'),
('TG050', N'Trần Hà', N'Tác giả và biên dịch viên các tác phẩm triết học và tâm linh.'),
('TG051', N'Phan Lê Nhật Hý', N'Tác giả, giảng viên, người biên soạn tài liệu kỹ năng sống.'),
('TG052', N'Quang Huy', N'Tác giả trẻ Việt Nam, chuyên viết về Phật học và phát triển bản thân.'),
('TG053', N'Geshe Kelsang Gyatso', N'Đại sư Phật giáo Tây Tạng, sáng lập truyền thống New Kadampa, tác giả nhiều sách thiền.'),
('TG054', N'Nguyễn Minh Tiến', N'Dịch giả và biên tập viên nổi tiếng trong lĩnh vực Phật học Việt Nam.'),
('TG055', N'Ngọc Cầm', N'Tác giả, biên dịch viên các tác phẩm về triết học và đời sống tâm linh.');



INSERT INTO NhaXuatBan VALUES
('NXB01', N'Nhà xuất bản Trẻ', N'124 Nguyễn Văn Cừ Q.1 Tp.HCM', N'1900156045', N'lienhe@nxbtre.com'),
('NXB02', N'NXB Thống kê', N'Biên Hòa-Đồng Nai', N'1900151112', N'contact@nxbthongke.com'),
('NXB03', N'Kim Đồng', N'Tp.HCM', N'1900157090', N'info@kimdong.com'),
('NXB04', N'Đại học Quốc gia', N'Tp.HCM', N'0908419981', N'contact@dhqg.com'),
('NXB05', N'Văn hóa nghệ thuật', N'Đà Nẵng', N'0903118833', N'vhnt@danang.com'),
('NXB06', N'Văn hóa', N'Bình Dương', N'0913336677', N'vanhoa@binhduong.com'),
('NXB07', N'NXB Lao động - Xã hội', N'Tp.HCM', N'0989888888', N'laodongxh@nxb.com'),
('NXB08', N'Khoa Học & Kỹ Thuật', N'Hà Nội', N'0903118824', N'khkt@hanoi.com'),
('NXB09', N'Thanh Niên', N'Tp.HCM', N'0903118811', N'thanhnien@nxb.com'),
('NXB10', N'NXB Tài Chính', N'Huế', N'0903118833', N'taichinh@hue.com'),
('NXB11', N'NXB Phụ Nữ', N'Tp.HCM', N'0989888885', N'phunu@nxb.com'),
('NXB12', N'NXB Hồng Đức', N'Tp.HCM', N'0989888885', N'hongduc@nxb.com'),
('NXB13', N'NXB Phương Đông', N'Tp.HCM', N'0989888889', N'phuongdong@nxb.com'),
('NXB14', N'NXB Thời Đại', N'Tp.HCM', N'0903118865', N'thoidai@nxb.com'),
('NXB15', N'NXB Tổng hợp TP.HCM', N'Tp.HCM', N'0903118878', N'tonghop@tphcm.com');


INSERT INTO Sach VALUES
('S001', N'Sketchup & Vray Trong Thiết Kế Kiến Trúc', 'TG001', 2020, 85000, 100000, 100, 'TL001', 'NXB01', N'Nội dung sách bao gồm 2 phần - 17 bài tập, hướng dẫn chi tiết từ cơ bản đến nâng cao.', N'000001.jpg', '2020-02-15'),
('S002', N'3DS Max - Thủ Thuật Render Phối Cảnh Nội Ngoại Thất', 'TG002', 2021, 75000, 95000, 80, 'TL002', 'NXB02', N'Cuốn sách giới thiệu kỹ năng V-Ray nâng cao giúp học viên phối cảnh thực tế.', N'000002.jpg', '2021-04-10'),
('S003', N'Tự Học InDesign CS3', 'TG003', 2019, 55000, 65000, 60, 'TL001', 'NXB03', N'Hướng dẫn chi tiết phần mềm InDesign CS3 phục vụ dàn trang chuyên nghiệp.', N'000003.jpg', '2019-05-18'),
('S004', N'Tự Học Illustrator CS3', 'TG004', 2019, 55000, 65000, 70, 'TL001', 'NXB03', N'Sách dạy Illustrator từ cơ bản đến nâng cao, thực hành qua ví dụ thực tế.', N'000004.jpg', '2019-07-09'),
('S005', N'Tự Học Photoshop CS3', 'TG005', 2020, 60000, 70000, 50, 'TL001', 'NXB03', N'Tài liệu hướng dẫn học Photoshop CS3 toàn tập, có minh họa dễ hiểu.', N'000005.jpg', '2020-03-22'),
('S006', N'Tự Học Autocad 2007', 'TG006', 2018, 50000, 60000, 40, 'TL002', 'NXB04', N'Hướng dẫn vẽ kỹ thuật với AutoCAD 2007, gồm bài tập ứng dụng.', N'000006.jpg', '2018-11-12'),
('S007', N'Tự Học Autocad 2010', 'TG006', 2019, 52000, 65000, 50, 'TL002', 'NXB04', N'Phiên bản nâng cấp Autocad 2010, tập trung vào công cụ 2D và 3D.', N'000007.jpg', '2019-10-05'),
('S008', N'Tự Học Autocad 3D', 'TG007', 2019, 65000, 78000, 30, 'TL002', 'NXB04', N'Học Autocad 3D thông qua mô hình trực quan và ví dụ thực tế.', N'000008.jpg', '2019-12-20'),
('S009', N'Thực Hành CorelDRAW X3', 'TG008', 2018, 45000, 60000, 60, 'TL001', 'NXB05', N'Hướng dẫn sử dụng CorelDRAW X3 để thiết kế đồ họa, logo, poster.', N'000009.jpg', '2018-09-01'),
('S010', N'Tự Học CorelDRAW X5', 'TG008', 2020, 50000, 65000, 50, 'TL001', 'NXB05', N'Nội dung học CorelDRAW X5 nâng cao, kèm các bài tập thực hành.', N'000010.jpg', '2020-06-14'),
('S011', N'Học Nhanh Word 2010', 'TG009', 2020, 40000, 55000, 80, 'TL003', 'NXB06', N'Hướng dẫn cơ bản và thủ thuật sử dụng Word 2010 cho người mới bắt đầu.', N'000011.jpg', '2020-08-11'),
('S012', N'Học Nhanh Excel 2010', 'TG009', 2020, 40000, 55000, 80, 'TL003', 'NXB06', N'Hướng dẫn sử dụng Excel 2010, công thức, hàm, và biểu đồ minh họa.', N'000012.jpg', '2020-09-03'),
('S013', N'Học Nhanh PowerPoint 2010', 'TG009', 2020, 40000, 55000, 70, 'TL003', 'NXB06', N'Thiết kế bài thuyết trình chuyên nghiệp bằng PowerPoint 2010.', N'000013.jpg', '2020-10-10'),
('S014', N'Học Nhanh Access 2010', 'TG009', 2020, 40000, 55000, 50, 'TL003', 'NXB06', N'Hướng dẫn thiết kế cơ sở dữ liệu và truy vấn trong Access 2010.', N'000014.jpg', GETDATE()),
('S015', N'Tin Học Văn Phòng Cho Người Mới', 'TG010', 2021, 55000, 65000, 90, 'TL003', 'NXB07', N'Tổng hợp các kỹ năng tin học văn phòng cơ bản: Word, Excel, PowerPoint.', N'000015.jpg', '2021-01-15'),
('S016', N'Lập Trình C Cơ Bản', 'TG011', 2019, 60000, 75000, 100, 'TL004', 'NXB08', N'Hướng dẫn nhập môn lập trình ngôn ngữ C cho sinh viên CNTT.', N'000016.jpg', '2019-04-08'),
('S017', N'Lập Trình C Nâng Cao', 'TG011', 2020, 65000, 80000, 90, 'TL004', 'NXB08', N'Tài liệu chuyên sâu về con trỏ, cấu trúc dữ liệu, và thuật toán trong C.', N'000017.jpg', '2020-05-05'),
('S018', N'Lập Trình Java Cơ Bản', 'TG012', 2019, 70000, 85000, 60, 'TL004', 'NXB09', N'Giới thiệu cú pháp, lập trình hướng đối tượng trong Java.', N'000018.jpg', '2019-07-14'),
('S019', N'Lập Trình Java Nâng Cao', 'TG012', 2020, 75000, 90000, 40, 'TL004', 'NXB09', N'Các kỹ thuật Java nâng cao: Thread, JDBC, Swing, Network.', N'000019.jpg', '2020-09-28'),
('S020', N'Lập Trình Python Cho Người Mới', 'TG013', 2021, 65000, 85000, 100, 'TL004', 'NXB10', N'Hướng dẫn học Python từ đầu, có ví dụ thực hành cụ thể.', N'000020.jpg', '2021-02-20'),
('S021', N'Lập Trình Web Với HTML & CSS', 'TG014', 2021, 60000, 80000, 100, 'TL004', 'NXB10', N'Học thiết kế web bằng HTML, CSS với ví dụ từng bước.', N'000021.jpg', '2021-03-09'),
('S022', N'Lập Trình JavaScript Cơ Bản', 'TG015', 2021, 62000, 82000, 80, 'TL004', 'NXB10', N'Hiểu về JavaScript cơ bản và ứng dụng trong web động.', N'000022.jpg', GETDATE()),
('S023', N'Lập Trình PHP Cho Người Bắt Đầu', 'TG016', 2020, 60000, 80000, 90, 'TL004', 'NXB11', N'Khóa học PHP cơ bản, hướng dẫn xây dựng website đơn giản.', N'000023.jpg', '2020-04-16'),
('S024', N'Lập Trình MySQL Cơ Bản', 'TG017', 2020, 58000, 75000, 70, 'TL004', 'NXB11', N'Học SQL cơ bản, thiết kế và quản lý cơ sở dữ liệu.', N'000024.jpg', '2020-06-12'),
('S025', N'Lập Trình ASP.NET MVC 5', 'TG018', 2021, 85000, 100000, 60, 'TL004', 'NXB12', N'Hướng dẫn lập trình web theo mô hình MVC trên nền tảng .NET.', N'000025.jpg', '2021-07-01'),
('S026', N'Lập Trình C# WinForms', 'TG019', 2020, 80000, 95000, 70, 'TL004', 'NXB12', N'Phát triển ứng dụng desktop bằng WinForms C#.', N'000026.jpg', '2020-09-05'),
('S027', N'Lập Trình C# WPF', 'TG019', 2021, 82000, 98000, 65, 'TL004', 'NXB12', N'Phát triển ứng dụng WPF với giao diện hiện đại và responsive.', N'000027.jpg', '2021-10-02'),
('S028', N'Lập Trình C++ Cho Người Mới', 'TG020', 2018, 60000, 75000, 50, 'TL004', 'NXB13', N'Nhập môn C++, cấu trúc, con trỏ, và hướng đối tượng cơ bản.', N'000028.jpg', '2018-07-10'),
('S029', N'Lập Trình C++ Nâng Cao', 'TG020', 2020, 70000, 90000, 45, 'TL004', 'NXB13', N'C++ nâng cao: Template, STL, và quản lý bộ nhớ.', N'000029.jpg', '2020-11-08'),
('S030', N'Thiết Kế Giao Diện Web Với Bootstrap', 'TG021', 2021, 60000, 75000, 85, 'TL004', 'NXB14', N'Hướng dẫn dùng Bootstrap để tạo giao diện web hiện đại.', N'000030.jpg', '2021-05-14'),
('S031', N'Lập Trình Node.js', 'TG022', 2021, 75000, 95000, 60, 'TL004', 'NXB14', N'Làm quen với Node.js, Express, và ứng dụng server-side.', N'000031.jpg', '2021-06-21'),
('S032', N'Lập Trình ReactJS', 'TG023', 2021, 85000, 100000, 70, 'TL004', 'NXB14', N'Giới thiệu ReactJS, component, props, state và project mẫu.', N'000032.jpg', '2021-09-09'),
('S033', N'Lập Trình Angular', 'TG024', 2020, 82000, 98000, 50, 'TL004', 'NXB15', N'Framework Angular và hướng dẫn xây dựng SPA.', N'000033.jpg', '2020-03-30'),
('S034', N'Lập Trình Vue.js', 'TG025', 2021, 80000, 95000, 50, 'TL004', 'NXB15', N'Học Vue.js căn bản, binding, directives, và component.', N'000034.jpg', GETDATE()),
('S035', N'Photoshop Cho Nhà Thiết Kế', 'TG005', 2021, 70000, 85000, 80, 'TL001', 'NXB03', N'Các kỹ thuật Photoshop nâng cao phục vụ thiết kế đồ họa.', N'000035.jpg', '2021-07-18'),
('S036', N'Lightroom Toàn Tập', 'TG026', 2020, 60000, 75000, 65, 'TL001', 'NXB03', N'Xử lý và quản lý ảnh chuyên nghiệp bằng Adobe Lightroom.', N'000036.jpg', '2020-09-22'),
('S037', N'Kỹ Năng Tin Học Cho Sinh Viên', 'TG010', 2021, 55000, 70000, 90, 'TL003', 'NXB07', N'Kỹ năng Word, Excel, PowerPoint cho sinh viên.', N'000037.jpg', '2021-12-02'),
('S038', N'Lập Trình Python Nâng Cao', 'TG013', 2021, 70000, 90000, 70, 'TL004', 'NXB10', N'Các kỹ thuật Python nâng cao: OOP, GUI, File, API.', N'000038.jpg', '2021-12-28'),
('S039', N'Kỹ Thuật Xử Lý Ảnh Số', 'TG027', 2020, 85000, 100000, 40, 'TL005', 'NXB09', N'Lý thuyết và ứng dụng xử lý ảnh số bằng phần mềm chuyên dụng.', N'000039.jpg', '2020-10-23'),
('S040', N'Trí Tuệ Nhân Tạo Cơ Bản', 'TG028', 2021, 90000, 110000, 50, 'TL005', 'NXB08', N'Giới thiệu khái niệm và thuật toán AI cơ bản.', N'000040.jpg', '2021-11-11'),
('S041', N'Machine Learning Cơ Bản', 'TG029', 2021, 95000, 120000, 40, 'TL005', 'NXB08', N'Cung cấp nền tảng Machine Learning với ví dụ minh họa.', N'000041.jpg', '2021-11-30'),
('S042', N'Deep Learning Ứng Dụng', 'TG029', 2022, 100000, 130000, 35, 'TL005', 'NXB08', N'Ứng dụng deep learning trong nhận dạng hình ảnh và dữ liệu lớn.', N'000042.jpg', '2022-02-18'),
('S043', N'Lập Trình Mobile Với Flutter', 'TG030', 2022, 90000, 115000, 60, 'TL004', 'NXB14', N'Phát triển ứng dụng đa nền tảng với Flutter và Dart.', N'000043.jpg', '2022-04-05'),
('S044', N'Lập Trình Android Cơ Bản', 'TG031', 2020, 85000, 105000, 70, 'TL004', 'NXB15', N'Hướng dẫn phát triển ứng dụng Android với Java.', N'000044.jpg', '2020-07-09'),
('S045', N'Lập Trình Android Nâng Cao', 'TG031', 2021, 95000, 120000, 65, 'TL004', 'NXB15', N'Thiết kế ứng dụng Android chuyên sâu, tối ưu hiệu năng.', N'000045.jpg', '2021-03-21'),
('S046', N'Lập Trình iOS Với Swift', 'TG032', 2022, 95000, 120000, 50, 'TL004', 'NXB15', N'Phát triển ứng dụng iOS bằng ngôn ngữ Swift và Xcode.', N'000046.jpg', GETDATE()),
('S047', N'Thiết Kế UX/UI Cho Người Mới Bắt Đầu', 'TG033', 2022, 90000, 115000, 60, 'TL005', 'NXB14', N'Hướng dẫn cơ bản về thiết kế trải nghiệm người dùng và giao diện.', N'000047.jpg', '2022-06-18'),
('S048', N'Thiết Kế Đồ Họa 3D Với Blender', 'TG034', 2021, 85000, 105000, 55, 'TL001', 'NXB09', N'Học mô hình hóa và render 3D với phần mềm Blender.', N'000048.jpg', '2021-09-14'),
('S049', N'Thiết Kế Game 2D Bằng Unity', 'TG035', 2022, 95000, 120000, 70, 'TL004', 'NXB10', N'Hướng dẫn phát triển game 2D bằng công cụ Unity.', N'000049.jpg', '2022-08-03'),
('S050', N'Lập Trình Game 3D Với Unity', 'TG035', 2023, 100000, 130000, 65, 'TL004', 'NXB10', N'Các kỹ thuật lập trình game 3D, vật lý và ánh sáng trong Unity.', N'000050.jpg', '2023-01-24'),
('S051', N'Blockchain Cơ Bản', 'TG036', 2022, 95000, 120000, 50, 'TL005', 'NXB08', N'Giới thiệu nền tảng công nghệ blockchain và ứng dụng.', N'000051.jpg', '2022-05-15'),
('S052', N'Phân Tích Dữ Liệu Với Power BI', 'TG037', 2023, 90000, 115000, 80, 'TL005', 'NXB07', N'Học cách trực quan hóa và báo cáo dữ liệu bằng Power BI.', N'000052.jpg', '2023-04-09'),
('S053', N'Phân Tích Dữ Liệu Với Excel Nâng Cao', 'TG037', 2021, 75000, 95000, 70, 'TL005', 'NXB07', N'Sử dụng Excel nâng cao để xử lý và phân tích dữ liệu.', N'000053.jpg', '2021-11-25'),
('S054', N'Khai Phá Dữ Liệu Với Python', 'TG038', 2023, 100000, 130000, 60, 'TL005', 'NXB08', N'Học khai phá dữ liệu bằng thư viện Pandas, Numpy và Scikit-learn.', N'000054.jpg', '2023-06-18'),
('S055', N'Trí Tuệ Nhân Tạo Với Python', 'TG038', 2023, 110000, 140000, 55, 'TL005', 'NXB08', N'Thực hành AI với TensorFlow và Keras.', N'000055.jpg', '2023-09-10'),
('S056', N'Lập Trình Web Fullstack Với MERN', 'TG039', 2023, 120000, 145000, 65, 'TL004', 'NXB14', N'Học lập trình web toàn diện bằng MongoDB, Express, React, Node.', N'000056.jpg', '2023-07-12'),
('S057', N'Lập Trình Web Fullstack Với MEAN', 'TG039', 2023, 115000, 140000, 50, 'TL004', 'NXB14', N'Học xây dựng web toàn diện với MongoDB, Express, Angular, Node.', N'000057.jpg', '2023-08-23'),
('S058', N'Phát Triển Web Với Django', 'TG040', 2022, 95000, 120000, 70, 'TL004', 'NXB10', N'Lập trình web nhanh chóng bằng framework Django.', N'000058.jpg', '2022-12-19'),
('S059', N'Phát Triển Web Với Laravel', 'TG041', 2022, 90000, 115000, 60, 'TL004', 'NXB11', N'Hướng dẫn lập trình Laravel cơ bản đến nâng cao.', N'000059.jpg', '2022-11-07'),
('S060', N'Thiết Kế CSDL Với SQL Server', 'TG042', 2021, 85000, 105000, 80, 'TL004', 'NXB12', N'Học cách thiết kế và tối ưu cơ sở dữ liệu SQL Server.', N'000060.jpg', '2021-04-28'),
('S061', N'Thiết Kế CSDL Với MySQL', 'TG042', 2021, 85000, 105000, 75, 'TL004', 'NXB11', N'Thiết kế và triển khai CSDL trên nền MySQL.', N'000061.jpg', '2021-06-09'),
('S062', N'Kỹ Năng Mềm Cho Sinh Viên CNTT', 'TG043', 2022, 65000, 85000, 90, 'TL006', 'NXB07', N'Rèn luyện kỹ năng giao tiếp, làm việc nhóm và tư duy logic.', N'000062.jpg', '2022-10-04'),
('S063', N'Thiết Kế Website Thương Mại Điện Tử', 'TG044', 2023, 100000, 125000, 60, 'TL004', 'NXB15', N'Hướng dẫn xây dựng website thương mại điện tử chuyên nghiệp.', N'000063.jpg', '2023-10-22'),
('S064', N'Ứng Dụng Trí Tuệ Nhân Tạo Trong Thương Mại', 'TG045', 2024, 120000, 150000, 45, 'TL005', 'NXB08', N'Ứng dụng AI vào thương mại điện tử và marketing số.', N'000064.jpg', GETDATE());

INSERT INTO HoaDon (MaHD, MaNV,MAKH, NgayLap, TongTien, TrangThai)
VALUES
('HD1', 'NV2','KH01' ,'2025-11-01', 190000, N'Hoàn tất'),
('HD2', 'NV1','KH02' ,'2025-12-20', 160000, N'Hoàn tất')

INSERT INTO ChiTietHoaDon (MaHD, MaSach, SoLuong, DonGia)
VALUES
('HD1', 'S001', 1, 70000),
('HD1', 'S002', 1, 120000),
('HD2', 'S003', 1, 110000);
INSERT INTO PhieuNhap (MaPN, MaNV, NgayNhap, TongTien)
VALUES
('PN1', 'NV1', '2025-10-25', 255000),
('PN2', 'NV2', '2025-10-30', 170000);
INSERT INTO ChiTietPhieuNhap (MaPN, MaSach, SoLuong, DonGia)
VALUES
('PN1', 'S001', 2, 50000),
('PN1', 'S002', 1, 90000),
('PN2', 'S003', 2, 85000);
INSERT INTO PhieuMuon (MaPM, MaNV, MaKH, NgayMuon, NgayHenTra, TrangThai, GhiChu)
VALUES
('PM01', 'NV2', 'KH01', '2025-11-10', '2025-11-17', N'Đang mượn', N'Mượn 2 cuốn sách mới'),
('PM02', 'NV2', 'KH02', '2025-11-11', '2025-11-18', N'Đang mượn', N'Mượn sách tham khảo')
INSERT INTO ChiTietPhieuMuon (MaPM, MaSach, SoLuong, NgayTra)
VALUES
('PM01', 'S001', 1, NULL),
('PM01', 'S002', 1, NULL),
('PM02', 'S003', 1, NULL)

Select * from ChiTietHoaDon
Select * from ChiTietPhieuMuon
Select * from ChiTietPhieuNhap
Select * from HoaDon
Select * from KhachHang
Select * from NhanVien
Select * from NhaXuatBan
Select * from PhieuMuon
Select * from PhieuNhap
Select * from Quyen
Select * from Sach
Select * from TacGia
Select * from TaiKhoan
Select * from TheLoai

