--TẠO BẢNG VÀ RÀNG BUỘC
CREATE DATABASE QLNSVADT 
ON PRIMARY (
	NAME = QLNSVADT_PRI,
	FILENAME = 'D:\TH_HQTCSDL\DoAnCuoiKi\QLNSVADT.mdf',
	SIZE = 4MB,
	MAXSIZE = UNLIMITED,
	FILEGROWTH = 2MB
)
LOG ON (
	NAME = QLNSVADT_LOG,
	FILENAME = 'D:\TH_HQTCSDL\DoAnCuoiKi\QLNSVADT.ldf',
	SIZE = 2MB,
	MAXSIZE = UNLIMITED,
	FILEGROWTH = 1MB
)
GO

USE QLNSVADT
GO

CREATE TABLE DSKYNANG (
	MAKN VARCHAR(300) PRIMARY KEY,
	TENKN NVARCHAR(20)
)
GO

CREATE TABLE DSBANGCAP (
	MABC VARCHAR(300) PRIMARY KEY,aaaaaaaaa
	TENBC NVARCHAR(20)
)
GO

CREATE TABLE DSNGONNGU (
	MANN VARCHAR(300) PRIMARY KEY,
	TENNN NVARCHAR(20)
)
GO

CREATE TABLE DSCHUYENMON (
	MACM VARCHAR(10) PRIMARY KEY,
	TENCM NVARCHAR(50),
	CACKN VARCHAR(300) FOREIGN KEY REFERENCES DSKYNANG(MAKN),
	CACBC VARCHAR(300) FOREIGN KEY REFERENCES DSBANGCAP(MABC),
	CACNN VARCHAR(300) FOREIGN KEY REFERENCES DSNGONNGU(MANN)
)
GO

CREATE TABLE VITRICONGVIEC(
	MACV VARCHAR(6) PRIMARY KEY,
	TENCV NVARCHAR(50),
	MACM VARCHAR(10) FOREIGN KEY REFERENCES DSCHUYENMON(MACM),
	HESOLUONG FLOAT
)
GO

CREATE TABLE PHONGBAN (
	MAPB VARCHAR(6) PRIMARY KEY,
	TENPB NVARCHAR(30),
	MATRG_PHG VARCHAR(10),
	DIADIEM TINYINT
)
GO
CREATE TABLE NHANVIEN (
	MANV VARCHAR(10) PRIMARY KEY,
	HOLOT NVARCHAR(20),
	TENNV NVARCHAR(10),
	NAMSINH SMALLINT,
	GIOITINH BIT,
	MAPB VARCHAR(6) FOREIGN KEY REFERENCES PHONGBAN(MAPB),
	MACV VARCHAR(6) FOREIGN KEY REFERENCES VITRICONGVIEC(MACV)
)
GO

ALTER TABLE PHONGBAN
ADD CONSTRAINT FK_TRGPHG FOREIGN KEY (MATRG_PHG) REFERENCES NHANVIEN(MANV)
GO

CREATE TABLE THONGTINLIENHE (
	MANV VARCHAR(10) PRIMARY KEY FOREIGN KEY REFERENCES NHANVIEN(MANV),
	SODT VARCHAR(10),
	DIACHI NVARCHAR(50),
	FB VARCHAR(15),
	X VARCHAR(20),
	QUEQUAN TINYINT
)
GO

CREATE TABLE THONGTINSUCKHOE (
	MANV VARCHAR(10) PRIMARY KEY FOREIGN KEY REFERENCES NHANVIEN(MANV),
	CHIEUCAO TINYINT,
	CANNANG TINYINT,
	TIENSUBENH NVARCHAR(20),
	THILUCTREN10 TINYINT,
	NGAYCAPNHAT DATE
)
GO

CREATE TABLE THONGTINBAOHIEM (
	MANV VARCHAR(10) PRIMARY KEY FOREIGN KEY REFERENCES NHANVIEN(MANV),
	LOAIBAOHIEM NVARCHAR(20),
	SOBAOHIEM VARCHAR(4),
	THOIHAN DATE
)
GO
CREATE TABLE NHANTHAN (
	MANV VARCHAR(10) PRIMARY KEY FOREIGN KEY REFERENCES NHANVIEN(MANV),
	TENNT NVARCHAR(30),
	DIENTaaa`HOAI VARCHAR(10),
	DIACHI NVARCHAR(50),
	QUANHE NVARCHAR(10)
)
GO

CREATE TABLE DUAN (
	MADA VARCHAR(10) PRIMARY KEY,
	TIENCOC MONEY,
    TIENNGHIEMTHU_DUTINH MONEY
)
GO

CREATE TABLE HOPDONG (
    MAHD VARCHAR(5) PRIMARY KEY,
    TENHD NVARCHAR(40),
    LOAI VARCHAR(4),
    NGAYBD DATE,
    NGAYKT_DUTINH DATE
)
GO

CREATE TABLE DUANTHEOHOPDONG (	
	MADA VARCHAR(10) FOREIGN KEY REFERENCES DUAN(MADA),
	MANV VARCHAR(10) FOREIGN KEY REFERENCES NHANVIEN(MANV),
	MAHD VARCHAR(5) FOREIGN KEY REFERENCES HOPDONG(MAHD),
	PRIMARY KEY(MADA, MANV, MAHD),
	NGAYKT DATETIME
)
GO

CREATE TABLE DSNGAYLE(
	NGAYLE DATE PRIMARY KEY,
	NOIDUNG NVARCHAR(30)
)
GO

CREATE TABLE LICHLAMVIEC (
	NGAYLAMVIEC DATE,
	MANV VARCHAR(10)  FOREIGN KEY REFERENCES NHANVIEN(MANV),
	PRIMARY KEY(NGAYLAMVIEC, MANV),
	CHUNHAT TINYINT DEFAULT 1,
	NGAYLE TINYINT DEFAULT 1,
	HESOLUONG REAL DEFAULT 1
)
GO

CREATE TABLE CHAMCONG (
	MANV VARCHAR(10) FOREIGN KEY REFERENCES NHANVIEN(MANV),
	NGAYCC DATE, 
	PRIMARY KEY (MANV, NGAYCC),
	GIOVAO TIME,
	GIORA TIME,
	GIOCONG FLOAT,
	TANGCA FLOAT,
	TONGCA FLOAT
)
GO

CREATE TABLE DSTHUONGPHAT (
	MANV VARCHAR(10) FOREIGN KEY REFERENCES NHANVIEN(MANV),
	NGAY DATE,
	PRIMARY KEY (MANV, NGAY),
	HINHTHUC VARCHAR(2),
	SOTIEN MONEY,
	HESOTIEN FLOAT,
	TONG MONEY
)
GO
CREATE TABLE DANHGIATOANCUC (
	NGAYDANHGIA DATE,
	MANV VARCHAR(10) FOREIGN KEY REFERENCES NHANVIEN(MANV),
	PRIMARY KEY(NGAYDANHGIA, MANV),
	DG_TRGPHG TINYINT,
	DG_NGUOITRONGDUAN TINYINT,
	DG_KHACHHANG TINYINT DEFAULT NULL,
	TRUNGBINH FLOAT
)
GO

CREATE TABLE DTTHEOLHCT (
    MALH VARCHAR(5) PRIMARY KEY,
    TENLH NVARCHAR(30)
)
GO

CREATE TABLE DTTHEOKV (
    MAKV VARCHAR(5) PRIMARY KEY,
    TENTINH NVARCHAR(20),
    HESOKV FLOAT
)
GO

CREATE TABLE RUIRO (
    MARR VARCHAR(30) PRIMARY KEY,
    TENRR NVARCHAR(20),
    HESORR FLOAT
)
GO

CREATE TABLE KHACHHANG (
    MAKH VARCHAR(8) PRIMARY KEY,
    LOAIKH NVARCHAR(50),
    THONGTIN NVARCHAR(20),
    LIENHE VARCHAR(50),
    DIACHI NVARCHAR(50)
)
GO
a
CREATE TABLE DTDICHVU (
    MAKH VARCHAR(8) FOREIGN KEY (MAKH) REFERENCES KHACHHANG(MAKH),
	MAKV VARCHAR(5) FOREIGN KEY REFERENCES DTTHEOKV,
	PRIMARY KEY(MAKH, MAKV),
    LHDICHVU NVARCHAR(20),
	NGAYSDDV DATE,
    GIACADUTINH MONEY,
	GIACATONG MONEY
)
GO

CREATE TABLE BIENDONGTHITRUONGTHEONAM (
	THOIGIAN DATE PRIMARY KEY,
	HSTHITRUONG FLOAT
)
GO
CREATE TABLE LUONG (
	MANV VARCHAR(10) PRIMARY KEY FOREIGN KEY REFERENCES NHANVIEN(MANV),
	LUONGCOBAN MONEY
)
GO

CREATE TABLE DTDUAN (
    MADA VARCHAR(10) FOREIGN KEY REFERENCES DUAN(MADA),
	MALH VARCHAR(5) FOREIGN KEY REFERENCES DTTHEOLHCT,
    MAKV VARCHAR(5) FOREIGN KEY REFERENCES DTTHEOKV,
	PRIMARY KEY(MADA, MALH, MAKV),
    DSMARR VARCHAR(30) FOREIGN KEY REFERENCES RUIRO(MARR),
    HSTHAYDOI MONEY,
	TIENNGHIEMTHU_TONG MONEY
)
GO



-------------------------------------------------------------------------------------------------------------------------------------------



--THÊM DỮ LIỆU 
--DS KỸ NĂNG
INSERT INTO DSKYNANG (MAKN, TENKN) 
VALUES
	('CA01', N'TC cầu'),
	('NH02', N'TC nhà'),
	('MT03', N'TC móng'),
	('VL04', N'TC ván lợp'),
	('DT05', N'TC tường'),
	('CT06', N'TC cống'),
	('BT07', N'TC bê tông'),
	('ĐH08', N'TC điện'),
	('TN09', N'TC nền'),
	('KM10', N'TC khung'),
	('CL11', N'Hoàn thiện'),
	('TH12', N'TC thang'),
	('ĐT13', N'TC đường ống'),
	('BK14', N'TC bậc thang'),
	('VL15', N'TC vách ngăn'),
	('CP16', N'TC cửa sổ'),
	('MN17', N'TC móng nhà'),
	('BB18', N'TC bãi đỗ xe'),
	('DT19', N'TC đường bê tông'),
	('HT20', N'Hệ thống thoát nước'),
	('KT21', N'Kết cấu thép'),
	('NL22', N'Nhà lắp ghép'),
	('CN23', N'TC cầu thang'),
	('TT24', N'TC tường chắn'),
	('TR25', N'TC trần'),
	('ND26', N'TC nền đất'),
	('TL27', N'Tường chịu lực'),
	('MC28', N'Mái chống nóng'),
	('BH29', N'TC bồn nước'),
	('HP30', N'TC hố ga'),
	('PT31', N'TC phòng tắm'),
	('HN32', N'TC hàn'),
	('CT33', N'TC cáp điện'),
	('TD34', N'TC gạch'),
	('CK35', N'TC chống thấm'),
	('HT36', N'TC hạ tầng'),
	('TN37', N'Tường bê tông'),
	('SD38', N'TC sân vườn'),
	('KT39', N'Khung thép'),
	('CL40', N'Cửa chính'),
	('CC41', N'TC cầu trục'),
	('NC42', N'Nhà container'),
	('TT43', N'TC tầng hầm'),
	('TX44', N'TC trạm điện'),
	('HM45', N'TC hố thang'),
	('NT46', N'Nền tảng'),
	('GH47', N'Gạch hoa'),
	('KQ48', N'Khung nhôm'),
	('TH49', N'Tấm lợp'),
	('BC50', N'TC bồn cầu'),
	('MN51', N'Mỏ hàn'),
	('TT52', N'TC tường chắn'),
	('ĐT53', N'Đổ bê tông'),
	('KT54', N'Kết cấu gỗ'),
	('KN55', N'Khoan cọc'),
	('HN56', N'Hố móng'),
	('CL57', N'Cửa cuốn'),
	('TN58', N'Tấm thạch cao'),
	('MT59', N'Mái tôn'),
	('BT60', N'Bồn rửa'),
	('NM61', N'Nẹp gỗ'),
	('TL62', N'Tấm xi măng'),
	('PL63', N'Phòng làm việc'),
	('CT64', N'Cống thoát nước'),
	('TT65', N'Tường chống'),
	('TN66', N'Tầng lầu'),
	('GD67', N'Gạch đá'),
	('KT68', N'Khung gỗ'),
	('TH69', N'Tấm che nắng'),
	('CK70', N'Chân đế'),
	('TL71', N'Tầng mái'),
	('DT72', N'Đường dây điện'),
	('BL73', N'Bồn chứa'),
	('BD74', N'Bậc thang rời'),
	('HT75', N'Hố ga thoát nước'),
	('DT76', N'Dàn giáo'),
	('TQ77', N'Tấm tường'),
	('TN78', N'Tường cách âm'),
	('MN79', N'Mái bê tông'),
	('ND80', N'Nền xi măng'),
	('CT81', N'Cầu bê tông'),
	('CK82', N'Cốt thép'),
	('TT83', N'Tấm lợp ngói'),
	('TN84', N'Tường ốp gạch'),
	('HT85', N'Hệ thống điện'),
	('CN86', N'Nhà kho'),
	('TH87', N'Thang bộ'),
	('VN88', N'Ván khuôn'),
	('VN89', N'Ván bẻ'),
	('CK90', N'Cửa gỗ'),
	('BT91', N'Bồn tắm'),
	('TK92', N'Tấm cách nhiệt'),
	('TN93', N'Tường làm mát'),
	('KN94', N'Khoan đá'),
	('KD95', N'Kết nối điện'),
	('TT96', N'Tường gỗ'),
	('MD97', N'Mạch điện'),
	('TD98', N'Tường rào'),
	('TH99', N'Tấm lợp mái'),
	('TN00', N'Tường kính');
GO
--DS NGÔN NGỮ
INSERT INTO DSNGONNGU (MANN, TENNN)
VALUES
	('VIE0', N'Việt'),
	('ENG1', N'Anh'),
	('FRA2', N'Pháp'),
	('DEU3', N'Đức'),
	('JPN4', N'Nhật'),
	('KOR5', N'Hàn'),
	('SPA6', N'Tây Ban Nha'),
	('RUS7', N'Nga'),
	('CHI8', N'Trung'),
	('ITA9', N'Ý'),
	('POR0', N'Bồ Đào Nha'),
	('HUN1', N'Hungari'),
	('NED2', N'Hà Lan'),
	('SWE3', N'Thụy Điển'),
	('DAN4', N'Đan Mạch'),
	('NOR5', N'Na Uy'),
	('THA6', N'Thá'),
	('FIN7', N'Phần Lan'),
	('IND8', N'Ấn Độ'),
	('MAL9', N'Mã Lai'),
	('CZE0', N'Séc'),
	('HEB1', N'Hebrew'),
	('TUR2', N'Thổ Nhĩ Kỳ'),
	('SLK3', N'Slovakia'),
	('SLV4', N'Slovenia'),
	('EST5', N'Estonia'),
	('LIT6', N'Litva'),
	('LAT7', N'Latvia'),
	('BGR8', N'Bulgaria'),
	('RUM9', N'Rumani'),
	('SRB0', N'Serbia'),
	('CRO1', N'Croatia'),
	('GLG2', N'Galician'),
	('BAS3', N'Basque'),
	('WEL4', N'Wales'),
	('GLE5', N'Gaelic'),
	('AMH6', N'Amharic'),
	('KIS7', N'Kiswahili'),
	('SWA8', N'Swahili'),
	('TGL9', N'Tagalog'),
	('HAI0', N'Haitian'),
	('TWI1', N'Twi'),
	('YOR2', N'Yoruba'),
	('ZUL3', N'Zulu'),
	('FUL4', N'Fulani'),
	('NEP5', N'Nepal'),
	('BHO6', N'Bhojpuri'),
	('GUJ7', N'Gujarati'),
	('MAR8', N'Marathi'),
	('TEL9', N'Telugu'),
	('TAM0', N'Tamil');
GO
--DS BẰNG CẤP
INSERT INTO DSBANGCAP (MABC, TENBC) 
VALUES
	('BC10', N'Cao đẳng'),
	('BC11', N'Dại học'),
	('BC12', N'Thạc sĩ'),
	('BC13', N'Tiến sĩ'),
	('BC14', N'Chứng chỉ nghề'),
	('BC15', N'B trung cấp'),
	('BC16', N'B cao đẳng nghề'),
	('BC17', N'B tốt nghiệp'),
	('BC18', N'B dự bị'),
	('BC19', N'B cử nhân'),
	('BC20', N'B đại học chính quy'),
	('BC23', N'B cao học'),
	('BC24', N'B cao cấp'),
	('BC25', N'B trung học'),
	('BC26', N'B nghề'),
	('BC27', N'B kỹ sư'),
	('BC28', N'B chuyên môn'),
	('BC29', N'B quốc tế'),
	('BC32', N'B hành nghề'),
	('BC33', N'B chứng chỉ'),
	('BC34', N'B kỷ thuật'),
	('BC35', N'B quản lý'),
	('BC37', N'B công nghệ'),
	('BC38', N'B nghệ thuật'),
	('BC39', N'B thiết kế'),
	('BC50', N'B điều dưỡng'),
	('BC51', N'B y tế'),
	('BC52', N'B luật'),
	('BC53', N'B môi trường'),
	('BC54', N'B xây dựng'),
	('BC55', N'B cơ khí'),
	('BC56', N'B điện tử'),
	('BC57', N'B vận tải'),
	('BC58', N'B an ninh'),
	('BC59', N'B du lịch'),
	('BC60', N'B truyền thông'),
	('BC61', N'B tài chính'),
	('BC62', N'B kế toán'),
	('BC63', N'B tâm lý học'),
	('BC80', N'B bảo trì'),
	('BC83', N'B tư vấn')
GO
--KHÁCH HÀNG
INSERT INTO KHACHHANG (MAKH, LOAIKH, THONGTIN, LIENHE, DIACHI) 
VALUES
	('CN000010', 'CN', N'Nguyễn Văn An', '0901234567', N'Hà Nội'),
	('CN000011', 'CN', N'Trần Thị Bình', '0902345678', N'TP Hồ Chí Minh'),
	('CN000012', 'CN', N'Lê Văn Cường', '0903456789', N'Đà Nẵng'),
	('CN000013', 'CN', N'Phạm Thị Duyên', '0904567890', N'Hải Phòng'),
	('CN000014', 'CN', N'Nguyễn Văn Hòa', '0905678901', N'Cần Thơ'),
	('CN000015', 'CN', N'Trần Văn Khải', '0906789012', N'Nha Trang'),
	('CN000016', 'CN', N'Lê Thị Lan', '0907890123', N'Huế'),
	('CN000017', 'CN', N'Nguyễn Văn Minh', '0908901234', N'Vũng Tàu'),
	('CN000018', 'CN', N'Phạm Văn Nam', '0909012345', N'Biên Hòa'),
	('CN000019', 'CN', N'Trần Thị Oanh', '0900123456', N'Bắc Ninh'),
	('CN000020', 'CN', N'Lê Văn Phúc', '0901234568', N'Nam Định'),
	('CN000021', 'CN', N'Nguyễn Thị Quỳnh', '0902345679', N'Hưng Yên'),
	('CN000022', 'CN', N'Trần Văn Sơn', '0903456780', N'Thái Nguyên'),
	('CN000023', 'CN', N'Lê Thị Thảo', '0904567891', N'Quảng Ninh'),
	('CN000024', 'CN', N'Nguyễn Văn Tài', '0905678902', N'Đồng Nai'),
	('CN000025', 'CN', N'Phạm Thị Uyen', '0906789013', N'Bình Dương'),
	('CN000026', 'CN', N'Trần Văn Vinh', '0907890124', N'Long An'),
	('CN000027', 'CN', N'Lê Thị Xuân', '0908901235', N'Kiên Giang'),
	('CN000028', 'CN', N'Nguyễn Văn Y', '0909012346', N'Cà Mau'), 
	('CN000029', 'CN', N'Phạm Văn Z', '0900123457', N'Bến Tre'),
	('CN000030', 'CN', N'Trần Thị A', '0901234569', N'Sóc Trăng'),
	('CN000031', 'CN', N'Lê Văn B', '0902345670', N'Hà Tĩnh'),
	('CN000032', 'CN', N'Nguyễn Thị C', '0903456781', N'Lào Cai'),
	('CN000033', 'CN', N'Trần Văn D', '0904567892', N'Hà Giang'),
	('CN000034', 'CN', N'Lê Thị E', '0905678903', N'Yên Bái'),
	('CN000035', 'CN', N'Nguyễn Văn F', '0906789014', N'Ninh Bình'),
	('CN000036', 'CN', N'Phạm Thị G', '0907890125', N'Hải Dương'),
	('CN000037', 'CN', N'Trần Văn H', '0908901236', N'Lạng Sơn'),
	('CN000038', 'CN', N'Lê Thị I', '0909012347', N'Thái Bình'),
	('CN000039', 'CN', N'Nguyễn Văn J', '0900123458', N'Nam Định'),
	('CN000040', 'CN', N'Phạm Thị K', '0901234570', N'Quảng Nam'),
	('CN000041', 'CN', N'Trần Văn L', '0902345671', N'Hà Nam'),
	('CN000042', 'CN', N'Lê Thị M', '0903456782', N'Bình Thuận'),
	('CN000043', 'CN', N'Nguyễn Văn N', '0904567893', N'Đắk Lắk'),
	('CN000044', 'CN', N'Phạm Thị O', '0905678904', N'Tây Ninh'),
	('CN000045', 'CN', N'Trần Văn P', '0906789015', N'Hậu Giang'),
	('CN000046', 'CN', N'Lê Thị Q', '0907890126', N'Thừa Thiên Huế'),
	('CN000047', 'CN', N'Nguyễn Văn R', '0908901237', N'Điện Biên'),
	('CN000048', 'CN', N'Phạm Thị S', '0909012348', N'Kon Tum'),
	('CN000049', 'CN', N'Trần Văn T', '0900123459', N'Bắc Kạn'),
	('CN000050', 'CN', N'Lê Thị U', '0901234571', N'Tuyên Quang'),
	('CN000051', 'CN', N'Phạm Thị W', '0902345672', N'Hà Tĩnh'),
	('CN000052', 'CN', N'Trần Văn X', '0904567894', N'Gia Lai'),
	('CN000053', 'CN', N'Lê Thị Y', '0905678905', N'Ninh Thuận'),
	('CN000054', 'CN', N'Nguyễn Văn Z', '0906789016', N'Bắc Ninh'),
	('CN000055', 'CN', N'Phạm Thị AA', '0907890127', N'Bình Dương'),
	('CN000056', 'CN', N'Trần Văn BB', '0908901238', N'Hà Nội'),
	('CN000057', 'CN', N'Lê Thị CC', '0909012349', N'TP Hồ Chí Minh'),
	('CN000058', 'CN', N'Nguyễn Văn DD', '0900123460', N'Đà Nẵng'),
	('CN000059', 'CN', N'Phạm Thị EE', '0901234572', N'Hải Phòng'),
	('CN000060', 'CN', N'Trần Văn FF', '0902345673', N'Cần Thơ'),
	('CN000061', 'CN', N'Lê Thị GG', '0903456784', N'Nha Trang'),
	('CN000062', 'CN', N'Nguyễn Văn HH', '0904567895', N'Huế'),
	('CN000063', 'CN', N'Phạm Thị II', '0905678906', N'Vũng Tàu'),
	('CN000064', 'CN', N'Trần Văn JJ', '0906789017', N'Biên Hòa'),
	('CN000065', 'CN', N'Lê Thị KK', '0907890128', N'Bắc Ninh'),
	('CN000066', 'CN', N'Nguyễn Văn LL', '0908901239', N'Nam Định'),
	('CN000067', 'CN', N'Phạm Thị MM', '0909012350', N'Hưng Yên'),
	('CN000068', 'CN', N'Trần Văn NN', '0900123461', N'Thái Nguyên'),
	('CN000069', 'CN', N'Lê Thị OO', '0901234573', N'Quảng Ninh'),
	('CN000070', 'CN', N'Nguyễn Văn PP', '0902345674', N'Đồng Nai'),
	('CN000071', 'CN', N'Phạm Thị QQ', '0903456785', N'Bình Dương'),
	('CN000072', 'CN', N'Trần Văn RR', '0904567896', N'Long An'),
	('CN000073', 'CN', N'Lê Thị SS', '0905678907', N'Kiên Giang'),
	('CN000074', 'CN', N'Nguyễn Văn TT', '0906789018', N'Cà Mau'),
	('CN000075', 'CN', N'Phạm Thị UU', '0907890129', N'Bến Tre'),
	('CN000076', 'CN', N'Trần Văn VV', '0908901240', N'Sóc Trăng'),
	('CN000077', 'CN', N'Lê Thị WW', '0909012351', N'Hà Tĩnh'),
	('CN000078', 'CN', N'Nguyễn Văn XX', '0900123462', N'Lào Cai'),
	('DN000010', 'DN', N'Công ty ABC', '0912345678', N'Hà Nội'),
	('DN000011', 'DN', N'Công ty DEF', '0912345679', N'TP Hồ Chí Minh'),
	('DN000012', 'DN', N'Công ty GHI', '0912345680', N'Đà Nẵng'),
	('DN000013', 'DN', N'Công ty JKL', '0912345681', N'Hải Phòng'),
	('DN000014', 'DN', N'Công ty MNO', '0912345682', N'Cần Thơ'),
	('DN000015', 'DN', N'Công ty PQR', '0912345683', N'Nha Trang'),
	('DN000016', 'DN', N'Công ty STU', '0912345684', N'Huế'),
	('DN000017', 'DN', N'Công ty VWX', '0912345685', N'Vũng Tàu'),
	('DN000018', 'DN', N'Công ty YZ', '0912345686', N'Biên Hòa'),
	('DN000019', 'DN', N'Công ty ABCD', '0912345687', N'Bắc Ninh'),
	('DN000020', 'DN', N'Công ty EFGH', '0912345688', N'Nam Định'),
	('DN000021', 'DN', N'Công ty IJKL', '0912345689', N'Hưng Yên'),
	('DN000022', 'DN', N'Công ty MNOP', '0912345690', N'Thái Nguyên'),
	('DN000023', 'DN', N'Công ty QRST', '0912345691', N'Quảng Ninh'),
	('DN000024', 'DN', N'Công ty UVWX', '0912345692', N'Đồng Nai'),
	('DN000025', 'DN', N'Công ty YZAB', '0912345693', N'Bình Dương'),
	('DN000026', 'DN', N'Công ty CDEF', '0912345694', N'Long An'),
	('DN000027', 'DN', N'Công ty GHJK', '0912345695', N'Kiên Giang'),
	('DN000028', 'DN', N'Công ty LMNO', '0912345696', N'Cà Mau'),
	('DN000029', 'DN', N'Công ty PQRS', '0912345697', N'Bến Tre'),
	('DN000030', 'DN', N'Công ty TUVW', '0912345698', N'Sóc Trăng'),
	('DN000031', 'DN', N'Công ty XYZA', '0912345699', N'Hà Tĩnh'),
	('DN000032', 'DN', N'Công ty BCDE', '0912345700', N'Lào Cai'),
	('DN000033', 'DN', N'Công ty FGHI', '0912345701', N'Hà Giang'),
	('DN000034', 'DN', N'Công ty JKLM', '0912345702', N'Yên Bái'),
	('DN000035', 'DN', N'Công ty NOPQ', '0912345703', N'Hải Dương'),
	('DN000036', 'DN', N'Công ty VWXY', '0912345704', N'Lạng Sơn'),
	('DN000037', 'DN', N'Công ty ZABC', '0912345705', N'Thái Bình'),
	('DN000038', 'DN', N'Công ty DEFG', '0912345706', N'Nam Định');
GO
--DS NGÀY LỄ 
INSERT INTO DSNGAYLE
VALUES 
    ('2024-1-1' , N'Tết Dương lịch'),
    ('2024-4-30', N'Ngày Chiến thắng DBP'),
    ('2024-5-1' , N'Ngày quốc tế lao động'),
    ('2024-9-2' , N'Quốc Khánh');
	
GO
--NHÂN VIÊN
INSERT INTO NHANVIEN (MANV, HOLOT, TENNV, NAMSINH, GIOITINH)
VALUES
    ('VAN90039BG', N'Nguyễn Thái', N'Văn', 1990, 1),
    ('MIN85180PT', N'Phạm Khổng', N'Minh', 1985, 1),
    ('CHI75011CD', N'Dỗ Diệu', N'Chi', 1975, 0),
    ('NHU00192SG', N'Thái Sương', N'Như', 2000, 1),
    ('QUY92111QT', N'Nguyễn Văn', N'Quý', 1992, 1),
    ('HIE87056MN', N'Mai Thị', N'Hiền', 1987, 0),
    ('TON64138TP', N'Phạm Văn', N'Tôn', 1964, 1),
    ('BIS05143HN', N'Sương Văn', N'Bi', 2005, 1),
    ('DUC98166QT', N'Trần Đình', N'Dũng', 1998, 1),
    ('HAN90084BG', N'Nguyễn Văn', N'Hằng', 1990, 0),
    ('PHU85149PT', N'Phạm Thái', N'Phúc', 1985, 1),
    ('THU75087YN', N'Nguyễn Trần', N'Thu', 1975, 0),
    ('KIM00162JL', N'Tôn Đình', N'Kim', 2000, 1),
    ('THO92114PH', N'Vũ Văn', N'Thọ', 1992, 1),
    ('DUC87043KT', N'Nguyễn Đình', N'Dức', 1987, 1),
    ('HAI64127LP', N'Phạm Khổng', N'Hải', 1964, 1),
    ('KHA11069FH', N'Hồ Thế', N'Khả', 2011, 0),
    ('THA05112TN', N'Tôn Lượng', N'Thành', 2005, 1),
    ('ANH98191KH', N'Nguyễn Trần', N'Anh', 1998, 1),
    ('MOT90052BD', N'Nguyễn Đình', N'Một', 1990, 1),
    ('TAM85134PT', N'Phạm Văn', N'Tâm', 1985, 1),
    ('THI75018MN', N'Mai Trúc', N'Thi', 1975, 0),
    ('DAN00184SG', N'Sương Diệu', N'Dân', 2000, 1),
    ('THU87012MN', N'Tôn Thế', N'Thu', 1987, 0),
    ('SON64122TP', N'Phạm Văn', N'Sơn', 1964, 1),
    ('BAO11031CF', N'Vũ Trọng', N'Bảo', 2011, 0),
    ('MIN05178HN', N'Nguyễn Đình', N'Minh', 2005, 1),
    ('HIE98151KT', N'Trần Văn', N'Hiền', 1998, 1),
    ('TRI90027BG', N'Nguyễn Vô', N'Tri', 1990, 1),
    ('THU85144PT', N'Phạm Thị', N'Thu', 1985, 1),
    ('LAM05123HN', N'Lê Văn', N'Lâm', 2005, 1),
    ('PHH98134BT', N'Hồ Tuấn', N'Phúc', 1998, 1),
    ('THH90078DA', N'Hồ Hoa', N'Thảo', 1990, 0),
    ('QUY85167TC', N'Nguyễn Uy', N'Quý', 1985, 1),
    ('THH75049XY', N'Hà Minh', N'Thị', 1975, 0),
    ('MIN00129JK', N'Tôn Công', N'Minh', 2000, 1),
    ('LAN92184PQ', N'Nguyễn Phần', N'Lan', 1992, 1),
    ('THI87056MN', N'Tôn Sử', N'Thi', 1987, 0),
    ('SON64185ZR', N'Nguyễn Thanh', N'Sơn', 1964, 1),
    ('HAN11032CF', N'Phạm Nhân', N'Hân', 2011, 0),
    ('KIM05145HN', N'Nguyễn Thùy', N'Kim', 2005, 1),
    ('THA98192QT', N'Huỳnh Thị', N'Thảo', 1998, 0),
    ('CHI90056BD', N'Bùi Văn', N'Chi', 1990, 1),
    ('HUU85177KT', N'Nguyễn Đình', N'Đa', 1985, 1),
    ('THU75011DC', N'Trần Mộng', N'Thu', 1975, 0),
    ('LAN92122DL', N'Vũ Như', N'Lan', 1992, 1),
    ('HUU87067PT', N'Phạm Duy', N'Hữu', 1987, 1),
    ('SON64195BL', N'Bùi Quốc', N'Sơn', 1964, 1),
    ('HAI11077MN', N'Mai Thúy', N'Hải', 2011, 0),
    ('TAM98188HG', N'Hồ Minh', N'Tâm', 1998, 1),
    ('THI90045QT', N'Nguyễn Sử', N'Thi', 1990, 0),
    ('DUC85112LM', N'Nguyễn Tô', N'Dũng', 1985, 1),
    ('THU75092PK', N'Phạm Doanh', N'Thu', 1975, 0),
    ('MIN00149TB', N'Tôn Vũ', N'Minh', 2000, 1),
	('VAN92166PH', N'Nguyễn Du', N'Văn', 1992, 1),
    ('HIE87058NC', N'Chi Thu', N'Hiền', 1987, 0),
    ('KHA64101FP', N'Phạm Như', N'Khả', 1964, 1),
    ('HUU11045JW', N'Vũ Thanh', N'Hữu', 2011, 0),
    ('THO05130TN', N'Trần Đức', N'Thọ', 2005, 1),
    ('HIE05188HN', N'Hồ Huy', N'Hiền', 2005, 0),
    ('TAN98154QT', N'Trần Tạ', N'Tấn', 1998, 1),
    ('PHU90029BG', N'Nguyễn Trần', N'Phú', 1990, 1),
    ('MIN00130GH', N'Nguyễn Đình', N'Minh', 1995, 1),
    ('HAI90012PD', N'Hồ Văn', N'Hải', 1991, 1),
    ('DUC75039MH', N'Nguyễn Thị', N'Dũng', 1987, 0),
    ('SON64140JG', N'Phạm Thanh', N'Sơn', 1980, 1),
    ('BUI05123HJ', N'Nguyễn Thùy', N'Bùi', 2003, 0),
    ('LAM98110KT', N'Lê Văn', N'Lâm', 1998, 1),
    ('HIE87014MT', N'Nguyễn Thị', N'Hiền', 1987, 0),
    ('PHU90004BG', N'Phạm Văn', N'Phúc', 1990, 1),
    ('ANH85012PT', N'Nguyễn Đức', N'Anh', 1985, 1),
    ('THU75097YN', N'Nguyễn Minh', N'Thu', 1975, 0),
    ('DUC00123SG', N'Hồ Thái', N'Dức', 2000, 1),
    ('SON64145TP', N'Nguyễn Văn', N'Sơn', 1965, 1),
    ('BAO11022CF', N'Vũ Trọng', N'Bảo', 2010, 0),
    ('NHU05145DN', N'Tôn Đình', N'Như', 2005, 0),
    ('KIM92123PQ', N'Nguyễn Thế', N'Kim', 1992, 1),
    ('THA98110HG', N'Huỳnh Văn', N'Thảo', 1998, 1),
    ('DUC87021KT', N'Nguyễn Văn', N'Dức', 1987, 1),
    ('HAI64129QP', N'Hồ Thế', N'Hải', 1964, 1),
    ('PHU11015JW', N'Nguyễn Đình', N'Phú', 2011, 0),
    ('LAM98111KT', N'Lê Văn', N'Lâm', 1998, 1),
    ('SON64198TP', N'Phạm Văn', N'Sơn', 1964, 1),
    ('BAO11044CF', N'Vũ Văn', N'Bảo', 2011, 0),
    ('NHU05199DN', N'Tôn Đình', N'Như', 2005, 0),
    ('THA98130HG', N'Huỳnh Văn', N'Thảo', 1998, 1),
    ('DUC87030KT', N'Nguyễn Văn', N'Dức', 1987, 1),
    ('HAI64130QP', N'Hồ Thế', N'Hải', 1964, 1),
    ('PHU11016JW', N'Nguyễn Đình', N'Phú', 2011, 0),
    ('THU05199HN', N'Nguyễn Thị', N'Thu', 2005, 0),
    ('LAM98112KT', N'Lê Văn', N'Lâm', 1998, 1),
    ('HUU11058CF', N'Hồ Thế', N'Hữu', 1990, 1),
    ('HUU92126QT', N'Nguyễn Văn', N'Hữu', 1992, 1)
GO

WITH UpdatedValues AS (
    SELECT *
    FROM (VALUES
        ('VAN90039BG', 'BKT030', 'TK123'),
        ('MIN85180PT', 'BKT041', 'TK123'),
        ('CHI75011CD', 'BKT057', 'TK123'),
        ('NHU00192SG', 'BKT067', 'QL456'),
        ('QUY92111QT', 'BKT089', 'QL456'),
        ('HIE87056MN', 'BPT010', 'QL456'),
        ('TON64138TP', 'CCT048', 'GS789'),
        ('BIS05143HN', 'CHC016', 'GS789'),
        ('DUC98166QT', 'CHC036', 'GS789'),
        ('HAN90084BG', 'CHC055', 'KT012'),
        ('PHU85149PT', 'CHC073', 'KT012'),
        ('THU75087YN', 'CHC095', 'KT012'),
        ('KIM00162JL', 'DCQ004', 'KS345'),
        ('THO92114PH', 'DTT024', 'KS345'),
        ('DUC87043KT', 'DTT060', 'KS345'),
        ('HAI64127LP', 'DTT083', 'DV678'),
        ('KHA11069FH', 'EHP018', 'DV678'),
        ('THA05112TN', 'EHP038', 'DV678'),
        ('ANH98191KH', 'EHP050', 'PT901'),
        ('MOT90052BD', 'EHP074', 'PT901'),
        ('TAM85134PT', 'EHP096', 'PT901'),
        ('THI75018MN', 'GAT012', 'NC234'),
        ('DAN00184SG', 'GAT032', 'NC234'),
        ('THU87012MN', 'GKT026', 'NC234'),
        ('SON64122TP', 'GKT051', 'DT567'),
        ('BAO11031CF', 'GKT069', 'DT567'),
        ('MIN05178HN', 'GKT085', 'DT567'),
        ('HIE98151KT', 'GKT091', 'QT890'),
        ('TRI90027BG', 'GSC001', 'QT890'),
        ('THU85144PT', 'GTB044', 'QT890'),
        ('LAM05123HN', 'GTB058', 'KH123'),
        ('PHH98134BT', 'GTC021', 'KH123'),
        ('THH90078DA', 'GTC062', 'KH123'),
        ('QUY85167TC', 'GTC080', 'HC456'),
        ('THH75049XY', 'GTC098', 'HC456'),
        ('MIN00129JK', 'GTT006', 'HC456'),
        ('LAN92184PQ', 'GTT020', 'AT789'),
        ('THI87056MN', 'GTT040', 'AT789'),
        ('SON64185ZR', 'KCL014', 'AT789'),
        ('HAN11032CF', 'KDC027', 'PC012'),
        ('KIM05145HN', 'KDC064', 'PC012'),
        ('THA98192QT', 'KDC086', 'PC012'),
        ('CHI90056BD', 'KTC045', 'KT345'),
        ('HUU85177KT', 'KTC054', 'KT345'),
        ('THU75011DC', 'KTC070', 'KT345'),
        ('LAN92122DL', 'KTC092', 'MK678'),
        ('HUU87067PT', 'KTS034', 'MK678'),
        ('SON64195BL', 'KTS059', 'MK678'),
        ('HAI11077MN', 'KTV007', 'DN901'),
        ('TAM98188HG', 'LDT005', 'DN901'),
        ('THI90045QT', 'LDT047', 'DN901'),
        ('DUC85112LM', 'LKP015', 'TD234'),
        ('THU75092PK', 'LQP035', 'TD234'),
        ('MIN00149TB', 'LQP072', 'TD234'),
        ('VAN92166PH', 'LQP094', 'KH567'),
        ('HIE87058NC', 'LTC025', 'KH567'),
        ('KHA64101FP', 'LTC061', 'KH567'),
        ('HUU11045JW', 'LTC084', 'CT890'),
        ('THO05130TN', 'PCP013', 'CT890'),
        ('HIE05188HN', 'PDT033', 'CT890'),
        ('TAN98154QT', 'QDT002', 'TK123'),
        ('PHU90029BG', 'QHR029', 'QL456'),
        ('MIN00130GH', 'QHR066', 'GS789'),
        ('HAI90012PD', 'QHR088', 'KT012'),
        ('DUC75039MH', 'QKT022', 'KS345'),
        ('SON64140JG', 'QKT053', 'DV678'),
        ('BUI05123HJ', 'QKT081', 'PT901'),
        ('LAM98110KT', 'QKT099', 'NC234'),
        ('HIE87014MT', 'QMR009', 'DT567'),
        ('PHU90004BG', 'QMV019', 'QT890'),
        ('ANH85012PT', 'QMV039', 'KH123'),
        ('THU75097YN', 'QMV075', 'HC456'),
        ('DUC00123SG', 'QMV097', 'AT789'),
        ('SON64145TP', 'TBM023', 'PC012'),
        ('BAO11022CF', 'TBM082', 'KT345'),
        ('NHU05145DN', 'TBM100', 'MK678'),
        ('KIM92123PQ', 'TBV003', 'DN901'),
        ('THA98110HG', 'TCD031', 'TD234'),
        ('DUC87021KT', 'TCD068', 'KH567'),
        ('HAI64129QP', 'TCD090', 'CT890'),
        ('PHU11015JW', 'TDA017', 'TK123'),
        ('LAM98111KT', 'TDA037', 'QL456'),
        ('SON64198TP', 'TDA056', 'GS789'),
        ('BAO11044CF', 'TDV046', 'KT012'),
        ('NHU05199DN', 'THH008', 'KS345'),
        ('THA98130HG', 'THK043', 'DV678'),
        ('DUC87030KT', 'THN028', 'PT901'),
        ('HAI64130QP', 'THN065', 'NC234'),
        ('PHU11016JW', 'THN087', 'DT567'),
        ('THU05199HN', 'TKT042', 'QT890'),
        ('LAM98112KT', 'TKT052', 'KH123'),
        ('HUU11058CF', 'TKT071', 'HC456'),
        ('HUU92126QT', 'TKT093', 'AT789')
    ) AS v(MANV, MACV, MAPB)
)

UPDATE NHANVIEN
SET 
    MACV = uv.MACV,
    MAPB = uv.MAPB
FROM UpdatedValues uv
WHERE NHANVIEN.MANV = uv.MANV; 
--PHÒNG BAN
INSERT INTO PHONGBAN (MAPB, TENPB, MATRG_PHG, DIADIEM) VALUES
    ('TK123', N'Thiết Kế Công Trình', 'VAN90039BG', 45),
    ('QL456', N'Quản Lý Dự Án', 'MIN85180PT', 32),
    ('GS789', N'Giám Sát Công Trình', 'CHI75011CD', 67),
    ('KT012', N'Kỹ Thuật Xây Dựng', 'NHU00192SG', 78),
    ('KS345', N'Kiểm Soát Chất Lượng', 'QUY92111QT', 23),
    ('DV678', N'Dịch Vụ Hậu Mãi', 'HIE87056MN', 56),
    ('PT901', N'Phát Triển Dự Án', 'TON64138TP', 89),
    ('NC234', N'Nghiên Cứu Phát Triển', 'BIS05143HN', 12),
    ('DT567', N'Đào Tạo Nhân Lực', 'DUC98166QT', 34),
    ('QT890', N'Quản Trị Rủi Ro', 'HAN90084BG', 45),
    ('KH123', N'Khách Hàng Doanh Nghiệp', 'PHU85149PT', 99),
    ('HC456', N'Hành Chính Dự Án', 'THU75087YN', 22),
    ('AT789', N'An Toàn Lao Động', 'KIM00162JL', 11),
    ('PC012', N'Pháp Chế Xây Dựng', 'THO92114PH', 85),
    ('KT345', N'Kế Toán Dự Án', 'DUC87043KT', 31),
    ('MK678', N'Marketing Dự Án', 'HAI64127LP', 54),
    ('DN901', N'Đối Ngoại Xây Dựng', 'KHA11069FH', 76),
    ('TD234', N'Thẩm Định Dự Án', 'THA05112TN', 59),
    ('KH567', N'Khách Hàng Xây Dựng', 'ANH98191KH', 44),
    ('CT890', N'Công Nghệ Xây Dựng', 'MOT90052BD', 88)
GO
--THÔNG TIN BẢO HIỂM
INSERT INTO THONGTINBAOHIEM (MANV, LOAIBAOHIEM, SOBAOHIEM, THOIHAN)
VALUES
    ('VAN90039BG', N'Sức khỏe', '1234', '2026-12-31'),
    ('MIN85180PT', N'Tai nạn', '5678', '2025-06-30'),
    ('CHI75011CD', N'Nhân thọ', '9101', '2027-11-15'),
    ('NHU00192SG', N'Sức khỏe', '2345', '2028-03-20'),
    ('QUY92111QT', N'Tai nạn', '6789', '2025-08-10'),
    ('HIE87056MN', N'Nhân thọ', '3456', '2029-02-28'),
    ('TON64138TP', N'Sức khỏe', '7890', '2026-05-25'),
    ('BIS05143HN', N'Tai nạn', '4321', '2027-01-01'),
    ('DUC98166QT', N'Nhân thọ', '8765', '2026-09-30'),
    ('HAN90084BG', N'Sức khỏe', '1357', '2029-12-31'),
    ('PHU85149PT', N'Tai nạn', '2468', '2025-11-20'),
    ('THU75087YN', N'Nhân thọ', '3579', '2028-07-15'),
    ('KIM00162JL', N'Sức khỏe', '8642', '2025-03-05'),
    ('THO92114PH', N'Tai nạn', '9753', '2027-12-12'),
    ('DUC87043KT', N'Nhân thọ', '1593', '2026-04-18'),
    ('HAI64127LP', N'Sức khỏe', '7531', '2029-10-30'),
    ('KHA11069FH', N'Tai nạn', '2589', '2028-01-22'),
    ('THA05112TN', N'Nhân thọ', '9510', '2027-05-11'),
    ('ANH98191KH', N'Sức khỏe', '3691', '2026-08-01'),
    ('MOT90052BD', N'Tai nạn', '8520', '2029-03-15'),
    ('TAM85134PT', N'Nhân thọ', '1478', '2028-04-10'),
    ('THI75018MN', N'Sức khỏe', '9632', '2025-07-07'),
    ('DAN00184SG', N'Tai nạn', '2587', '2027-09-20'),
    ('THU87012MN', N'Nhân thọ', '7530', '2026-11-29'),
    ('SON64122TP', N'Sức khỏe', '1598', '2028-12-31'),
    ('BAO11031CF', N'Tai nạn', '4862', '2025-04-15'),
    ('MIN05178HN', N'Nhân thọ', '0246', '2029-01-18'),
    ('HIE98151KT', N'Sức khỏe', '1359', '2026-02-15'),
    ('TRI90027BG', N'Tai nạn', '7536', '2027-07-30'),
    ('THU85144PT', N'Nhân thọ', '8521', '2028-10-20'),
    ('LAM05123HN', N'Sức khỏe', '6543', '2029-11-11'),
    ('PHH98134BT', N'Tai nạn', '9876', '2026-09-22'),
    ('THH90078DA', N'Nhân thọ', '4324', '2025-12-12'),
    ('QUY85167TC', N'Sức khỏe', '3210', '2026-08-30'),
    ('THH75049XY', N'Tai nạn', '5432', '2027-10-15'),
    ('MIN00129JK', N'Nhân thọ', '6780', '2028-05-05'),
    ('LAN92184PQ', N'Sức khỏe', '7891', '2029-03-31'),
    ('THI87056MN', N'Tai nạn', '1230', '2026-11-15'),
    ('SON64185ZR', N'Nhân thọ', '4567', '2025-10-25'),
    ('HAN11032CF', N'Sức khỏe', '8901', '2028-02-20'),
    ('KIM05145HN', N'Tai nạn', '5671', '2027-03-15'),
    ('THA98192QT', N'Nhân thọ', '2347', '2029-04-01'),
    ('CHI90056BD', N'Sức khỏe', '7894', '2026-06-29'),
    ('HUU85177KT', N'Tai nạn', '3214', '2025-05-12'),
    ('THU75011DC', N'Nhân thọ', '1358', '2028-12-25'),
    ('LAN92122DL', N'Sức khỏe', '4569', '2026-07-18'),
    ('HUU87067PT', N'Tai nạn', '7895', '2029-01-30'),
    ('SON64195BL', N'Nhân thọ', '3456', '2025-04-20'),
    ('HAI11077MN', N'Sức khỏe', '6781', '2028-09-15'),
    ('TAM98188HG', N'Tai nạn', '2341', '2027-12-10'),
    ('THI90045QT', N'Nhân thọ', '1238', '2026-03-05'),
    ('DUC85112LM', N'Sức khỏe', '4563', '2029-05-11'),
    ('THU75092PK', N'Tai nạn', '8907', '2028-01-01'),
    ('MIN00149TB', N'Nhân thọ', '3215', '2026-11-22'),
    ('VAN92166PH', N'Sức khỏe', '6548', '2025-08-08'),
    ('HIE87058NC', N'Tai nạn', '9873', '2029-06-30'),
    ('KHA64101FP', N'Nhân thọ', '1354', '2026-02-25'),
    ('HUU11045JW', N'Sức khỏe', '2584', '2027-03-30'),
    ('THO05130TN', N'Tai nạn', '7539', '2028-12-19'),
    ('HIE05188HN', N'Nhân thọ', '3695', '2025-07-01'),
    ('TAN98154QT', N'Sức khỏe', '8523', '2029-11-11'),
    ('PHU90029BG', N'Tai nạn', '1475', '2026-08-03'),
    ('MIN00130GH', N'Nhân thọ', '2581', '2028-10-12'),
    ('HAI90012PD', N'Sức khỏe', '1236', '2027-05-18'),
    ('DUC75039MH', N'Tai nạn', '4561', '2026-09-09'),
    ('SON64140JG', N'Nhân thọ', '7898', '2029-02-14'),
    ('BUI05123HJ', N'Sức khỏe', '3458', '2025-04-20'),
    ('LAM98110KT', N'Tai nạn', '5674', '2027-06-25'),
    ('HIE87014MT', N'Nhân thọ', '1237', '2028-03-19'),
    ('PHU90004BG', N'Sức khỏe', '4568', '2029-01-10'),
    ('ANH85012PT', N'Tai nạn', '7893', '2026-12-15'),
    ('THU75097YN', N'Nhân thọ', '2342', '2027-11-11'),
    ('DUC00123SG', N'Sức khỏe', '5672', '2028-08-18'),
    ('SON64145TP', N'Tai nạn', '8904', '2025-09-09'),
    ('BAO11022CF', N'Nhân thọ', '3219', '2029-04-25'),
    ('NHU05145DN', N'Sức khỏe', '6547', '2026-02-20'),
    ('KIM92123PQ', N'Tai nạn', '1476', '2028-10-15'),
    ('THA98110HG', N'Nhân thọ', '2586', '2027-05-05'),
    ('DUC87021KT', N'Sức khỏe', '9630', '2026-07-27'),
    ('HAI64129QP', N'Tai nạn', '8525', '2029-03-30'),
    ('PHU11015JW', N'Nhân thọ', '7538', '2028-12-12'),
    ('LAM98111KT', N'Sức khỏe', '3690', '2025-06-16'),
    ('SON64198TP', N'Tai nạn', '1596', '2029-11-22'),
    ('BAO11044CF', N'Nhân thọ', '7532', '2026-10-30'),
    ('NHU05199DN', N'Sức khỏe', '2585', '2027-04-18'),
    ('THA98130HG', N'Tai nạn', '6541', '2028-01-15'),
    ('DUC87030KT', N'Nhân thọ', '1472', '2025-08-22'),
    ('HAI64130QP', N'Sức khỏe', '9631', '2029-05-11'),
    ('PHU11016JW', N'Tai nạn', '8526', '2026-03-15'),
    ('THU05199HN', N'Nhân thọ', '7534', '2027-12-12'),
    ('LAM98112KT', N'Sức khỏe', '3698', '2028-10-20'),
    ('HUU11058CF', N'Tai nạn', '2583', '2025-11-18'),
    ('HUU92126QT', N'Nhân thọ', '0000', '2029-05-11')
GO
--DOANH THU THEO LOẠI HÌNH CÔNG TRÌNH
INSERT INTO DTTHEOLHCT (MALH, TENLH)
VALUES
	('TCT10', N'Tòa Chung Cư'),
	('NHX11', N'Nhà Xưởng'),
	('VTC12', N'Villa Thương Mại'),
	('CTN13', N'Công Trình Nhà'),
	('NCC14', N'Nhà Cao Cấp'),
	('KDC15', N'Khu Dân Cư'),
	('CCT16', N'Công Trình Công Cộng'),
	('CTH17', N'Công Trình Hạ Tầng'),
	('KHT18', N'Khu Hành Chính'),
	('TTM19', N'Trade Center'),
	('CCT20', N'Công Trình Thể Thao'),
	('VHD21', N'Văn Hóa Điện'),
	('TTC22', N'Trung Tâm Thương Mại'),
	('KHT23', N'Khu Nghỉ Dưỡng'),
	('CTK24', N'Công Trình Kiến Trúc'),
	('KHT25', N'Khu Học Tập'),
	('NCC26', N'Nhà Cấp 4'),
	('NCC27', N'Nhà Cấp 3'),
	('NCC28', N'Nhà Phố'),
	('NCC29', N'Biệt Thự'),
	('NCC30', N'Nhà Vườn'),
	('CTT31', N'Nhà Trọ'),
	('KDC32', N'Khu Dân Cư Cao Cấp'),
	('TTM33', N'Trung Tâm Thương Mại'),
	('CCT34', N'Công Trình Thủy Lợi'),
	('CTH35', N'Công Trình Đường Bộ');
GO
--THÔNG TIN LIÊN HỆ
INSERT INTO THONGTINLIENHE (MANV, SODT, DIACHI, FB, X, QUEQUAN) VALUES
    ('VAN90039BG', '0912345670', N'Phú Thọ', '1234567890', 'X-RND01', 19),
    ('MIN85180PT', '0912345671', N'Lạng Sơn', '2345678901', 'X-RND02', 12),
    ('CHI75011CD', '0912345672', N'Quảng Ninh', '3456789012', 'X-RND03', 14),
    ('NHU00192SG', '0912345673', N'Hải Phòng dùng cho ô tô', '4567890123', 'X-RND04', 15),
    ('QUY92111QT', '0912345674', N'Hải Phòng dùng cho xe máy', '5678901234', 'X-RND05', 16),
    ('HIE87056MN', '0912345675', N'Thái Bình', '6789012345', 'X-RND06', 17),
    ('TON64138TP', '0912345676', N'Nam Định', '7890123456', 'X-RND07', 18),
    ('BIS05143HN', '0912345677', N'Cao Bằng', '8901234567', 'X-RND08', 11),
    ('DUC98166QT', '0912345678', N'Thái Nguyên', '9012345678', 'X-RND09', 20),
    ('HAN90084BG', '0912345679', N'Yên Bái', '0123456789', 'X-RND10', 21),
    ('PHU85149PT', '0912345680', N'Tuyên Quang', '1234567890', 'X-RND11', 22),
    ('THU75087YN', '0912345681', N'Hà Giang', '2345678901', 'X-RND12', 23),
    ('KIM00162JL', '0912345682', N'Lào Cai', '3456789012', 'X-RND13', 24),
    ('THO92114PH', '0912345683', N'Lai Châu', '4567890123', 'X-RND14', 25),
    ('DUC87043KT', '0912345684', N'Sơn La', '5678901234', 'X-RND15', 26),
    ('HAI64127LP', '0912345685', N'Điện Biên', '6789012345', 'X-RND16', 27),
    ('KHA11069FH', '0912345686', N'Hòa Bình', '7890123456', 'X-RND17', 28),
    ('THA05112TN', '0912345687', N'Hà Nội', '8901234567', 'X-RND18', 29),
    ('ANH98191KH', '0912345688', N'Hải Dương', '9012345678', 'X-RND19', 34),
    ('MOT90052BD', '0912345689', N'Ninh Bình', '0123456789', 'X-RND20', 35),
    ('TAM85134PT', '0912345690', N'Thanh Hóa', '1234567890', 'X-RND21', 36),
    ('THI75018MN', '0912345691', N'Nghệ An', '2345678901', 'X-RND22', 37),
    ('DAN00184SG', '0912345692', N'Hà Tĩnh', '3456789012', 'X-RND23', 38),
    ('THU87012MN', '0912345693', N'Đà Nẵng', '4567890123', 'X-RND24', 43),
    ('SON64122TP', '0912345694', N'ĐắkLak', '5678901234', 'X-RND25', 47),
    ('BAO11031CF', '0912345695', N'Đắc Nông', '6789012345', 'X-RND26', 48),
    ('MIN05178HN', '0912345696', N'Lâm Đồng', '7890123456', 'X-RND27', 49),
    ('HIE98151KT', '0912345697', N'TPHCM', '8901234567', 'X-RND28', 50),
    ('TRI90027BG', '0912345698', N'TPHCM', '9012345678', 'X-RND29', 52),
    ('THU85144PT', '0912345699', N'TPHCM', '0123456789', 'X-RND30', 51),
    ('LAM05123HN', '0912345700', N'Bến Tre', '1234567891', 'X-RND31', 71),
    ('PHH98134BT', '0912345701', N'Vũng Tàu', '2345678902', 'X-RND32', 72),
    ('THH90078DA', '0912345702', N'Quảng Bình', '3456789013', 'X-RND33', 73),
    ('QUY85167TC', '0912345703', N'Quảng Trị', '4567890124', 'X-RND34', 74),
    ('THH75049XY', '0912345704', N'Huế', '5678901235', 'X-RND35', 75),
    ('MIN00129JK', '0912345705', N'Quảng Ngãi', '6789012346', 'X-RND36', 76),
    ('LAN92184PQ', '0912345706', N'Bình Định', '7890123457', 'X-RND37', 77),
    ('THI87056MN', '0912345707', N'Phú Yên', '8901234568', 'X-RND38', 78),
    ('SON64185ZR', '0912345708', N'Nha Trang', '9012345679', 'X-RND39', 79),
    ('HAN11032CF', '0912345709', N'Gia Lai', '0123456780', 'X-RND40', 81),
    ('KIM05145HN', '0912345710', N'Kon Tum', '1234567891', 'X-RND41', 82),
    ('THA98192QT', '0912345711', N'Sóc Trăng', '2345678902', 'X-RND42', 83),
    ('CHI90056BD', '0912345712', N'Trá Vinh', '3456789013', 'X-RND43', 84),
    ('HUU85177KT', '0912345713', N'Ninh Thuận', '4567890124', 'X-RND44', 85),
    ('THU75011DC', '0912345714', N'Bình Thuận', '5678901235', 'X-RND45', 86),
    ('LAN92122DL', '0912345715', N'Vĩnh Phúc', '6789012346', 'X-RND46', 88),
    ('HUU87067PT', '0912345716', N'Hưng Yên', '7890123457', 'X-RND47', 89),
    ('SON64195BL', '0912345717', N'Hà Nam', '8901234568', 'X-RND48', 90),
    ('HAI11077MN', '0912345718', N'Quảng Nam', '9012345679', 'X-RND49', 92),
    ('TAM98188HG', '0912345719', N'Bình Phước', '0123456780', 'X-RND50', 93),
    ('THI90045QT', '0912345720', N'Bạc Liêu', '1234567891', 'X-RND51', 94),
    ('DUC85112LM', '0912345721', N'Hậu Giang', '2345678902', 'X-RND52', 95),
    ('THU75092PK', '0912345722', N'Bắc Cạn', '3456789013', 'X-RND53', 97),
    ('MIN00149TB', '0912345723', N'Bắc Giang', '4567890124', 'X-RND54', 98),
    ('VAN92166PH', '0912345724', N'Bắc Ninh', '5678901235', 'X-RND55', 99),
    ('HIE87058NC', '0912345725', N'Hà Tĩnh', '6789012346', 'X-RND56', 38),
    ('KHA64101FP', '0912345726', N'Đà Nẵng', '7890123457', 'X-RND57', 43),
    ('HUU11045JW', '0912345727', N'Hải Dương', '8901234568', 'X-RND58', 34),
    ('THO05130TN', '0912345728', N'Ninh Bình', '8901234569', 'X-RND59', 35),
    ('HIE05188HN', '0912345729', N'Bến Tre', '9012345670', 'X-RND60', 71),
    ('TAN98154QT', '0912345730', N'Vũng Tàu', '0123456781', 'X-RND61', 72),
    ('PHU90029BG', '0912345731', N'Quảng Bình', '1234567892', 'X-RND62', 73),
    ('MIN00130GH', '0912345732', N'Quảng Trị', '2345678903', 'X-RND63', 74),
    ('HAI90012PD', '0912345733', N'Huế', '3456789014', 'X-RND64', 75),
    ('DUC75039MH', '0912345734', N'Quảng Ngãi', '4567890125', 'X-RND65', 76),
    ('SON64140JG', '0912345735', N'Bình Định', '5678901236', 'X-RND66', 77),
    ('BUI05123HJ', '0912345736', N'Phú Yên', '6789012347', 'X-RND67', 78),
    ('LAM98110KT', '0912345737', N'Nha Trang', '7890123458', 'X-RND68', 79),
    ('HIE87014MT', '0912345738', N'Gia Lai', '8901234569', 'X-RND69', 81),
    ('PHU90004BG', '0912345739', N'Kon Tum', '9012345670', 'X-RND70', 82),
    ('ANH85012PT', '0912345740', N'Sóc Trăng', '0123456781', 'X-RND71', 83),
    ('THU75097YN', '0912345741', N'Trá Vinh', '1234567892', 'X-RND72', 84),
    ('DUC00123SG', '0912345742', N'Ninh Thuận', '2345678903', 'X-RND73', 85),
    ('SON64145TP', '0912345743', N'Bình Thuận', '3456789014', 'X-RND74', 86),
    ('BAO11022CF', '0912345744', N'Vĩnh Phúc', '4567890125', 'X-RND75', 88),
    ('NHU05145DN', '0912345745', N'Hưng Yên', '5678901236', 'X-RND76', 89),
    ('KIM92123PQ', '0912345746', N'Hà Nam', '6789012347', 'X-RND77', 90),
    ('THA98110HG', '0912345747', N'Quảng Nam', '7890123458', 'X-RND78', 92),
    ('DUC87021KT', '0912345748', N'Bình Phước', '8901234569', 'X-RND79', 93),
    ('HAI64129QP', '0912345749', N'Bạc Liêu', '9012345670', 'X-RND80', 94),
    ('PHU11015JW', '0912345750', N'Hậu Giang', '0123456781', 'X-RND81', 95),
    ('LAM98111KT', '0912345751', N'Bắc Cạn', '1234567892', 'X-RND82', 97),
    ('SON64198TP', '0912345752', N'Bắc Giang', '2345678903', 'X-RND83', 98),
    ('BAO11044CF', '0912345753', N'Bắc Ninh', '3456789014', 'X-RND84', 99),
    ('NHU05199DN', '0912345754', N'Đà Nẵng', '4567890125', 'X-RND85', 43),
    ('THA98130HG', '0912345755', N'Hải Dương', '5678901236', 'X-RND86', 34),
    ('DUC87030KT', '0912345756', N'Ninh Bình', '6789012347', 'X-RND87', 35),
    ('HAI64130QP', '0912345757', N'Hà Giang', '7890123458', 'X-RND88', 23),
    ('PHU11016JW', '0912345758', N'Lai Châu', '8901234569', 'X-RND89', 25),
    ('THU05199HN', '0912345759', N'Lào Cai', '9012345670', 'X-RND90', 24),
    ('LAM98112KT', '0912345760', N'TháI Bình', '0123456781', 'X-RND91', 17),
    ('HUU11058CF', '0912345761', N'Nam Định', '1234567892', 'X-RND92', 18),
    ('HUU92126QT', '0912345762', N'Quảng Ngãi', '2345678903', 'X-RND93', 76)
GO
--BIẾN ĐỘNG THỊ TRƯỜNG
INSERT INTO BIENDONGTHITRUONGTHEONAM (THOIGIAN, HSTHITRUONG) 
VALUES
	('2024-12-15', 0.5),
	('2025-01-25', 1.2),
	('2026-03-10', 1.7),
	('2025-07-05', 0.3),
	('2025-11-01', 1.4),
	('2024-10-20', 0.9),
	('2024-11-15', 0.6),
	('2026-02-05', 1.0),
	('2025-02-20', 1.8),
	('2024-12-05', 0.2),
	('2025-08-25', 1.4),
	('2024-10-10', 0.1),
	('2025-04-15', 1.6),
	('2026-05-15', 0.7),
	('2026-09-25', 1.3),
	('2024-11-05', 0.4),
	('2025-03-25', 1.9),
	('2024-12-20', 1.1),
	('2025-06-01', 0.8),
	('2026-01-10', 0.5),
	('2026-08-05', 0.3),
	('2025-10-15', 1.5),
	('2025-09-05', 1.2),
	('2026-11-15', 0.6),
	('2025-05-25', 1.0),
	('2026-04-10', 1.8),
	('2025-02-10', 0.9),
	('2026-12-01', 1.4),
	('2025-07-15', 0.2),
	('2025-09-15', 1.3),
	('2026-06-20', 1.0),
	('2024-10-30', 1.6),
	('2026-03-20', 0.4),
	('2025-12-10', 0.7),
	('2024-11-25', 1.3),
	('2025-03-05', 0.8),
	('2026-07-05', 1.9),
	('2025-10-10', 0.1),
	('2024-12-25', 1.5),
	('2026-06-05', 0.8),
	('2025-04-25', 0.4),
	('2026-08-15', 0.3),
	('2025-01-05', 1.2),
	('2026-09-10', 1.0),
	('2025-11-05', 1.6),
	('2026-02-15', 0.9),
	('2025-08-05', 1.7),
	('2025-01-15', 0.2),
	('2026-10-25', 1.4),
	('2024-10-05', 0.6),
	('2026-11-01', 0.3),
	('2025-05-05', 1.1),
	('2026-12-20', 1.8)
GO
--RỦI RO
INSERT INTO RUIRO (MARR, TENRR, HESORR) VALUES
	('XAY10', 'Xây dựng', 1.5),
	('TAI15', 'Tài chính', 2.3),
	('ANH20', 'An toàn', 3.1),
	('PHA25', 'Pháp lý', 1.8),
	('CHAT30', 'Chất lượng', 4.0),
	('MOI35', 'Môi trường', 2.1),
	('TIEN40', 'Tiến độ', 3.6),
	('NHAN45', 'Nhân sự', 1.9),
	('THIET50', 'Thiết bị', 4.5),
	('NHA55', 'Nhà thầu', 3.8),
	('VAT60', 'Vật liệu', 2.7),
	('THIETKE65', 'Thiết kế', 1.4),
	('THICONG70', 'Thi công', 3.2),
	('BAO75', 'Bảo trì', 2.9),
	('KIEM80', 'Kiểm tra', 4.1),
	('BAOHIEM85', 'Bảo hiểm', 1.2),
	('ANHUNG90', 'Ảnh hưởng', 5.0),
	('CHIPHIEU95', 'Chi phí', 3.5),
	('THI10', 'Thiên tai', 4.2),
	('LUQ15', 'Lũ quét', 3.8),
	('BAO20', 'Bão', 2.9),
	('NGH25', 'Ngập nước', 1.5),
	('DONG30', 'Động đất', 4.7),
	('HONG35', 'Hỏa hoạn', 3.3),
	('GION40', 'Gió mạnh', 1.6),
	('NANG45', 'Nắng nóng', 2.5),
	('SANG50', 'Sạt lở', 3.1),
	('BOC55', 'Bốc hơi nước', 2.2),
	('DONG60', 'Đợt lạnh', 1.4),
	('KHAN65', 'Khô hạn', 4.0),
	('XUAN70', 'Xuân lũ', 3.7),
	('MUA75', 'Mưa lớn', 2.8)
GO
--NHÂN THÂN
INSERT INTO NHANTHAN (MANV, TENNT, DIENTHOAI, DIACHI, QUANHE) VALUES
	('VAN90039BG', N'Nguyễn Văn', '0987654321', N'123 Nguyễn Trãi, HCM', N'VỢ'),
	('MIN85180PT', N'Trần Minh', '0123456789', N'456 Lê Lai, HN', N'CHỒNG'),
	('CHI75011CD', N'Lê Thị', '0765432190', N'789 Trường Sơn, DN', N'BA'),
	('NHU00192SG', N'Phạm Duy', '0934567890', N'321 Hoàng Hoa Thám, HCM', N'MẸ'),
	('QUY92111QT', N'Nguyễn Hữu', '0834567890', N'654 Nguyễn Văn Cừ, HN', N'ANH'),
	('HIE87056MN', N'Vũ Hoàng', '0998765432', N'987 Hoàng Sa, DN', N'CHỊ'),
	('TON64138TP', N'Ngô Thi', '0909876543', N'159 Lê Duẩn, HCM', N'EM'),
	('BIS05143HN', N'Vũ Minh', '0812345678', N'753 Trần Phú, HN', N'VỢ'),
	('DUC98166QT', N'Nguyễn Thanh', '0765981234', N'258 Nguyễn Thị Minh Khai, DN', N'CHỒNG'),
	('HAN90084BG', N'Trần Văn', '0956123456', N'789 Lê Lai, HN', N'BA'),
	('PHU85149PT', N'Lê Thị', '0923456789', N'123 Trường Chinh, HCM', N'MẸ'),
	('THU75087YN', N'Phạm Minh', '0789123456', N'456 Nguyễn Bình Khiêm, DN', N'ANH'),
	('KIM00162JL', N'Nguyễn Thị', '0843216789', N'654 Lý Thái Tổ, HN', N'CHỊ'),
	('THO92114PH', N'Nguyễn Văn', '0901234567', N'321 Trần Hưng Đạo, HCM', N'EM'),
	('DUC87043KT', N'Lê Quốc', '0965432190', N'159 Hoàng Văn Thụ, DN', N'VỢ'),
	('HAI64127LP', N'Trần Thanh', '0798765432', N'753 Lê Văn Sỹ, HN', N'CHỒNG'),
	('KHA11069FH', N'Vũ Anh', '0981234567', N'258 Nguyễn Trãi, DN', N'BA'),
	('THA05112TN', N'Bùi Văn', '0912345678', N'654 Hoàng Hoa Thám, HCM', N'MẸ'),
	('ANH98191KH', N'Nguyễn Hồng', '0956789123', N'321 Trường Sơn, HN', N'ANH'),
	('MOT90052BD', N'Phạm Thị', '0876543210', N'456 Lê Duẩn, DN', N'CHỊ'),
	('TAM85134PT', N'Lê Minh', '0801234567', N'159 Nguyễn Văn Cừ, HCM', N'EM'),
	('THI75018MN', N'Nguyễn Vũ', '0934567891', N'789 Hoàng Sa, HN', N'VỢ'),
	('DAN00184SG', N'Trần Quốc', '0743219876', N'321 Lê Lai, DN', N'CHỒNG'),
	('THU87012MN', N'Vũ Hoàng', '0456789123', N'654 Nguyễn Thị Minh Khai, HCM', N'BA'),
	('SON64122TP', N'Bùi Thị', '0678901234', N'789 Trần Phú, HN', N'MẸ'),
	('BAO11031CF', N'Nguyễn Văn', '0789012345', N'258 Hoàng Văn Thụ, DN', N'ANH'),
	('MIN05178HN', N'Phạm Ngọc', '0345678912', N'123 Nguyễn Trãi, HCM', N'CHỊ'),
	('HIE98151KT', N'Lê Đình', '0956123457', N'456 Lê Lai, HN', N'EM'),
	('TRI90027BG', N'Nguyễn Minh', '0923456780', N'789 Trường Sơn, DN', N'VỢ'),
	('THU85144PT', N'Trần Hữu', '0834567891', N'321 Hoàng Hoa Thám, HCM', N'CHỒNG'),
	('LAM05123HN', N'Vũ Văn', '0909876544', N'654 Nguyễn Văn Cừ, HN', N'BA'),
	('PHH98134BT', N'Bùi Quốc', '0765432191', N'159 Lê Duẩn, DN', N'MẸ'),
	('THH90078DA', N'Nguyễn Thành', '0998765433', N'321 Trần Hưng Đạo, HCM', N'ANH'),
	('QUY85167TC', N'Phạm Minh', '0789012341', N'258 Hoàng Sa, DN', N'CHỊ'),
	('THH75049XY', N'Lê Hồng', '0678901235', N'654 Lê Lai, HN', N'EM'),
	('MIN00129JK', N'Nguyễn Văn', '0923456781', N'123 Nguyễn Bình Khiêm, HCM', N'VỢ'),
	('LAN92184PQ', N'Trần Đình', '0901234568', N'456 Nguyễn Thị Minh Khai, DN', N'CHỒNG'),
	('THI87056MN', N'Vũ Minh', '0912345679', N'789 Hoàng Hoa Thám, HN', N'BA'),
	('SON64185ZR', N'Bùi Văn', '0789012342', N'321 Trường Sơn, HCM', N'MẸ'),
	('HAN11032CF', N'Nguyễn Quốc', '0956789124', N'654 Lê Lai, DN', N'ANH'),
	('KIM05145HN', N'Phạm Hữu', '0834567892', N'258 Hoàng Văn Thụ, HN', N'CHỊ'),
	('THA98192QT', N'Lê Thành', '0901234569', N'159 Nguyễn Trãi, DN', N'EM'),
	('CHI90056BD', N'Nguyễn Văn', '0789012343', N'321 Hoàng Hoa Thám, HCM', N'VỢ'),
	('HUU85177KT', N'Trần Ngọc', '0678901236', N'456 Lê Duẩn, DN', N'CHỒNG'),
	('THU75011DC', N'Vũ Văn', '0987654322', N'789 Nguyễn Văn Cừ, HN', N'BA'),
	('LAN92122DL', N'Bùi Quốc', '0965432192', N'123 Trường Sơn, HCM', N'MẸ'),
	('HUU87067PT', N'Nguyễn Hữu', '0934567893', N'258 Hoàng Sa, DN', N'ANH'),
	('SON64195BL', N'Phạm Văn', '0909876545', N'654 Lê Lai, HN', N'CHỊ'),
	('HAI11077MN', N'Trần Hoàng', '0998765434', N'321 Nguyễn Thị Minh Khai, HCM', N'EM'),
	('TAM98188HG', N'Vũ Anh', '0789012344', N'753 Trần Phú, DN', N'VỢ'),
	('THI90045QT', N'Nguyễn Văn', '0876543219', N'159 Hoàng Hoa Thám, HN', N'CHỒNG'),
	('DUC85112LM', N'Phạm Hùng', '0765432193', N'321 Lê Lai, DN', N'BA'),
	('THU75092PK', N'Lê Văn', '0934567894', N'654 Nguyễn Văn Cừ, HCM', N'MẸ'),
	('MIN00149TB', N'Nguyễn Hòa', '0901234570', N'789 Hoàng Sa, DN', N'ANH'),
	('VAN92166PH', N'Trần Đức', '0856789123', N'258 Hoàng Văn Thụ, HN', N'CHỊ'),
	('HIE87058NC', N'Vũ Minh', '0998765435', N'321 Trường Sơn, HCM', N'VỢ'),
	('KHA64101FP', N'Nguyễn Khánh', '0789012345', N'456 Lê Lai, DN', N'CHỒNG'),
	('HUU11045JW', N'Phạm Đại', '0765432194', N'789 Nguyễn Thị Minh Khai, HN', N'BA'),
	('THO05130TN', N'Vũ Đình', '0901234560', N'321 Hoàng Hoa Thám, DN', N'MẸ'),
	('HIE05188HN', N'Bùi Thế', '0998765436', N'258 Hoàng Sa, HCM', N'ANH'),
	('TAN98154QT', N'Nguyễn Tiến', '0856789124', N'654 Lê Duẩn, HN', N'CHỊ'),
	('PHU90029BG', N'Phạm Thọ', '0987654323', N'123 Trần Phú, DN', N'EM')
GO
--THÔNG TIN SỨC KHỎE
INSERT INTO THONGTINSUCKHOE (MANV, CHIEUCAO, CANNANG, TIENSUBENH, THILUCTREN10, NGAYCAPNHAT) 
VALUES
    ('VAN90039BG', 170, 65, N'Không', 8, '2024-01-15'),
    ('MIN85180PT', 168, 60, N'Tiểu đường', 7, '2024-02-20'),
    ('CHI75011CD', 175, 70, N'Không', 9, '2024-03-05'),
    ('NHU00192SG', 160, 50, N'Đau dạ dày', 6, '2024-04-10'),
    ('QUY92111QT', 172, 68, N'Huyết áp cao', 5, '2024-05-15'),
    ('HIE87056MN', 180, 80, N'Viêm gan B', 10, '2024-06-25'),
    ('TON64138TP', 169, 64, N'Không', 7, '2024-07-30'),
    ('BIS05143HN', 173, 75, N'Tiểu đường', 9, '2024-08-10'),
    ('DUC98166QT', 171, 66, N'Không', 8, '2024-09-15'),
    ('HAN90084BG', 165, 55, N'Huyết áp thấp', 6, '2024-10-01'),
    ('PHU85149PT', 177, 73, N'Rối loạn tiêu hóa', 8, '2024-11-05'),
    ('THU75087YN', 176, 74, N'Không', 10, '2024-12-20'),
    ('KIM00162JL', 162, 52, N'Tiểu đường', 5, '2024-01-12'),
    ('THO92114PH', 178, 76, N'Không', 9, '2024-02-28'),
    ('DUC87043KT', 164, 54, N'Viêm xoang', 6, '2024-03-18'),
    ('HAI64127LP', 166, 59, N'Huyết áp cao', 7, '2024-04-22'),
    ('KHA11069FH', 169, 65, N'Không', 4, '2024-05-30'),
    ('THA05112TN', 172, 70, N'Thoái hóa khớp', 5, '2024-06-15'),
    ('ANH98191KH', 165, 58, N'Huyết áp thấp', 7, '2024-07-12'),
    ('MOT90052BD', 176, 72, N'Không', 9, '2024-08-20'),
    ('TAM85134PT', 170, 64, N'Viêm phổi', 6, '2024-09-28'),
    ('THI75018MN', 168, 61, N'Không', 4, '2024-10-14'),
    ('DAN00184SG', 171, 67, N'Không', 8, '2024-11-01'),
    ('THU87012MN', 175, 69, N'Huyết áp cao', 9, '2024-12-30'),
    ('SON64122TP', 173, 74, N'Đau dạ dày', 10, '2024-01-20'),
    ('BAO11031CF', 162, 53, N'Không', 6, '2024-02-12'),
    ('MIN05178HN', 169, 66, N'Suy giáp', 5, '2024-03-25'),
    ('HIE98151KT', 167, 62, N'Viêm gan B', 7, '2024-04-17'),
    ('TRI90027BG', 174, 71, N'Huyết áp cao', 9, '2024-05-11'),
    ('THU85144PT', 175, 74, N'Thoái hóa cột sống', 10, '2024-06-04'),
    ('LAM05123HN', 170, 68, N'Không', 8, '2024-07-15'),
    ('PHH98134BT', 168, 60, N'Rối loạn tiêu hóa', 6, '2024-08-21'),
    ('THH90078DA', 171, 65, N'Huyết áp thấp', 7, '2024-09-10'),
    ('QUY85167TC', 166, 56, N'Tiểu đường', 4, '2024-10-02'),
    ('THH75049XY', 167, 62, N'Không', 9, '2024-11-09'),
    ('MIN00129JK', 174, 70, N'Huyết áp cao', 10, '2024-12-16'),
    ('LAN92184PQ', 172, 69, N'Suy tim', 7, '2024-01-23'),
    ('THI87056MN', 169, 65, N'Không', 6, '2024-02-14'),
    ('SON64185ZR', 171, 67, N'Viêm xoang', 8, '2024-03-29'),
    ('HAN11032CF', 173, 72, N'Huyết áp thấp', 9, '2024-04-04'),
    ('KIM05145HN', 175, 75, N'Tiểu đường', 10, '2024-05-29'),
    ('THA98192QT', 168, 64, N'Không', 7, '2024-06-11'),
    ('CHI90056BD', 166, 61, N'Viêm phổi', 5, '2024-07-20'),
    ('HUU85177KT', 170, 66, N'Huyết áp cao', 8, '2024-08-01'),
    ('THU75011DC', 172, 68, N'Không', 9, '2024-09-30'),
    ('LAN92122DL', 174, 70, N'Không', 7, '2024-10-08'),
    ('HUU87067PT', 169, 65, N'Tiểu đường', 6, '2024-11-11'),
    ('SON64195BL', 167, 63, N'Huyết áp thấp', 5, '2024-12-22'),
    ('HAI11077MN', 171, 69, N'Không', 6, '2024-01-14'),
    ('TAM98188HG', 167, 64, N'Không', 8, '2024-02-20'),
    ('THI90045QT', 176, 80, N'Không', 9, '2024-03-16'),
    ('DUC85112LM', 173, 71, N'Đau dạ dày', 8, '2024-04-21'),
    ('THU75092PK', 169, 65, N'Không', 7, '2024-05-25'),
    ('MIN00149TB', 164, 62, N'Không', 6, '2024-06-30'),
    ('VAN92166PH', 175, 75, N'Rối loạn lipid máu', 9, '2024-07-14'),
    ('HIE87058NC', 167, 60, N'Không', 8, '2024-08-18'),
    ('KHA64101FP', 168, 62, N'Không', 5, '2024-09-12'),
    ('HUU11045JW', 172, 69, N'Thiếu canxi', 7, '2024-10-05'),
    ('THO05130TN', 178, 82, N'Không', 9, '2024-11-01'),
    ('HIE05188HN', 166, 61, N'Không', 7, '2024-12-08'),
    ('TAN98154QT', 173, 68, N'Không', 6, '2024-01-25'),
    ('PHU90029BG', 175, 70, N'Không', 10, '2024-02-10'),
    ('MIN00130GH', 168, 66, N'Không', 5, '2024-03-14'),
    ('HAI90012PD', 170, 65, N'Không', 7, '2024-04-09'),
    ('DUC75039MH', 176, 78, N'Không', 8, '2024-05-19'),
    ('SON64140JG', 171, 67, N'Đau khớp', 6, '2024-06-23'),
    ('BUI05123HJ', 173, 71, N'Không', 7, '2024-07-27'),
    ('LAM98110KT', 170, 68, N'Thiếu vitamin D', 9, '2024-08-29'),
    ('HIE87014MT', 172, 70, N'Không', 8, '2024-09-18'),
    ('PHU90004BG', 169, 65, N'Viêm họng', 6, '2024-10-23'),
    ('ANH85012PT', 175, 74, N'Không', 9, '2024-11-02'),
    ('HAI64129QP', 174, 72, N'Không', 8, '2024-10-20')
GO

--DOANH THU THEO DỊCH VỤ
INSERT INTO DTDICHVU (MAKH, MAKV, LHDICHVU, NGAYSDDV, GIACADUTINH) 
VALUES
	('CN000010', '11', N'BẢO TRÌ', '2024-10-01', 250000.00),
	('CN000011', '25', N'SƠN NHÀ', '2023-11-02', 500000.00),
	('CN000012', '40', N'XÂY DỰNG', '2025-01-03', 750000.00),
	('CN000013', '70', N'CẢI TẠO', '2026-03-04', 1000000.00),
	('CN000014', '18', N'SỬA CHỮA', '2024-05-05', 1500000.00),
	('CN000015', '36', N'XÂY DỰNG', '2023-07-11', 1200000.00),
	('CN000016', '16', N'BẢO TRÌ', '2024-10-12', 1300000.00),
	('CN000020', '61', N'VỆ SINH', '2025-10-16', 300000.00),
	('CN000022', '11', N'BẢO DƯỠNG', '2026-01-24', 2000000.00),
	('CN000023', '62', N'THI CÔNG', '2025-02-25', 1900000.00),
	('CN000025', '34', N'SƠN NHÀ', '2024-06-27', 1600000.00),
	('DN000010', '33', N'BẢO DƯỠNG', '2023-08-06', 200000.00),
	('DN000011', '29', N'THI CÔNG', '2026-09-07', 300000.00),
	('DN000012', '14', N'LẮP ĐẶT', '2024-12-08', 400000.00),
	('DN000014', '52', N'TƯ VẤN', '2025-06-10', 900000.00),
	('DN000015', '57', N'BẢO DƯỠNG', '2023-02-17', 450000.00),
	('DN000016', '22', N'THI CÔNG', '2026-03-18', 700000.00),
	('DN000017', '12', N'LẮP ĐẶT', '2024-08-19', 1000000.00),
	('DN000018', '30', N'BẢO TRÌ', '2025-11-20', 750000.00),
	('DN000019', '41', N'CẢI TẠO', '2023-12-21', 850000.00),
	('DN000021', '56', N'VỆ SINH', '2023-03-28', 500000.00),
	('DN000022', '15', N'TƯ VẤN', '2025-10-29', 450000.00),
	('DN000023', '21', N'BẢO TRÌ', '2024-09-30', 600000.00),
	('DN000025', '42', N'XÂY DỰNG', '2023-04-01', 800000.00),
	('DN000026', '70', N'CẢI TẠO', '2025-01-02', 900000.00),
	('DN000027', '88', N'BẢO DƯỠNG', '2026-11-03', 1500000.00),
	('DN000030', '44', N'VỆ SINH', '2024-05-06', 1100000.00),
	('DN000031', '48', N'TƯ VẤN', '2023-09-07', 1200000.00),
	('DN000032', '19', N'BẢO TRÌ', '2024-04-08', 900000.00),
	('DN000034', '55', N'XÂY DỰNG', '2025-05-10', 700000.00),
	('DN000036', '90', N'BẢO DƯỠNG', '2026-06-12', 500000.00),
	('DN000037', '38', N'THI CÔNG', '2024-05-13', 400000.00)
GO
--DOANH THU THEO KHU VỰC
INSERT INTO DTTHEOKV (MAKV, TENTINH, HESOKV) 
VALUES
	('11', N'Cao Bằng', 0.1),
	('12', N'Lạng Sơn', 0.2),
	('14', N'Quảng Ninh', 0.3),
	('15', N'Hải Phòng (Ô tô)', 0.4),
	('16', N'Hải Phòng (Xe máy)', 0.5),
	('17', N'Thái Bình', 0.6),
	('18', N'Nam Định', 0.7),
	('19', N'Phú Thọ', 0.8),
	('20', N'Thái Nguyên', 0.9),
	('21', N'Yên Bái', 1.0),
	('22', N'Tuyên Quang', 1.1),
	('23', N'Hà Giang', 1.2),
	('24', N'Lào Cai', 1.3),
	('25', N'Lai Châu', 1.4),
	('26', N'Sơn La', 1.5),
	('27', N'Điện Biên', 1.6),
	('28', N'Hòa Bình', 1.7),
	('29', N'Hà Nội', 1.8),
	('30', N'Hà Nội', 1.9),
	('31', N'Hà Nội', 2.0),
	('32', N'Hà Nội', 2.1),
	('33', N'Hà Nội', 2.2),
	('34', N'Hải Dương', 2.3),
	('35', N'Ninh Bình', 2.4),
	('36', N'Thanh Hóa', 2.5),
	('37', N'Nghệ An', 2.6),
	('38', N'Hà Tĩnh', 2.7),
	('39', N'Đà Nẵng', 2.8),
	('40', N'Quảng Nam', 2.9),
	('41', N'Quảng Ngãi', 3.0),
	('42', N'Bình Định', 2.5),
	('43', N'Khánh Hòa', 2.6),
	('44', N'Ninh Thuận', 2.7),
	('45', N'Bình Thuận', 2.8),
	('46', N'TP Hồ Chí Minh', 2.9),
	('47', N'Đắk Lắk', 3.0),
	('48', N'Đắk Nông', 2.8),
	('49', N'Lâm Đồng', 2.7),
	('50', N'TP Hồ Chí Minh', 2.6),
	('51', N'TP Hồ Chí Minh', 2.5),
	('52', N'TP Hồ Chí Minh', 2.4),
	('53', N'TP Hồ Chí Minh', 2.3),
	('54', N'TP Hồ Chí Minh', 2.2),
	('55', N'Đồng Nai', 2.1),
	('56', N'Bình Dương', 2.0),
	('57', N'Long An', 1.9),
	('58', N'Tiền Giang', 1.8),
	('59', N'Vĩnh Long', 1.7),
	('60', N'Cần Thơ', 1.6),
	('61', N'Đồng Tháp', 1.5),
	('62', N'An Giang', 1.4),
	('63', N'Kiên Giang', 1.3),
	('64', N'Cà Mau', 1.2),
	('65', N'Tây Ninh', 1.1),
	('66', N'Bến Tre', 1.0),
	('67', N'Vũng Tàu', 0.9),
	('68', N'Quảng Bình', 0.8),
	('69', N'Quảng Trị', 0.7),
	('70', N'Huế', 0.6),
	('71', N'Quảng Ngãi', 0.5),
	('72', N'Bình Định', 0.4),
	('73', N'Phú Yên', 0.3),
	('74', N'Nha Trang', 0.2),
	('75', N'Gia Lai', 0.1),
	('76', N'Kon Tum', 0.9),
	('77', N'Sóc Trăng', 0.8),
	('78', N'Trà Vinh', 0.7),
	('79', N'Ninh Thuận', 0.6),
	('80', N'Bình Thuận', 0.5),
	('81', N'Vĩnh Phúc', 0.4),
	('82', N'Hưng Yên', 0.3),
	('83', N'Hà Nam', 0.2),
	('84', N'Quảng Nam', 0.1),
	('85', N'Bình Phước', 0.5),
	('86', N'Bạc Liêu', 0.6),
	('87', N'Hậu Giang', 0.7),
	('88', N'Bắc Cạn', 0.8),
	('89', N'Bắc Giang', 0.9),
	('90', N'Bắc Ninh', 1.0);
GO
--ĐÁNH GIÁ TOÀN CỤC
INSERT INTO DANHGIATOANCUC (NGAYDANHGIA, MANV, DG_TRGPHG, DG_NGUOITRONGDUAN, DG_KHACHHANG, TRUNGBINH) 
VALUES
    ('2025-03-15', 'VAN90039BG', 8, 9, NULL, NULL),
    ('2024-01-29', 'MIN85180PT', 7, 8, 6, NULL),
    ('2026-02-14', 'CHI75011CD', 9, 8, 7, NULL),
    ('2025-04-11', 'NHU00192SG', 10, 9, NULL, NULL),
    ('2026-03-22', 'QUY92111QT', 6, 7, 5, NULL),
    ('2024-04-01', 'HIE87056MN', 8, 8, 9, NULL),
    ('2025-01-04', 'TON64138TP', 7, 8, 6, NULL),
    ('2026-02-01', 'BIS05143HN', 10, 9, 8, NULL),
    ('2025-04-18', 'DUC98166QT', 9, 8, 7, NULL),
    ('2024-01-10', 'HAN90084BG', 6, 7, 5, NULL),
    ('2026-02-22', 'PHU85149PT', 8, 9, 8, NULL),
    ('2025-04-15', 'THU75087YN', 10, 10, NULL, NULL),
    ('2024-01-20', 'KIM00162JL', 7, 8, NULL, NULL),
    ('2025-02-28', 'THO92114PH', 9, 10, NULL, NULL),
    ('2026-03-09', 'DUC87043KT', 6, 5, 7, NULL),
    ('2025-03-01', 'HAI64127LP', 8, 9, 9, NULL),
    ('2024-04-20', 'KHA11069FH', 10, 10, NULL, NULL),
    ('2025-01-21', 'THA05112TN', 8, 7, 6, NULL),
    ('2026-03-30', 'ANH98191KH', 7, 8, 7, NULL),
    ('2024-04-07', 'MOT90052BD', 6, 7, 5, NULL),
    ('2025-01-05', 'TAM85134PT', 9, 10, 8, NULL),
    ('2026-02-13', 'THI75018MN', 7, 6, 7, NULL),
    ('2025-03-12', 'DAN00184SG', 8, 9, NULL, NULL),
    ('2024-01-03', 'THU87012MN', 6, 5, 6, NULL),
    ('2025-03-05', 'SON64122TP', 8, 9, NULL, NULL),
    ('2026-02-25', 'BAO11031CF', 10, 9, 8, NULL),
    ('2025-04-25', 'MIN05178HN', 7, 8, 6, NULL),
    ('2024-01-31', 'HIE98151KT', 6, 7, 5, NULL),
    ('2025-03-27', 'TRI90027BG', 9, 10, 9, NULL),
    ('2026-02-20', 'THU85144PT', 8, 8, NULL, NULL),
    ('2024-04-14', 'LAM05123HN', 10, 9, 8, NULL),
    ('2025-02-16', 'PHH98134BT', 7, 8, 6, NULL),
    ('2026-01-27', 'THH90078DA', 6, 7, 5, NULL),
    ('2025-03-21', 'QUY85167TC', 9, 8, 7, NULL),
    ('2024-04-12', 'THH75049XY', 8, 9, NULL, NULL),
    ('2025-02-19', 'MIN00129JK', 7, 6, 5, NULL),
    ('2026-03-28', 'LAN92184PQ', 9, 9, 8, NULL),
    ('2024-01-22', 'THI87056MN', 6, 7, 5, NULL),
    ('2025-04-10', 'SON64185ZR', 8, 8, 9, NULL),
    ('2026-03-08', 'HAN11032CF', 7, 6, 7, NULL),
    ('2024-01-16', 'KIM05145HN', 9, 8, 7, NULL),
    ('2025-02-11', 'THA98192QT', 10, 10, NULL, NULL),
    ('2026-01-08', 'CHI90056BD', 7, 6, 5, NULL),
    ('2025-04-09', 'HUU85177KT', 8, 7, 6, NULL),
    ('2024-03-02', 'THU75011DC', 9, 10, 8, NULL),
    ('2025-04-17', 'LAN92122DL', 10, 9, NULL, NULL),
    ('2024-01-14', 'HUU87067PT', 6, 7, 5, NULL),
    ('2025-03-25', 'SON64195BL', 8, 9, 8, NULL),
    ('2026-02-05', 'HAI11077MN', 9, 8, 7, NULL),
    ('2025-03-20', 'TAM98188HG', 7, 8, 6, NULL),
    ('2024-02-02', 'THI90045QT', 8, 9, 7, NULL),
    ('2024-01-30', 'DUC85112LM', 10, 9, NULL, NULL),
    ('2025-03-18', 'THU75092PK', 8, 8, 9, NULL),
    ('2026-02-15', 'MIN00149TB', 7, 6, 5, NULL),
    ('2024-04-03', 'VAN92166PH', 9, 10, 8, NULL),
    ('2025-01-26', 'HIE87058NC', 10, 9, NULL, NULL),
    ('2024-01-23', 'KHA64101FP', 9, 8, 7, NULL),
    ('2026-02-10', 'HUU11045JW', 8, 9, 9, NULL),
    ('2025-03-11', 'THO05130TN', 6, 7, 5, NULL),
    ('2024-02-26', 'HIE05188HN', 7, 8, NULL, NULL),
    ('2025-01-18', 'TAN98154QT', 9, 10, 9, NULL),
    ('2025-04-05', 'PHU90029BG', 8, 9, 8, NULL),
    ('2026-03-19', 'MIN00130GH', 6, 5, 6, NULL),
    ('2025-04-02', 'HAI90012PD', 10, 10, 10, NULL),
    ('2024-01-24', 'DUC75039MH', 9, 8, 7, NULL),
    ('2025-03-29', 'SON64140JG', 7, 6, 5, NULL),
    ('2025-01-12', 'BUI05123HJ', 8, 9, 9, NULL),
    ('2026-02-06', 'LAM98110KT', 10, 10, NULL, NULL),
    ('2024-03-17', 'HIE87014MT', 9, 8, 7, NULL),
    ('2025-02-04', 'PHU90004BG', 7, 6, 5, NULL),
    ('2025-03-26', 'ANH85012PT', 8, 9, 8, NULL),
    ('2024-01-11', 'THU75097YN', 10, 9, 10, NULL),
    ('2025-02-18', 'DUC00123SG', 7, 8, 6, NULL),
    ('2025-03-07', 'SON64145TP', 9, 9, NULL, NULL),
    ('2024-01-09', 'BAO11022CF', 6, 5, 6, NULL),
    ('2025-02-09', 'NHU05145DN', 10, 10, 10, NULL),
    ('2024-01-28', 'KIM92123PQ', 9, 8, NULL, NULL),
    ('2025-04-16', 'THA98110HG', 8, 9, 9, NULL),
    ('2026-01-25', 'DUC87021KT', 7, 6, 6, NULL),
    ('2025-04-13', 'HAI64129QP', 8, 9, 8, NULL),
    ('2026-03-06', 'PHU11015JW', 6, 5, 5, NULL),
    ('2024-01-17', 'LAM98111KT', 8, 7, NULL, NULL),
    ('2025-03-31', 'SON64198TP', 9, 8, 7, NULL),
    ('2024-04-08', 'BAO11044CF', 7, 6, 6, NULL),
    ('2025-01-15', 'NHU05199DN', 10, 9, 9, NULL),
    ('2026-02-23', 'THA98130HG', 9, 10, 8, NULL),
    ('2025-03-04', 'DUC87030KT', 8, 8, 9, NULL),
    ('2025-01-09', 'HAI64130QP', 6, 5, 6, NULL),
    ('2025-02-20', 'PHU11016JW', 10, 10, 9, NULL),
    ('2024-01-30', 'THU05199HN', 7, 8, 6, NULL),
    ('2026-04-20', 'LAM98112KT', 8, 9, 7, NULL),
    ('2025-01-06', 'HUU11058CF', 6, 5, 5, NULL),
    ('2025-04-22', 'HUU92126QT', 10, 10, NULL, NULL),
    ('2026-02-07', 'SON64195BL', 9, 8, 7, NULL),
    ('2025-03-24', 'HAI11077MN', 6, 7, 6, NULL),
    ('2025-04-23', 'TAM98188HG', 8, 9, NULL, NULL),
    ('2024-01-20', 'THI90045QT', 7, 6, NULL, NULL),
    ('2025-03-08', 'DUC00123SG', 9, 8, 7, NULL),
    ('2025-04-26', 'SON64145TP', 6, 7, NULL, NULL),
    ('2025-01-31', 'BAO11031CF', 10, 9, 8, NULL),
    ('2026-01-18', 'HIE87058NC', 8, 9, 8, NULL)
GO
--DANH SÁCH CHUYÊN MÔN
INSERT INTO DSCHUYENMON (MACM, TENCM, CACKN, CACBC, CACNN)
VALUES 
	('XAY0000001', N'Quản lý dự án xây dựng', 'CA01', 'BC10', 'VIE0'),
	('KYX0000002', N'Kỹ sư xây dựng dân dụng', 'NH02', 'BC11', 'ENG1'),
	('THI0000003', N'Kỹ sư kết cấu', 'MT03', 'BC12', 'FRA2'),
	('CON0000004', N'Kỹ sư cơ điện', 'VL04', 'BC13', 'DEU3'),
	('CDA0000005', N'Chuyên viên an toàn lao động', 'DT05', 'BC14', 'JPN4'),
	('VTD0000006', N'Giám sát thi công', 'CT06', 'BC15', 'KOR5'),
	('XAY0000007', N'Kỹ sư giao thông', 'BT07', 'BC16', 'SPA6'),
	('KYX0000008', N'Kỹ sư thủy lợi', 'ĐH08', 'BC17', 'RUS7'),
	('THI0000009', N'Kỹ sư môi trường xây dựng', 'TN09', 'BC18', 'CHI8'),
	('CON0000010', N'Kiến trúc sư', 'KM10', 'BC19', 'ITA9'),
	('CDA0000011', N'Kỹ sư địa chất công trình', 'CL11', 'BC20', 'POR0'),
	('VTD0000012', N'Kỹ sư vật liệu xây dựng', 'TH12', 'BC23', 'HUN1'),
	('XAY0000013', N'Kỹ sư đo đạc và trắc địa', 'ĐT13', 'BC24', 'NED2'),
	('KYX0000014', N'Chuyên viên lập dự toán', 'BK14', 'BC25', 'SWE3'),
	('THI0000015', N'Chuyên viên thẩm định thiết kế', 'VL15', 'BC26', 'DAN4'),
	('CON0000016', N'Kỹ sư điện nước công trình', 'CP16', 'BC27', 'NOR5'),
	('CDA0000017', N'Quản lý chất lượng công trình', 'MN17', 'BC28', 'THA6'),
	('VTD0000018', N'Chuyên viên quy hoạch đô thị', 'BB18', 'BC29', 'FIN7'),
	('XAY0000019', N'Kỹ sư bảo trì công trình', 'DT19', 'BC32', 'IND8'),
	('KYX0000020', N'Chuyên viên tư vấn xây dựng', 'HT20', 'BC33', 'MAL9'),
	('THI0000021', N'Kỹ sư thiết kế hệ thống thoát nước', 'KT21', 'BC34', 'CZE0'),
	('CON0000022', N'Kỹ sư điện tử viễn thông', 'NL22', 'BC35', 'HEB1'),
	('CDA0000023', N'Chuyên viên hạ tầng đô thị', 'CN23', 'BC37', 'TUR2'),
	('VTD0000024', N'Chuyên viên kiến trúc cảnh quan', 'TT24', 'BC38', 'SLK3'),
	('XAY0000025', N'Chuyên viên kỹ thuật công trình ngầm', 'TR25', 'BC39', 'SLV4'),
	('KYX0000026', N'Chuyên viên vật liệu xây dựng', 'ND26', 'BC50', 'EST5'),
	('THI0000027', N'Kỹ sư xây dựng đường bộ', 'TL27', 'BC51', 'LIT6'),
	('CON0000028', N'Chuyên viên thẩm định quy hoạch', 'MC28', 'BC52', 'LAT7'),
	('CDA0000029', N'Kỹ sư khảo sát địa chất', 'BH29', 'BC53', 'BGR8'),
	('VTD0000030', N'Chuyên viên tư vấn đầu tư xây dựng', 'HP30', 'BC54', 'RUM9'),
	('XAY0000031', N'Chuyên viên cấp thoát nước đô thị', 'PT31', 'BC55', 'SRB0'),
	('KYX0000032', N'Chuyên viên hạ tầng kỹ thuật', 'HN32', 'BC56', 'CRO1'),
	('THI0000033', N'Chuyên viên phân tích chi phí xây dựng', 'CT33', 'BC57', 'GLG2'),
	('CON0000034', N'Kỹ sư vật liệu mới', 'TD34', 'BC58', 'BAS3'),
	('CDA0000035', N'Chuyên viên đánh giá tác động môi trường', 'CK35', 'BC59', 'WEL4'),
	('VTD0000036', N'Kỹ sư quản lý dự án công nghiệp', 'HT36', 'BC60', 'GLE5'),
	('XAY0000037', N'Chuyên viên quản lý quy hoạch', 'TN37', 'BC61', 'AMH6'),
	('KYX0000038', N'Kỹ sư an toàn xây dựng', 'SD38', 'BC62', 'KIS7'),
	('THI0000039', N'Kỹ sư kết cấu cầu đường', 'KT39', 'BC63', 'SWA8'),
	('CON0000040', N'Chuyên viên công nghệ xây dựng', 'CL40', 'BC80', 'TGL9'),
	('CDA0000041', N'Chuyên viên thiết kế cảnh quan', 'CC41', 'BC83', 'HAI0'),
	('VTD0000042', N'Kỹ sư hạ tầng giao thông', 'NC42', 'BC10', 'TWI1'),
	('XAY0000043', N'Chuyên viên thi công cơ khí', 'TT43', 'BC11', 'YOR2'),
	('KYX0000044', N'Chuyên viên vật liệu xây dựng bền vững', 'TX44', 'BC12', 'ZUL3'),
	('THI0000045', N'Kỹ sư thiết kế nội thất', 'HM45', 'BC13', 'FUL4'),
	('CON0000046', N'Chuyên viên quản lý dự án đô thị', 'NT46', 'BC14', 'NEP5'),
	('CDA0000047', N'Kỹ sư công trình đường sắt', 'GH47', 'BC15', 'BHO6'),
	('VTD0000048', N'Kỹ sư điện xây dựng', 'KQ48', 'BC16', 'GUJ7'),
	('XAY0000049', N'Kỹ sư bảo vệ môi trường xây dựng', 'TH49', 'BC17', 'MAR8'),
	('KYX0000050', N'Kỹ sư quản lý công trình thủy lợi', 'BC50', 'BC18', 'TEL9'),
	('THI0000051', N'Kỹ sư công trình thủy điện', 'MN51', 'BC19', 'TAM0'),
	('CON0000052', N'Kỹ sư kết cấu bê tông', 'TT52', 'BC20', 'VIE0'),
	('CDA0000053', N'Kỹ sư xây dựng công trình biển', 'ĐT53', 'BC23', 'ENG1'),
	('VTD0000054', N'Chuyên viên quản lý giao thông', 'KT54', 'BC24', 'FRA2'),
	('XAY0000055', N'Kỹ sư cơ sở hạ tầng giao thông', 'KN55', 'BC25', 'DEU3'),
	('KYX0000056', N'Chuyên viên an toàn lao động công trình', 'HN56', 'BC26', 'JPN4'),
	('THI0000057', N'Chuyên viên kỹ thuật công trình xây dựng', 'CL57', 'BC27', 'KOR5'),
	('CON0000058', N'Kỹ sư xây dựng nhà cao tầng', 'TN58', 'BC28', 'SPA6'),
	('CDA0000059', N'Kỹ sư tư vấn kỹ thuật xây dựng', 'MT59', 'BC29', 'RUS7'),
	('VTD0000060', N'Chuyên viên kỹ thuật hạ tầng công nghiệp', 'BT60', 'BC32', 'CHI8'),
	('XAY0000061', N'Chuyên viên vật liệu kết cấu', 'NM61', 'BC33', 'ITA9'),
	('KYX0000062', N'Kỹ sư thiết kế kiến trúc xây dựng', 'TL62', 'BC34', 'POR0'),
	('CON0000064', N'Kỹ sư bảo dưỡng công trình xây dựng', 'CT64', 'BC35', 'HUN1'),
	('CDA0000065', N'Chuyên viên quy hoạch giao thông', 'TT65', 'BC37', 'NED2'),
	('VTD0000066', N'Chuyên viên kỹ thuật điện nước', 'TN66', 'BC38', 'SWE3'),
	('XAY0000067', N'Chuyên viên kỹ thuật hạ tầng xây dựng', 'GD67', 'BC39', 'DAN4'),
	('KYX0000068', N'Chuyên viên dự toán công trình', 'KT68', 'BC50', 'NOR5'),
	('THI0000069', N'Chuyên viên quản lý dự án xây dựng dân dụng', 'TH69', 'BC51', 'THA6'),
	('CON0000070', N'Chuyên viên kiểm tra chất lượng công trình', 'CK70', 'BC52', 'FIN7'),
	('CDA0000071', N'Chuyên viên quy hoạch thủy lợi', 'TL71', 'BC53', 'IND8'),
	('VTD0000072', N'Kỹ sư quản lý môi trường đô thị', 'DT72', 'BC54', 'MAL9'),
	('XAY0000073', N'Chuyên viên kỹ thuật cơ sở hạ tầng', 'BL73', 'BC55', 'CZE0'),
	('KYX0000074', N'Chuyên viên lập kế hoạch xây dựng', 'BD74', 'BC56', 'HEB1'),
	('THI0000075', N'Kỹ sư công trình công nghiệp', 'HT75', 'BC57', 'TUR2'),
	('CON0000076', N'Chuyên viên giám sát thi công công trình', 'DT76', 'BC58', 'SLK3'),
	('CDA0000077', N'Kỹ sư kết cấu công nghiệp', 'TQ77', 'BC59', 'SLV4'),
	('VTD0000078', N'Kỹ sư hệ thống kỹ thuật hạ tầng', 'TN78', 'BC60', 'EST5'),
	('XAY0000079', N'Kỹ sư quản lý hệ thống điện', 'MN79', 'BC61', 'LIT6'),
	('KYX0000080', N'Chuyên viên giám sát hệ thống thoát nước', 'ND80', 'BC62', 'LAT7'),
	('THI0000081', N'Kỹ sư phát triển hạ tầng giao thông', 'CT81', 'BC63', 'BGR8'),
	('CON0000082', N'Chuyên viên kỹ thuật giao thông vận tải', 'CK82', 'BC80', 'RUM9'),
	('CDA0000083', N'Kỹ sư kiểm định công trình', 'TT83', 'BC83', 'SRB0'),
	('VTD0000084', N'Chuyên viên tư vấn xây dựng công nghiệp', 'TN84', 'BC10', 'CRO1'),
	('XAY0000085', N'Chuyên viên quy hoạch xây dựng đô thị', 'HT85', 'BC11', 'GLG2'),
	('KYX0000086', N'Kỹ sư xây dựng công trình cầu', 'CN86', 'BC12', 'BAS3'),
	('THI0000087', N'Chuyên viên thẩm định kỹ thuật xây dựng', 'TH87', 'BC13', 'WEL4'),
	('CON0000088', N'Chuyên viên kỹ thuật công trình hạ tầng', 'VN88', 'BC14', 'GLE5'),
	('CDA0000089', N'Kỹ sư quản lý xây dựng', 'VN89', 'BC15', 'AMH6'),
	('VTD0000090', N'Chuyên viên kiểm tra vật liệu xây dựng', 'CK90', 'BC16', 'KIS7'),
	('XAY0000091', N'Chuyên viên phát triển kỹ thuật xây dựng', 'BT91', 'BC17', 'SWA8'),
	('KYX0000092', N'Chuyên viên thiết kế kết cấu', 'TK92', 'BC18', 'TGL9'),
	('THI0000093', N'Chuyên viên nghiên cứu công nghệ xây dựng', 'TN93', 'BC19', 'HAI0'),
	('CON0000094', N'Kỹ sư hệ thống cơ khí công trình', 'KN94', 'BC20', 'TWI1'),
	('CDA0000095', N'Chuyên viên kiểm tra công trình xây dựng', 'KD95', 'BC23', 'YOR2'),
	('VTD0000096', N'Chuyên viên lập kế hoạch xây dựng hạ tầng', 'TT96', 'BC24', 'ZUL3'),
	('XAY0000097', N'Kỹ sư thiết kế hệ thống nước', 'MD97', 'BC25', 'FUL4'),
	('KYX0000098', N'Chuyên viên tư vấn hệ thống cấp thoát nước', 'TD98', 'BC26', 'NEP5'),
	('THI0000099', N'Chuyên viên quản lý kỹ thuật công trình', 'TH99', 'BC27', 'BHO6'),
	('CON0000100', N'Kỹ sư điều hành xây dựng', 'TN00', 'BC28', 'GUJ7')
GO 
--VỊ TRÍ CÔNG VIỆC
INSERT INTO VITRICONGVIEC (MACV, TENCV, MACM, HESOLUONG) 
VALUES
	('BKT030', N'Báo cáo kỹ thuật', 'VTD0000030', 1.8),
	('BKT041', N'Báo cáo thực hiện', 'CDA0000041', 3.4),
	('BKT057', N'Báo cáo môi trường', 'THI0000057', 3.6),
	('BKT067', N'Báo cáo tài chính', 'XAY0000067', 1.8),
	('BKT089', N'Báo cáo dự án', 'XAY0000085', 1.8),
	('BPT010', N'Lập báo cáo tiến độ', 'CON0000010', 1.2),
	('CCT048', N'Chỉ huy công trình cầu', 'VTD0000048', 4),
	('CHC016', N'Chỉ huy công trường', 'CON0000016', 4.4),
	('CHC036', N'Chỉ huy thi công', 'VTD0000036', 2.1),
	('CHC055', N'Chỉ huy thiết kế', 'XAY0000055', 4.1),
	('CHC073', N'Chỉ huy điều hành', 'XAY0000073', 4.1),
	('CHC095', N'Chỉ huy điều hành xây dựng', 'XAY0000091', 4.1),
	('DCQ004', N'Đánh giá chất lượng', 'CON0000004', 2.1),
	('DTT024', N'Đánh giá thiết kế', 'VTD0000024', 3.2),
	('DTT060', N'Đánh giá vật liệu', 'VTD0000060', 4.2),
	('DTT083', N'Đánh giá dự toán', 'XAY0000079', 3.2),
	('EHP018', N'Đánh giá hiệu suất', 'VTD0000018', 3.6),
	('EHP038', N'Đánh giá môi trường', 'KYX0000038', 1.2),
	('EHP050', N'Đánh giá hiệu quả', 'KYX0000050', 3.7),
	('EHP074', N'Đánh giá kỹ thuật', 'KYX0000074', 2),
	('EHP096', N'Đánh giá kỹ thuật công trình', 'KYX0000092', 2),
	('GAT012', N'Giám sát an toàn', 'VTD0000012', 2.7),
	('GAT032', N'Giám sát an toàn xây dựng', 'KYX0000032', 2.4),
	('GKT026', N'Giám sát công việc', 'KYX0000026', 2.6),
	('GKT051', N'Giám sát tiến độ', 'THI0000051', 2.2),
	('GKT069', N'Giám sát tiến trình', 'THI0000069', 4),
	('GKT085', N'Giám sát an toàn kỹ thuật', 'THI0000081', 2.6),
	('GKT091', N'Giám sát tiến độ công trình', 'THI0000087', 4),
	('GSC001', N'Giám sát công trường', 'XAY0000001', 2.4),
	('GTB044', N'Giám sát thi công đường', 'KYX0000044', 2.8),
	('GTB058', N'Giám sát công trình hạ tầng', 'CON0000058', 1.5),
	('GTC021', N'Giám sát công trình', 'THI0000021', 2.5),
	('GTC062', N'Giám sát quy hoạch', 'KYX0000062', 1.7),
	('GTC080', N'Giám sát công trình biển', 'CON0000076', 2.5),
	('GTC098', N'Giám sát công trình xây dựng', 'CON0000094', 2.5),
	('GTT006', N'Giám sát thi công', 'VTD0000006', 1.6),
	('GTT020', N'Giám sát thi công hạ tầng', 'KYX0000020', 4.3),
	('GTT040', N'Giám sát chất lượng hạ tầng', 'CON0000040', 4.3),
	('KCL014', N'Kiểm tra chất lượng công trình', 'KYX0000014', 3.8),
	('KDC027', N'Kiểm định chất lượng', 'THI0000027', 3.9),
	('KDC064', N'Kiểm tra an toàn', 'CON0000064', 1.9),
	('KDC086', N'Kiểm định thiết kế công trình', 'CON0000082', 3.9),
	('KTC045', N'Kiểm tra thiết kế', 'THI0000045', 3.1),
	('KTC054', N'Kiểm tra công trình cầu đường', 'VTD0000054', 2),
	('KTC070', N'Kiểm tra vật liệu xây dựng', 'CON0000070', 3.1),
	('KTC092', N'Kiểm tra vật liệu xây dựng', 'CON0000088', 3.1),
	('KTS034', N'Kiểm tra sản phẩm', 'CON0000034', 4.1),
	('KTS059', N'Kiểm định thiết kế', 'CDA0000059', 2.5),
	('KTV007', N'Kiểm tra vật liệu', 'XAY0000007', 3.3),
	('LDT005', N'Lập dự toán', 'CDA0000005', 4.5),
	('LDT047', N'Lập tài liệu dự án', 'CDA0000047', 2.9),
	('LKP015', N'Lập kế hoạch dự án', 'THI0000015', 2.2),
	('LQP035', N'Lập kế hoạch công trình', 'CDA0000035', 3.5),
	('LQP072', N'Lập dự án hạ tầng', 'VTD0000072', 2.8),
	('LQP094', N'Lập dự án xây dựng', 'VTD0000090', 2.8),
	('LTC025', N'Lập tổng hợp dự toán', 'XAY0000025', 1.4),
	('LTC061', N'Lập kế hoạch kỹ thuật', 'XAY0000061', 3.3),
	('LTC084', N'Lập tổng hợp dự án', 'KYX0000080', 1.4),
	('PCP013', N'Phân tích chi phí', 'XAY0000013', 4),
	('PDT033', N'Phân tích dự toán', 'THI0000033', 1.6),
	('QDT002', N'Quản lý tiến độ', 'KYX0000002', 3),
	('QHR029', N'Quản lý hợp đồng', 'CDA0000029', 2.3),
	('QHR066', N'Quản lý kiểm tra', 'VTD0000066', 2.6),
	('QHR088', N'Quản lý điều hành công trình', 'VTD0000084', 2.3),
	('QKT022', N'Quản lý kỹ thuật', 'CON0000022', 1.7),
	('QKT053', N'Quản lý chất lượng', 'CDA0000053', 3.8),
	('QKT081', N'Quản lý kỹ thuật công trình', 'CDA0000077', 1.7),
	('QKT099', N'Quản lý kỹ thuật xây dựng', 'CDA0000095', 1.7),
	('QMR009', N'Quản lý rủi ro', 'THI0000009', 4.1),
	('QMV019', N'Quản lý vật tư', 'XAY0000019', 1.9),
	('QMV039', N'Quản lý nhân sự', 'THI0000039', 2.7),
	('QMV075', N'Quản lý dự án', 'THI0000075', 3.4),
	('QMV097', N'Quản lý dự án xây dựng', 'THI0000093', 3.4),
	('TBM023', N'Thiết kế môi trường', 'CDA0000023', 4),
	('TBM082', N'Thiết kế quy hoạch đô thị', 'VTD0000078', 4),
	('TBM100', N'Thiết kế quy hoạch xây dựng', 'VTD0000096', 4),
	('TBV003', N'Thiết kế bản vẽ', 'THI0000003', 1.8),
	('TCD031', N'Tư vấn công trình', 'XAY0000031', 3),
	('TCD068', N'Tư vấn sản phẩm', 'KYX0000068', 2.4),
	('TCD090', N'Tư vấn thiết kế xây dựng', 'KYX0000086', 2.4),
	('TDA017', N'Tư vấn đầu tư', 'CDA0000017', 1.1),
	('TDA037', N'Tư vấn thiết kế đô thị', 'XAY0000037', 3.3),
	('TDA056', N'Tư vấn quy hoạch xây dựng', 'KYX0000056', 1.4),
	('TDV046', N'Tư vấn bảo trì', 'CON0000046', 1.9),
	('THH008', N'Thiết kế hạ tầng', 'KYX0000008', 2.9),
	('THK043', N'Thẩm định báo cáo', 'XAY0000043', 1.5),
	('THN028', N'Thiết kế quy hoạch', 'CON0000028', 4.2),
	('THN065', N'Thiết kế kiến trúc công trình', 'CDA0000065', 3.9),
	('THN087', N'Thiết kế môi trường đô thị', 'CDA0000083', 4.2),
	('TKT042', N'Thiết kế kỹ thuật', 'VTD0000042', 2),
	('TKT052', N'Thiết kế kết cấu công trình', 'CON0000052', 4.4),
	('TKT071', N'Thiết kế công trình', 'CDA0000071', 1.3),
	('TKT093', N'Thiết kế công trình xây dựng', 'CDA0000089', 1.3),
	('TTD049', N'Tư vấn đầu tư hạ tầng', 'XAY0000049', 1.3),
	('TVD011', N'Tư vấn thiết kế', 'CDA0000011', 3.5)
	GO
--HỢP ĐỒNG
INSERT INTO HOPDONG (MAHD, TENHD, LOAI, NGAYBD, NGAYKT_DUTINH)
VALUES
	('XNN01', N'Xây nhà nhỏ', '1', '2024-01-10', '2024-06-10'),
	('XNB02', N'Xây nhà biệt thự', '2', '2024-02-12', '2024-12-30'),
	('XCC03', N'Xây cầu đường', '3', '2024-03-25', '2025-04-30'),
	('XCP04', N'Xây công trình chính phủ', '4', '2024-05-05', '2026-05-15'),
	('XNN05', N'Xây nhà cấp 4', '1', '2024-03-20', '2024-08-15'),
	('XNB06', N'Xây nhà phố', '2', '2024-04-18', '2025-01-22'),
	('XCC07', N'Xây cầu vượt', '3', '2024-07-17', '2025-07-28'),
	('XCP08', N'Xây trụ sở nhà nước', '4', '2024-09-22', '2026-09-01'),
	('XNN09', N'Sửa chữa nhà nhỏ', '1', '2024-01-01', '2024-03-20'),
	('XNB10', N'Sửa chữa nhà biệt thự', '2', '2024-03-15', '2024-09-30'),
	('XCC11', N'Sửa chữa cầu đường', '3', '2024-06-10', '2025-05-01'),
	('XCP12', N'Sửa chữa công trình chính phủ', '4', '2024-09-05', '2026-02-28'),
	('XNN13', N'Xây nhà ở nông thôn', '1', '2025-01-20', '2025-06-10'),
	('XNB14', N'Xây nhà biệt lập', '2', '2025-03-12', '2025-12-22'),
	('XCC15', N'Xây cầu treo', '3', '2025-05-14', '2026-07-25'),
	('XCP16', N'Xây trụ sở quốc phòng', '4', '2025-08-19', '2027-08-30'),
	('XNN17', N'Xây căn hộ mini', '1', '2024-10-05', '2025-02-05'),
	('XNB18', N'Xây biệt thự nghỉ dưỡng', '2', '2024-12-12', '2025-12-12'),
	('XCC19', N'Xây cầu bê tông', '3', '2025-02-20', '2026-02-28'),
	('XCP20', N'Xây viện nghiên cứu', '4', '2025-04-01', '2027-06-01'),
	('XNN21', N'Sửa nhà phố', '1', '2024-03-05', '2024-06-05'),
	('XNB22', N'Sửa biệt thự', '2', '2024-05-10', '2024-10-01'),
	('XCC23', N'Sửa cầu đường bộ', '3', '2024-07-12', '2025-04-10'),
	('XCP24', N'Sửa bệnh viện nhà nước', '4', '2025-01-15', '2026-01-15'),
	('XNN25', N'Xây căn hộ chung cư', '1', '2025-05-20', '2025-10-30'),
	('XNB26', N'Xây biệt thự cao cấp', '2', '2025-08-12', '2026-06-20'),
	('XCC27', N'Xây cầu dây văng', '3', '2025-10-01', '2026-10-10'),
	('XCP28', N'Xây sân bay', '4', '2026-01-01', '2028-06-01'),
	('XNN29', N'Sửa căn hộ nhỏ', '1', '2024-11-01', '2025-03-15'),
	('XNB30', N'Sửa biệt thự nghỉ dưỡng', '2', '2025-02-20', '2025-09-10'),
	('XCC31', N'Sửa cầu treo', '3', '2025-05-25', '2026-04-30'),
	('XCP32', N'Sửa cảng biển quốc tế', '4', '2025-08-15', '2027-08-20'),
	('XNN33', N'Xây nhà tiền chế', '1', '2025-04-10', '2025-08-15'),
	('XNB34', N'Xây nhà liên kế', '2', '2025-06-05', '2026-02-15'),
	('XCC35', N'Xây cầu treo lớn', '3', '2025-09-10', '2026-09-15'),
	('XCP36', N'Xây khu công nghiệp', '4', '2026-02-10', '2027-11-30'),
	('XNN37', N'Xây nhà ở xã hội', '1', '2024-10-20', '2025-03-20'),
	('XNB38', N'Xây khu nghỉ dưỡng', '2', '2025-03-10', '2026-01-25'),
	('XCC39', N'Xây cầu cao tốc', '3', '2025-06-01', '2026-12-01'),
	('XCP40', N'Xây sân vận động', '4', '2025-09-15', '2027-03-20')
GO
--LỊCH LÀM VIỆC
INSERT INTO LICHLAMVIEC (NGAYLAMVIEC, MANV)
VALUES
	('2024-08-01', 'VAN90039BG'),
	('2024-08-01', 'MIN85180PT'),
	('2024-08-02', 'CHI75011CD'),
	('2024-08-02', 'NHU00192SG'),
	('2024-08-03', 'QUY92111QT'),
	('2024-08-04', 'HIE87056MN'),
	('2024-08-04', 'TON64138TP'),
	('2024-08-05', 'BIS05143HN'),
	('2024-08-06', 'DUC98166QT'),
	('2024-08-06', 'HAN90084BG'),
	('2024-08-07', 'PHU85149PT'),
	('2024-08-08', 'THU75087YN'),
	('2024-08-09', 'KIM00162JL'),
	('2024-08-10', 'THO92114PH'),
	('2024-08-11', 'DUC87043KT'),
	('2024-08-12', 'HAI64127LP'),
	('2024-08-13', 'KHA11069FH'),
	('2024-08-14', 'THA05112TN'),
	('2024-08-15', 'ANH98191KH'),
	('2024-08-15', 'MOT90052BD'),
	('2024-08-16', 'TAM85134PT'),
	('2024-08-17', 'THI75018MN'),
	('2024-08-18', 'DAN00184SG'),
	('2024-08-19', 'THU87012MN'),
	('2024-08-20', 'SON64122TP'),
	('2024-08-21', 'BAO11031CF'),
	('2024-08-22', 'MIN05178HN'),
	('2024-08-23', 'HIE98151KT'),
	('2024-08-24', 'TRI90027BG'),
	('2024-08-25', 'THU85144PT'),
	('2024-08-26', 'LAM05123HN'),
	('2024-08-27', 'PHH98134BT'),
	('2024-08-28', 'THH90078DA'),
	('2024-08-29', 'QUY85167TC'),
	('2024-08-30', 'THH75049XY'),
	('2024-08-31', 'MIN00129JK'),
	('2024-09-01', 'LAN92184PQ'),
	('2024-09-01', 'THI87056MN'),
	('2024-09-02', 'SON64185ZR'),
	('2024-09-06', 'THU75011DC'),
	('2024-09-06', 'LAN92122DL'),
	('2024-09-07', 'HUU87067PT'),
	('2024-09-08', 'SON64195BL'),
	('2024-09-08', 'HAI11077MN'),
	('2024-09-09', 'TAM98188HG'),
	('2024-09-10', 'THI90045QT'),
	('2024-09-11', 'DUC85112LM'),
	('2024-09-12', 'THU75092PK'),
	('2024-09-12', 'MIN00149TB'),
	('2024-09-13', 'VAN92166PH'),
	('2024-09-14', 'HIE87058NC'),
	('2024-09-15', 'KHA64101FP'),
	('2024-09-16', 'HUU11045JW'),
	('2024-09-17', 'THO05130TN'),
	('2024-09-18', 'HIE05188HN'),
	('2024-09-19', 'TAN98154QT'),
	('2024-09-20', 'PHU90029BG'),
	('2024-09-21', 'MIN00130GH'),
	('2024-09-22', 'HAI90012PD'),
	('2024-09-23', 'DUC75039MH'),
	('2024-09-24', 'SON64140JG'),
	('2024-09-25', 'BUI05123HJ'),
	('2024-09-26', 'LAM98110KT'),
	('2024-09-27', 'HIE87014MT'),
	('2024-09-28', 'PHU90004BG'),
	('2024-09-29', 'ANH85012PT'),
	('2024-09-30', 'DUC00123SG'),
	('2024-10-01', 'SON64145TP'),
	('2024-10-02', 'BAO11022CF'),
	('2024-10-03', 'NHU05145DN'),
	('2024-10-04', 'KIM92123PQ'),
	('2024-10-05', 'THA98110HG'),
	('2024-10-06', 'DUC87021KT'),
	('2024-10-07', 'HAI64129QP'),
	('2024-10-08', 'PHU11015JW'),
	('2024-10-09', 'LAM98111KT'),
	('2024-10-10', 'SON64198TP'),
	('2024-10-11', 'BAO11044CF'),
	('2024-10-12', 'NHU05199DN'),
	('2024-10-13', 'THA98130HG'),
	('2024-10-14', 'DUC87030KT'),
	('2024-10-15', 'HAI64130QP'),
	('2024-10-16', 'PHU11016JW'),
	('2024-10-17', 'THU05199HN'),
	('2024-10-18', 'LAM98112KT'),
	('2024-10-19', 'HUU11058CF'),
	('2024-10-20', 'HUU92126QT'),
	('2024-10-21', 'VAN90039BG'),
	('2024-10-22', 'MIN85180PT'),
	('2024-10-23', 'CHI75011CD'),
	('2024-10-24', 'NHU00192SG'),
	('2024-10-25', 'QUY92111QT'),
	('2024-10-26', 'HIE87056MN'),
	('2024-10-27', 'TON64138TP'),
	('2024-10-28', 'BIS05143HN'),
	('2024-10-29', 'DUC98166QT'),
	('2024-10-30', 'HAN90084BG'),
	('2024-10-31', 'PHU85149PT'),
	('2024-11-01', 'THU75087YN'),
	('2024-11-02', 'KIM00162JL'),
	('2024-11-03', 'THO92114PH'),
	('2024-11-04', 'DUC87043KT'),
	('2024-11-05', 'HAI64127LP'),
	('2024-11-06', 'KHA11069FH'),
	('2024-11-07', 'THA05112TN'),
	('2024-11-08', 'ANH98191KH'),
	('2024-11-09', 'MOT90052BD'),
	('2024-11-10', 'TAM85134PT'),
	('2024-11-11', 'THI75018MN'),
	('2024-11-12', 'DAN00184SG'),
	('2024-11-13', 'THU87012MN'),
	('2024-11-14', 'SON64122TP'),
	('2024-11-15', 'BAO11031CF'),
	('2024-11-16', 'MIN05178HN'),
	('2024-11-17', 'HIE98151KT'),
	('2024-11-18', 'TRI90027BG'),
	('2024-11-19', 'THU85144PT'),
	('2024-11-20', 'LAM05123HN'),
	('2024-11-21', 'PHH98134BT'),
	('2024-11-22', 'THH90078DA'),
	('2024-11-23', 'QUY85167TC'),
	('2024-11-24', 'THH75049XY'),
	('2024-11-25', 'MIN00129JK'),
	('2024-11-26', 'LAN92184PQ'),
	('2024-11-27', 'THI87056MN'),
	('2024-11-28', 'SON64185ZR'),
	('2024-11-29', 'HAN11032CF'),
	('2024-11-30', 'KIM05145HN'),
	('2024-12-01', 'THA98192QT'),
	('2024-12-02', 'CHI90056BD'),
	('2024-12-03', 'HUU85177KT'),
	('2024-12-04', 'THU75011DC'),
	('2024-12-05', 'LAN92122DL'),
	('2024-12-06', 'HUU87067PT'),
	('2024-12-07', 'SON64195BL'),
	('2024-12-08', 'HAI11077MN'),
	('2024-12-09', 'TAM98188HG'),
	('2024-12-10', 'THI90045QT'),
	('2024-12-11', 'DUC85112LM'),
	('2024-12-12', 'THU75092PK'),
	('2024-12-13', 'MIN00149TB'),
	('2024-12-14', 'VAN92166PH'),
	('2024-12-15', 'HIE87058NC'),
	('2024-12-16', 'KHA64101FP'),
	('2024-12-17', 'HUU11045JW'),
	('2024-12-18', 'THO05130TN'),
	('2024-12-19', 'HIE05188HN'),
	('2024-12-20', 'TAN98154QT'),
	('2024-12-21', 'PHU90029BG'),
	('2024-12-22', 'MIN00130GH'),
	('2024-12-23', 'HAI90012PD'),
	('2024-12-24', 'DUC75039MH'),
	('2024-12-25', 'SON64140JG'),
	('2024-12-26', 'BUI05123HJ'),
	('2024-12-27', 'LAM98110KT'),
	('2024-12-28', 'HIE87014MT'),
	('2024-12-29', 'PHU90004BG'),
	('2024-12-30', 'ANH85012PT'),
	('2024-12-31', 'DUC00123SG'),
	('2025-01-01', 'SON64145TP'),
	('2025-01-01', 'BAO11022CF'),
	('2025-01-02', 'NHU05145DN'),
	('2025-01-03', 'KIM92123PQ'),
	('2025-01-04', 'THA98110HG'),
	('2025-01-05', 'DUC87021KT'),
	('2025-01-06', 'HAI64129QP'),
	('2025-01-07', 'PHU11015JW'),
	('2025-01-08', 'LAM98111KT'),
	('2025-01-09', 'SON64198TP'),
	('2025-01-10', 'BAO11044CF'),
	('2025-01-11', 'NHU05199DN'),
	('2025-01-12', 'THA98130HG'),
	('2025-01-13', 'DUC87030KT'),
	('2025-01-14', 'HAI64130QP'),
	('2025-01-15', 'PHU11016JW'),
	('2025-01-16', 'THU05199HN'),
	('2025-01-17', 'LAM98112KT'),
	('2025-01-18', 'HUU11058CF'),
	('2025-01-19', 'HUU92126QT'),
	('2025-01-20', 'VAN90039BG'),
	('2025-01-21', 'MIN85180PT'),
	('2025-01-22', 'CHI75011CD'),
	('2025-01-23', 'NHU00192SG'),
	('2025-01-24', 'QUY92111QT'),
	('2025-01-25', 'HIE87056MN'),
	('2025-01-26', 'TON64138TP'),
	('2025-01-27', 'BIS05143HN'),
	('2025-01-28', 'DUC98166QT'),
	('2025-01-29', 'HAN90084BG'),
	('2025-01-30', 'PHU85149PT'),
	('2025-01-31', 'THU75087YN'),
	('2025-02-01', 'KIM00162JL'),
	('2025-02-02', 'THO92114PH'),
	('2025-02-03', 'DUC87043KT'),
	('2025-02-04', 'HAI64127LP'),
	('2025-02-05', 'KHA11069FH'),
	('2025-02-06', 'THA05112TN'),
	('2025-02-07', 'ANH98191KH'),
	('2025-02-08', 'MOT90052BD'),
	('2025-02-09', 'TAM85134PT'),
	('2025-02-10', 'THI75018MN'),
	('2025-02-11', 'DAN00184SG'),
	('2025-02-12', 'THU87012MN'),
	('2025-02-13', 'SON64122TP'),
	('2025-02-14', 'BAO11031CF'),
	('2025-02-15', 'MIN05178HN'),
	('2025-02-16', 'HIE98151KT'),
	('2025-02-17', 'TRI90027BG'),
	('2025-02-18', 'THU85144PT'),
	('2025-02-19', 'LAM05123HN'),
	('2025-02-20', 'PHH98134BT'),
	('2025-02-21', 'THH90078DA'),
	('2025-02-22', 'QUY85167TC'),
	('2025-02-23', 'THH75049XY'),
	('2025-02-24', 'MIN00129JK'),
	('2025-02-25', 'LAN92184PQ'),
	('2025-02-26', 'THI87056MN'),
	('2025-02-27', 'SON64185ZR'),
	('2025-02-28', 'HAN11032CF'),
	('2025-03-01', 'KIM05145HN'),
	('2025-03-02', 'THA98192QT'),
	('2025-03-03', 'CHI90056BD'),
	('2025-03-04', 'HUU85177KT'),
	('2025-03-05', 'THU75011DC'),
	('2025-03-06', 'LAN92122DL'),
	('2025-03-07', 'HUU87067PT'),
	('2025-03-08', 'SON64195BL'),
	('2025-03-09', 'HAI11077MN'),
	('2025-03-10', 'TAM98188HG'),
	('2025-03-11', 'THI90045QT'),
	('2025-03-12', 'DUC85112LM'),
	('2025-03-13', 'THU75092PK'),
	('2025-03-14', 'MIN00149TB'),
	('2025-03-15', 'VAN92166PH'),
	('2025-03-16', 'HIE87058NC'),
	('2025-03-17', 'KHA64101FP'),
	('2025-03-18', 'HUU11045JW'),
	('2025-03-19', 'THO05130TN'),
	('2025-03-20', 'HIE05188HN'),
	('2025-03-21', 'TAN98154QT'),
	('2025-03-22', 'PHU90029BG'),
	('2025-03-23', 'MIN00130GH'),
	('2025-03-24', 'HAI90012PD'),
	('2025-03-25', 'DUC75039MH'),
	('2025-03-26', 'SON64140JG'),
	('2025-03-27', 'BUI05123HJ'),
	('2025-03-28', 'LAM98110KT'),
	('2025-03-29', 'HIE87014MT'),
	('2025-03-30', 'PHU90004BG'),
	('2025-03-31', 'ANH85012PT'),
	('2025-04-01', 'DUC00123SG'),
	('2025-04-01', 'SON64145TP'),
	('2025-04-02', 'BAO11022CF'),
	('2025-04-03', 'NHU05145DN'),
	('2025-04-04', 'KIM92123PQ'),
	('2025-04-05', 'THA98110HG'),
	('2025-04-06', 'DUC87021KT'),
	('2025-04-07', 'HAI64129QP'),
	('2025-04-08', 'PHU11015JW')
GO
SET DATEFIRST 7;
--DỰ ÁN
INSERT INTO DUAN (MADA, TIENCOC, TIENNGHIEMTHU_DUTINH)
VALUES
	('1XNN01', 53870000, 123870000), 
	('2XNB02', 748500000, 1725000000), 
	('3XCC03', 1258000000, 2950000000), 
	('4XCP04', 2195000000, 4268000000), 
	('1XNN05', 498700000, 1142500000), 
	('2XNB06', 784300000, 1804500000), 
	('3XCC07', 1355000000, 3052000000), 
	('4XCP08', 2206000000, 4196000000), 
	('1XNN09', 654800000, 1510500000), 
	('2XNB10', 600000000, 1370500000), 
	('3XCC11', 1475000000, 3359000000), 
	('4XCP12', 2500000000, 4658000000), 
	('1XNN13', 470300000, 1080500000), 
	('2XNB14', 760000000, 1749000000), 
	('3XCC15', 1565000000, 3563000000), 
	('4XCP16', 1986000000, 4751000000), 
	('1XNN17', 593700000, 1353000000), 
	('2XNB18', 678000000, 1565000000), 
	('3XCC19', 1398000000, 3202000000), 
	('4XCP20', 2347000000, 4601000000), 
	('1XNN21', 487500000, 1113500000), 
	('2XNB22', 800000000, 1901000000), 
	('3XCC23', 1648000000, 3883000000), 
	('4XCP24', 2700000000, 5318000000), 
	('1XNN25', 552600000, 1261200000), 
	('2XNB26', 740000000, 1750500000), 
	('3XCC27', 1580000000, 3602000000), 
	('4XCP28', 2650000000, 5249000000), 
	('1XNN29', 432000000, 1000100000), 
	('2XNB30', 795000000, 1801100000), 
	('3XCC31', 1259000000, 2900000000), 
	('4XCP32', 2427000000, 4794000000), 
	('1XNN33', 512300000, 1179000000), 
	('2XNB34', 615000000, 1407000000), 
	('3XCC35', 1384000000, 3155000000), 
	('4XCP36', 2720000000, 5303000000), 
	('1XNN37', 360900000, 830100000), 
	('2XNB38', 765000000, 1851000000), 
	('3XCC39', 1622000000, 3888000000), 
	('4XCP40', 2150000000, 4603000000)
GO
--DỰ ÁN THEO HỢP ĐỒNG
INSERT INTO DUANTHEOHOPDONG (MADA, MANV, MAHD, NGAYKT) VALUES 
	('1XNN01', 'VAN90039BG', 'XNN01', '2027-10-10'),
	('1XNN01', 'MIN85180PT', 'XNN01', '2027-11-15'),
	('1XNN01', 'CHI75011CD', 'XNN01', '2027-12-01'),
	('1XNN01', 'NHU00192SG', 'XNN01', '2028-01-05'),
	('1XNN01', 'QUY92111QT', 'XNN01', '2028-02-20'),
	('2XNB02', 'HIE87056MN', 'XNB02', '2027-10-12'),
	('2XNB02', 'TON64138TP', 'XNB02', '2027-11-18'),
	('2XNB02', 'BIS05143HN', 'XNB02', '2028-01-22'),
	('3XCC03', 'DUC98166QT', 'XCC03', '2027-10-15'),
	('3XCC03', 'HAN90084BG', 'XCC03', '2028-03-10'),
	('4XCP04', 'PHU85149PT', 'XCP04', '2028-04-14'),
	('4XCP04', 'THU75087YN', 'XCP04', '2028-05-20'),
	('1XNN05', 'KIM00162JL', 'XNN05', '2028-07-30'),
	('1XNN05', 'THO92114PH', 'XNN05', '2028-09-10'),
	('1XNN05', 'DUC87043KT', 'XNN05', '2028-10-05'),
	('2XNB06', 'HAI64127LP', 'XNB06', '2028-08-15'),
	('2XNB06', 'KHA11069FH', 'XNB06', '2028-09-20'),
	('2XNB06', 'THA05112TN', 'XNB06', '2028-10-25'),
	('3XCC07', 'ANH98191KH', 'XCC07', '2028-09-10'),
	('3XCC07', 'MOT90052BD', 'XCC07', '2028-10-15'),
	('4XCP08', 'TAM85134PT', 'XCP08', '2028-10-05'),
	('4XCP08', 'THI75018MN', 'XCP08', '2028-11-10'),
	('1XNN09', 'DAN00184SG', 'XNN09', '2027-10-10'),
	('1XNN09', 'THU87012MN', 'XNN09', '2027-11-15'),
	('2XNB10', 'SON64122TP', 'XNB10', '2028-01-22'),
	('3XCC11', 'BAO11031CF', 'XCC11', '2027-10-12'),
	('3XCC11', 'MIN05178HN', 'XCC11', '2027-11-18'),
	('4XCP12', 'HIE98151KT', 'XCP12', '2028-03-05'),
	('1XNN13', 'TRI90027BG', 'XNN13', '2028-04-14'),
	('1XNN13', 'THU85144PT', 'XNN13', '2028-05-20'),
	('2XNB14', 'LAM05123HN', 'XNB14', '2028-08-15'),
	('3XCC15', 'PHH98134BT', 'XCC15', '2028-09-10'),
	('3XCC15', 'LAN92184PQ', 'XCC15', '2028-09-10'),
	('3XCC15', 'HUU85177KT', 'XCC15', '2028-10-15'),
	('4XCP16', 'THU75011DC', 'XCP16', '2028-11-01'),
	('4XCP16', 'HUU87067PT', 'XCP16', '2028-12-01'),
	('1XNN17', 'SON64185ZR', 'XNN17', '2028-12-05'),
	('1XNN17', 'HAN11032CF', 'XNN17', '2028-12-10'),
	('2XNB18', 'KIM05145HN', 'XNB18', '2028-12-15'),
	('3XCC19', 'THA98192QT', 'XCC19', '2028-12-20'),
	('3XCC19', 'CHI90056BD', 'XCC19', '2028-12-25'),
	('4XCP20', 'HUU11045JW', 'XCP20', '2028-12-30'),
	('1XNN21', 'HIE05188HN', 'XNN21', '2028-10-10'),
	('2XNB22', 'TAN98154QT', 'XNB22', '2028-11-15'),
	('3XCC23', 'PHU90029BG', 'XCC23', '2028-12-01'),
	('4XCP24', 'MIN00130GH', 'XCP24', '2028-12-05'),
	('1XNN25', 'HAI90012PD', 'XNN25', '2028-12-10'),
	('1XNN25', 'DUC75039MH', 'XNN25', '2028-12-15'),
	('2XNB26', 'SON64140JG', 'XNB26', '2028-11-30'),
	('3XCC27', 'BUI05123HJ', 'XCC27', '2028-12-25'),
	('4XCP28', 'LAM98110KT', 'XCP28', '2028-12-31'),
	('1XNN29', 'HIE87014MT', 'XNN29', '2028-12-31'),
	('2XNB30', 'PHU90004BG', 'XNB30', '2028-12-31'),
	('3XCC31', 'ANH85012PT', 'XCC31', '2028-12-31'),
	('4XCP32', 'THU75097YN', 'XCP32', '2028-12-31'),
	('1XNN33', 'DUC00123SG', 'XNN33', '2028-12-31'),
	('2XNB34', 'SON64145TP', 'XNB34', '2028-12-31'),
	('3XCC35', 'BAO11022CF', 'XCC35', '2028-12-31'),
	('4XCP36', 'NHU05145DN', 'XCP36', '2028-12-31'),
	('1XNN37', 'KIM92123PQ', 'XNN37', '2028-12-31'),
	('2XNB38', 'THA98110HG', 'XNB38', '2028-12-31'),
	('3XCC39', 'DUC87021KT', 'XCC39', '2028-12-31'),
	('4XCP40', 'HAI64129QP', 'XCP40', '2028-12-31')
GO
--KHEN THƯỞNG VÀ KỶ LUẬT
INSERT INTO DSTHUONGPHAT (MANV, NGAY, HINHTHUC, SOTIEN) VALUES
('VAN90039BG', '2025-01-15', 'KT', 2500000),
('MIN85180PT', '2025-02-20', 'KL', 5000000),
('CHI75011CD', '2025-03-05', 'KT', 1500000),
('NHU00192SG', '2025-04-10', 'KL', 3000000),
('QUY92111QT', '2025-05-25', 'KT', 7500000),
('HIE87056MN', '2025-06-30', 'KL', 1000000),
('TON64138TP', '2025-07-15', 'KT', 6000000),
('BIS05143HN', '2025-08-22', 'KL', 4500000),
('DUC98166QT', '2025-09-10', 'KT', 8000000),
('HAN90084BG', '2025-10-05', 'KL', 2000000),
('PHU85149PT', '2025-11-28', 'KT', 3500000),
('THU75087YN', '2025-12-15', 'KL', 9000000),
('KIM00162JL', '2026-01-01', 'KT', 10000000),
('THO92114PH', '2025-01-20', 'KL', 750000),
('DUC87043KT', '2025-02-15', 'KT', 1250000),
('HAI64127LP', '2025-03-25', 'KL', 4500000),
('KHA11069FH', '2025-04-05', 'KT', 3000000),
('THA05112TN', '2025-05-12', 'KL', 4000000),
('ANH98191KH', '2025-06-20', 'KT', 500000),
('MOT90052BD', '2025-07-30', 'KL', 3500000),
('TAM85134PT', '2025-08-10', 'KT', 9000000),
('THI75018MN', '2025-09-15', 'KL', 2000000),
('DAN00184SG', '2025-10-22', 'KT', 5500000),
('THU87012MN', '2025-11-01', 'KL', 1200000),
('SON64122TP', '2025-12-01', 'KT', 7500000),
('BAO11031CF', '2025-01-05', 'KL', 8000000),
('MIN05178HN', '2025-02-12', 'KT', 6700000),
('HIE98151KT', '2025-03-10', 'KL', 3900000),
('TRI90027BG', '2025-04-20', 'KT', 4500000),
('THU85144PT', '2025-05-30', 'KL', 600000),
('LAM05123HN', '2025-06-15', 'KT', 2500000),
('PHH98134BT', '2025-07-01', 'KL', 8000000),
('THH90078DA', '2025-08-05', 'KT', 1200000),
('QUY85167TC', '2025-09-12', 'KL', 7200000),
('THH75049XY', '2025-10-16', 'KT', 3500000),
('MIN00129JK', '2025-11-22', 'KL', 450000),
('LAN92184PQ', '2025-12-20', 'KT', 1000000),
('THI87056MN', '2026-01-10', 'KL', 5500000),
('SON64185ZR', '2025-01-30', 'KT', 9500000),
('HAN11032CF', '2025-02-25', 'KL', 4000000),
('KIM05145HN', '2025-03-15', 'KT', 3000000),
('THA98192QT', '2025-04-25', 'KL', 6500000),
('CHI90056BD', '2025-05-05', 'KT', 2100000),
('HUU85177KT', '2025-06-10', 'KL', 4800000),
('THU75011DC', '2025-07-12', 'KT', 1500000),
('LAN92122DL', '2025-08-15', 'KL', 7500000),
('HUU87067PT', '2025-09-18', 'KT', 8000000),
('SON64195BL', '2025-10-12', 'KL', 2500000),
('HAI11077MN', '2025-11-10', 'KT', 6000000),
('TAM98188HG', '2025-12-05', 'KL', 3500000),
('THI90045QT', '2026-01-02', 'KT', 9000000),
('DUC85112LM', '2025-01-22', 'KL', 1200000),
('THU75092PK', '2025-02-20', 'KT', 500000),
('MIN00149TB', '2025-03-30', 'KL', 7000000),
('VAN92166PH', '2025-04-18', 'KT', 9500000),
('HIE87058NC', '2025-05-26', 'KL', 850000),
('KHA64101FP', '2025-06-05', 'KT', 1600000),
('HUU11045JW', '2025-07-22', 'KL', 7400000),
('THO05130TN', '2025-08-15', 'KT', 2800000),
('HIE05188HN', '2025-09-05', 'KL', 4600000),
('TAN98154QT', '2025-10-10', 'KT', 5300000),
('PHU90029BG', '2025-11-14', 'KL', 300000),
('MIN00130GH', '2025-12-21', 'KT', 9100000),
('HAI90012PD', '2025-01-10', 'KL', 2000000),
('DUC75039MH', '2025-02-02', 'KT', 3700000),
('SON64140JG', '2025-03-28', 'KL', 8600000),
('BUI05123HJ', '2025-04-01', 'KT', 1200000),
('LAM98110KT', '2025-05-09', 'KL', 9900000),
('HIE87014MT', '2025-06-17', 'KT', 450000),
('PHU90004BG', '2025-07-30', 'KL', 7800000),
('ANH85012PT', '2025-08-20', 'KT', 2600000),
('THU75097YN', '2025-09-12', 'KL', 3900000),
('DUC00123SG', '2025-10-18', 'KT', 1500000),
('SON64145TP', '2025-11-26', 'KL', 3500000),
('BAO11022CF', '2025-12-03', 'KT', 6400000),
('NHU05145DN', '2025-01-20', 'KL', 8000000),
('KIM92123PQ', '2025-02-25', 'KT', 500000),
('THA98110HG', '2025-03-10', 'KL', 9000000),
('DUC87021KT', '2025-04-05', 'KT', 3200000),
('HAI64129QP', '2025-05-18', 'KL', 4000000),
('PHU11015JW', '2025-06-24', 'KT', 1500000),
('LAM98111KT', '2025-07-15', 'KL', 6500000),
('SON64198TP', '2025-08-28', 'KT', 300000),
('BAO11044CF', '2025-09-30', 'KL', 7200000),
('NHU05199DN', '2025-10-14', 'KT', 1000000),
('THA98130HG', '2025-11-02', 'KL', 5800000),
('DUC87030KT', '2025-12-11', 'KT', 8500000),
('HAI64130QP', '2026-01-01', 'KL', 4500000),
('PHU11016JW', '2025-01-17', 'KT', 2300000),
('THU05199HN', '2025-02-22', 'KL', 5000000),
('LAM98112KT', '2025-03-13', 'KT', 1200000),
('HUU11058CF', '2025-04-15', 'KL', 9000000),
('HUU92126QT', '2025-05-29', 'KT', 6700000),
('DUC00123SG', '2026-02-11', 'KT', 2500000),
('SON64140JG', '2026-03-15', 'KL', 5000000),
('KIM92123PQ', '2026-04-20', 'KT', 1500000),
('THU75011DC', '2026-05-10', 'KL', 3000000),
('PHU90004BG', '2026-06-25', 'KT', 7500000),
('HAI64129QP', '2026-07-30', 'KL', 1000000),
('HIE87056MN', '2026-08-15', 'KT', 6000000),
('THI90045QT', '2026-09-22', 'KL', 4500000),
('THA05112TN', '2026-10-10', 'KT', 8000000),
('DUC98166QT', '2026-11-05', 'KL', 2000000),
('MIN05178HN', '2026-12-28', 'KT', 3500000),
('KHA11069FH', '2026-01-15', 'KL', 9000000),
('VAN90039BG', '2026-02-01', 'KT', 10000000),
('HUU87067PT', '2026-02-20', 'KL', 750000),
('TRI90027BG', '2026-03-15', 'KT', 1250000),
('MOT90052BD', '2026-04-25', 'KL', 4500000),
('THU75087YN', '2026-05-05', 'KT', 3000000),
('ANH98191KH', '2026-06-12', 'KL', 4000000),
('HIE05188HN', '2026-07-20', 'KT', 500000),
('SON64195BL', '2026-08-30', 'KL', 3500000),
('THU87012MN', '2026-09-10', 'KT', 9000000),
('BAO11031CF', '2026-10-15', 'KL', 2000000),
('HUU92126QT', '2026-11-22', 'KT', 5500000),
('KIM00162JL', '2026-12-01', 'KL', 1200000),
('LAM98110KT', '2027-01-01', 'KT', 7500000),
('HIE98151KT', '2026-02-05', 'KL', 8000000),
('THA98110HG', '2026-03-12', 'KT', 6700000),
('THU75097YN', '2026-04-10', 'KL', 3900000),
('HIE87014MT', '2026-05-20', 'KT', 4500000),
('NHU05145DN', '2026-06-30', 'KL', 600000),
('DUC75039MH', '2026-07-15', 'KT', 2500000),
('PHH98134BT', '2026-08-01', 'KL', 8000000),
('SON64122TP', '2026-09-05', 'KT', 1200000),
('LAN92184PQ', '2026-10-12', 'KL', 7200000),
('DUC87021KT', '2026-11-16', 'KT', 3500000),
('THU75092PK', '2026-01-10', 'KT', 1000000),
('THI87056MN', '2026-02-25', 'KL', 5500000),
('DUC00123SG', '2026-03-30', 'KT', 9500000),
('HUU11058CF', '2026-04-25', 'KL', 4000000),
('KIM05145HN', '2026-05-15', 'KT', 3000000),
('THA98192QT', '2026-06-10', 'KL', 6500000),
('CHI90056BD', '2026-07-20', 'KT', 2100000),
('SON64140JG', '2026-10-18', 'KL', 7500000),
('THI75018MN', '2026-11-22', 'KT', 8000000),
('HIE87056MN', '2026-12-14', 'KL', 2500000),
('MIN05178HN', '2027-01-01', 'KT', 6000000),
('KHA64101FP', '2026-02-18', 'KL', 3500000),
('THI90045QT', '2026-03-15', 'KT', 9000000),
('LAM05123HN', '2026-04-10', 'KL', 1200000),
('LAM98111KT', '2026-10-12', 'KL', 7400000),
('BAO11044CF', '2026-11-11', 'KT', 2800000),
('NHU05199DN', '2026-12-05', 'KL', 4600000),
('HIE05188HN', '2027-01-01', 'KT', 5300000),
('DUC87030KT', '2026-02-12', 'KL', 300000),
('PHU90029BG', '2026-03-07', 'KT', 9100000),
('KIM92123PQ', '2026-04-17', 'KL', 2000000),
('HAI64127LP', '2026-05-30', 'KT', 3700000),
('HIE87014MT', '2026-06-20', 'KL', 8600000),
('SON64122TP', '2026-07-15', 'KT', 1200000),
('THU75011DC', '2026-08-01', 'KL', 9900000),
('THA05112TN', '2026-09-10', 'KT', 450000),
('THU75092PK', '2026-10-18', 'KL', 7800000),
('HAI90012PD', '2026-11-05', 'KT', 2600000),
('THI75018MN', '2026-12-15', 'KL', 3900000),
('HUU11058CF', '2027-01-01', 'KT', 1500000),
('VAN90039BG', '2026-01-20', 'KL', 3500000),
('DUC87021KT', '2026-02-25', 'KT', 6400000),
('KIM00162JL', '2026-03-10', 'KL', 8000000),
('QUY92111QT', '2026-04-01', 'KT', 500000),
('THA98110HG', '2026-05-12', 'KL', 9000000),
('SON64198TP', '2026-06-15', 'KT', 3200000),
('THU05199HN', '2026-07-18', 'KL', 4000000),
('BAO11022CF', '2026-08-05', 'KT', 1500000),
('THU75097YN', '2026-09-22', 'KL', 6500000),
('KHA11069FH', '2026-10-30', 'KT', 300000),
('HIE87056MN', '2026-11-15', 'KL', 7200000),
('THU75092PK', '2026-12-10', 'KT', 1000000),
('THI87056MN', '2027-01-01', 'KL', 5800000);
GO
--CHẤM CÔNG
INSERT INTO CHAMCONG (MANV, NGAYCC, GIOVAO, GIORA) VALUES
	('VAN90039BG', '2024-08-01', '2024-08-01 07:30', '2024-08-01 17:00'),
	('MIN85180PT', '2024-08-01', '2024-08-01 08:15', '2024-08-01 16:45'),
	('CHI75011CD', '2024-08-02', '2024-08-02 07:45', '2024-08-02 17:30'),
	('NHU00192SG', '2024-08-02', '2024-08-02 08:00', '2024-08-02 17:00'),
	('QUY92111QT', '2024-08-03', '2024-08-03 09:00', '2024-08-03 18:00'),
	('HIE87056MN', '2024-08-04', '2024-08-04 08:30', '2024-08-04 17:15'),
	('TON64138TP', '2024-08-04', '2024-08-04 07:15', '2024-08-04 16:30'),
	('BIS05143HN', '2024-08-05', '2024-08-05 08:45', '2024-08-05 17:30'),
	('DUC98166QT', '2024-08-06', '2024-08-06 08:00', '2024-08-06 17:00'),
	('HAN90084BG', '2024-08-06', '2024-08-06 07:30', '2024-08-06 16:45'),
	('PHU85149PT', '2024-08-07', '2024-08-07 08:15', '2024-08-07 17:30'),
	('THU75087YN', '2024-08-08', '2024-08-08 07:45', '2024-08-08 16:30'),
	('KIM00162JL', '2024-08-09', '2024-08-09 08:30', '2024-08-09 17:00'),
	('THO92114PH', '2024-08-10', '2024-08-10 08:00', '2024-08-10 17:15'),
	('DUC87043KT', '2024-08-11', '2024-08-11 09:00', '2024-08-11 18:00'),
	('HAI64127LP', '2024-08-12', '2024-08-12 08:15', '2024-08-12 17:30'),
	('KHA11069FH', '2024-08-13', '2024-08-13 07:30', '2024-08-13 16:45'),
	('THA05112TN', '2024-08-14', '2024-08-14 08:45', '2024-08-14 17:30'),
	('ANH98191KH', '2024-08-15', '2024-08-15 08:00', '2024-08-15 17:00'),
	('MOT90052BD', '2024-08-15', '2024-08-15 07:15', '2024-08-15 16:30'),
	('TAM85134PT', '2024-08-16', '2024-08-16 08:30', '2024-08-16 17:15'),
	('THI75018MN', '2024-08-17', '2024-08-17 09:00', '2024-08-17 18:00'),
	('DAN00184SG', '2024-08-18', '2024-08-18 08:15', '2024-08-18 17:30'),
	('THU87012MN', '2024-08-19', '2024-08-19 08:00', '2024-08-19 17:00'),
	('SON64122TP', '2024-08-20', '2024-08-20 07:30', '2024-08-20 16:45'),
	('BAO11031CF', '2024-08-21', '2024-08-21 08:30', '2024-08-21 17:15'),
	('MIN05178HN', '2024-08-22', '2024-08-22 08:00', '2024-08-22 17:00'),
	('HIE98151KT', '2024-08-23', '2024-08-23 07:45', '2024-08-23 17:30'),
	('TRI90027BG', '2024-08-24', '2024-08-24 09:00', '2024-08-24 18:00'),
	('THU85144PT', '2024-08-25', '2024-08-25 08:15', '2024-08-25 17:30'),
	('LAM05123HN', '2024-08-26', '2024-08-26 07:30', '2024-08-26 16:45'),
	('PHH98134BT', '2024-08-27', '2024-08-27 08:30', '2024-08-27 17:15'),
	('THH90078DA', '2024-08-28', '2024-08-28 09:00', '2024-08-28 18:00'),
	('QUY85167TC', '2024-08-29', '2024-08-29 08:00', '2024-08-29 17:00'),
	('THH75049XY', '2024-08-30', '2024-08-30 07:45', '2024-08-30 16:30'),
	('MIN00129JK', '2024-08-31', '2024-08-31 08:15', '2024-08-31 17:30'),
	('LAN92184PQ', '2024-09-01', '2024-09-01 09:00', '2024-09-01 18:00'),
	('THI87056MN', '2024-09-01', '2024-09-01 08:00', '2024-09-01 17:00'),
	('SON64185ZR', '2024-09-02', '2024-09-02 07:30', '2024-09-02 16:45'),
	('THU75011DC', '2024-09-06', '2024-09-06 08:15', '2024-09-06 17:30'),
	('LAN92122DL', '2024-09-06', '2024-09-06 09:00', '2024-09-06 18:00'),
	('HUU87067PT', '2024-09-07', '2024-09-07 08:00', '2024-09-07 17:00'),
	('SON64195BL', '2024-09-08', '2024-09-08 07:15', '2024-09-08 16:30'),
	('HAI11077MN', '2024-09-08', '2024-09-08 08:30', '2024-09-08 17:15'),
	('TAM98188HG', '2024-09-09', '2024-09-09 09:00', '2024-09-09 18:00'),
	('THI90045QT', '2024-09-10', '2024-09-10 08:15', '2024-09-10 17:30'),
	('DUC85112LM', '2024-09-11', '2024-09-11 07:30', '2024-09-11 16:45'),
	('THU75092PK', '2024-09-12', '2024-09-12 08:30', '2024-09-12 17:00'),
	('MIN00149TB', '2024-09-12', '2024-09-12 09:00', '2024-09-12 18:00'),
	('VAN92166PH', '2024-09-13', '2024-09-13 08:00', '2024-09-13 17:15'),
	('HIE87058NC', '2024-09-14', '2024-09-14 07:45', '2024-09-14 16:30'),
	('KHA64101FP', '2024-09-15', '2024-09-15 08:15', '2024-09-15 17:30'),
	('HUU11045JW', '2024-09-16', '2024-09-16 09:00', '2024-09-16 18:00'),
	('THO05130TN', '2024-09-17', '2024-09-17 08:00', '2024-09-17 17:00'),
	('HIE05188HN', '2024-09-18', '2024-09-18 07:30', '2024-09-18 16:45'),
	('TAN98154QT', '2024-09-19', '2024-09-19 08:30', '2024-09-19 17:15'),
	('PHU90029BG', '2024-09-20', '2024-09-20 09:00', '2024-09-20 18:00'),
	('MIN00130GH', '2024-09-21', '2024-09-21 08:15', '2024-09-21 17:30'),
	('HAI90012PD', '2024-09-22', '2024-09-22 07:45', '2024-09-22 16:30'),
	('DUC75039MH', '2024-09-23', '2024-09-23 08:00', '2024-09-23 17:00'),
	('SON64140JG', '2024-09-24', '2024-09-24 09:00', '2024-09-24 18:00'),
	('BUI05123HJ', '2024-09-25', '2024-09-25 08:30', '2024-09-25 17:15'),
	('LAM98110KT', '2024-09-26', '2024-09-26 07:30', '2024-09-26 16:45'),
	('HIE87014MT', '2024-09-27', '2024-09-27 08:00', '2024-09-27 17:00'),
	('PHU90004BG', '2024-09-28', '2024-09-28 09:00', '2024-09-28 18:00'),
	('ANH85012PT', '2024-09-29', '2024-09-29 08:15', '2024-09-29 17:30'),
	('DUC00123SG', '2024-09-30', '2024-09-30 08:00', '2024-09-30 17:15'),
	('SON64145TP', '2024-10-01', '2024-10-01 07:30', '2024-10-01 16:45'),
	('BAO11022CF', '2024-10-02', '2024-10-02 08:30', '2024-10-02 17:30'),
	('NHU05145DN', '2024-10-03', '2024-10-03 09:00', '2024-10-03 18:00'),
	('KIM92123PQ', '2024-10-04', '2024-10-04 08:15', '2024-10-04 17:00'),
	('THA98110HG', '2024-10-05', '2024-10-05 07:45', '2024-10-05 16:30'),
	('DUC87021KT', '2024-10-06', '2024-10-06 08:30', '2024-10-06 17:15'),
	('HAI64129QP', '2024-10-07', '2024-10-07 09:00', '2024-10-07 18:00'),
	('PHU11015JW', '2024-10-08', '2024-10-08 07:15', '2024-10-08 16:45'),
	('LAM98111KT', '2024-10-09', '2024-10-09 08:00', '2024-10-09 17:00'),
	('SON64198TP', '2024-10-10', '2024-10-10 09:00', '2024-10-10 17:30'),
	('BAO11044CF', '2024-10-11', '2024-10-11 08:30', '2024-10-11 16:30'),
	('NHU05199DN', '2024-10-12', '2024-10-12 08:15', '2024-10-12 17:15'),
	('THA98130HG', '2024-10-13', '2024-10-13 09:00', '2024-10-13 18:00'),
	('DUC87030KT', '2024-10-14', '2024-10-14 07:30', '2024-10-14 16:45'),
	('HAI64130QP', '2024-10-15', '2024-10-15 08:00', '2024-10-15 17:00'),
	('PHU11016JW', '2024-10-16', '2024-10-16 09:00', '2024-10-16 18:00'),
	('THU05199HN', '2024-10-17', '2024-10-17 08:15', '2024-10-17 17:30'),
	('LAM98112KT', '2024-10-18', '2024-10-18 07:45', '2024-10-18 16:30'),
	('HUU11058CF', '2024-10-19', '2024-10-19 08:30', '2024-10-19 17:15'),
	('HUU92126QT', '2024-10-20', '2024-10-20 09:00', '2024-10-20 18:00'),
	('VAN90039BG', '2024-10-21', '2024-10-21 08:00', '2024-10-21 17:00'),
	('MIN85180PT', '2024-10-22', '2024-10-22 07:15', '2024-10-22 16:45'),
	('CHI75011CD', '2024-10-23', '2024-10-23 08:30', '2024-10-23 17:30'),
	('NHU00192SG', '2024-10-24', '2024-10-24 09:00', '2024-10-24 18:00'),
	('QUY92111QT', '2024-10-25', '2024-10-25 08:15', '2024-10-25 17:15'),
	('HIE87056MN', '2024-10-26', '2024-10-26 07:30', '2024-10-26 16:30'),
	('TON64138TP', '2024-10-27', '2024-10-27 08:30', '2024-10-27 17:00'),
	('BIS05143HN', '2024-10-28', '2024-10-28 09:00', '2024-10-28 18:00'),
	('DUC98166QT', '2024-10-29', '2024-10-29 08:00', '2024-10-29 17:30'),
	('HAN90084BG', '2024-10-30', '2024-10-30 07:45', '2024-10-30 17:15'),
	('PHU85149PT', '2024-10-31', '2024-10-31 08:15', '2024-10-31 18:00'),
	('THU75087YN', '2024-11-01', '2024-11-01 08:30', '2024-11-01 17:15'),
	('KIM00162JL', '2024-11-02', '2024-11-02 07:45', '2024-11-02 16:45'),
	('THO92114PH', '2024-11-03', '2024-11-03 09:00', '2024-11-03 17:30'),
	('DUC87043KT', '2024-11-04', '2024-11-04 07:30', '2024-11-04 16:30'),
	('HAI64127LP', '2024-11-05', '2024-11-05 08:15', '2024-11-05 17:00'),
	('KHA11069FH', '2024-11-06', '2024-11-06 08:00', '2024-11-06 17:15'),
	('THA05112TN', '2024-11-07', '2024-11-07 07:45', '2024-11-07 16:45'),
	('ANH98191KH', '2024-11-08', '2024-11-08 08:30', '2024-11-08 17:30'),
	('MOT90052BD', '2024-11-09', '2024-11-09 07:30', '2024-11-09 17:00'),
	('TAM85134PT', '2024-11-10', '2024-11-10 09:00', '2024-11-10 18:00'),
	('THI75018MN', '2024-11-11', '2024-11-11 08:15', '2024-11-11 16:30'),
	('DAN00184SG', '2024-11-12', '2024-11-12 07:45', '2024-11-12 17:15'),
	('THU87012MN', '2024-11-13', '2024-11-13 08:00', '2024-11-13 17:00'),
	('SON64122TP', '2024-11-14', '2024-11-14 08:30', '2024-11-14 18:00'),
	('BAO11031CF', '2024-11-15', '2024-11-15 07:30', '2024-11-15 16:45'),
	('MIN05178HN', '2024-11-16', '2024-11-16 08:15', '2024-11-16 17:30'),
	('HIE98151KT', '2024-11-17', '2024-11-17 09:00', '2024-11-17 18:00'),
	('TRI90027BG', '2024-11-18', '2024-11-18 08:00', '2024-11-18 17:15'),
	('THU85144PT', '2024-11-19', '2024-11-19 08:30', '2024-11-19 16:30'),
	('LAM05123HN', '2024-11-20', '2024-11-20 07:45', '2024-11-20 17:00'),
	('PHH98134BT', '2024-11-21', '2024-11-21 08:15', '2024-11-21 17:30'),
	('THH90078DA', '2024-11-22', '2024-11-22 09:00', '2024-11-22 18:00'),
	('QUY85167TC', '2024-11-23', '2024-11-23 07:30', '2024-11-23 16:45'),
	('THH75049XY', '2024-11-24', '2024-11-24 08:00', '2024-11-24 17:00'),
	('MIN00129JK', '2024-11-25', '2024-11-25 08:30', '2024-11-25 18:00'),
	('LAN92184PQ', '2024-11-26', '2024-11-26 07:45', '2024-11-26 17:15'),
	('THI87056MN', '2024-11-27', '2024-11-27 08:00', '2024-11-27 17:00'),
	('SON64185ZR', '2024-11-28', '2024-11-28 08:30', '2024-11-28 16:30'),
	('HAN11032CF', '2024-11-29', '2024-11-29 09:00', '2024-11-29 17:15'),
	('KIM05145HN', '2024-11-30', '2024-11-30 08:15', '2024-11-30 18:00'),
	('THA98192QT', '2024-12-01', '2024-12-01 07:30', '2024-12-01 16:45'),
	('CHI90056BD', '2024-12-02', '2024-12-02 08:00', '2024-12-02 17:00'),
	('HUU85177KT', '2024-12-03', '2024-12-03 08:30', '2024-12-03 18:00'),
	('THU75011DC', '2024-12-04', '2024-12-04 07:45', '2024-12-04 17:15'),
	('LAN92122DL', '2024-12-05', '2024-12-05 08:00', '2024-12-05 17:00'),
	('HUU87067PT', '2024-12-06', '2024-12-06 08:30', '2024-12-06 16:30'),
	('SON64195BL', '2024-12-07', '2024-12-07 09:00', '2024-12-07 18:00'),
	('HAI11077MN', '2024-12-08', '2024-12-08 07:15', '2024-12-08 17:00'),
	('TAM98188HG', '2024-12-09', '2024-12-09 08:00', '2024-12-09 17:30'),
	('THI90045QT', '2024-12-10', '2024-12-10 07:30', '2024-12-10 16:45'),
	('DUC85112LM', '2024-12-11', '2024-12-11 08:15', '2024-12-11 17:15'),
	('THU75092PK', '2024-12-12', '2024-12-12 09:00', '2024-12-12 18:00'),
	('MIN00149TB', '2024-12-13', '2024-12-13 08:30', '2024-12-13 17:00'),
	('VAN92166PH', '2024-12-14', '2024-12-14 07:45', '2024-12-14 16:30'),
	('HIE87058NC', '2024-12-15', '2024-12-15 08:00', '2024-12-15 17:30'),
	('KHA64101FP', '2024-12-16', '2024-12-16 08:30', '2024-12-16 18:00'),
	('HUU11045JW', '2024-12-17', '2024-12-17 07:30', '2024-12-17 16:45'),
	('THO05130TN', '2024-12-18', '2024-12-18 08:15', '2024-12-18 17:00'),
	('HIE05188HN', '2024-12-19', '2024-12-19 09:00', '2024-12-19 18:00'),
	('TAN98154QT', '2024-12-20', '2024-12-20 08:30', '2024-12-20 17:15'),
	('PHU90029BG', '2024-12-21', '2024-12-21 07:45', '2024-12-21 16:30'),
	('MIN00130GH', '2024-12-22', '2024-12-22 08:00', '2024-12-22 17:00'),
	('HAI90012PD', '2024-12-23', '2024-12-23 09:00', '2024-12-23 18:00'),
	('DUC75039MH', '2024-12-24', '2024-12-24 08:15', '2024-12-24 17:15'),
	('SON64140JG', '2024-12-25', '2024-12-25 07:30', '2024-12-25 16:45'),
	('BUI05123HJ', '2024-12-26', '2024-12-26 08:30', '2024-12-26 17:30'),
	('LAM98110KT', '2024-12-27', '2024-12-27 08:00', '2024-12-27 17:00'),
	('HIE87014MT', '2024-12-28', '2024-12-28 07:45', '2024-12-28 16:30'),
	('PHU90004BG', '2024-12-29', '2024-12-29 08:30', '2024-12-29 17:15'),
	('ANH85012PT', '2024-12-30', '2024-12-30 07:30', '2024-12-30 17:00'),
	('DUC00123SG', '2024-12-31', '2024-12-31 09:00', '2024-12-31 18:00'),
	('SON64145TP', '2025-01-01', '2025-01-01 08:30', '2025-01-01 17:15'),
	('BAO11022CF', '2025-01-01', '2025-01-01 07:45', '2025-01-01 16:45'),
	('NHU05145DN', '2025-01-02', '2025-01-02 09:00', '2025-01-02 17:30'),
	('KIM92123PQ', '2025-01-03', '2025-01-03 08:00', '2025-01-03 17:00'),
	('THA98110HG', '2025-01-04', '2025-01-04 08:15', '2025-01-04 17:15'),
	('DUC87021KT', '2025-01-05', '2025-01-05 07:30', '2025-01-05 16:30'),
	('HAI64129QP', '2025-01-06', '2025-01-06 08:45', '2025-01-06 17:45'),
	('PHU11015JW', '2025-01-07', '2025-01-07 09:00', '2025-01-07 18:00'),
	('LAM98111KT', '2025-01-08', '2025-01-08 08:30', '2025-01-08 17:15'),
	('SON64198TP', '2025-01-09', '2025-01-09 07:45', '2025-01-09 16:45'),
	('BAO11044CF', '2025-01-10', '2025-01-10 08:00', '2025-01-10 17:00'),
	('NHU05199DN', '2025-01-11', '2025-01-11 09:00', '2025-01-11 18:00'),
	('THA98130HG', '2025-01-12', '2025-01-12 08:15', '2025-01-12 17:15'),
	('DUC87030KT', '2025-01-13', '2025-01-13 08:30', '2025-01-13 17:30'),
	('HAI64130QP', '2025-01-14', '2025-01-14 07:30', '2025-01-14 16:30'),
	('PHU11016JW', '2025-01-15', '2025-01-15 08:45', '2025-01-15 17:45'),
	('THU05199HN', '2025-01-16', '2025-01-16 09:00', '2025-01-16 18:00'),
	('LAM98112KT', '2025-01-17', '2025-01-17 08:30', '2025-01-17 17:15'),
	('HUU11058CF', '2025-01-18', '2025-01-18 07:45', '2025-01-18 16:45'),
	('HUU92126QT', '2025-01-19', '2025-01-19 08:00', '2025-01-19 17:00'),
	('VAN90039BG', '2025-01-20', '2025-01-20 08:15', '2025-01-20 17:15'),
	('MIN85180PT', '2025-01-21', '2025-01-21 09:00', '2025-01-21 18:00'),
	('CHI75011CD', '2025-01-22', '2025-01-22 07:30', '2025-01-22 16:30'),
	('NHU00192SG', '2025-01-23', '2025-01-23 08:45', '2025-01-23 17:45'),
	('QUY92111QT', '2025-01-24', '2025-01-24 08:30', '2025-01-24 17:15'),
	('HIE87056MN', '2025-01-25', '2025-01-25 07:30', '2025-01-25 16:30'),
	('TON64138TP', '2025-01-26', '2025-01-26 09:00', '2025-01-26 18:00'),
	('BIS05143HN', '2025-01-27', '2025-01-27 08:15', '2025-01-27 17:15'),
	('DUC98166QT', '2025-01-28', '2025-01-28 07:45', '2025-01-28 16:45'),
	('HAN90084BG', '2025-01-29', '2025-01-29 08:00', '2025-01-29 17:00'),
	('PHU85149PT', '2025-01-30', '2025-01-30 09:00', '2025-01-30 18:00'),
	('THU75087YN', '2025-01-31', '2025-01-31 08:30', '2025-01-31 17:30'),
	('KIM00162JL', '2025-02-01', '2025-02-01 07:30', '2025-02-01 16:30'),
	('THO92114PH', '2025-02-02', '2025-02-02 08:45', '2025-02-02 17:15'),
	('DUC87043KT', '2025-02-03', '2025-02-03 09:00', '2025-02-03 18:00'),
	('HAI64127LP', '2025-02-04', '2025-02-04 08:30', '2025-02-04 17:15'),
	('KHA11069FH', '2025-02-05', '2025-02-05 07:45', '2025-02-05 16:45'),
	('THA05112TN', '2025-02-06', '2025-02-06 08:00', '2025-02-06 17:00'),
	('ANH98191KH', '2025-02-07', '2025-02-07 08:15', '2025-02-07 17:15'),
	('MOT90052BD', '2025-02-08', '2025-02-08 09:00', '2025-02-08 18:00'),
	('TAM85134PT', '2025-02-09', '2025-02-09 07:30', '2025-02-09 16:30'),
	('THI75018MN', '2025-02-10', '2025-02-10 08:45', '2025-02-10 17:45'),
	('DAN00184SG', '2025-02-11', '2025-02-11 08:30', '2025-02-11 17:15'),
	('THU87012MN', '2025-02-12', '2025-02-12 07:45', '2025-02-12 16:45'),
	('SON64122TP', '2025-02-13', '2025-02-13 08:00', '2025-02-13 17:00'),
	('BAO11031CF', '2025-02-14', '2025-02-14 09:00', '2025-02-14 18:00'),
	('MIN05178HN', '2025-02-15', '2025-02-15 08:30', '2025-02-15 17:30'),
	('HIE98151KT', '2025-02-16', '2025-02-16 07:30', '2025-02-16 16:30'),
	('TRI90027BG', '2025-02-17', '2025-02-17 08:15', '2025-02-17 17:15'),
	('THU85144PT', '2025-02-18', '2025-02-18 09:00', '2025-02-18 18:00'),
	('LAM05123HN', '2025-02-19', '2025-02-19 08:30', '2025-02-19 17:30'),
	('PHH98134BT', '2025-02-20', '2025-02-20 07:45', '2025-02-20 16:45'),
	('THH90078DA', '2025-02-21', '2025-02-21 08:00', '2025-02-21 17:00'),
	('QUY85167TC', '2025-02-22', '2025-02-22 08:15', '2025-02-22 17:15'),
	('THH75049XY', '2025-02-23', '2025-02-23 09:00', '2025-02-23 18:00'),
	('MIN00129JK', '2025-02-24', '2025-02-24 07:30', '2025-02-24 16:30'),
	('LAN92184PQ', '2025-02-25', '2025-02-25 08:45', '2025-02-25 17:45'),
	('THI87056MN', '2025-02-26', '2025-02-26 08:30', '2025-02-26 17:15'),
	('SON64185ZR', '2025-02-27', '2025-02-27 07:30', '2025-02-27 16:30'),
	('HAN11032CF', '2025-02-28', '2025-02-28 09:00', '2025-02-28 18:00'),
	('KIM05145HN', '2025-03-01', '2025-03-01 08:15', '2025-03-01 17:15'),
	('THA98192QT', '2025-03-02', '2025-03-02 08:30', '2025-03-02 17:30'),
	('CHI90056BD', '2025-03-03', '2025-03-03 07:45', '2025-03-03 17:00'),
	('HUU85177KT', '2025-03-04', '2025-03-04 09:00', '2025-03-04 18:00'),
	('THU75011DC', '2025-03-05', '2025-03-05 08:30', '2025-03-05 17:30'),
	('LAN92122DL', '2025-03-06', '2025-03-06 07:30', '2025-03-06 16:30'),
	('HUU87067PT', '2025-03-07', '2025-03-07 08:45', '2025-03-07 17:45'),
	('SON64195BL', '2025-03-08', '2025-03-08 09:00', '2025-03-08 18:00'),
	('HAI11077MN', '2025-03-09', '2025-03-09 08:15', '2025-03-09 17:15'),
	('TAM98188HG', '2025-03-10', '2025-03-10 08:30', '2025-03-10 17:30'),
	('THI90045QT', '2025-03-11', '2025-03-11 07:45', '2025-03-11 16:45'),
	('DUC85112LM', '2025-03-12', '2025-03-12 08:00', '2025-03-12 17:00'),
	('THU75092PK', '2025-03-13', '2025-03-13 09:00', '2025-03-13 18:00'),
	('MIN00149TB', '2025-03-14', '2025-03-14 08:30', '2025-03-14 17:30'),
	('VAN92166PH', '2025-03-15', '2025-03-15 07:30', '2025-03-15 16:30'),
	('HIE87058NC', '2025-03-16', '2025-03-16 08:15', '2025-03-16 17:15'),
	('KHA64101FP', '2025-03-17', '2025-03-17 09:00', '2025-03-17 18:00'),
	('HUU11045JW', '2025-03-18', '2025-03-18 08:30', '2025-03-18 17:30'),
	('THO05130TN', '2025-03-19', '2025-03-19 07:45', '2025-03-19 16:45'),
	('HIE05188HN', '2025-03-20', '2025-03-20 08:00', '2025-03-20 17:00'),
	('TAN98154QT', '2025-03-21', '2025-03-21 09:00', '2025-03-21 18:00'),
	('PHU90029BG', '2025-03-22', '2025-03-22 08:30', '2025-03-22 17:15'),
	('MIN00130GH', '2025-03-23', '2025-03-23 07:30', '2025-03-23 16:30'),
	('HAI90012PD', '2025-03-24', '2025-03-24 08:45', '2025-03-24 17:45'),
	('DUC75039MH', '2025-03-25', '2025-03-25 08:30', '2025-03-25 17:15'),
	('SON64140JG', '2025-03-26', '2025-03-26 09:00', '2025-03-26 18:00'),
	('BUI05123HJ', '2025-03-27', '2025-03-27 07:45', '2025-03-27 16:45'),
	('LAM98110KT', '2025-03-28', '2025-03-28 08:00', '2025-03-28 17:00'),
	('HIE87014MT', '2025-03-29', '2025-03-29 08:30', '2025-03-29 17:30'),
	('PHU90004BG', '2025-03-30', '2025-03-30 07:30', '2025-03-30 16:30'),
	('ANH85012PT', '2025-03-31', '2025-03-31 09:00', '2025-03-31 18:00'),
	('DUC00123SG', '2025-04-01', '2025-04-01 08:15', '2025-04-01 17:15'),
	('SON64145TP', '2025-04-01', '2025-04-01 07:45', '2025-04-01 16:45'),
	('BAO11022CF', '2025-04-02', '2025-04-02 08:30', '2025-04-02 17:30'),
	('NHU05145DN', '2025-04-03', '2025-04-03 09:00', '2025-04-03 18:00'),
	('KIM92123PQ', '2025-04-04', '2025-04-04 08:15', '2025-04-04 17:15'),
	('THA98110HG', '2025-04-05', '2025-04-05 07:30', '2025-04-05 16:30'),
	('DUC87021KT', '2025-04-06', '2025-04-06 08:30', '2025-04-06 17:30'),
	('HAI64129QP', '2025-04-07', '2025-04-07 08:30', '2025-04-07 17:00'),
	('PHU11015JW', '2025-04-08', '2025-04-08 07:45', '2025-04-08 16:45')
GO
--LƯƠNG
INSERT INTO LUONG (MANV, LUONGCOBAN) 
VALUES
	('VAN90039BG', 123000), 
	('MIN85180PT', 77000), 
	('CHI75011CD', 143000), 
	('NHU00192SG', 89000), 
	('QUY92111QT', 155000), 
	('HIE87056MN', 65000), 
	('TON64138TP', 187000), 
	('BIS05143HN', 104000), 
	('DUC98166QT', 175000), 
	('HAN90084BG', 92000), 
	('PHU85149PT', 158000), 
	('THU75087YN', 67000), 
	('KIM00162JL', 134000), 
	('THO92114PH', 78000), 
	('DUC87043KT', 120000), 
	('HAI64127LP', 163000), 
	('KHA11069FH', 53000), 
	('THA05112TN', 101000), 
	('ANH98191KH', 200000), 
	('MOT90052BD', 49000), 
	('TAM85134PT', 85000), 
	('THI75018MN', 142000), 
	('DAN00184SG', 67000), 
	('THU87012MN', 130000), 
	('SON64122TP', 165000), 
	('BAO11031CF', 110000), 
	('MIN05178HN', 120000), 
	('HIE98151KT', 95000), 
	('TRI90027BG', 156000), 
	('THU85144PT', 68000), 
	('LAM05123HN', 180000), 
	('PHH98134BT', 72000), 
	('THH90078DA', 138000), 
	('QUY85167TC', 135000), 
	('THH75049XY', 54000), 
	('MIN00129JK', 145000), 
	('LAN92184PQ', 82000), 
	('THI87056MN', 98000), 
	('SON64185ZR', 92000), 
	('HAN11032CF', 130000), 
	('KIM05145HN', 157000), 
	('THA98192QT', 66000), 
	('CHI90056BD', 124000), 
	('HUU85177KT', 70000), 
	('THU75011DC', 158000), 
	('LAN92122DL', 119000), 
	('HUU87067PT', 107000), 
	('SON64195BL', 99000), 
	('HAI11077MN', 114000), 
	('TAM98188HG', 172000), 
	('THI90045QT', 59000), 
	('DUC85112LM', 162000), 
	('THU75092PK', 60000), 
	('MIN00149TB', 85000), 
	('VAN92166PH', 132000), 
	('HIE87058NC', 56000), 
	('KHA64101FP', 147000), 
	('HUU11045JW', 135000), 
	('THO05130TN', 97000), 
	('HIE05188HN', 99000), 
	('TAN98154QT', 178000), 
	('PHU90029BG', 45000), 
	('MIN00130GH', 155000), 
	('HAI90012PD', 71000), 
	('DUC75039MH', 190000), 
	('SON64140JG', 78000), 
	('BUI05123HJ', 104000), 
	('LAM98110KT', 150000), 
	('HIE87014MT', 122000), 
	('PHU90004BG', 65000), 
	('ANH85012PT', 81000), 
	('THU75097YN', 111000), 
	('DUC00123SG', 135000), 
	('SON64145TP', 75000), 
	('BAO11022CF', 86000), 
	('NHU05145DN', 92000), 
	('KIM92123PQ', 162000), 
	('THA98110HG', 87000), 
	('DUC87021KT', 139000), 
	('HAI64129QP', 68000), 
	('PHU11015JW', 157000), 
	('LAM98111KT', 72000), 
	('SON64198TP', 105000), 
	('BAO11044CF', 130000), 
	('NHU05199DN', 83000), 
	('THA98130HG', 164000), 
	('DUC87030KT', 94000), 
	('HAI64130QP', 180000), 
	('PHU11016JW', 112000), 
	('THU05199HN', 50000), 
	('LAM98112KT', 109000), 
	('HUU11058CF', 148000), 
	('HUU92126QT', 137000)
GO
--DOANH THU DỰ ÁN
INSERT INTO DTDUAN (MADA, MALH, MAKV, DSMARR)
VALUES
	('1XNN01', 'CCT34', '11', 'MUA75'),
    ('1XNN05', 'CTH17', '12', 'NANG45'),
    ('1XNN13', 'CTK24', '14', 'NHA55'),
INSERT INTO DTDUAN (MADA, MALH, MAKV, DSMARR)
VALUES
    ('1XNN17', 'CTN13', '15', 'NHAN45'),
    ('1XNN21', 'CTT31', '16', 'PHA25'),
    ('1XNN25', 'KDC15', '17', 'SANG50'),
    ('1XNN29', 'KDC32', '18', 'TAI15'),
    ('1XNN33', 'KHT18', '19', 'THI10'),
    ('1XNN37', 'KHT23', '20', 'THICONG70'),
    ('2XNB02', 'KHT25', '21', 'THIET50'),
    ('2XNB06', 'NCC14', '22', 'THIETKE65'),
    ('2XNB10', 'NCC26', '23', 'TIEN40'),
    ('2XNB14', 'NCC27', '24', 'VAT60'),
    ('2XNB18', 'NCC28', '25', 'XAY10'),
    ('2XNB22', 'NCC29', '26', 'XUAN70'),
    ('2XNB26', 'NCC30', '27', 'ANH20'),
    ('2XNB30', 'NHX11', '28', 'ANHUNG90'),
    ('2XNB34', 'TCT10', '29', 'BAO20'),
    ('2XNB38', 'TTC22', '30', 'BAO75'),
    ('3XCC03', 'TTM19', '31', 'BAOHIEM85'),
    ('3XCC07', 'TTM33', '32', 'BOC55'),
    ('3XCC11', 'VHD21', '33', 'CHAT30'),
    ('3XCC15', 'VTC12', '34', 'CHIPHIEU95'),
    ('3XCC19', 'CCT16', '35', 'DONG30'),
    ('3XCC23', 'CCT20', '36', 'DONG60'),
    ('3XCC27', 'CCT34', '37', 'GION40'),
    ('3XCC31', 'CTH17', '38', 'HONG35'),
    ('3XCC35', 'CTH35', '39', 'KHAN65'),
    ('3XCC39', 'CTK24', '40', 'KIEM80'),
    ('4XCP04', 'CTN13', '41', 'LUQ15'),
    ('4XCP08', 'CTT31', '42', 'MOI35'),
    ('4XCP12', 'KDC15', '43', 'MUA75'),
    ('4XCP16', 'KDC32', '44', 'NANG45'),
    ('4XCP20', 'KHT18', '45', 'NGH25'),
    ('4XCP24', 'KHT23', '46', 'NHA55'),
    ('4XCP28', 'KHT25', '47', 'NHAN45'),
    ('4XCP32', 'NCC14', '48', 'PHA25'),
    ('4XCP36', 'NCC26', '49', 'SANG50'),
    ('4XCP40', 'NCC27', '50', 'TAI15'),
	('1XNN01', 'CCT16', '51', 'MOI35'),
    ('1XNN05', 'CCT20', '52', 'MUA75'),
    ('1XNN09', 'CCT34', '53', 'NANG45'),
    ('1XNN13', 'CTH17', '54', 'NGH25'),
    ('1XNN17', 'CTH35', '55', 'NHA55'),
    ('1XNN21', 'CTK24', '56', 'NHAN45'),
    ('1XNN25', 'CTN13', '57', 'PHA25'),
    ('1XNN29', 'CTT31', '58', 'SANG50'),
    ('1XNN33', 'KDC15', '59', 'TAI15'),
    ('1XNN37', 'KDC32', '60', 'THI10'),
    ('2XNB02', 'KHT18', '61', 'THICONG70'),
    ('2XNB06', 'KHT23', '62', 'THIET50'),
    ('2XNB10', 'KHT25', '63', 'THIETKE65'),
    ('2XNB14', 'NCC14', '64', 'TIEN40'),
    ('2XNB18', 'NCC26', '65', 'VAT60'),
    ('2XNB22', 'NCC27', '66', 'XAY10'),
    ('2XNB26', 'NCC28', '67', 'XUAN70'),
    ('2XNB30', 'NCC29', '68', 'ANH20'),
    ('2XNB34', 'NCC30', '69', 'ANHUNG90'),
    ('2XNB38', 'NHX11', '70', 'BAO20'),
    ('3XCC03', 'TCT10', '71', 'BAO75'),
    ('3XCC07', 'TTC22', '72', 'BAOHIEM85'),
    ('3XCC11', 'TTM19', '73', 'BOC55'),
    ('3XCC15', 'TTM33', '74', 'CHAT30'),
    ('3XCC19', 'VHD21', '75', 'CHIPHIEU95'),
    ('3XCC23', 'VTC12', '76', 'DONG30'),
    ('3XCC27', 'CCT16', '77', 'DONG60'),
    ('3XCC31', 'CCT20', '78', 'GION40'),
    ('3XCC35', 'CCT34', '79', 'HONG35'),
    ('3XCC39', 'CTH17', '80', 'KHAN65'),
    ('4XCP04', 'CTH35', '81', 'KIEM80'),
    ('4XCP08', 'CTK24', '82', 'LUQ15'),
    ('4XCP12', 'CTN13', '83', 'MOI35'),
    ('4XCP16', 'CTT31', '84', 'MUA75'),
    ('4XCP20', 'KDC15', '85', 'NANG45'),
    ('4XCP24', 'KDC32', '86', 'NGH25'),
    ('4XCP28', 'KHT18', '87', 'NHA55'),
    ('4XCP32', 'KHT23', '88', 'NHAN45'),
    ('4XCP36', 'KHT25', '89', 'PHA25'),
    ('4XCP40', 'NCC14', '90', 'SANG50'),
    ('1XNN01', 'CCT16', '11', 'ANH20'),
    ('1XNN05', 'CCT20', '12', 'ANHUNG90'),
    ('1XNN09', 'CCT34', '14', 'BAO20'),
    ('1XNN13', 'CTH17', '15', 'BAO75'),
    ('1XNN17', 'CTH35', '16', 'BAOHIEM85'),
    ('1XNN21', 'CTK24', '17', 'BOC55'),
    ('1XNN25', 'CTN13', '18', 'CHAT30'),
    ('1XNN29', 'CTT31', '19', 'CHIPHIEU95'),
    ('1XNN33', 'KDC15', '20', 'DONG30'),
    ('1XNN37', 'KDC32', '21', 'DONG60'),
    ('2XNB02', 'KHT18', '22', 'GION40'),
    ('2XNB06', 'KHT23', '23', 'HONG35'),
    ('2XNB10', 'KHT25', '24', 'KHAN65'),
    ('2XNB14', 'NCC14', '25', 'KIEM80'),
    ('2XNB18', 'NCC26', '26', 'LUQ15'),
    ('2XNB22', 'NCC27', '27', 'MOI35'),
    ('2XNB26', 'NCC28', '28', 'MUA75'),
    ('2XNB30', 'NCC29', '29', 'NANG45'),
    ('2XNB34', 'NCC30', '30', 'NGH25'),
    ('2XNB38', 'NHX11', '31', 'NHA55'),
    ('3XCC03', 'TCT10', '32', 'NHAN45'),
    ('3XCC07', 'TTC22', '33', 'PHA25'),
    ('3XCC11', 'TTM19', '34', 'SANG50'),
    ('3XCC15', 'TTM33', '35', 'TAI15'),
    ('3XCC19', 'VHD21', '36', 'THI10'),
    ('3XCC23', 'VTC12', '37', 'THICONG70'),
    ('3XCC27', 'CCT16', '38', 'THIET50'),
    ('3XCC31', 'CCT20', '39', 'THIETKE65'),
    ('3XCC35', 'CCT34', '40', 'TIEN40'),
    ('3XCC39', 'CTH17', '41', 'VAT60'),
    ('4XCP04', 'CTH35', '42', 'XAY10'),
    ('4XCP08', 'CTK24', '43', 'XUAN70'),
    ('4XCP12', 'CTN13', '44', 'ANH20'),
    ('4XCP16', 'CTT31', '45', 'ANHUNG90'),
    ('4XCP20', 'KDC15', '46', 'BAO20'),
    ('4XCP24', 'KDC32', '47', 'BAO75'),
    ('4XCP28', 'KHT18', '48', 'BAOHIEM85'),
    ('4XCP32', 'KHT23', '49', 'BOC55'),
    ('4XCP36', 'KHT25', '50', 'CHAT30'),
    ('4XCP40', 'NCC14', '51', 'CHIPHIEU95'),
    ('1XNN01', 'NCC26', '52', 'DONG30'),
    ('1XNN05', 'NCC27', '53', 'DONG60'),
    ('1XNN09', 'NCC28', '54', 'GION40'),
    ('1XNN13', 'NCC29', '55', 'HONG35'),
    ('1XNN17', 'NCC30', '56', 'KHAN65'),
    ('1XNN21', 'NHX11', '57', 'KIEM80'),
    ('1XNN25', 'TCT10', '58', 'LUQ15'),
    ('1XNN29', 'TTC22', '59', 'MOI35'),
    ('1XNN33', 'TTM19', '60', 'MUA75'),
    ('1XNN37', 'TTM33', '61', 'NANG45'),
    ('2XNB02', 'VHD21', '62', 'NGH25'),
    ('2XNB06', 'VTC12', '63', 'NHA55'),
    ('2XNB10', 'CCT16', '64', 'NHAN45'),
    ('2XNB14', 'CCT20', '65', 'PHA25'),
    ('2XNB18', 'CCT34', '66', 'SANG50'),
    ('2XNB22', 'CTH17', '67', 'TAI15'),
    ('2XNB26', 'CTH35', '68', 'THI10'),
    ('2XNB30', 'CTK24', '69', 'THICONG70'),
    ('2XNB34', 'CTN13', '70', 'THIET50'),
    ('2XNB38', 'CTT31', '71', 'THIETKE65'),
    ('3XCC03', 'KDC15', '72', 'TIEN40'),
    ('3XCC07', 'KDC32', '73', 'VAT60'),
    ('3XCC11', 'KHT18', '74', 'XAY10'),
    ('3XCC15', 'KHT23', '75', 'XUAN70'),
    ('3XCC19', 'KHT25', '76', 'ANH20'),
    ('3XCC23', 'NCC14', '77', 'ANHUNG90'),
    ('3XCC27', 'NCC26', '78', 'BAO20'),
    ('3XCC31', 'NCC27', '79', 'BAO75'),
    ('3XCC35', 'NCC28', '80', 'BAOHIEM85'),
    ('3XCC39', 'NCC29', '81', 'BOC55'),
    ('4XCP04', 'NCC30', '82', 'CHAT30'),
    ('4XCP08', 'NHX11', '83', 'CHIPHIEU95'),
    ('4XCP12', 'TCT10', '84', 'DONG30'),
    ('4XCP16', 'TTC22', '85', 'DONG60'),
    ('4XCP20', 'TTM19', '86', 'GION40'),
    ('4XCP24', 'TTM33', '87', 'HONG35'),
    ('4XCP28', 'VHD21', '88', 'KHAN65'),
    ('4XCP32', 'VTC12', '89', 'KIEM80'),
    ('4XCP36', 'CCT16', '90', 'LUQ15')
GO
--INSERT CHO CÂU 2
INSERT INTO NHANVIEN (MANV, HOLOT, TENNV, NAMSINH, GIOITINH, MAPB, MACV) VALUES
	('NGU05111HH', N'Ngô Tấn', 'Khang', 2005, 1, 'GS789', 'CHC016'),
	('HON00222AA', N'Đặng Hồng', 'Linh', 2000, 0, 'KH123', 'QMV039');
INSERT INTO HOPDONG (MAHD, TENHD, LOAI, NGAYBD, NGAYKT_DUTINH) VALUES
	('NCC39', N'Xây cầu vượt núi', 3, '2020-01-30', '2022-07-18'),
	('NCC40', N'Xây nhà dân làng', 2, '2021-03-12', '2023-12-22');
INSERT INTO DUAN (MADA,TIENCOC, TIENNGHIEMTHU_DUTINH) VALUES
	('3NCC39', 1930600000, 4000000000),
	('2NCC40', 720000000, 960000000);
INSERT INTO DUANTHEOHOPDONG (MADA, MANV, MAHD, NGAYKT) VALUES
	('3NCC39', 'NGU05111HH', 'NCC39', '2024-09-20'),
	('2NCC40', 'HON00222AA', 'NCC40', '2024-10-10');
GO
--CONGVIEC3NHANVIEN
UPDATE NHANVIEN
SET MACV = 'GTB044' 
WHERE MANV = 'SON64185ZR' OR MANV = 'HIE87014MT';
--NHANVIENKHOE
UPDATE THONGTINSUCKHOE 
SET TIENSUBENH = N'Không', CHIEUCAO = 171
WHERE MANV = 'CHI90056BD' OR MANV = 'THI75018MN'



-----------------------------------------------------------------------------------------------------------------------------------------------------------



--TẠO VIEW
--Tạo khung nhìn về những nhân viên không bị bệnh, có chiều cao hơn m7, biết tiếng anh, có tham gia vào hợp đồng loại 2 trở lên
--và có người thân và có bảo hiểm sức khỏe và tên hợp đồng có chữ XÂY
CREATE VIEW NHANVIENKHOE AS
SELECT DISTINCT NV.MANV AS 'Mã NV', CONCAT(HOLOT, ' ', TENNV) AS 'Họ và tên', 
				CASE
					WHEN GIOITINH = 1 THEN N'Nam'
					ELSE N'Nữ'
				END AS N'Giới tính',
				CHIEUCAO AS N'Chiều cao',
				TIENSUBENH AS N'Tiền sử bệnh',
				LOAIBAOHIEM AS N'Bảo hiểm',
				TENNT AS N'Tên người thân',
				TENHD AS N'Tên hợp đồng',
				LOAI AS N'Loại'
FROM NHANVIEN NV, NHANTHAN NT, DSNGONNGU NN, 
	 VITRICONGVIEC VT, DSCHUYENMON CM, DUANTHEOHOPDONG DAHD, 
	 HOPDONG HD, THONGTINBAOHIEM BH, THONGTINSUCKHOE SK
WHERE NV.MANV = NT.MANV AND NV.MACV = VT.MACV AND VT.MACM = CM.MACM 
	  AND NV.MANV = DAHD.MANV AND HD.MAHD = DAHD.MAHD AND NV.MANV = SK.MANV AND NV.MANV = BH.MANV
	  AND TENNN = 'ANH' AND LOAI >= 2 AND LOAIBAOHIEM = N'Sức khỏe' AND TIENSUBENH = N'Không' AND CHIEUCAO > 170 AND TENHD LIKE 'XÂY%'
SELECT * FROM NHANVIENKHOE

--Tạo khung nhìn những dự án có trung bình lương cơ bản của nhân viên trong khoảng từ 70000 đến 130000,
--Năm bắt đầu phải lớn hơn bằng năm 2024 và tổng nghiệm thu phải lớn hơn 1 tỷ
CREATE VIEW DUANTRONGDIEM AS
SELECT DISTINCT DA.MADA AS N'Mã dự án',
				TENHD AS N'Tên dự án',
				AVG(LUONGCOBAN) AS N'Trung bình LCB',
				NGAYBD AS N'Ngày bắt đầu',
				SUM(TIENNGHIEMTHU_TONG) AS 'Tổng nghiệm thu'
FROM NHANVIEN NV, LUONG L, DUANTHEOHOPDONG DAHD, HOPDONG HD, DUAN DA, DTDUAN DT
WHERE NV.MANV = L.MANV AND NV.MANV = DAHD.MANV AND HD.MAHD = DAHD.MAHD AND DA.MADA = DAHD.MADA AND DA.MADA = DT.MADA
	  AND YEAR(NGAYBD) >= 2024
GROUP BY DA.MADA, TENHD, NGAYBD
HAVING AVG(LUONGCOBAN) < 130000 AND AVG(LUONGCOBAN) > 70000 AND SUM(TIENNGHIEMTHU_TONG) > 1000000000

SELECT * FROM DUANTRONGDIEM

-------
CREATE VIEW ViTriCongViecCo3NhanVien AS
SELECT 
	NV.MACV,
	VTCV.TENCV,
	LOAIBAOHIEM,
	MAX(TIENCOC) AS N'Tiền cọc',
	COUNT(NV.MACV) AS N'Số nhân viên'
FROM (VITRICONGVIEC VTCV JOIN NHANVIEN NV ON NV.MACV=VTCV.MACV)
	JOIN THONGTINBAOHIEM BH ON BH.MANV=NV.MANV
	JOIN DUANTHEOHOPDONG DAHD ON DAHD.MANV=NV.MANV
	JOIN DUAN DA ON DA.MADA=DAHD.MADA
WHERE LOAIBAOHIEM = N'Nhân thọ'
GROUP BY NV.MACV, VTCV.TENCV, LOAIBAOHIEM
HAVING 
	COUNT(NV.MACV) >= 3 AND 
	MAX(DA.TIENCOC) > 200000;
SELECT * FROM ViTriCongViecCo3NhanVien
------
CREATE VIEW NhanVienLuongThap AS
SELECT
	NV.*,
	DAHD.MAHD, DAHD.NGAYKT,
	LUONGCOBAN, 
	DTKV.MAKV, TENTINH,
	LOAI
FROM (NHANVIEN NV JOIN DUANTHEOHOPDONG DAHD ON DAHD.MANV=NV.MANV)
	JOIN PHONGBAN PB ON PB.MAPB=NV.MAPB
	JOIN DTTHEOKV DTKV ON DTKV.MAKV=PB.DIADIEM
	JOIN LUONG L ON L.MANV=NV.MANV
	JOIN HOPDONG HD ON HD.MAHD=DAHD.MAHD
WHERE 
	DIADIEM BETWEEN 29 AND 33
	AND HD.LOAI >= 3
	AND LUONGCOBAN < 100000;

--Hãy cho ra tất cả dữ liệu của bảng dữ liệu và không trùng lặp manv
SELECT DISTINCT NV.*
FROM NHANVIEN NV
JOIN (
    SELECT MANV, MIN(HOLOT) AS HOLOT, MIN(TENNV) AS TENNV, MIN(NAMSINH) AS NAMSINH,
           MIN(GIOITINH) AS GIOITINH, MIN(MAPB) AS MAPB, MIN(MACV) AS MACV
    FROM NHANVIEN
    GROUP BY MANV
) AS UniqueEmployees ON NV.MANV = UniqueEmployees.MANV;




-----------------------------------------------------------------------------------------------------------------------------------------------------------------------




--TẠO STORED PROCEDURE



--LƯƠNG THEO THÁNG CỦA MỘT NHÂN VIÊN YÊU CẦU THEO MANV
CREATE PROC sp_LUONGTHEOTHANGNHANVIEN 
	@THANG TINYINT,
	@NAM INT,
	@MANV VARCHAR(10)
AS
BEGIN
	DECLARE @TONGCA_VAL FLOAT;
	DECLARE @TONGCA FLOAT = 0;
	DECLARE @LUONGCOBAN MONEY;
	DECLARE @THUONGPHAT_VAL MONEY;
	DECLARE @THUONGPHAT MONEY = 0;
	DECLARE @NGAYCC DATE;
	DECLARE @NGAY DATE;
	DECLARE @HT VARCHAR(2);
	DECLARE i CURSOR FOR
	SELECT TONGCA, NGAYCC FROM CHAMCONG WHERE MANV = @MANV;
	OPEN i;
	FETCH NEXT FROM i INTO @TONGCA_VAL, @NGAYCC;
	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @TONGCA =
			CASE
				WHEN MONTH(@NGAYCC) = @THANG AND YEAR(@NGAYCC) = @NAM THEN @TONGCA + @TONGCA_VAL
				ELSE @TONGCA 
			END
		FETCH NEXT FROM i INTO @TONGCA_VAL, @NGAYCC;
	END
	CLOSE i;
	DEALLOCATE i;
	SELECT @LUONGCOBAN = LUONGCOBAN FROM LUONG WHERE MANV = @MANV;
	DECLARE j CURSOR FOR
	SELECT NGAY, HINHTHUC, TONG FROM DSTHUONGPHAT WHERE MANV = @MANV
	OPEN j;
	FETCH NEXT FROM j INTO @NGAY, @HT, @THUONGPHAT_VAL;
	WHILE @@FETCH_STATUS = 0 
	BEGIN
		SET @THUONGPHAT =
			CASE 
				WHEN MONTH(@NGAY) = @THANG AND YEAR(@NGAY) = @NAM THEN
				CASE
					WHEN @HT = 'KT' THEN @THUONGPHAT + @THUONGPHAT_VAL
					WHEN @HT = 'KL' THEN @THUONGPHAT - @THUONGPHAT_VAL
				END
				ELSE @THUONGPHAT
			END

		FETCH NEXT FROM j INTO @NGAY, @HT, @THUONGPHAT_VAL;
	END
	CLOSE j;
	DEALLOCATE j;
	PRINT 'LUONG: ' + CAST(@LUONGCOBAN AS VARCHAR(20));
	PRINT 'TONGCA: ' + CAST(@TONGCA AS VARCHAR(20));
	PRINT 'THUONGPHAT: ' + CAST(@THUONGPHAT AS VARCHAR(20));
	PRINT N'LƯƠNG THÁNG ' + CAST(@THANG AS VARCHAR(2)) + N' CỦA NHÂN VIÊN CÓ MÃ ' + @MANV + ' LÀ: ' + CAST(CAST((@THUONGPHAT + @LUONGCOBAN * @TONGCA) AS INT) 
	AS VARCHAR(20)) + N' ĐỒNG';
END
GO
EXEC sp_LUONGTHEOTHANGNHANVIEN 10, 2024, 'VAN90039BG'
DROP PROC sp_LUONGTHEOTHANGNHANVIEN
GO
--DOANH THU THEO THÁNG
CREATE PROC sp_DOANHTHUTHEOTHANG
	@THANG TINYINT,
	@NAM INT
AS
BEGIN
	DECLARE @RES MONEY = 0;
	DECLARE @GIACATONG MONEY;
	DECLARE @HSTHITRUONG INT = 1;
	DECLARE @NGAYSDDV DATE;
	DECLARE @NGAYKT DATE;
	DECLARE @TIENNGHIEMTHU_TONG MONEY;
	DECLARE @TIENCOC MONEY;
	DECLARE @DAYHS DATE = DATEFROMPARTS(@NAM, @THANG, 1);
	DECLARE @HSTAMTHOI INT;
	--TÌM GIÁ TRỊ HSTHITRUONG 
	SELECT TOP 1 @HSTHITRUONG = HSTHITRUONG FROM BIENDONGTHITRUONGTHEONAM WHERE MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM ORDER BY MONTH(THOIGIAN) DESC
	DECLARE I CURSOR FOR
	SELECT GIACATONG, NGAYSDDV FROM  DTDICHVU WHERE MONTH(NGAYSDDV) = @THANG AND YEAR(NGAYSDDV) = @NAM ORDER BY NGAYSDDV ASC
	DECLARE J CURSOR FOR
	SELECT TIENNGHIEMTHU_TONG, NGAYKT FROM  DTDUAN DA, DUANTHEOHOPDONG HD WHERE MONTH(NGAYKT) = @THANG AND YEAR(NGAYKT) = @NAM AND DA.MADA = HD.MADA ORDER BY NGAYKT ASC
	OPEN I;
	OPEN J;
	FETCH NEXT FROM I INTO @GIACATONG, @NGAYSDDV
	DECLARE @FSI INT = @@FETCH_STATUS;
	FETCH NEXT FROM J INTO @TIENNGHIEMTHU_TONG, @NGAYKT
	DECLARE @FSJ INT = @@FETCH_STATUS;
	WHILE @FSI = 0 OR @FSJ = 0
	BEGIN
		--TRƯỜNG HỢP HAI SỐ NGÀY CÓ SỰ CHÊNH LỆCH
		IF(@FSI = 0 AND @FSJ = 0)
		BEGIN
			IF (DAY(@NGAYSDDV) <> DAY(@NGAYKT))
			BEGIN
				--TÌM HỆ SỐ THỊ TRƯỜNG KHI CHỈ CÓ NGAYSDDV
				IF (DAY(@NGAYSDDV) < DAY(@NGAYKT))
				BEGIN
					DECLARE @DAYHSTAMTHOI DATE;
					SET @DAYHSTAMTHOI = @DAYHS
					IF (DAY(@DAYHSTAMTHOI) < DAY(@NGAYSDDV))
					BEGIN			
						DECLARE TT CURSOR FOR
						SELECT HSTHITRUONG, THOIGIAN FROM BIENDONGTHITRUONGTHEONAM WHERE DAY(THOIGIAN) <= DAY(@NGAYSDDV) AND MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM
						OPEN TT
						FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI

						WHILE  @@FETCH_STATUS = 0
						BEGIN
							SET @HSTHITRUONG = @HSTAMTHOI  
							SET @DAYHS = @DAYHSTAMTHOI
							FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
						END	

						CLOSE TT
						DEALLOCATE TT
					END
					SET @FSI = @@FETCH_STATUS
					SET @RES = @RES + @GIACATONG * @HSTHITRUONG
					FETCH NEXT FROM I INTO @GIACATONG, @NGAYSDDV
				END
				--TÌM HỆ SỐ THỊ TRƯỜNG KHI CHỈ CÓ NGAYKT
				ELSE
				BEGIN
					SET @DAYHSTAMTHOI = @DAYHS
					IF (DAY(@DAYHSTAMTHOI) < DAY(@NGAYKT))
					BEGIN			
						DECLARE TT CURSOR FOR
						SELECT HSTHITRUONG, THOIGIAN FROM BIENDONGTHITRUONGTHEONAM WHERE DAY(THOIGIAN) <= DAY(@NGAYKT) AND MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM	
						OPEN TT
						FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI

						WHILE  @@FETCH_STATUS = 0
						BEGIN
							SET @HSTHITRUONG = @HSTAMTHOI  
							SET @DAYHS = @DAYHSTAMTHOI
							FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
						END

						CLOSE TT
						DEALLOCATE TT
					END
					SET @RES = @RES + @TIENNGHIEMTHU_TONG * @HSTHITRUONG
					FETCH NEXT FROM J INTO @TIENNGHIEMTHU_TONG, @NGAYKT
					SET @FSJ = @@FETCH_STATUS
					
				END
			END
			--TRƯỜNG HỢP HAI NGÀY TRÙNG NHAU
			ELSE
			BEGIN
				SET @DAYHSTAMTHOI = @DAYHS
				IF (DAY(@DAYHSTAMTHOI) < DAY(@NGAYKT))
				BEGIN			
					DECLARE TT CURSOR FOR
					SELECT HSTHITRUONG, THOIGIAN FROM BIENDONGTHITRUONGTHEONAM WHERE DAY(THOIGIAN) <= DAY(@NGAYKT) AND MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM	
					OPEN TT
					FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI

					WHILE  @@FETCH_STATUS = 0
					BEGIN
						SET @HSTHITRUONG = @HSTAMTHOI  
						SET @DAYHS = @DAYHSTAMTHOI
						FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
					END
					CLOSE TT
					DEALLOCATE TT
				END
				SET @RES = @RES + (@TIENNGHIEMTHU_TONG + @GIACATONG) * @HSTHITRUONG
				FETCH NEXT FROM I INTO @GIACATONG, @NGAYSDDV
				SET @FSI = @@FETCH_STATUS
				FETCH NEXT FROM J INTO @TIENNGHIEMTHU_TONG, @NGAYKT
				SET @FSJ = @@FETCH_STATUS	
			END
		END
		IF(@FSJ <> 0)
		BEGIN
			SET @DAYHSTAMTHOI = @DAYHS
			IF (DAY(@DAYHSTAMTHOI) < DAY(@NGAYSDDV))
				BEGIN			
					DECLARE TT CURSOR FOR
					SELECT HSTHITRUONG, THOIGIAN FROM BIENDONGTHITRUONGTHEONAM WHERE DAY(THOIGIAN) <= DAY(@NGAYSDDV) AND MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM
					OPEN TT
					FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
					WHILE  @@FETCH_STATUS = 0
					BEGIN
						SET @HSTHITRUONG = @HSTAMTHOI  
						SET @DAYHS = @DAYHSTAMTHOI
						FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
					END	
					CLOSE TT
					DEALLOCATE TT
				END	
			SET @RES = @RES + @GIACATONG * @HSTHITRUONG
			FETCH NEXT FROM I INTO @GIACATONG, @NGAYSDDV
			SET @FSI = @@FETCH_STATUS
			
		END
		IF(@FSI <> 0)
		BEGIN
			SET @DAYHSTAMTHOI = @DAYHS
			IF (DAY(@DAYHSTAMTHOI) < DAY(@NGAYKT))
			BEGIN			
				DECLARE TT CURSOR FOR
				SELECT HSTHITRUONG, THOIGIAN FROM BIENDONGTHITRUONGTHEONAM WHERE DAY(THOIGIAN) <= DAY(@NGAYKT) AND MONTH(THOIGIAN) = @THANG AND YEAR(THOIGIAN) = @NAM	
				OPEN TT
				FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
				WHILE  @@FETCH_STATUS = 0
				BEGIN
					SET @HSTHITRUONG = @HSTAMTHOI  
					SET @DAYHS = @DAYHSTAMTHOI
					FETCH NEXT FROM TT INTO @HSTAMTHOI, @DAYHSTAMTHOI
				END
				CLOSE TT
				DEALLOCATE TT		
			END
			SET @RES = @RES + ISNULL(@TIENNGHIEMTHU_TONG, 0) * CAST(ISNULL(@HSTHITRUONG, 1) AS MONEY)
			FETCH NEXT FROM J INTO @TIENNGHIEMTHU_TONG, @NGAYKT
			SET @FSJ = @@FETCH_STATUS
			
		END
	END
	CLOSE I
	DEALLOCATE I
	CLOSE J
	DEALLOCATE J
	PRINT 'DOANHTHUCHUATINHCOC: ' + CAST(@RES AS VARCHAR(50));
	--DECLARE @TIENCOCTAMTHOI MONEY
	DECLARE TC CURSOR FOR
	SELECT TIENCOC FROM DUAN DA, DUANTHEOHOPDONG DAHD, HOPDONG HD WHERE MONTH(NGAYBD) = @THANG AND YEAR(NGAYBD) = @NAM AND DA.MADA = DAHD.MADA AND HD.MAHD = DAHD.MAHD
	OPEN TC
	FETCH NEXT FROM TC INTO @TIENCOC
	DECLARE @TIENCOCTAMTHOI MONEY;
	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @RES = @RES + @TIENCOC
		FETCH NEXT FROM TC INTO @TIENCOC
	END
	CLOSE TC
	DEALLOCATE TC
	PRINT N'DOANH THU CỦA THÁNG ' + CAST(@THANG AS VARCHAR(2)) + N' NĂM ' + CAST(@NAM AS VARCHAR(4)) + N' LÀ: ' + CAST(CAST(@RES AS BIGINT) AS VARCHAR(50)) + N' ĐỒNG'
END
GO
EXEC sp_DOANHTHUTHEOTHANG 5, 2024
DROP PROC sp_DOANHTHUTHEOTHANG;


--Cho biết công việc nào có hệ số lương theo yêu và nhân viên nào đang làm công việc này (nếu có trên hai thì phải trung bình tất cả công việc đó lại
--Hãy kiểm tra xem TRUNG BÌNH LƯƠNG CƠ BẢN của những nhân viên CÓ THAM GIA CÔNG VIỆC này có 
--cao hơn hay thấp hơn TRUNG BÌNH LƯƠNG CƠ BẢN của các nhân viên KHÔNG LÀM CÔNG VIỆC đó hay không? Nếu có hãy cho biết cao hơn bao nhiêu phần trăm
CREATE TYPE dbo.DSMACV AS TABLE
(
	DSMACV VARCHAR(6)
)


CREATE PROC sp_CHIATBHAIDULIEU 
	@HSL FLOAT
AS
BEGIN
	
	DECLARE @MACV VARCHAR(6)
	DECLARE @BANGTAM dbo.DSMACV
	DECLARE CV CURSOR FOR
	SELECT MACV FROM VITRICONGVIEC WHERE HESOLUONG = @HSL
	OPEN CV;
	FETCH NEXT FROM CV INTO @MACV
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO @BANGTAM
		VALUES (@MACV)
		FETCH NEXT FROM CV INTO @MACV
	END
	DECLARE @Result NVARCHAR(MAX);
SET @Result = N'CÁC MÃ CÔNG VIỆC CÓ HSL ' + CAST(@HSL AS NVARCHAR(20)) + ' LÀ: ';
	SELECT @Result = @Result + STUFF((
    SELECT ', ' + DSMACV
    FROM @BANGTAM
    FOR XML PATH('')), 1, 2, '');
	PRINT @Result;
	DECLARE @AVG_1 DECIMAL(10, 2) = dbo.avgLUONGCOBAN(@BANGTAM, 1);
	DECLARE @AVG_0 DECIMAL(10, 2) = dbo.avgLUONGCOBAN(@BANGTAM, 0);
	DECLARE @RES NVARCHAR(1000)
	PRINT N'TRUNG BÌNH LƯƠNG CƠ BẢN CỦA NGƯỜI LÀM CÔNG VIỆC CÓ CÙNG HSL ' + CAST(@HSL AS VARCHAR(20)) + ' LÀ: ' + CAST(@AVG_1 AS VARCHAR(20));
	PRINT N'TRUNG BÌNH KHÁC ' + CAST(@HSL AS VARCHAR(20)) + ' LÀ: ' + CAST(@AVG_0 AS VARCHAR(20));
	DECLARE @HSCHIA DECIMAL(10, 2) = (@AVG_1 / @AVG_0) * 100;
	SET @RES = N'TRUNG BÌNH LƯƠNG ';
	IF @HSCHIA < 100 
	BEGIN
		SET @HSCHIA = 100 - @HSCHIA;
		SET @RES = @RES + N'THẤP HƠN ' + CAST(@HSCHIA AS VARCHAR(20)) + ' %';
	END
	ELSE
	BEGIN
		SET @HSCHIA = @HSCHIA - 100;
		SET @RES = @RES + N'CAO HƠN ' + CAST(@HSCHIA AS VARCHAR(20)) + ' %';
	END
	PRINT @RES;
	CLOSE CV;
	DEALLOCATE CV;
END
GO
EXEC sp_CHIATBHAIDULIEU 4.2
DROP PROC sp_CHIATBHAIDULIEU

--CẬP NHẬT LẠI THÔNG TIN CỦA DỰ ÁN
--THÊM NHÂN VIÊN THEO YÊU CẦU NHÂN VIÊN ĐƯỢC THÊM VÀO DỰ ÁN PHẢI BIẾT TRUNG HOẶC TIẾNG NHẬT, VÀ THỊ LỰC NHÂN VIÊN PHẢI ĐẠT 8/10
--KIỂM TRA XEM ĐIỂM ĐÁNH GIÁ TRUNG BÌNH CỦA NHÂN VIÊN ĐẠT ĐIỀU KIỆN TRÊN 
--LÀ BAO NHIÊU, NẾU DỰ ÁN LOẠI 4 CẦN ĐIỂM ĐẠT >8, LOẠI 3 CẦN 6-8, LOẠI 2 4-6 VÀ LOẠI 1 < 4
CREATE PROC sp_CAPNHATDUAN
	@MADA VARCHAR(10),
	@TIENCOC MONEY,
	@MANV VARCHAR(10)
AS
BEGIN
	BEGIN TRY
	UPDATE DUAN
	SET TIENCOC = @TIENCOC
	WHERE MADA = @MADA
	END TRY
	BEGIN CATCH
		PRINT N'DỰ ÁN KHÔNG TỒN TẠI'
		RETURN
	END CATCH
	IF(@MANV IN (SELECT MANV FROM DUANTHEOHOPDONG WHERE MADA = @MADA))
	BEGIN
		PRINT N'NHÂN VIÊN ĐÃ THAM GIA DỰ ÁN NÀY!';
		RETURN
	END
	DECLARE @NGONNGU VARCHAR(20) = (
		SELECT TENNN
		FROM NHANVIEN NV, VITRICONGVIEC VT, DSCHUYENMON CM, DSNGONNGU NN
		WHERE NV.MACV = VT.MACV AND VT.MACM = CM.MACM AND CM.CACNN = NN.MANN 
		AND (TENNN = 'Trung' OR TENNN = 'Anh')  AND MANV = @MANV
	)
	DECLARE @NGAYKT DATE = (SELECT TOP 1 NGAYKT FROM DUANTHEOHOPDONG WHERE MADA = @MADA)
	DECLARE @THILUC INT = (SELECT TOP 1 THILUCTREN10 FROM THONGTINSUCKHOE WHERE MANV = @MANV)
	PRINT 'THILUC: ' + CAST(@THILUC AS VARCHAR(2));
	DECLARE @LOAI VARCHAR(1) = (SELECT TOP 1 LOAI FROM DUAN DA, DUANTHEOHOPDONG DAHD, HOPDONG HD WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA)
	PRINT 'LOAI:  ' + CAST(@LOAI AS VARCHAR(2));
	DECLARE @DANHGIA FLOAT = (SELECT TOP 1 TRUNGBINH FROM DANHGIATOANCUC WHERE MANV = @MANV)
	PRINT 'DANHGIA:  ' + CAST(@DANHGIA AS VARCHAR(2));
	IF(@NGONNGU IS NOT NULL AND @THILUC IS NOT NULL)
	BEGIN
		IF(@THILUC >= 6 AND ((@LOAI = 1) OR (@LOAI = 2 AND @DANHGIA > 4) OR (@LOAI = 3 AND @DANHGIA > 6) OR (@LOAI = 4 AND @DANHGIA >8)))
		BEGIN
				INSERT INTO DUANTHEOHOPDONG
				VALUES (@MADA, @MANV,  SUBSTRING(@MADA, 2, LEN(@MADA) - 1), @NGAYKT)
			IF @@ROWCOUNT > 0 PRINT N'NHÂN VIÊN ĐÃ ĐƯỢC THÊM VÀO'
		END
		ELSE PRINT N'NHÂN VIÊN KHÔNG THỎA ĐIỀU KIỆN'
		RETURN
	END
	ELSE PRINT N'NHÂN VIÊN KHÔNG THỎA ĐIỀU KIỆN'
END
GO
EXEC sp_CAPNHATDUAN '1XNN13', 1011412321, 'DUC87043KT'
SELECT * FROM THONGTINSUCKHOE
SELECT * FROM DSNGONNGU
--TĂNG LƯƠNG CHO NHÂN VIÊN CHĂM CHỈ
--TIM NHÂN VIÊN NẰM TRONG DỰ ÁN NGHIỆM THU HOÀN TẤT SAU NGÀY DỰ TÍNH (DO LÀM NHIỀU HƠN) NÊN
-- SẼ TĂNG LƯƠNG LÀM VIỆC TRONG THỜI GIAN DỰ ÁN YÊU CẦU LÀM HƠN 10 TIẾNG TỔNG CÁC NGÀY CHỦ NHẬT
-- TĂNG 2% LƯƠNG CƠ BẢN VÀ GIẢM TẤT CẢ HESOPHAT XUỐNG 0.3
CREATE PROC sp_TANGLUONG
	@MADA VARCHAR(10)
AS
BEGIN
	IF(@MADA NOT IN (SELECT MADA FROM DUAN))
	BEGIN
		PRINT N'DỰ ÁN KHÔNG TỒN TẠI'
		RETURN
	END
	DECLARE @NGAYBD DATE = (SELECT TOP 1 NGAYBD FROM DUAN DA, HOPDONG HD, DUANTHEOHOPDONG DAHD WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA);
	DECLARE @NGAYKT DATE = (SELECT TOP 1 NGAYKT FROM DUAN DA, HOPDONG HD, DUANTHEOHOPDONG DAHD WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA 
	ORDER BY NGAYKT DESC)
	DECLARE @NGAYKT_DUTINH DATE = (SELECT TOP 1 NGAYKT_DUTINH FROM DUAN DA, HOPDONG HD, DUANTHEOHOPDONG DAHD 
	WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA ORDER BY NGAYKT_DUTINH DESC)
	PRINT 'NGAYBD: ' + CAST(@NGAYBD AS VARCHAR(20))
	PRINT 'NGAYKT: ' + CAST(@NGAYKT AS VARCHAR(20))
	PRINT 'NGAYKT_DUTINH: ' + CAST(@NGAYKT_DUTINH AS VARCHAR(20))
	IF(DATEDIFF(SECOND,@NGAYKT, @NGAYKT_DUTINH) > 0)
	BEGIN
		PRINT N'DỰ ÁN KHÔNG ĐẠT TIÊU CHUẨN TĂNG LƯƠNG';
		RETURN;
	END
	DECLARE @MANV VARCHAR(10)
	DECLARE TL CURSOR FOR
	SELECT MANV FROM DUANTHEOHOPDONG 
	OPEN TL
	FETCH NEXT FROM TL INTO @MANV
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF (dbo.THAYDOILUONGCOBAN(@MADA, @MANV) = 1) 
		BEGIN
			PRINT @MANV
			UPDATE LUONG
			SET LUONGCOBAN = LUONGCOBAN * 102/100
			WHERE MANV = @MANV
			UPDATE DSTHUONGPHAT
			SET HESOTIEN = 0.3
			WHERE HESOTIEN >= 1 AND HINHTHUC = 'KL' AND MANV = @MANV
		END
		FETCH NEXT FROM TL INTO @MANV
	END
	CLOSE TL;
	DEALLOCATE TL;
END
GO
EXEC sp_TANGLUONG '1XNN05'
DROP PROC sp_TANGLUONG

---TÍNH SỐ LƯỢNG TRƯỞNG PHÒNG THAM GIA NHIỀU HƠN 1 DỰ ÁN TRONG VÒNG 1 NĂM GẦN NHẤT VÀ CÓ CÁC YÊU CẦU SAU:
--TIỀN PHẠT NHỎ HƠN 5000000 VÀ TIỀN THƯỞNG TRÊN 300000 VÀ CÁC DỰ ÁN PHẢI CÓ ÍT NHẤT MỘT DỰ ÁN LOẠI 3 VÀ KHÔNG ĐƯỢC THAM GIA DỰ ÁN LOẠI 1
--V ĐUỔI NHỮNG TRƯỞNG PHÒNG CHỈ THAM GIA 1 DỰ ÁN(
--TRỪ NHỮNG NGƯỜI TRƯỞNG PHÒNG CÓ LƯƠNG DƯỚI 80000/h HOẶC LÀM VIỆC TRÊN 50H TRONG VÒNG 3 THÁNG GẦN ĐÂY)
CREATE PROC sp_DUOITRUONGPHONG
AS
BEGIN
	PRINT N'SỐ LƯỢNG TRƯỞNG PHÒNG ĐẠT YÊU CẦU: ' + CAST(dbo.TINHSLTRUONGPHONG() AS VARCHAR(10))
	DECLARE @DEM INT = 0;
	DECLARE @MATRG_PHG VARCHAR(10)

	DECLARE TP CURSOR FOR
	SELECT MATRG_PHG FROM PHONGBAN

	OPEN TP
	FETCH NEXT FROM TP INTO @MATRG_PHG
	WHILE @@FETCH_STATUS = 0 
	BEGIN
		IF(SELECT COUNT(MADA) FROM DUANTHEOHOPDONG WHERE MANV = @MATRG_PHG) = 1
		BEGIN
			DELETE FROM DUANTHEOHOPDONG
			WHERE MANV = @MATRG_PHG
		END	
		FETCH NEXT FROM TP INTO @MATRG_PHG
	END

	CLOSE TP;
	DEALLOCATE TP;
END
GO
EXEC sp_DUOITRUONGPHONG
DROP PROC sp_DUOITRUONGPHONG
SELECT MATRG_PHG FROM PHONGBAN
SELECT NV.MANV, COUNT(MADA) FROM DUANTHEOHOPDONG DA, NHANVIEN NV, PHONGBAN PB WHERE NV.MANV = DA.MANV AND NV.MANV = PB.MATRG_PHG GROUP BY NV.MANV
SELECT * FROM DUANTHEOHOPDONG




--------------------------------------------------------------------------------------------------------------------------------------------------------------



--TẠO FUNCTION
--LƯƠNG CƠ BẢN CỦA CÁC NHÂN VIÊN CỦA CÙNG MỘT CÔNG VIỆC HOẶC KHÁC CÔNG VIỆC
CREATE FUNCTION dbo.avgLUONGCOBAN (@DSMACV dbo.DSMACV READONLY, @CHECK BIT)
RETURNS BIGINT
AS
BEGIN
	DECLARE @RES INT;
	IF @CHECK = 1
	BEGIN
		SELECT  @RES = AVG(LUONGCOBAN)
	FROM LUONG L, NHANVIEN NV, @DSMACV BT
	WHERE L.MANV = NV.MANV AND BT.DSMACV = NV.MACV
	END
	ELSE
	BEGIN
		SELECT @RES = AVG(L.LUONGCOBAN)
		FROM LUONG L
		JOIN NHANVIEN NV ON L.MANV = NV.MANV
		LEFT JOIN @DSMACV BT ON NV.MACV = BT.DSMACV
		WHERE BT.DSMACV IS NULL;
	END
	RETURN @RES
END

--KIỂM TRA GIỜ CÔNG KHÔNG TÍNH TĂNG CA CỦA MỘT NHÂN VIÊN VÀO CÁC NGÀY CHỦ NHẬT TRONG MỘT DỰ ÁN
CREATE FUNCTION dbo.THAYDOILUONGCOBAN (@MADA VARCHAR(10), @MANV VARCHAR(10))
RETURNS BIT
BEGIN
	DECLARE @GIOCONG TINYINT;
	DECLARE @NGAYBD DATE = (SELECT TOP 1 NGAYBD FROM DUAN DA, HOPDONG HD, DUANTHEOHOPDONG DAHD WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA);
	DECLARE @NGAYKT DATE = (SELECT TOP 1 NGAYKT FROM DUAN DA, HOPDONG HD, DUANTHEOHOPDONG DAHD WHERE DA.MADA = DAHD.MADA AND DAHD.MAHD = HD.MAHD AND DA.MADA = @MADA);
	SELECT TOP 1 @GIOCONG = SUM(GIOCONG)
	FROM LICHLAMVIEC LV, CHAMCONG CC
	WHERE NGAYLAMVIEC BETWEEN @NGAYBD AND @NGAYKT AND CC.MANV = @MANV AND CC.NGAYCC = LV.NGAYLAMVIEC AND CHUNHAT <> 1
	IF(@GIOCONG > 10) RETURN 1
	RETURN 0
END

---TÍNH SỐ LƯỢNG TRƯỞNG PHÒNG THAM GIA NHIỀU HƠN 1 DỰ ÁN TRONG VÒNG 1 NĂM GẦN NHẤT VÀ CÓ CÁC YÊU CẦU SAU:
--TIỀN PHẠT NHỎ HƠN 5000000 VÀ TIỀN THƯỞNG TRÊN 300000 VÀ CÁC DỰ ÁN PHẢI CÓ ÍT NHẤT MỘT DỰ ÁN LOẠI 3 VÀ KHÔNG ĐƯỢC THAM GIA DỰ ÁN LOẠI 1
--V ĐUỔI NHỮNG TRƯỞNG PHÒNG CHỈ THAM GIA 1 DỰ ÁN(
--TRỪ NHỮNG NGƯỜI TRƯỞNG PHÒNG CÓ LƯƠNG DƯỚI 80000/h HOẶC LÀM VIỆC TRÊN 50H TRONG VÒNG 3 THÁNG GẦN ĐÂY)

CREATE FUNCTION dbo.TINHSLTRUONGPHONG()
RETURNS INT
BEGIN
	DECLARE @DEM INT = 0;
	DECLARE @MATRG_PHG VARCHAR(10)
	DECLARE TP CURSOR FOR
	SELECT MATRG_PHG FROM PHONGBAN
	OPEN TP
	FETCH NEXT FROM TP INTO @MATRG_PHG
	DECLARE @TIENPHAT MONEY
	DECLARE @TIENTHUONG MONEY
	WHILE @@FETCH_STATUS = 0 
	BEGIN
		SET @TIENPHAT = (SELECT TOP 1 SUM(TONG) FROM DSTHUONGPHAT WHERE HINHTHUC = 'KL' AND MANV = @MATRG_PHG)
		SET @TIENTHUONG = (SELECT TOP 1 SUM(TONG) FROM DSTHUONGPHAT WHERE HINHTHUC = 'KT' AND MANV = @MATRG_PHG)
		IF (SELECT TOP 1 COUNT(MADA) FROM DUANTHEOHOPDONG WHERE MANV = @MATRG_PHG) > 1 
		BEGIN
			IF (EXISTS (SELECT 1 FROM DUANTHEOHOPDONG DA, HOPDONG HD 
                       WHERE DA.MAHD = HD.MAHD 
                       AND MANV = @MATRG_PHG 
                       AND LOAI >= 3)
            AND NOT EXISTS (SELECT 1 FROM DUANTHEOHOPDONG DA, HOPDONG HD 
                            WHERE DA.MAHD = HD.MAHD 
                            AND MANV = @MATRG_PHG 
                            AND LOAI = 1)
			AND @TIENPHAT < 10000000 
			AND @TIENTHUONG > 300000)
			BEGIN
				SET @DEM = @DEM + 1;
			END
		END
		FETCH NEXT FROM TP INTO @MATRG_PHG
	END
	CLOSE TP
	DEALLOCATE TP
	RETURN @DEM
END



---------------------------------------------------------------------------------------------------------------------------------



--TẠO TRIGGER

--CẬP NHẬT DỮ LIỆU ĐƯỢC TÍNH TOÁN SAU KHI CHÈNA`Z

--INSERT GIACATONG
CREATE TRIGGER trg_INSERT_GIACATONG
ON DTDICHVU
AFTER INSERT
AS
BEGIN
	UPDATE DTDICHVU
	SET GIACATONG = DV.GIACADUTINH * KV.HESOKV
	FROM DTDICHVU DV, DTTHEOKV KV
	WHERE DV.MAKV = KV.MAKV
END
GO

--INSERT TRUNGBINH
CREATE TRIGGER trg_INSERT_TRUNGBINH
ON DANHGIATOANCUC
AFTER INSERT
AS
BEGIN
    UPDATE DANHGIATOANCUC
    SET TRUNGBINH = CASE 
                        WHEN DG_KHACHHANG IS NULL THEN 
                            (DG_TRGPHG + DG_NGUOITRONGDUAN) / 2
                        ELSE 
                            (DG_TRGPHG + DG_NGUOITRONGDUAN + DG_KHACHHANG) / 3
                    END
    FROM DANHGIATOANCUC
END
GO

--INSERT TB_LICHLAMVIEC
CREATE TRIGGER trg_INSERT_LICHLAMVIEC
ON LICHLAMVIEC 
AFTER INSERT
AS
BEGIN
	SET DATEFIRST 7;
    UPDATE LICHLAMVIEC
    SET CHUNHAT = 
        CASE 
            WHEN DATEPART(WEEKDAY, NGAYLAMVIEC) = 1 THEN 2
            ELSE 1
        END,
        NGAYLE =
        CASE
            WHEN EXISTS (
                SELECT 1 
                FROM DSNGAYLE 
                WHERE MONTH(NGAYLE) = MONTH(NGAYLAMVIEC) 
                  AND DAY(NGAYLE) = DAY(NGAYLAMVIEC)
            ) THEN 3
            ELSE 1
        END
	UPDATE LICHLAMVIEC
	SET HESOLUONG = CHUNHAT * NGAYLE
END
GO

--INSERT TB_CHAMCONG
CREATE TRIGGER trg_INSERT_CHAMCONG
ON CHAMCONG
AFTER INSERT
AS
BEGIN
	UPDATE CHAMCONG 
	SET TANGCA = 
		CASE 
			WHEN (DATEDIFF(SECOND, GIOVAO, GIORA) / 3600.0) > 8 
				THEN ((DATEDIFF(SECOND, GIOVAO, GIORA) / 3600.0) - 8.0)
			ELSE 0
		END,
		GIOCONG =
		CASE
			WHEN (DATEDIFF(SECOND, GIOVAO, GIORA) / 3600.0) > 8 THEN 8
			ELSE DATEDIFF(SECOND, GIOVAO, GIORA) / 3600.0
		END
	UPDATE CHAMCONG
	SET TONGCA = (GIOCONG + TANGCA*1.5) * HESOLUONG
	FROM VITRICONGVIEC VT, NHANVIEN NV
	WHERE CHAMCONG.MANV = NV.MANV AND NV.MACV = VT.MACV
END
GO

--INSERT TB_DSTHUONGPHAT
CREATE TRIGGER trg_INSERT_DSTHUONGPHAT
ON DSTHUONGPHAT
AFTER INSERT
AS
BEGIN
	UPDATE DSTHUONGPHAT 
	SET HESOTIEN =
		CASE 
			WHEN HINHTHUC = 'KT' THEN
				CASE 
					WHEN TRUNGBINH < 3 THEN 1.2
					WHEN TRUNGBINH >= 3 AND TRUNGBINH < 5 THEN 1.5
					WHEN TRUNGBINH >= 5 AND TRUNGBINH < 8 THEN 1.7
					WHEN TRUNGBINH >= 8 THEN 2
				END
			WHEN HINHTHUC = 'KL' THEN
				CASE 
					WHEN TRUNGBINH < 3 THEN 2
					WHEN TRUNGBINH >= 3 AND TRUNGBINH < 5 THEN 1.6
					WHEN TRUNGBINH >= 5 AND TRUNGBINH < 8 THEN 1
					WHEN TRUNGBINH >= 8 THEN 0.7
				END
		END
	FROM DANHGIATOANCUC DG
	WHERE DG.MANV = DSTHUONGPHAT.MANV
	UPDATE DSTHUONGPHAT
	SET TONG = SOTIEN*HESOTIEN
END
GO

--INSERT TB_DTDUAN
CREATE TRIGGER trg_INSERT_DTDUAN 
ON DTDUAN
AFTER INSERT
AS
BEGIN
	UPDATE DTDUAN
	SET HSTHAYDOI = HESOKV * HESORR
	FROM RUIRO RR, DTTHEOKV KV
	WHERE RR.MARR = DTDUAN.DSMARR AND KV.MAKV = DTDUAN.MAKV
	UPDATE DTDUAN
	SET TIENNGHIEMTHU_TONG = TIENNGHIEMTHU_DUTINH * HSTHAYDOI
	FROM DUAN DA
	WHERE DTDUAN.MADA = DA.MADA
END
GO
--CÂU 4
--UPDATE TB_DUAN
CREATE TRIGGER trg_INSERT_DUAN
ON DUAN
INSTEAD OF UPDATE 
AS
BEGIN
	IF EXISTS (SELECT 1 FROM DUAN WHERE MADA IN (SELECT MADA FROM inserted))
	BEGIN
		DECLARE @TIENCOC MONEY = (SELECT TOP 1 TIENCOC FROM DUAN WHERE MADA IN (SELECT MADA FROM inserted)) 
		PRINT N'GIÁ TRỊ TIỀN CỌC BAN ĐẦU ' + CAST(@TIENCOC AS VARCHAR(30))
		IF(@TIENCOC > 1000000000)
		BEGIN
			PRINT N'ĐÂY LÀ ĐỒ ÁN HÀNG TỶ ĐỒNG KHÔNG THỂ SỬA'
			RETURN
		END
	END
	ELSE
	BEGIN
		RAISERROR ('', 16, 1);
		RETURN
	END
END 
DROP TRIGGER trg_INSERT_DUAN
--UPDATE TB_DUANTHEOHOPDONG TỒN TẠI NHÂN VIÊN THEO YÊU CẦU
CREATE TRIGGER trg_THEMNVVAODUANTHEOYEUCAU
ON DUANTHEOHOPDONG
INSTEAD OF INSERT
AS
BEGIN
	DECLARE @CHECK INT;
	SELECT @CHECK = COUNT(MADA)
	FROM DUANTHEOHOPDONG
	WHERE MADA IN (SELECT TOP 1 MADA FROM inserted) 
	IF @CHECK > 3 
	BEGIN
		RAISERROR ('DỰ ÁN ĐÃ ĐỦ NGƯỜI', 16, 1);
		RETURN
	END
END
--HẾT CÂU 4
--NHÂN VIÊN ĐẠT CHUẨN ĐƯỢC Ở LẠI DỰ ÁN
CREATE TRIGGER trg_DIEUKIENKHONGBIDUOI
ON DUANTHEOHOPDONG
INSTEAD OF DELETE
AS
BEGIN
    IF (SELECT TOP 1 LUONGCOBAN FROM LUONG WHERE MANV IN (SELECT MANV FROM deleted)) < 80000
       OR (SELECT SUM(TONGCA) FROM CHAMCONG WHERE MANV IN (SELECT MANV FROM deleted) 
           AND NGAYCC BETWEEN DATEADD(MONTH, -3, GETDATE()) AND GETDATE()) > 50
    BEGIN
        RAISERROR('Nhân viên này xứng đáng được ở lại', 16, 1);
    END

END;



-----------------------------------------------------------------------------------------------------------------------------------------------



--TẠO TRANSACTION
--Giao dịch giữa hai nhân viên muốn đổi dự án cho nhau với điều kiện lương cơ bản không chênh lệch quá 30000,
--hai người phải tham gia dự án cùng loại, trung bình đánh giá phải trên 6 và 
--trung bình tổng ca của hai người trong năm cùng với năm kết thúc dự án phải lớn hơn 7 và
--bắt buộc trong thời gian đó phải có làm ngày chủ nhật
BEGIN TRANSACTION;

DECLARE @MANV1 VARCHAR(10) = 'QUY85167TC';
DECLARE @MANV2 VARCHAR(10) = 'THH75049XY'; 
DECLARE @LUONG1 MONEY;
DECLARE @LUONG2 MONEY;
DECLARE @LOAI_HD1 VARCHAR(4);
DECLARE @LOAI_HD2 VARCHAR(4);
DECLARE @NGAYKT1 DATE;
DECLARE @NGAYKT2 DATE;
DECLARE @DANHGIA1 FLOAT;
DECLARE @DANHGIA2 FLOAT;
DECLARE @TONGCA1 FLOAT;
DECLARE @TONGCA2 FLOAT;
DECLARE @CHUNHAT1 INT;
DECLARE @CHUNHAT2 INT;
SELECT @LUONG1 = LUONGCOBAN FROM LUONG WHERE MANV = @MANV1;
SELECT @LUONG2 = LUONGCOBAN FROM LUONG WHERE MANV = @MANV2;
SELECT @LOAI_HD1 = HD1.LOAI, @NGAYKT1 = HD1.NGAYKT_DUTINH
FROM DUANTHEOHOPDONG DT1, HOPDONG HD1
WHERE DT1.MANV = @MANV1 AND DT1.MAHD = HD1.MAHD;
SELECT @LOAI_HD2 = HD2.LOAI, @NGAYKT2 = HD2.NGAYKT_DUTINH
FROM DUANTHEOHOPDONG DT2, HOPDONG HD2
WHERE DT2.MANV = @MANV2 AND DT2.MAHD = HD2.MAHD;
SELECT @DANHGIA1 = TRUNGBINH FROM DANHGIATOANCUC WHERE MANV = @MANV1;
SELECT @DANHGIA2 = TRUNGBINH FROM DANHGIATOANCUC WHERE MANV = @MANV2;
SELECT @TONGCA1 = SUM(TONGCA)
FROM CHAMCONG
WHERE MANV = @MANV1
AND YEAR(NGAYCC) = YEAR(@NGAYKT1);
SELECT @TONGCA2 = SUM(TONGCA)
FROM CHAMCONG
WHERE MANV = @MANV2
AND YEAR(NGAYCC) = YEAR(@NGAYKT2);

SELECT @CHUNHAT1 = COUNT(*)
FROM LICHLAMVIEC
WHERE MANV = @MANV1
AND CHUNHAT = 2
AND YEAR(NGAYLAMVIEC) = YEAR(@NGAYKT1);

SELECT @CHUNHAT2 = COUNT(*)
FROM LICHLAMVIEC
WHERE MANV = @MANV2
AND CHUNHAT = 2
AND YEAR(NGAYLAMVIEC) = YEAR(@NGAYKT2);
DECLARE @AVG_TONGCA FLOAT = (@TONGCA1 + @TONGCA2) / 2;
DECLARE @AVG_TRUNGBINH FLOAT = (@DANHGIA1 + @DANHGIA2) / 2;

IF ABS(@LUONG1 - @LUONG2) <= 30000 
   AND @LOAI_HD1 = @LOAI_HD2
   AND YEAR(@NGAYKT1) = YEAR(@NGAYKT2)
   AND @AVG_TRUNGBINH > 6 
   AND @AVG_TONGCA > 7 
   AND @CHUNHAT1 >= 1 
   AND @CHUNHAT2 >= 1
BEGIN
    UPDATE DUANTHEOHOPDONG
    SET MANV = CASE WHEN MANV = @MANV1 THEN @MANV2 ELSE @MANV1 END
    WHERE MANV IN (@MANV1, @MANV2);

    PRINT N'Đã hoán đổi MANV thành công trong bảng DUANTHEOHOPDONG';
    COMMIT TRANSACTION;
END
ELSE
BEGIN
    PRINT N'Các điều kiện không thỏa mãn, transaction bị rollback';
    ROLLBACK TRANSACTION;
END;
--Đình chỉ(Xóa tất cả thông tin của người đó ở các bảng liên quan tới tiền bạc, công việc) những nhân viên có năm trong dự án nhưng trong ngaycc 
--lại không có ngày nào trong khoảng từ ngaybd đến ngaykt của dự án đó 
-- tuy nhiên nếu trong năm hiện tại getdate() nhân viên đó đã tham gia từ 2 dự án trở lên thì được miễn sa thải
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Ngayht INT = YEAR(GETDATE());

    CREATE TABLE #NHANVIEN_CAN_THAI (
        MANV VARCHAR(10)
    );

    INSERT INTO #NHANVIEN_CAN_THAI (MANV)
    SELECT DISTINCT DTHD.MANV
    FROM DUANTHEOHOPDONG DTHD
    JOIN HOPDONG HD ON DTHD.MAHD = HD.MAHD
    LEFT JOIN CHAMCONG CC ON DTHD.MANV = CC.MANV AND CC.NGAYCC BETWEEN HD.NGAYBD AND HD.NGAYKT_DUTINH
    WHERE CC.MANV IS NULL 
    AND DTHD.MANV NOT IN (
        -- Loại trừ những nhân viên đã tham gia từ 2 dự án trở lên trong năm hiện tại
        SELECT DTHD.MANV
        FROM DUANTHEOHOPDONG DTHD
        JOIN HOPDONG HD ON DTHD.MAHD = HD.MAHD
        WHERE YEAR(HD.NGAYBD) = @Ngayht
        GROUP BY DTHD.MANV
        HAVING COUNT(DISTINCT DTHD.MADA) >= 2
    );
	DELETE FROM DSTHUONGPHAT WHERE MANV IN (SELECT MANV FROM #NHANVIEN_CAN_THAI);
	DELETE FROM LICHLAMVIEC WHERE MANV IN (SELECT MANV FROM #NHANVIEN_CAN_THAI); 
    DELETE FROM CHAMCONG WHERE MANV IN (SELECT MANV FROM #NHANVIEN_CAN_THAI);
    DELETE FROM DUANTHEOHOPDONG WHERE MANV IN (SELECT MANV FROM #NHANVIEN_CAN_THAI);
    DELETE FROM LUONG WHERE MANV IN (SELECT MANV FROM #NHANVIEN_CAN_THAI);

    COMMIT TRANSACTION;
    PRINT N'Nhân viên đã bị sa thải thành công!';

END TRY
BEGIN CATCH
    -- Xử lý lỗi, rollback transaction
    ROLLBACK TRANSACTION;
    PRINT N'Có lỗi xảy ra trong quá trình sa thải: ' + ERROR_MESSAGE();
END CATCH;
DROP TABLE IF EXISTS #NHANVIEN_CAN_THAI;



--Cập nhật loại khách hàng cho 3 khách hàng hàng đầu (LOAIKH được cập nhật thành 'VP') 
--có tổng giá trị dịch vụ sử dụng trong 3 năm gần đây lớn hơn 50 triệu đồng.
--Địa chỉ của khách hàng phải trùng với tên tỉnh trong bảng DTTHEOKV. 
--Chỉ cập nhật khách hàng nào có ít nhất 5 giao dịch dịch vụ đã sử dụng và loại dịch vụ phải bắt đầu bằng "bảo" hoặc "dịch vụ". 
--Nếu khách hàng đã có loại khách hàng là 'DN', thì không được cập nhật. 
BEGIN TRANSACTION;

BEGIN TRY
    DECLARE @MAKH VARCHAR(8);
    DECLARE @GIACATONG MONEY;
    DECLARE CustomerCursor CURSOR FOR
    SELECT KH.MAKH, SUM(DV.GIACATONG) AS TONG_GIACATONG
    FROM KHACHHANG KH, DTDICHVU DV, DTTHEOKV KV
    WHERE (DV.LHDICHVU LIKE 'bảo%' OR DV.LHDICHVU LIKE 'dịch vụ%') 
    AND KH.MAKH = DV.MAKH AND DV.MAKV = KV.MAKV
    AND KH.DIACHI = KV.TENTINH 
    AND DV.NGAYSDDV >= DATEADD(YEAR, -3, GETDATE()) 
	AND KH.LOAIKH <> 'DN'  
    GROUP BY KH.MAKH
    HAVING COUNT(DV.MAKV) >= 5  
    AND SUM(DV.GIACATONG) > 50000000  
  
    ORDER BY SUM(DV.GIACATONG) DESC; 

    OPEN CustomerCursor;
    FETCH NEXT FROM CustomerCursor INTO @MAKH, @GIACATONG;
	IF @@FETCH_STATUS <> 0 PRINT N'KHÔNG CÓ KHÁCH HÀNG THỎA MÃN'
    WHILE @@FETCH_STATUS = 0
    BEGIN
        BEGIN TRY
            UPDATE KHACHHANG
            SET LOAIKH = 'VP'
            WHERE MAKH = @MAKH;
			PRINT N'KHÁCH HÀNG ĐÃ ĐƯỢC CẬP NHẬT LÊN VP'
            FETCH NEXT FROM CustomerCursor INTO @MAKH, @GIACATONG;
        END TRY
        BEGIN CATCH
            PRINT ERROR_MESSAGE();
            BREAK;
        END CATCH;
    END

    CLOSE CustomerCursor;
    DEALLOCATE CustomerCursor;

    COMMIT TRANSACTION; 
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION; 
    PRINT ERROR_MESSAGE();
END CATCH;



---------------------------------------------------------------------------------------------------------------------------------------------



--TẠO USER
USE master
GO
CREATE LOGIN QLNS_SystemAdmin
	WITH PASSWORD = N'HOANGTHIEN',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN QLNS_Admin 
	WITH PASSWORD = N'QLNS_Admmin',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN QLNS_Alterer
	WITH PASSWORD = N'QLNS_Alterer',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN Customer
	WITH PASSWORD = N'Customer',
	CHECK_POLICY = OFF
CREATE LOGIN QLNS_FullReader
	WITH PASSWORD = N'QLNS_FullReader',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN QLNS_PermissionGranter
	WITH PASSWORD = N'QLNS_PermissionGranter',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN QLNS_Backup
	WITH PASSWORD = N'QLNS_Backup',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN QLNS_Writer 
	WITH PASSWORD = N'QLNS_Writer',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
CREATE LOGIN Accountant
	WITH PASSWORD = 'Accountant',
	CHECK_POLICY = OFF,
	CHECK_EXPIRATION = OFF
GO


USE QLNSVADT;
--User với quyền quản trị SQL SERVER
CREATE USER QLNS_SystemAdmin FOR LOGIN QLNS_SystemAdmin;
ALTER ROLE db_sysadmin ADD MEMBER QLNS_SystemAdmin;
--user với quyền quản trị database QLNSVADT
CREATE USER QLNS_Admin FOR LOGIN QLNS_Admin;
ALTER ROLE db_owner ADD MEMBER QLNS_Admin;
--user với các quyền chỉnh sửa toàn bộ bảng
CREATE USER QLNS_Alterer FOR LOGIN QLNS_Alterer;
ALTER ROLE db_ddladmin ADD MEMBER QLNS_Alterer;
--user quản lí quyền truy cập
CREATE USER QLNS_PermissionGranter FOR LOGIN QLNS_PermissionGranter;
ALTER ROLE db_securityadmin ADD MEMBER QLNS_PermissionGranter;
--User backup database
CREATE USER QLNS_Backup FOR LOGIN QLNS_Backup;
ALTER ROLE db_backupoperator ADD MEMBER QLNS_Backup;
--User chỉnh sửa dữ liệu bảng
CREATE USER QLNS_Writer FOR LOGIN QLNS_Writer;
ALTER ROLE db_datawriter ADD MEMBER QLNS_Writer;
--user xem toàn bộ bảng, bao gồm các bảng được thêm vào sau
CREATE USER QLNS_FullReader FOR LOGIN QLNS_FullReader;
ALTER ROLE db_datareader ADD MEMBER QLNS_Reader;
ALTER ROLE db_datareader DROP MEMBER QLNS_Reader; --Thu hồi vai trò xem bảng của QLNS_Reader 
--User chỉ xem các bảng được chỉ định (Khách hàng)
CREATE USER Customer FOR LOGIN Customer;
GRANT SELECT ON [dbo].[NHANVIEN] TO [Customer];
GRANT SELECT ON [dbo].[VITRICONGVIEC] TO [Customer];
GRANT SELECT ON [dbo].[DUAN] TO [Customer];
GRANT SELECT ON [dbo].[THONGGTINLIENHE] TO [Customer];
GRANT SELECT, UPDATE ON [dbo].[DANHGIATOANCUC] TO [Customer];
GRANT SELECT ON [dbo].[THONGTINSUCKHOE] TO [Customer];
REVOKE SELECT ON [dbo].[DUAN] FROM [Customer]; --thu hồi quyền xem bảng dự án của customer
--User kế toán
CREATE USER Accountant FOR LOGIN Accountant;
GRANT SELECT ON [dbo].[VITRICONGVIEC] TO [Acountant];
GRANT SELECT ON [dbo].[LICHLAMVIEC] TO [Acountant];
GRANT SELECT ON [dbo].[CHAMCONG] TO [Acountant];
GRANT SELECT, UPDATE ON [dbo].[LUONG] TO [Acountant];
REVOKE ALL PRIVILEGES ON DATABASE::QLNSVADT FROM Acountant;