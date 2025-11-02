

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