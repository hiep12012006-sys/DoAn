-- Script tạo bảng AdminMenu và chèn dữ liệu mẫu theo hướng dẫn TH06
-- Hãy chạy script này trong SQL Server (Database: QLTH_Web)

USE [QLTH_Web]
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AdminMenu')
BEGIN
    CREATE TABLE [dbo].[AdminMenu] (
        [AdminMenuID] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ItemName] NVARCHAR(50) NULL,
        [ItemLevel] INT NULL,
        [ParentLevel] INT NULL,
        [ItemOrder] INT NULL,
        [IsActive] BIT NULL,
        [ItemTarget] NVARCHAR(20) NULL,
        [AreaName] NVARCHAR(20) NULL,
        [ControllerName] NVARCHAR(20) NULL,
        [ActionName] NVARCHAR(20) NULL,
        [Icon] NVARCHAR(50) NULL,
        [IdName] NVARCHAR(50) NULL
    );
END
GO

-- Xóa dữ liệu cũ nếu có
DELETE FROM [dbo].[AdminMenu];
GO

SET IDENTITY_INSERT [dbo].[AdminMenu] ON;
GO

INSERT INTO [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName])
VALUES
(1, N'Bảng điều khiển', 0, 0, 1, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(2, N'Thông tin cá nhân', 0, 0, 1, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(3, N'Hướng dẫn sử dụng', 0, 0, 2, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(4, N'Liên lạc', 0, 0, 3, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(5, N'Đăng xuất', 0, 0, 4, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(6, N'Quản lý bài viết', 1, 0, 1, 1, N'components-nav', N'Admin', N'Home', N'Index', N'bi bi-menu-button-wide', N'components-nav'),
(7, N'Cập nhật bài viết', 2, 6, 1, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(8, N'Duyệt và đăng bài viết', 2, 6, 2, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(9, N'Bài viết đã đăng', 2, 6, 3, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(10, N'Quản lý menu', 1, 0, 1, 1, N'forms-nav', N'Admin', N'Home', N'Index', N'bi bi-journal-text', N'forms-nav'),
(11, N'Thêm mới menu', 2, 10, 1, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(12, N'Chỉnh sửa menu', 2, 10, 2, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(13, N'Quản lý slide', 1, 0, 1, 1, N'charts-nav', N'Admin', N'Home', N'Index', N'bi bi-bar-chart', N'charts-nav'),
(14, N'Thêm mới slide', 2, 13, 1, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL),
(15, N'Chỉnh sửa slide', 2, 13, 2, 1, NULL, N'Admin', N'Home', N'Index', NULL, NULL);

SET IDENTITY_INSERT [dbo].[AdminMenu] OFF;
GO
