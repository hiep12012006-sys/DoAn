f-- ============================================================
-- Database: QLTH_Web (Schema + Data)
-- Generated: 2026-12-13 15:17:48
-- Huong dan: Mo file nay trong SSMS va bam Execute (F5)
-- ============================================================
IF DB_ID(N'QLTH_Web') IS NULL
BEGIN
    CREATE DATABASE [QLTH_Web];
END
GO
USE [QLTH_Web];
GO

/****** Cannot script Unresolved Entities : Server[@Name='DESKTOP-NC78VN5']/Database[@Name='QLTH_Web']/UnresolvedEntity[@Name='inserted'] ******/
GO
/****** Object:  Table [dbo].[AdminMenu]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AdminMenu](
	[AdminMenuID] [bigint] IDENTITY(1,1) NOT NULL,
	[ItemName] [nvarchar](50) NULL,
	[ItemLevel] [int] NULL,
	[ParentLevel] [int] NULL,
	[ItemOrder] [int] NULL,
	[IsActive] [bit] NULL,
	[ItemTarget] [nvarchar](20) NULL,
	[AreaName] [nvarchar](20) NULL,
	[ControllerName] [nvarchar](20) NULL,
	[ActionName] [nvarchar](20) NULL,
	[Icon] [nvarchar](50) NULL,
	[IdName] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[AdminMenuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Promotions]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Promotions](
	[PromotionID] [int] IDENTITY(1,1) NOT NULL,
	[PromotionName] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[StartAt] [datetime2](7) NOT NULL,
	[EndAt] [datetime2](7) NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PromotionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Vouchers]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Vouchers](
	[VoucherID] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](50) NOT NULL,
	[Title] [nvarchar](255) NOT NULL,
	[VoucherType] [nvarchar](20) NOT NULL,
	[DiscountType] [nvarchar](20) NOT NULL,
	[DiscountValue] [decimal](18, 2) NOT NULL,
	[MinOrderAmount] [decimal](18, 2) NOT NULL,
	[MaxDiscount] [decimal](18, 2) NULL,
	[TotalQuantity] [int] NOT NULL,
	[RemainingQuantity] [int] NOT NULL,
	[MaxPerUser] [int] NOT NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[VoucherID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Notifications]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Notifications](
	[NotificationID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[TargetRole] [nvarchar](20) NOT NULL,
	[Title] [nvarchar](255) NOT NULL,
	[Message] [nvarchar](1000) NOT NULL,
	[Link] [nvarchar](255) NULL,
	[Type] [nvarchar](50) NOT NULL,
	[IsRead] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[MonthlyExpenses]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MonthlyExpenses](
	[ExpenseID] [int] IDENTITY(1,1) NOT NULL,
	[Year] [int] NOT NULL,
	[Month] [int] NOT NULL,
	[ExpenseName] [nvarchar](100) NOT NULL,
	[Category] [nvarchar](50) NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[Note] [nvarchar](500) NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ExpenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Categories]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[CategoryID] [int] IDENTITY(1,1) NOT NULL,
	[CategoryName] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CategoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Posts]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Posts](
	[PostID] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](250) NOT NULL,
	[Abstract] [nvarchar](500) NULL,
	[Contents] [nvarchar](max) NULL,
	[Images] [nvarchar](500) NULL,
	[Author] [nvarchar](100) NULL,
	[CreatedAt] [datetime] NULL,
	[IsActive] [bit] NULL,
	[PostOrder] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[PostID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  Table [dbo].[tblMenu]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMenu](
	[MenuID] [int] IDENTITY(1,1) NOT NULL,
	[MenuName] [nvarchar](50) NULL,
	[IsActive] [bit] NULL,
	[ControllerName] [nvarchar](50) NULL,
	[ActionName] [nvarchar](50) NULL,
	[Levels] [int] NULL,
	[ParentID] [int] NULL,
	[Link] [nvarchar](50) NULL,
	[MenuOrder] [int] NULL,
	[Position] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[MenuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Suppliers]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Suppliers](
	[SupplierID] [int] IDENTITY(1,1) NOT NULL,
	[SupplierName] [nvarchar](200) NOT NULL,
	[Phone] [varchar](20) NULL,
	[Email] [varchar](255) NULL,
	[Address] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[SupplierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Slides]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Slides](
	[SlideID] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](200) NOT NULL,
	[SubTitle] [nvarchar](300) NULL,
	[Image] [nvarchar](500) NULL,
	[Link] [nvarchar](500) NULL,
	[DisplayOrder] [int] NULL,
	[IsActive] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[SlideID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Roles]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[RoleID] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Users]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[RoleID] [int] NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Email] [varchar](255) NULL,
	[Phone] [varchar](20) NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[Username] [nvarchar](50) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Products]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[ProductID] [int] IDENTITY(1,1) NOT NULL,
	[CategoryID] [int] NOT NULL,
	[ProductName] [nvarchar](200) NOT NULL,
	[Unit] [nvarchar](50) NOT NULL,
	[ImportPrice] [decimal](18, 2) NOT NULL,
	[Price] [decimal](18, 2) NOT NULL,
	[StockQuantity] [int] NOT NULL,
	[ImageURL] [nvarchar](1000) NULL,
	[Description] [nvarchar](1000) NULL,
	[ExpiryDate] [date] NULL,
	[SKU] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[ProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[UserVouchers]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserVouchers](
	[UserVoucherID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[VoucherID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[ClaimedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserVoucherID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[PromotionProducts]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PromotionProducts](
	[PromotionProductID] [int] IDENTITY(1,1) NOT NULL,
	[PromotionID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[SalePrice] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PromotionProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Carts]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Carts](
	[CartID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[UpdatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CartID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[ProductReviews]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductReviews](
	[ReviewID] [int] IDENTITY(1,1) NOT NULL,
	[ProductID] [int] NOT NULL,
	[UserID] [int] NOT NULL,
	[Rating] [int] NOT NULL,
	[Comment] [nvarchar](1000) NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ReviewID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Orders]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[OrderID] [int] IDENTITY(1,1) NOT NULL,
	[OrderCode] [varchar](30) NOT NULL,
	[UserID] [int] NOT NULL,
	[OrderDate] [datetime2](7) NOT NULL,
	[ReceiverName] [nvarchar](100) NOT NULL,
	[ReceiverPhone] [varchar](20) NOT NULL,
	[AddressDetail] [nvarchar](500) NOT NULL,
	[PaymentMethod] [nvarchar](50) NOT NULL,
	[Subtotal] [decimal](18, 2) NOT NULL,
	[ShippingFee] [decimal](18, 2) NOT NULL,
	[TotalAmount] [decimal](18, 2) NOT NULL,
	[Note] [nvarchar](1000) NULL,
	[Status] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OrderID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[UserAddresses]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserAddresses](
	[AddressID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[ReceiverName] [nvarchar](100) NOT NULL,
	[ReceiverPhone] [varchar](20) NOT NULL,
	[AddressDetail] [nvarchar](500) NOT NULL,
	[IsDefault] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[AddressID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[PurchaseReceipts]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PurchaseReceipts](
	[PurchaseReceiptID] [int] IDENTITY(1,1) NOT NULL,
	[SupplierID] [int] NOT NULL,
	[UserID] [int] NOT NULL,
	[ReceiptDate] [datetime2](7) NOT NULL,
	[TotalAmount] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PurchaseReceiptID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[PurchaseReceiptDetails]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PurchaseReceiptDetails](
	[DetailID] [int] IDENTITY(1,1) NOT NULL,
	[PurchaseReceiptID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[ImportPrice] [decimal](18, 2) NOT NULL,
	[LineTotal] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DetailID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[OrderItems]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderItems](
	[OrderItemID] [int] IDENTITY(1,1) NOT NULL,
	[OrderID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[ProductName] [nvarchar](200) NOT NULL,
	[UnitPrice] [decimal](18, 2) NOT NULL,
	[Quantity] [int] NOT NULL,
	[LineTotal] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OrderItemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[CartItems]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CartItems](
	[CartItemID] [int] IDENTITY(1,1) NOT NULL,
	[CartID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CartItemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO
SET IDENTITY_INSERT [dbo].[AdminMenu] ON 

GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (1, N'Bảng điều khiển', 0, 0, 1, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (2, N'Thông tin cá nhân', 0, 0, 1, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (3, N'Hướng dẫn sử dụng', 0, 0, 2, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (4, N'Liên lạc', 0, 0, 3, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (5, N'Đăng xuất', 0, 0, 4, 0, NULL, N'Admin', N'Home', N'Index', NULL, NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (6, N'Quản lý bài viết', 1, 0, 1, 1, N'components-nav', N'Admin', N'Posts', N'Index', N'bi bi-menu-button-wide', N'components-nav')
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (10, N'Quản lý menu', 1, 0, 2, 1, N'forms-nav', N'Admin', N'Menus', N'Index', N'bi bi-journal-text', N'forms-nav')
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (16, N'Quản lý sản phẩm', 1, 0, 4, 1, N'products-nav', N'Admin', N'Products', N'Index', N'bi bi-box-seam', N'products-nav')
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (19, N'Quản lý đơn hàng', 1, 0, 5, 1, N'orders-nav', N'Admin', N'Orders', N'Index', N'bi bi-cart-check', N'orders-nav')
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (22, N'Quản lý voucher', 1, 0, 6, 1, N'vouchers-nav', NULL, N'Vouchers', N'Index', N'bi bi-ticket-perforated', N'vouchers-nav')
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (25, N'Quản lý danh mục', 1, 0, 3, 1, N'', N'Admin', N'Categories', N'Index', N'bi bi-grid-3x3-gap', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (26, N'Quản lý nhà cung cấp', 1, 0, 7, 1, N'', N'Admin', N'Suppliers', N'Index', N'bi bi-truck-front', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (27, N'Quản lý nhập kho', 1, 0, 8, 1, N'', N'Admin', N'PurchaseReceipts', N'Index', N'bi bi-box-arrow-in-down', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (28, N'Quản lý khuyến mãi', 1, 0, 9, 1, N'', N'Admin', N'Promotions', N'Index', N'bi bi-percent', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (29, N'Báo cáo', 1, 0, 10, 1, NULL, N'Admin', N'Report', N'Index', N'bi bi-clipboard2-data', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (30, N'Bán hàng tại quầy', 1, 0, 11, 1, NULL, N'Admin', N'Pos', N'Index', N'bi bi-shop-window', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (31, N'Quản lý tài khoản', 1, 0, 12, 1, NULL, N'Admin', N'Users', N'Index', N'bi bi-people', NULL)
GO
INSERT [dbo].[AdminMenu] ([AdminMenuID], [ItemName], [ItemLevel], [ParentLevel], [ItemOrder], [IsActive], [ItemTarget], [AreaName], [ControllerName], [ActionName], [Icon], [IdName]) VALUES (32, N'Quản lý Slide', 1, 0, 13, 1, NULL, N'Admin', N'Slides', N'Index', N'bi bi-images', NULL)
GO
SET IDENTITY_INSERT [dbo].[AdminMenu] OFF
GO
SET IDENTITY_INSERT [dbo].[Promotions] ON 

GO
INSERT [dbo].[Promotions] ([PromotionID], [PromotionName], [Description], [StartAt], [EndAt], [IsActive]) VALUES (1, N'Khai trương tiệm Tạp Hóa Nhà Mình', N'Giảm giá các mặt hàng đồ uống và mì ăn liền thiết yếu', CAST(N'2026-10-31T15:51:10.6943233' AS DateTime2), CAST(N'2026-12-15T15:51:10.6943233' AS DateTime2), 1)
GO
INSERT [dbo].[Promotions] ([PromotionID], [PromotionName], [Description], [StartAt], [EndAt], [IsActive]) VALUES (2, N'Tri ân khách hàng thân thiết', N'Ưu đãi đặc biệt cho dầu ăn và gia vị nấu nướng', CAST(N'2026-11-10T15:51:10.6943233' AS DateTime2), CAST(N'2026-11-30T15:51:10.6943233' AS DateTime2), 1)
GO
INSERT [dbo].[Promotions] ([PromotionID], [PromotionName], [Description], [StartAt], [EndAt], [IsActive]) VALUES (3, N'Cuối Tháng Ăn Mì!', N'Hết tiền rồi đúng ko? Ăn mì đi!', CAST(N'2026-11-30T09:42:00.0000000' AS DateTime2), CAST(N'2026-12-06T09:42:00.0000000' AS DateTime2), 1)
GO
SET IDENTITY_INSERT [dbo].[Promotions] OFF
GO
SET IDENTITY_INSERT [dbo].[Vouchers] ON 

GO
INSERT [dbo].[Vouchers] ([VoucherID], [Code], [Title], [VoucherType], [DiscountType], [DiscountValue], [MinOrderAmount], [MaxDiscount], [TotalQuantity], [RemainingQuantity], [MaxPerUser], [StartDate], [EndDate], [IsActive], [CreatedAt]) VALUES (1, N'TAPHOA20K', N'Giảm 20.000đ cho đơn từ 100k', N'PRODUCT', N'FIXED', CAST(20000.00 AS Decimal(18, 2)), CAST(100000.00 AS Decimal(18, 2)), NULL, 200, 194, 3, CAST(N'2026-11-28T19:54:09.413' AS DateTime), CAST(N'2027-01-27T19:54:09.413' AS DateTime), 1, CAST(N'2026-11-28T19:54:09.413' AS DateTime))
GO
INSERT [dbo].[Vouchers] ([VoucherID], [Code], [Title], [VoucherType], [DiscountType], [DiscountValue], [MinOrderAmount], [MaxDiscount], [TotalQuantity], [RemainingQuantity], [MaxPerUser], [StartDate], [EndDate], [IsActive], [CreatedAt]) VALUES (2, N'GIAM10', N'Giảm 10% tối đa 30.000đ cho mọi đơn', N'PRODUCT', N'PERCENT', CAST(10.00 AS Decimal(18, 2)), CAST(50000.00 AS Decimal(18, 2)), CAST(30000.00 AS Decimal(18, 2)), 300, 289, 3, CAST(N'2026-11-28T19:54:09.413' AS DateTime), CAST(N'2027-01-27T19:54:09.413' AS DateTime), 1, CAST(N'2026-11-28T19:54:09.413' AS DateTime))
GO
INSERT [dbo].[Vouchers] ([VoucherID], [Code], [Title], [VoucherType], [DiscountType], [DiscountValue], [MinOrderAmount], [MaxDiscount], [TotalQuantity], [RemainingQuantity], [MaxPerUser], [StartDate], [EndDate], [IsActive], [CreatedAt]) VALUES (3, N'TAPHOA5K', N'Giảm 5.000đ cho đơn bất kỳ', N'PRODUCT', N'FIXED', CAST(5000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), NULL, 500, 478, 5, CAST(N'2026-11-28T19:54:09.413' AS DateTime), CAST(N'2027-01-27T19:54:09.413' AS DateTime), 1, CAST(N'2026-11-28T19:54:09.413' AS DateTime))
GO
INSERT [dbo].[Vouchers] ([VoucherID], [Code], [Title], [VoucherType], [DiscountType], [DiscountValue], [MinOrderAmount], [MaxDiscount], [TotalQuantity], [RemainingQuantity], [MaxPerUser], [StartDate], [EndDate], [IsActive], [CreatedAt]) VALUES (4, N'FREESHIP', N'Miễn phí vận chuyển toàn quốc (Giảm 15.000đ)', N'SHIPPING', N'FIXED', CAST(15000.00 AS Decimal(18, 2)), CAST(50000.00 AS Decimal(18, 2)), NULL, 500, 449, 3, CAST(N'2026-11-28T19:54:09.413' AS DateTime), CAST(N'2027-01-27T19:54:09.413' AS DateTime), 1, CAST(N'2026-11-28T19:54:09.413' AS DateTime))
GO
INSERT [dbo].[Vouchers] ([VoucherID], [Code], [Title], [VoucherType], [DiscountType], [DiscountValue], [MinOrderAmount], [MaxDiscount], [TotalQuantity], [RemainingQuantity], [MaxPerUser], [StartDate], [EndDate], [IsActive], [CreatedAt]) VALUES (5, N'FREESHIPMAX', N'Miễn phí vận chuyển 100% cho đơn từ 150k', N'SHIPPING', N'FIXED', CAST(30000.00 AS Decimal(18, 2)), CAST(150000.00 AS Decimal(18, 2)), NULL, 200, 179, 2, CAST(N'2026-11-28T19:54:09.413' AS DateTime), CAST(N'2027-01-27T19:54:09.413' AS DateTime), 1, CAST(N'2026-11-28T19:54:09.413' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[Vouchers] OFF
GO
SET IDENTITY_INSERT [dbo].[Notifications] ON 

GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (1, NULL, N'Admin', N'Đơn hàng mới #DH261128438', N'Khách hàng Trần Thị Mai vừa đặt đơn hàng #DH261128438 (32,500₫)', N'/Admin/Orders/Details/24', N'NewOrder', 1, CAST(N'2026-11-28T23:18:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (2, 3, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261128438)', N'Đơn hàng #DH261128438 đã đặt thành công (32,500₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 1, CAST(N'2026-11-28T23:18:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (3, NULL, N'Admin', N'Đơn hàng mới #DH261128558', N'Khách hàng Lê Hoàng Nam vừa đặt đơn hàng #DH261128558 (28,000₫)', N'/Admin/Orders/Details/23', N'NewOrder', 1, CAST(N'2026-11-28T23:14:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (4, 4, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261128558)', N'Đơn hàng #DH261128558 đã đặt thành công (28,000₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 1, CAST(N'2026-11-28T23:14:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (5, NULL, N'Admin', N'Khách nhận hàng #DH261128562', N'Khách hàng Lê Hoàng Nam đã nhận được hàng thành công đơn #DH261128562', N'/Admin/Orders/Details/11', N'Received', 1, CAST(N'2026-11-28T20:47:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (6, 4, N'Customer', N'Đã nhận hàng thành công (#DH261128562)', N'Bạn đã xác nhận nhận hàng thành công. Hãy bấm Đánh giá sản phẩm nhé!', N'/Account/Profile?tab=orders', N'Received', 1, CAST(N'2026-11-28T20:47:00.0000000' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (7, NULL, N'Admin', N'Đơn hàng mới #DH261128860', N'Khách hàng Trần Thị Mai vừa đặt đơn hàng #DH261128860 (32,000₫)', N'/Admin/Orders/Details/30', N'NewOrder', 1, CAST(N'2026-11-28T23:56:11.4667654' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (8, 3, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261128860)', N'Đơn hàng #DH261128860 đã được đặt thành công (32,000₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 1, CAST(N'2026-11-28T23:56:11.4694628' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (9, 3, N'Customer', N'Hàng đang ship (#DH261128860)', N'Đơn hàng #DH261128860 đã được bàn giao cho Shipper và đang trên đường tới bạn. Vui lòng chuẩn bị nhận hàng nhé!', N'/Account/Profile?tab=orders', N'Shipping', 1, CAST(N'2026-11-28T23:56:35.7809607' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (10, NULL, N'Admin', N'Khách nhận hàng #DH261128860', N'Khách hàng Trần Thị Mai đã xác nhận nhận hàng thành công đơn #DH261128860.', N'/Admin/Orders/Details/30', N'Received', 1, CAST(N'2026-11-28T23:57:02.3413913' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (11, 3, N'Customer', N'Đã nhận hàng thành công (#DH261128860)', N'Bạn đã nhận được hàng thành công. Hãy bấm Đánh giá sản phẩm để chia sẻ cảm nhận nhé!', N'/Account/Profile?tab=orders', N'Received', 1, CAST(N'2026-11-28T23:57:02.3418066' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (12, NULL, N'Admin', N'Khách nhận hàng #DH261128558', N'Khách hàng Lê Hoàng Nam đã xác nhận nhận hàng thành công đơn #DH261128558.', N'/Admin/Orders/Details/23', N'Received', 1, CAST(N'2026-11-29T15:14:31.7899246' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (13, 4, N'Customer', N'Đã nhận hàng thành công (#DH261128558)', N'Bạn đã nhận được hàng thành công. Hãy bấm Đánh giá sản phẩm để chia sẻ cảm nhận nhé!', N'/Account/Profile?tab=orders', N'Received', 1, CAST(N'2026-11-29T15:14:31.8354635' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (14, NULL, N'Admin', N'Khách nhận hàng #DH261128704', N'Khách hàng Lê Hoàng Nam đã xác nhận nhận hàng thành công đơn #DH261128704.', N'/Admin/Orders/Details/12', N'Received', 1, CAST(N'2026-11-29T15:14:36.3826038' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (15, 4, N'Customer', N'Đã nhận hàng thành công (#DH261128704)', N'Bạn đã nhận được hàng thành công. Hãy bấm Đánh giá sản phẩm để chia sẻ cảm nhận nhé!', N'/Account/Profile?tab=orders', N'Received', 1, CAST(N'2026-11-29T15:14:36.3832880' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (16, NULL, N'Admin', N'Đơn hàng mới #DH261129620', N'Khách hàng Lê Hoàng Nam vừa đặt đơn hàng #DH261129620 (76,500₫)', N'/Admin/Orders/Details/31', N'NewOrder', 0, CAST(N'2026-11-29T15:24:57.3245554' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (17, 4, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261129620)', N'Đơn hàng #DH261129620 đã được đặt thành công (76,500₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 1, CAST(N'2026-11-29T15:24:57.3247457' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (18, NULL, N'Admin', N'Đơn hàng mới #DH261207403', N'Khách hàng Lê Hoàng Nam vừa đặt đơn hàng #DH261207403 (27,500₫)', N'/Admin/Orders/Details/33', N'NewOrder', 0, CAST(N'2026-12-07T09:35:18.0143477' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (19, 4, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261207403)', N'Đơn hàng #DH261207403 đã được đặt thành công (27,500₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 0, CAST(N'2026-12-07T09:35:18.0218414' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (20, NULL, N'Admin', N'Đơn hàng mới #DH261207351', N'Khách hàng Lê Hoàng Nam vừa đặt đơn hàng #DH261207351 (27,500₫)', N'/Admin/Orders/Details/34', N'NewOrder', 0, CAST(N'2026-12-07T09:35:58.2378140' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (21, 4, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261207351)', N'Đơn hàng #DH261207351 đã được đặt thành công (27,500₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 0, CAST(N'2026-12-07T09:35:58.2380064' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (22, NULL, N'Admin', N'Đơn hàng mới #DH261207382', N'Khách hàng Lê Hoàng Nam vừa đặt đơn hàng #DH261207382 (27,500₫)', N'/Admin/Orders/Details/35', N'NewOrder', 0, CAST(N'2026-12-07T09:38:06.8215451' AS DateTime2))
GO
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [TargetRole], [Title], [Message], [Link], [Type], [IsRead], [CreatedAt]) VALUES (23, 4, N'Customer', N'Đã đặt hàng & đang chuẩn bị (#DH261207382)', N'Đơn hàng #DH261207382 đã được đặt thành công (27,500₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.', N'/Account/Profile?tab=orders', N'NewOrder', 0, CAST(N'2026-12-07T09:38:06.8313345' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Notifications] OFF
GO
SET IDENTITY_INSERT [dbo].[Categories] ON 

GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (1, N'Mì gói', N'Mì ăn liền, phở, bún, miến và cháo ăn liền', 1, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (2, N'Nước giải khát', N'Nước khoáng tinh khiết, nước ngọt có ga, trà xanh và nước hoa quả đóng chai', 2, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (3, N'Sữa & đồ uống', N'Sữa tươi tiệt trùng, sữa đặc có đường, cà phê hòa tan và bột ngũ cốc', 3, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (4, N'Bánh kẹo', N'Bánh quy, bánh mềm, snack khoai tây và kẹo các loại', 4, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (5, N'Gia vị & đồ khô', N'Dầu ăn thực vật, nước mắm truyền thống, đường cát, muối sấy và gạo thơm', 5, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (6, N'Hóa phẩm gia đình', N'Bột giặt, nước xả vải, nước rửa chén bát và chất tẩy rửa gia dụng', 6, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (7, N'Đồ dùng cá nhân', N'Kem đánh răng, bàn chải, khăn giấy rút cao cấp và khẩu trang y tế kháng khuẩn', 7, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (8, N'Đồ gia dụng', N'Pin tiện ích, bật lửa gas, băng dính đóng hàng và văn phòng phẩm', 8, 1)
GO
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [DisplayOrder], [IsActive]) VALUES (9, N'Ăn vặt', N'Học sinh trẻ em đến đây', 9, 1)
GO
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
SET IDENTITY_INSERT [dbo].[Posts] ON 

GO
INSERT [dbo].[Posts] ([PostID], [Title], [Abstract], [Contents], [Images], [Author], [CreatedAt], [IsActive], [PostOrder]) VALUES (1, N'Mẹo lựa chọn thực phẩm sạch và an toàn cho gia đình', N'Lựa chọn thực phẩm tươi ngon mỗi ngày là bí quyết giúp bảo vệ sức khỏe cho cả nhà.', N'<p>Thực phẩm sạch là yếu tố then chốt giúp duy trì sức khỏe dẻo dai. Khi chọn rau củ quả, nên chọn các loại tươi non tự nhiên, không dập nát...</p>', N'/assets/images/blog/blog-1.jpg', N'Admin', CAST(N'2026-11-28T16:58:48.323' AS DateTime), 1, 1)
GO
INSERT [dbo].[Posts] ([PostID], [Title], [Abstract], [Contents], [Images], [Author], [CreatedAt], [IsActive], [PostOrder]) VALUES (2, N'Top 5 loại gia vị không thể thiếu trong gian bếp Việt', N'Những loại gia vị truyền thống giúp bữa cơm thêm đậm đà chuẩn vị quê hương.', N'<p>Nước mắm truyền thống, hạt nêm, tiêu đen Phú Quốc là những gia vị thân quen mang lại hương vị thơm ngon cho từng món ăn...</p>', N'/assets/images/blog/blog-2.jpg', N'Admin', CAST(N'2026-11-28T16:58:48.323' AS DateTime), 1, 2)
GO
SET IDENTITY_INSERT [dbo].[Posts] OFF
GO
SET IDENTITY_INSERT [dbo].[tblMenu] ON 

GO
INSERT [dbo].[tblMenu] ([MenuID], [MenuName], [IsActive], [ControllerName], [ActionName], [Levels], [ParentID], [Link], [MenuOrder], [Position]) VALUES (1, N'Trang chủ', 1, NULL, NULL, 1, 0, N'/', 1, 1)
GO
INSERT [dbo].[tblMenu] ([MenuID], [MenuName], [IsActive], [ControllerName], [ActionName], [Levels], [ParentID], [Link], [MenuOrder], [Position]) VALUES (3, N'Mì gói', 1, NULL, NULL, 1, 0, N'/sanpham?cat=Mì gói', 3, 1)
GO
INSERT [dbo].[tblMenu] ([MenuID], [MenuName], [IsActive], [ControllerName], [ActionName], [Levels], [ParentID], [Link], [MenuOrder], [Position]) VALUES (4, N'Nước giải khát', 1, NULL, NULL, 1, 0, N'/sanpham?cat=Nước giải khát', 2, 1)
GO
INSERT [dbo].[tblMenu] ([MenuID], [MenuName], [IsActive], [ControllerName], [ActionName], [Levels], [ParentID], [Link], [MenuOrder], [Position]) VALUES (8, N'Tin tức & Mẹo hay', 1, NULL, NULL, 1, NULL, N'/baiviet', 4, 1)
GO
INSERT [dbo].[tblMenu] ([MenuID], [MenuName], [IsActive], [ControllerName], [ActionName], [Levels], [ParentID], [Link], [MenuOrder], [Position]) VALUES (9, N'Săn Voucher', 1, NULL, NULL, 1, NULL, N'/Voucher', 5, NULL)
GO
SET IDENTITY_INSERT [dbo].[tblMenu] OFF
GO
SET IDENTITY_INSERT [dbo].[Suppliers] ON 

GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (1, N'Công ty Cổ phần Acecook Việt Nam', N'02838154064', N'contact@acecookvietnam.vn', N'KCN Tân Bình, Tân Phú, TP. Hồ Chí Minh')
GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (2, N'Công ty TNHH Nước Giải Khát Coca-Cola Việt Nam', N'1900555584', N'coke@cocacola.com.vn', N'Xa Lộ Hà Nội, Linh Trung, TP. Thủ Đức, TP. Hồ Chí Minh')
GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (3, N'Công ty Cổ phần Sữa Việt Nam (Vinamilk)', N'02854155555', N'vinamilk@vinamilk.com.vn', N'Số 10 Tân Trào, Tân Phú, Quận 7, TP. Hồ Chí Minh')
GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (4, N'Công ty TNHH Mondelez Kinh Đô Việt Nam', N'02838270838', N'customercare@mdlz.com', N'Tòa nhà Empress, Đa Kao, Quận 1, TP. Hồ Chí Minh')
GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (5, N'Công ty Cổ phần Hàng Tiêu Dùng Masan (Masan Consumer)', N'02862563862', N'contact@masangroup.com', N'Tòa nhà Central Plaza, 17 Lê Duẩn, Quận 1, TP. Hồ Chí Minh')
GO
INSERT [dbo].[Suppliers] ([SupplierID], [SupplierName], [Phone], [Email], [Address]) VALUES (6, N'Công ty TNHH Quốc tế Unilever Việt Nam', N'02854135686', N'unilever@unilever.com', N'Khu chế xuất Tân Thuận, Quận 7, TP. Hồ Chí Minh')
GO
SET IDENTITY_INSERT [dbo].[Suppliers] OFF
GO
SET IDENTITY_INSERT [dbo].[Slides] ON 

GO
INSERT [dbo].[Slides] ([SlideID], [Title], [SubTitle], [Image], [Link], [DisplayOrder], [IsActive]) VALUES (1, N'Thực phẩm tươi sạch mỗi ngày!', N'Giảm giá đến 30% cho khách hàng thân thiết', N'https://images.unsplash.com/photo-1604719312566-8912e9227c6a?w=1000&q=85', N'/sanpham', 1, 1)
GO
INSERT [dbo].[Slides] ([SlideID], [Title], [SubTitle], [Image], [Link], [DisplayOrder], [IsActive]) VALUES (2, N'Bánh kẹo & nước giải khát nhập khẩu', N'Đảm bảo chất lượng, xuất xứ rõ ràng', N'https://images.unsplash.com/photo-1578916171728-46686eac8d58?w=1000&q=85', N'/sanpham', 2, 1)
GO
SET IDENTITY_INSERT [dbo].[Slides] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON 

GO
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (1, N'Admin')
GO
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (3, N'Customer')
GO
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (2, N'Staff')
GO
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

GO
INSERT [dbo].[Users] ([UserID], [RoleID], [FullName], [Email], [Phone], [PasswordHash], [CreatedAt], [Username], [IsActive]) VALUES (1, 1, N'Quản trị viên', N'admin@taphoanhaminh.vn', N'0387843935', N'e10adc3949ba59abbe56e057f20f883e', CAST(N'2026-11-15T15:51:10.3130735' AS DateTime2), N'admin', 1)
GO
INSERT [dbo].[Users] ([UserID], [RoleID], [FullName], [Email], [Phone], [PasswordHash], [CreatedAt], [Username], [IsActive]) VALUES (2, 2, N'Nguyễn Văn Thu Ngân', N'thungan@taphoanhaminh.vn', N'0912345678', N'e10adc3949ba59abbe56e057f20f883e', CAST(N'2026-11-15T15:51:10.3130735' AS DateTime2), N'thungan', 1)
GO
INSERT [dbo].[Users] ([UserID], [RoleID], [FullName], [Email], [Phone], [PasswordHash], [CreatedAt], [Username], [IsActive]) VALUES (3, 3, N'Trần Thị Mai', N'maitran@gmail.com', N'0987654321', N'e10adc3949ba59abbe56e057f20f883e', CAST(N'2026-11-15T15:51:10.3130735' AS DateTime2), N'maitran', 1)
GO
INSERT [dbo].[Users] ([UserID], [RoleID], [FullName], [Email], [Phone], [PasswordHash], [CreatedAt], [Username], [IsActive]) VALUES (4, 3, N'Lê Hoàng Nam', N'namle@gmail.com', N'0905123456', N'e10adc3949ba59abbe56e057f20f883e', CAST(N'2026-11-15T15:51:10.3130735' AS DateTime2), N'namle', 1)
GO
INSERT [dbo].[Users] ([UserID], [RoleID], [FullName], [Email], [Phone], [PasswordHash], [CreatedAt], [Username], [IsActive]) VALUES (6, 3, N'Hip Tran', N'hiep121012006@gmail.com', N'0987654356', N'e10adc3949ba59abbe56e057f20f883e', CAST(N'2026-11-30T08:25:50.4292501' AS DateTime2), N'thhie', 1)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET IDENTITY_INSERT [dbo].[Products] ON 

GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (1, 1, N'Mì Hảo Hảo tôm chua cay', N'Gói', CAST(3700.00 AS Decimal(18, 2)), CAST(4500.00 AS Decimal(18, 2)), 234, N'https://images.unsplash.com/photo-1612929633738-8fe44f7ec841?w=500&q=80', N'Mì Hảo Hảo tôm chua cay hương vị truyền thống thơm ngon, sợi mì dai vàng giòn đậm đà chuẩn vị Acecook.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (2, 1, N'Mì Omachi sườn hầm', N'Gói', CAST(7000.00 AS Decimal(18, 2)), CAST(8500.00 AS Decimal(18, 2)), 115, N'https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=500&q=80', N'Mì khoai tây Omachi nước sốt sườn hầm ngũ quả thơm ngon đậm đà, không lo bị nóng.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (3, 1, N'Mì Kokomi 90g', N'Gói', CAST(3200.00 AS Decimal(18, 2)), CAST(4000.00 AS Decimal(18, 2)), 112, N'https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=500&q=80', N'Mì Kokomi gói lớn 90g ăn no dai ngon, vị tôm chua cay đậm đà hấp dẫn.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (4, 1, N'Phở ăn liền bò', N'Gói', CAST(7500.00 AS Decimal(18, 2)), CAST(9000.00 AS Decimal(18, 2)), 69, N'https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=500&q=80', N'Bánh phở dẻo mềm hòa quyện nước dùng súp bò thơm ngọt thanh đặc trưng hương vị Hà Nội.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (5, 2, N'Nước suối Aquafina 500ml', N'Chai', CAST(4000.00 AS Decimal(18, 2)), CAST(6000.00 AS Decimal(18, 2)), 200, N'https://images.unsplash.com/photo-1532635241-17e820acc59f?w=500&q=80', N'Nước uống tinh khiết Aquafina qua quy trình lọc Hydro-7 chuẩn quốc tế, tinh khiết vị tự nhiên.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (6, 2, N'Coca-Cola lon 320ml', N'Lon', CAST(9500.00 AS Decimal(18, 2)), CAST(12000.00 AS Decimal(18, 2)), 280, N'https://images.unsplash.com/photo-1554866585-cd94860890b7?w=500&q=80', N'Nước ngọt có ga Coca-Cola sảng khoái bùng nổ, đánh thức mọi giác quan tức thì.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (7, 2, N'Pepsi lon 320ml', N'Lon', CAST(9000.00 AS Decimal(18, 2)), CAST(11000.00 AS Decimal(18, 2)), 260, N'https://images.unsplash.com/photo-1629203851122-3726ecdf080e?w=500&q=80', N'Nước giải khát có ga Pepsi vị cola mát lạnh sảng khoái cho ngày dài năng động.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (8, 2, N'Trà xanh không độ 455ml', N'Chai', CAST(8800.00 AS Decimal(18, 2)), CAST(11000.00 AS Decimal(18, 2)), 110, N'https://images.unsplash.com/photo-1544145945-f90425340c7e?w=500&q=80', N'Chiết xuất từ búp trà xanh Thái Nguyên, giàu EGCG giúp thanh lọc cơ thể và giải tỏa căng thẳng.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (9, 3, N'Sữa Vinamilk có đường 180ml', N'Hộp', CAST(7000.00 AS Decimal(18, 2)), CAST(8500.00 AS Decimal(18, 2)), 240, N'https://images.unsplash.com/photo-1550583724-b2692b85b150?w=500&q=80', N'Sữa tươi tiệt trùng 100% Vinamilk thơm ngậy giàu dinh dưỡng, bổ sung Canxi và Vitamin D3.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (10, 3, N'Sữa đặc Ông Thọ 380g', N'Lon', CAST(23000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), 90, N'https://images.unsplash.com/photo-1550583724-b2692b85b150?w=500&q=80', N'Sữa đặc có đường Ông Thọ nhãn đỏ sánh mịn béo ngọt, chuyên dùng pha cà phê sữa và làm bánh.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (11, 3, N'Cà phê G7 hộp 20 gói', N'Hộp', CAST(46000.00 AS Decimal(18, 2)), CAST(55000.00 AS Decimal(18, 2)), 74, N'https://images.unsplash.com/photo-1559056199-641a0ac8b55e?w=500&q=80', N'Cà phê hòa tan 3in1 G7 Trung Nguyên đậm đà hương thơm cà phê rang xay nguyên chất.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (12, 4, N'Bánh Oreo gói 133g', N'Gói', CAST(14500.00 AS Decimal(18, 2)), CAST(18000.00 AS Decimal(18, 2)), 85, N'https://images.unsplash.com/photo-1558961363-fa8fdf82db35?w=500&q=80', N'Bánh quy sô-cô-la kẹp kem vani thơm lừng đặc trưng, xoay bánh - nếm kem - chấm sữa.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (13, 4, N'Bánh ChocoPie hộp 12 cái', N'Hộp', CAST(45000.00 AS Decimal(18, 2)), CAST(54000.00 AS Decimal(18, 2)), 60, N'https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=500&q=80', N'Bánh ChocoPie Orion phủ sô-cô-la mềm thơm kèm nhân kẹo dẻo marshmallow dẻo dai béo ngậy.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (14, 4, N'Kẹo Alpenliebe gói', N'Gói', CAST(9500.00 AS Decimal(18, 2)), CAST(12000.00 AS Decimal(18, 2)), 110, N'https://images.unsplash.com/photo-1582058091505-f87a2e55a40f?w=500&q=80', N'Kẹo caramen sữa Alpenliebe ngọt ngào thơm béo hương vị sữa bơ nồng nàn.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (15, 4, N'Snack khoai tây Oishi', N'Gói', CAST(5200.00 AS Decimal(18, 2)), CAST(7000.00 AS Decimal(18, 2)), 130, N'https://images.unsplash.com/photo-1566478989037-eec170784d0b?w=500&q=80', N'Snack khoai tây lát Oishi chiên giòn rụm tẩm vị cay ngọt thơm ngon ăn là mê.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (16, 5, N'Dầu ăn Simply 1L', N'Chai', CAST(44000.00 AS Decimal(18, 2)), CAST(52000.00 AS Decimal(18, 2)), 130, N'https://images.unsplash.com/photo-1474979266404-7eaacbcd87c5?w=500&q=80', N'Dầu đậu nành nguyên chất Simply giàu Omega 3-6-9 tốt cho sức khỏe tim mạch cả gia đình.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (17, 5, N'Nước mắm Nam Ngư 500ml', N'Chai', CAST(23500.00 AS Decimal(18, 2)), CAST(29000.00 AS Decimal(18, 2)), 145, N'https://images.unsplash.com/photo-1608571423902-eed4a5ad8108?w=500&q=80', N'Nước mắm cá cơm Nam Ngư Đệ Nhị vị ngon đậm đà, mùi thơm dịu cho bữa cơm trọn vị.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (18, 5, N'Đường trắng 1kg', N'Túi', CAST(21000.00 AS Decimal(18, 2)), CAST(26000.00 AS Decimal(18, 2)), 100, N'https://images.unsplash.com/photo-1581441363689-1f3c3c414f40?w=500&q=80', N'Đường cát trắng tinh luyện từ mía tự nhiên, hạt đều không lẫn tạp chất, dễ hòa tan.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (19, 5, N'Muối i-ốt 500g', N'Gói', CAST(4500.00 AS Decimal(18, 2)), CAST(6500.00 AS Decimal(18, 2)), 140, N'https://images.unsplash.com/photo-1518110925495-5fe2fda0442d?w=500&q=80', N'Muối tinh sấy bổ sung vi chất I-ốt giúp phát triển trí tuệ và phòng ngừa bệnh bướu cổ.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (20, 6, N'Bột giặt OMO 800g', N'Túi', CAST(37000.00 AS Decimal(18, 2)), CAST(45000.00 AS Decimal(18, 2)), 64, N'https://images.unsplash.com/photo-1585421514738-01798e348b17?w=500&q=80', N'Bột giặt Omo hệ bọt thông minh xoáy bay vết bẩn cứng đầu chỉ sau 1 lần giặt nhẹ nhàng.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (21, 6, N'Nước rửa chén Sunlight 750ml', N'Chai', CAST(26000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), 85, N'https://images.unsplash.com/photo-1608571423902-eed4a5ad8108?w=500&q=80', N'Nước rửa chén Sunlight chiết xuất chanh tươi khử sạch mùi tanh triệt để, sạch bong kin kít.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (22, 7, N'Kem đánh răng P/S 180g', N'Hộp', CAST(23000.00 AS Decimal(18, 2)), CAST(29000.00 AS Decimal(18, 2)), 70, N'https://images.unsplash.com/photo-1609840114035-3c981b782dfe?w=500&q=80', N'Kem đánh răng P/S bảo vệ 123 chăm sóc răng toàn diện, ngừa sâu răng và hơi thở thơm mát.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (23, 7, N'Khăn giấy rút 180 tờ', N'Gói', CAST(13500.00 AS Decimal(18, 2)), CAST(18000.00 AS Decimal(18, 2)), 120, N'https://images.unsplash.com/photo-1584556812952-905ffd0c611a?w=500&q=80', N'Khăn giấy lụa rút đa năng 180 tờ mềm dai thấm nước tốt, an toàn cho mọi loại da.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (24, 8, N'Pin AA vỉ 4 viên', N'Vỉ', CAST(21000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), 60, N'https://images.unsplash.com/photo-1609592424833-49a7d0f886a6?w=500&q=80', N'Pin kiềm AA Energizer dung lượng cao chống rò rỉ, dùng cho đồng hồ, điều khiển tivi, đồ chơi.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (25, 8, N'Bật lửa gas tiện dụng', N'Cái', CAST(3500.00 AS Decimal(18, 2)), CAST(6000.00 AS Decimal(18, 2)), 150, N'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=500&q=80', N'Bật lửa gas vỏ nhựa trong suốt an toàn, ngọn lửa xanh đều bền bỉ, tiện lợi cho gia đình.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (26, 8, N'Băng keo trong cuộn', N'Cuộn', CAST(8000.00 AS Decimal(18, 2)), CAST(12000.00 AS Decimal(18, 2)), 90, N'https://images.unsplash.com/photo-1455390582262-044cdead277a?w=500&q=80', N'Băng dính dán thùng bản 4.8cm bám dính chắc chắn, chống đứt rách khi đóng gói hàng hóa.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (27, 8, N'Bút bi Thiên Long', N'Cây', CAST(3200.00 AS Decimal(18, 2)), CAST(5000.00 AS Decimal(18, 2)), 200, N'https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?w=500&q=80', N'Bút bi ngòi 0.5mm mực xanh viết êm trơn đều mực, thương hiệu Thiên Long quen thuộc.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (28, 7, N'Khẩu trang y tế hộp 50 cái', N'Hộp', CAST(16000.00 AS Decimal(18, 2)), CAST(22000.00 AS Decimal(18, 2)), 100, N'https://images.unsplash.com/photo-1584634731339-252c581abfc5?w=500&q=80', N'Khẩu trang y tế 4 lớp kháng khuẩn lọc bụi mịn và vi khuẩn, nẹp mũi ôm khít mặt dễ thở.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (29, 4, N'Bánh quy Marie Cosy 120g x 24 gói', N'Gói', CAST(18500.00 AS Decimal(18, 2)), CAST(23000.00 AS Decimal(18, 2)), 78, N'/uploads/products/prod_20261128203834_8b05ef66.jpeg', N'Bánh quy bơ sữa Cosy giòn xốp thơm lừng, cung cấp năng lượng cho bữa phụ ngon miệng.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (30, 5, N'Gạo ST25 túi 5kg', N'Túi', CAST(155000.00 AS Decimal(18, 2)), CAST(185000.00 AS Decimal(18, 2)), 38, N'/uploads/products/prod_20261128203504_1bc920f5.jpg', N'Gạo ST25 thượng hạng đạt danh hiệu gạo ngon nhất thế giới, hạt thon dài thơm lá dứa dẻo ngọt.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (32, 1, N'Thùng 30 Gói Mì Hảo Hảo Tôm Chua Cay 75g', N'thùng', CAST(99000.00 AS Decimal(18, 2)), CAST(150000.00 AS Decimal(18, 2)), 999, N'/uploads/products/prod_20261129001052_4f6ac5a7.webp', N'Được sản xuất theo đúng tiêu chuẩn, công nghệ Nhật Bản, với sự điều hành, hỗ trợ và giám sát liên tục, tỉ mỉ của chính nguồn nhân lực Nhật Bản cùng đội ngũ nhân sự người Việt được đào tạo bài bản tại Acecook chính là “bảo chứng” cho chất lượng của mỗi gói mì Hảo Hảo trước khi được tung ra thị trường. Đây cũng chính là tôn chỉ giúp thương hiệu mì Hảo Hảo luôn là sự lựa chọn an toàn, chất lượng và phù hợp với người tiêu dùng Việt ngay từ khi mới “ra mắt” thị trường vào năm 2000.
Sợi mì Hảo Hảo vàng dai ngon hòa quyện trong nước súp tôm chua cay đậm đà từng sợi mì sóng sánh cùng hương thơm quyến rũ ngất ngây. Thùng 30 gói mì Hảo Hảo tôm chua cay 75g là lựa chọn hấp dẫn không thể bỏ qua đặc biệt là những ngày bận rộn cần bổ sung năng lượng nhanh chóng, đủ chất.', NULL, NULL)
GO
INSERT [dbo].[Products] ([ProductID], [CategoryID], [ProductName], [Unit], [ImportPrice], [Price], [StockQuantity], [ImageURL], [Description], [ExpiryDate], [SKU]) VALUES (33, 9, N'thịt chó 3 miền', N'kg', CAST(60000.00 AS Decimal(18, 2)), CAST(100000.00 AS Decimal(18, 2)), 999, N'/uploads/products/prod_20261129151649_3432f903.webp', N'filju;koik''l', NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[Products] OFF
GO
SET IDENTITY_INSERT [dbo].[UserVouchers] ON 

GO
INSERT [dbo].[UserVouchers] ([UserVoucherID], [UserID], [VoucherID], [Quantity], [ClaimedAt]) VALUES (1, 4, 5, 1, CAST(N'2026-11-28T20:15:15.980' AS DateTime))
GO
INSERT [dbo].[UserVouchers] ([UserVoucherID], [UserID], [VoucherID], [Quantity], [ClaimedAt]) VALUES (2, 4, 4, 1, CAST(N'2026-11-28T20:15:18.563' AS DateTime))
GO
INSERT [dbo].[UserVouchers] ([UserVoucherID], [UserID], [VoucherID], [Quantity], [ClaimedAt]) VALUES (3, 4, 3, 0, CAST(N'2026-11-28T20:15:20.567' AS DateTime))
GO
INSERT [dbo].[UserVouchers] ([UserVoucherID], [UserID], [VoucherID], [Quantity], [ClaimedAt]) VALUES (4, 4, 1, 1, CAST(N'2026-11-28T20:15:22.563' AS DateTime))
GO
INSERT [dbo].[UserVouchers] ([UserVoucherID], [UserID], [VoucherID], [Quantity], [ClaimedAt]) VALUES (5, 4, 2, 1, CAST(N'2026-11-28T20:15:25.710' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[UserVouchers] OFF
GO
SET IDENTITY_INSERT [dbo].[PromotionProducts] ON 

GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (1, 1, 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (2, 1, 6, CAST(11000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (3, 2, 16, CAST(49000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (6, 3, 2, CAST(7225.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (7, 3, 1, CAST(3825.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (8, 3, 3, CAST(3400.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (9, 3, 4, CAST(7650.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PromotionProducts] ([PromotionProductID], [PromotionID], [ProductID], [SalePrice]) VALUES (10, 3, 32, CAST(127500.00 AS Decimal(18, 2)))
GO
SET IDENTITY_INSERT [dbo].[PromotionProducts] OFF
GO
SET IDENTITY_INSERT [dbo].[Carts] ON 

GO
INSERT [dbo].[Carts] ([CartID], [UserID], [UpdatedAt]) VALUES (1, 3, CAST(N'2026-11-29T09:13:07.0302431' AS DateTime2))
GO
INSERT [dbo].[Carts] ([CartID], [UserID], [UpdatedAt]) VALUES (2, 4, CAST(N'2026-12-07T09:38:06.9570184' AS DateTime2))
GO
INSERT [dbo].[Carts] ([CartID], [UserID], [UpdatedAt]) VALUES (3, 1, CAST(N'2026-11-30T08:25:00.1516687' AS DateTime2))
GO
INSERT [dbo].[Carts] ([CartID], [UserID], [UpdatedAt]) VALUES (4, 6, CAST(N'2026-11-30T08:26:03.9788786' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Carts] OFF
GO
SET IDENTITY_INSERT [dbo].[Orders] ON 

GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (6, N'DH261128471', 4, CAST(N'2026-11-28T18:58:16.7073644' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'frghsghrterg', N'COD - Thanh toán khi nhận hàng', CAST(21500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(36500.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (7, N'DH261128275', 4, CAST(N'2026-11-28T19:00:49.5139868' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'rgfeafe', N'COD - Thanh toán khi nhận hàng', CAST(17000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), N'ƯEDWQD', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (8, N'DH261128736', 4, CAST(N'2026-11-28T19:02:38.2104233' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'sgefdvg', N'COD - Thanh toán khi nhận hàng', CAST(13000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), N'sdfegvrbr', N'Đã hủy')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (9, N'DH261128419', 4, CAST(N'2026-11-28T19:03:30.3862824' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'dcS', N'COD - Thanh toán khi nhận hàng', CAST(13000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), N'ACDS', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (10, N'DH261128608', 4, CAST(N'2026-11-28T19:20:35.1731288' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'frdvse', N'COD - Thanh toán khi nhận hàng', CAST(8500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(23500.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (11, N'DH261128562', 4, CAST(N'2026-11-28T20:47:13.4420951' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'èaewf', N'COD - Thanh toán khi nhận hàng', CAST(208000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(203000.00 AS Decimal(18, 2)), N'koi | [Voucher SP: TAPHOA5K (-5,000₫)]', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (12, N'DH261128704', 4, CAST(N'2026-11-28T20:48:13.6561398' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'ewcd', N'COD - Thanh toán khi nhận hàng', CAST(208000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(208000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (13, N'DH260715101', 4, CAST(N'2026-07-15T10:15:00.0000000' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh', N'COD - Thanh toán khi nhận hàng', CAST(180000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(195000.00 AS Decimal(18, 2)), N'Giao giờ hành chính', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (14, N'DH260728202', 3, CAST(N'2026-07-28T16:30:00.0000000' AS DateTime2), N'Trần Thị Mai', N'0912345678', N'45 Nguyễn Thị Minh Khai', N'COD - Thanh toán khi nhận hàng', CAST(310000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(325000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (15, N'DH260810103', 4, CAST(N'2026-08-10T09:20:00.0000000' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh', N'COD - Thanh toán khi nhận hàng', CAST(245000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(260000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (16, N'DH260822204', 3, CAST(N'2026-08-22T14:45:00.0000000' AS DateTime2), N'Trần Thị Mai', N'0912345678', N'45 Nguyễn Thị Minh Khai', N'Chuyển khoản ngân hàng (QR Pay)', CAST(580000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(580000.00 AS Decimal(18, 2)), N'Freeship', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (17, N'DH260905105', 4, CAST(N'2026-09-05T11:10:00.0000000' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh', N'COD - Thanh toán khi nhận hàng', CAST(420000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(435000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (18, N'DH260918206', 3, CAST(N'2026-09-18T17:05:00.0000000' AS DateTime2), N'Trần Thị Mai', N'0912345678', N'45 Nguyễn Thị Minh Khai', N'COD - Thanh toán khi nhận hàng', CAST(620000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(635000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (19, N'DH260927307', 4, CAST(N'2026-09-27T19:30:00.0000000' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh', N'Chuyển khoản ngân hàng (QR Pay)', CAST(360000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(360000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (20, N'DH261004108', 3, CAST(N'2026-10-04T08:40:00.0000000' AS DateTime2), N'Trần Thị Mai', N'0912345678', N'45 Nguyễn Thị Minh Khai', N'COD - Thanh toán khi nhận hàng', CAST(750000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(765000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (21, N'DH261016209', 4, CAST(N'2026-10-16T15:25:00.0000000' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh', N'COD - Thanh toán khi nhận hàng', CAST(540000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(555000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (22, N'DH261025310', 3, CAST(N'2026-10-25T18:10:00.0000000' AS DateTime2), N'Trần Thị Mai', N'0912345678', N'45 Nguyễn Thị Minh Khai', N'Chuyển khoản ngân hàng (QR Pay)', CAST(840000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(840000.00 AS Decimal(18, 2)), N'Đã thanh toán QR', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (23, N'DH261128558', 4, CAST(N'2026-11-28T23:14:49.2896364' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'averdf', N'COD - Thanh toán khi nhận hàng', CAST(13000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (24, N'DH261128438', 3, CAST(N'2026-11-28T23:18:00.1665637' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'srth', N'Chuyển khoản Ngân hàng (VietQR)', CAST(17500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32500.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (25, N'DH261128783', 3, CAST(N'2026-11-28T23:25:00.6670149' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'sdc', N'Ví điện tử MoMo', CAST(13000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (26, N'DH261128967', 3, CAST(N'2026-11-28T23:30:49.7008509' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'èg', N'COD - Thanh toán khi nhận hàng', CAST(17000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (27, N'DH261128465', 3, CAST(N'2026-11-28T23:31:53.8781639' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'Sd', N'COD - Thanh toán khi nhận hàng', CAST(17000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (28, N'DH261128377', 3, CAST(N'2026-11-28T23:33:50.5861560' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'cds', N'COD - Thanh toán khi nhận hàng', CAST(17000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), N'', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (29, N'DH261128487', 3, CAST(N'2026-11-28T23:35:15.0787431' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'ưef', N'COD - Thanh toán khi nhận hàng', CAST(13000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(28000.00 AS Decimal(18, 2)), N'ACDS', N'Đang giao hàng')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (30, N'DH261128860', 3, CAST(N'2026-11-28T23:56:11.0780571' AS DateTime2), N'Trần Thị Mai', N'0987654321', N'vewaD', N'COD - Thanh toán khi nhận hàng', CAST(17000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(32000.00 AS Decimal(18, 2)), N'koi', N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (31, N'DH261129620', 4, CAST(N'2026-11-29T15:24:57.0929247' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh, Nghệ An', N'COD - Thanh toán khi nhận hàng', CAST(61500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(76500.00 AS Decimal(18, 2)), N'', N'Đang xử lý')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (32, N'POS261130083619', 1, CAST(N'2026-11-30T08:36:19.8943063' AS DateTime2), N'Khách lẻ tại quầy', N'T?i qu?y', N'Mua trực tiếp tại quầy', N'Tiền mặt tại quầy', CAST(55000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), CAST(55000.00 AS Decimal(18, 2)), NULL, N'Hoàn thành')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (33, N'DH261207403', 4, CAST(N'2026-12-07T09:35:17.7391521' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh, Nghệ An', N'VNPay - Thanh toán trực tuyến', CAST(12500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(27500.00 AS Decimal(18, 2)), N'', N'Chờ thanh toán')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (34, N'DH261207351', 4, CAST(N'2026-12-07T09:35:58.1622575' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh, Nghệ An', N'VNPay - Thanh toán trực tuyến', CAST(12500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(27500.00 AS Decimal(18, 2)), N'', N'Chờ thanh toán')
GO
INSERT [dbo].[Orders] ([OrderID], [OrderCode], [UserID], [OrderDate], [ReceiverName], [ReceiverPhone], [AddressDetail], [PaymentMethod], [Subtotal], [ShippingFee], [TotalAmount], [Note], [Status]) VALUES (35, N'DH261207382', 4, CAST(N'2026-12-07T09:38:06.4499534' AS DateTime2), N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh, Nghệ An', N'VNPay - Thanh toán trực tuyến', CAST(12500.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), CAST(27500.00 AS Decimal(18, 2)), N'[Đã thanh toán VNPay - Mã GD: 15761076]', N'Đang xử lý')
GO
SET IDENTITY_INSERT [dbo].[Orders] OFF
GO
SET IDENTITY_INSERT [dbo].[UserAddresses] ON 

GO
INSERT [dbo].[UserAddresses] ([AddressID], [UserID], [ReceiverName], [ReceiverPhone], [AddressDetail], [IsDefault]) VALUES (1, 3, N'Trần Thị Mai', N'0987654321', N'Số 15 ngõ 42 Triều Khúc, Thanh Xuân, Hà Nội', 1)
GO
INSERT [dbo].[UserAddresses] ([AddressID], [UserID], [ReceiverName], [ReceiverPhone], [AddressDetail], [IsDefault]) VALUES (2, 4, N'Lê Hoàng Nam', N'0905123456', N'182 Lê Duẩn, TP. Vinh, Nghệ An', 1)
GO
SET IDENTITY_INSERT [dbo].[UserAddresses] OFF
GO
SET IDENTITY_INSERT [dbo].[PurchaseReceipts] ON 

GO
INSERT [dbo].[PurchaseReceipts] ([PurchaseReceiptID], [SupplierID], [UserID], [ReceiptDate], [TotalAmount]) VALUES (1, 1, 1, CAST(N'2026-11-05T15:51:10.5551502' AS DateTime2), CAST(720000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceipts] ([PurchaseReceiptID], [SupplierID], [UserID], [ReceiptDate], [TotalAmount]) VALUES (2, 2, 1, CAST(N'2026-11-08T15:51:10.5551502' AS DateTime2), CAST(1850000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceipts] ([PurchaseReceiptID], [SupplierID], [UserID], [ReceiptDate], [TotalAmount]) VALUES (3, 5, 1, CAST(N'2026-11-12T15:51:10.5551502' AS DateTime2), CAST(3375000.00 AS Decimal(18, 2)))
GO
SET IDENTITY_INSERT [dbo].[PurchaseReceipts] OFF
GO
SET IDENTITY_INSERT [dbo].[PurchaseReceiptDetails] ON 

GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (1, 1, 1, 100, CAST(3700.00 AS Decimal(18, 2)), CAST(370000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (2, 1, 2, 50, CAST(7000.00 AS Decimal(18, 2)), CAST(350000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (3, 2, 6, 100, CAST(9500.00 AS Decimal(18, 2)), CAST(950000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (4, 2, 7, 100, CAST(9000.00 AS Decimal(18, 2)), CAST(900000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (5, 3, 16, 50, CAST(44000.00 AS Decimal(18, 2)), CAST(2200000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[PurchaseReceiptDetails] ([DetailID], [PurchaseReceiptID], [ProductID], [Quantity], [ImportPrice], [LineTotal]) VALUES (6, 3, 17, 50, CAST(23500.00 AS Decimal(18, 2)), CAST(1175000.00 AS Decimal(18, 2)))
GO
SET IDENTITY_INSERT [dbo].[PurchaseReceiptDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderItems] ON 

GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (17, 6, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 2, CAST(9000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (18, 6, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (19, 6, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (20, 7, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (21, 7, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (22, 7, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (23, 8, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (24, 8, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (25, 9, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (26, 9, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (27, 10, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (28, 11, 30, N'Gạo ST25 túi 5kg', CAST(185000.00 AS Decimal(18, 2)), 1, CAST(185000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (29, 11, 29, N'Bánh quy Marie Cosy 120g x 24 gói', CAST(23000.00 AS Decimal(18, 2)), 1, CAST(23000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (30, 12, 30, N'Gạo ST25 túi 5kg', CAST(185000.00 AS Decimal(18, 2)), 1, CAST(185000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (31, 12, 29, N'Bánh quy Marie Cosy 120g x 24 gói', CAST(23000.00 AS Decimal(18, 2)), 1, CAST(23000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (32, 23, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (33, 23, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (34, 24, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (35, 24, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (36, 24, 4, N'Phở ăn liền bò', CAST(9000.00 AS Decimal(18, 2)), 1, CAST(9000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (37, 25, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (38, 25, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (39, 26, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (40, 26, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (41, 26, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (42, 27, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (43, 27, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (44, 27, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (45, 28, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (46, 28, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (47, 28, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (48, 29, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (49, 29, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (50, 30, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4500.00 AS Decimal(18, 2)), 1, CAST(4500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (51, 30, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (52, 30, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (53, 31, 20, N'Bột giặt OMO 800g', CAST(45000.00 AS Decimal(18, 2)), 1, CAST(45000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (54, 31, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (55, 31, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (56, 31, 3, N'Mì Kokomi 90g', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (57, 32, 11, N'Cà phê G7 hộp 20 gói', CAST(55000.00 AS Decimal(18, 2)), 1, CAST(55000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (58, 33, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (59, 33, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (60, 34, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (61, 34, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (62, 35, 1, N'Mì Hảo Hảo tôm chua cay', CAST(4000.00 AS Decimal(18, 2)), 1, CAST(4000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [ProductName], [UnitPrice], [Quantity], [LineTotal]) VALUES (63, 35, 2, N'Mì Omachi sườn hầm', CAST(8500.00 AS Decimal(18, 2)), 1, CAST(8500.00 AS Decimal(18, 2)))
GO
SET IDENTITY_INSERT [dbo].[OrderItems] OFF
GO
SET IDENTITY_INSERT [dbo].[CartItems] ON 

GO
INSERT [dbo].[CartItems] ([CartItemID], [CartID], [ProductID], [Quantity]) VALUES (1, 1, 1, 5)
GO
INSERT [dbo].[CartItems] ([CartItemID], [CartID], [ProductID], [Quantity]) VALUES (2, 1, 7, 3)
GO
INSERT [dbo].[CartItems] ([CartItemID], [CartID], [ProductID], [Quantity]) VALUES (4, 1, 2, 1)
GO
SET IDENTITY_INSERT [dbo].[CartItems] OFF
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Vouchers__A25C5AA7052AB104]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Vouchers] ADD UNIQUE NONCLUSTERED 
(
	[Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_MonthlyExpenses_YearMonth]    Script Date: 13/12/2026 15:18:17 ******/
CREATE NONCLUSTERED INDEX [IX_MonthlyExpenses_YearMonth] ON [dbo].[MonthlyExpenses]
(
	[Year] ASC,
	[Month] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Categori__8517B2E00B407A88]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Categories] ADD UNIQUE NONCLUSTERED 
(
	[CategoryName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Roles__8A2B61609E178AB7]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Roles] ADD UNIQUE NONCLUSTERED 
(
	[RoleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Users__A9D10534B697F715]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_User_Voucher]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[UserVouchers] ADD  CONSTRAINT [UQ_User_Voucher] UNIQUE NONCLUSTERED 
(
	[UserID] ASC,
	[VoucherID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_PromotionProducts_Promotion_Product]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[PromotionProducts] ADD  CONSTRAINT [UQ_PromotionProducts_Promotion_Product] UNIQUE NONCLUSTERED 
(
	[PromotionID] ASC,
	[ProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Carts__1788CCAD4A64BFA5]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Carts] ADD UNIQUE NONCLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ProductReviews_ProductID]    Script Date: 13/12/2026 15:18:17 ******/
CREATE NONCLUSTERED INDEX [IX_ProductReviews_ProductID] ON [dbo].[ProductReviews]
(
	[ProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Orders__999B5229E1487DDB]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[Orders] ADD UNIQUE NONCLUSTERED 
(
	[OrderCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_CartItems_Cart_Product]    Script Date: 13/12/2026 15:18:17 ******/
ALTER TABLE [dbo].[CartItems] ADD  CONSTRAINT [UQ_CartItems_Cart_Product] UNIQUE NONCLUSTERED 
(
	[CartID] ASC,
	[ProductID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Promotions] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ('FIXED') FOR [DiscountType]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ((0)) FOR [MinOrderAmount]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ((100)) FOR [TotalQuantity]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ((100)) FOR [RemainingQuantity]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ((3)) FOR [MaxPerUser]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Vouchers] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ('Customer') FOR [TargetRole]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ('Order') FOR [Type]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ((0)) FOR [IsRead]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[MonthlyExpenses] ADD  DEFAULT ('Other') FOR [Category]
GO
ALTER TABLE [dbo].[MonthlyExpenses] ADD  DEFAULT ((0)) FOR [Amount]
GO
ALTER TABLE [dbo].[MonthlyExpenses] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Categories] ADD  DEFAULT ((1)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[Categories] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Posts] ADD  DEFAULT (N'Quản trị viên') FOR [Author]
GO
ALTER TABLE [dbo].[Posts] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Posts] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Posts] ADD  DEFAULT ((1)) FOR [PostOrder]
GO
ALTER TABLE [dbo].[Slides] ADD  DEFAULT ((1)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[Slides] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT ((0)) FOR [ImportPrice]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT ((0)) FOR [StockQuantity]
GO
ALTER TABLE [dbo].[UserVouchers] ADD  DEFAULT ((1)) FOR [Quantity]
GO
ALTER TABLE [dbo].[UserVouchers] ADD  DEFAULT (getdate()) FOR [ClaimedAt]
GO
ALTER TABLE [dbo].[Carts] ADD  DEFAULT (sysdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[ProductReviews] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT (sysdatetime()) FOR [OrderDate]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ((0)) FOR [ShippingFee]
GO
ALTER TABLE [dbo].[Orders] ADD  CONSTRAINT [DF_Orders_Status]  DEFAULT (N'Chá» xÃ¡c nháº­n') FOR [Status]
GO
ALTER TABLE [dbo].[UserAddresses] ADD  DEFAULT ((0)) FOR [IsDefault]
GO
ALTER TABLE [dbo].[PurchaseReceipts] ADD  DEFAULT (sysdatetime()) FOR [ReceiptDate]
GO
ALTER TABLE [dbo].[PurchaseReceipts] ADD  DEFAULT ((0)) FOR [TotalAmount]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Roles] FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Roles]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_Categories] FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Categories] ([CategoryID])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Categories]
GO
ALTER TABLE [dbo].[UserVouchers]  WITH CHECK ADD  CONSTRAINT [FK_UserVouchers_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[UserVouchers] CHECK CONSTRAINT [FK_UserVouchers_Users]
GO
ALTER TABLE [dbo].[UserVouchers]  WITH CHECK ADD  CONSTRAINT [FK_UserVouchers_Vouchers] FOREIGN KEY([VoucherID])
REFERENCES [dbo].[Vouchers] ([VoucherID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[UserVouchers] CHECK CONSTRAINT [FK_UserVouchers_Vouchers]
GO
ALTER TABLE [dbo].[PromotionProducts]  WITH CHECK ADD  CONSTRAINT [FK_PromotionProducts_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[PromotionProducts] CHECK CONSTRAINT [FK_PromotionProducts_Products]
GO
ALTER TABLE [dbo].[PromotionProducts]  WITH CHECK ADD  CONSTRAINT [FK_PromotionProducts_Promotions] FOREIGN KEY([PromotionID])
REFERENCES [dbo].[Promotions] ([PromotionID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PromotionProducts] CHECK CONSTRAINT [FK_PromotionProducts_Promotions]
GO
ALTER TABLE [dbo].[Carts]  WITH CHECK ADD  CONSTRAINT [FK_Carts_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Carts] CHECK CONSTRAINT [FK_Carts_Users]
GO
ALTER TABLE [dbo].[ProductReviews]  WITH CHECK ADD  CONSTRAINT [FK_ProductReviews_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ProductReviews] CHECK CONSTRAINT [FK_ProductReviews_Products]
GO
ALTER TABLE [dbo].[ProductReviews]  WITH CHECK ADD  CONSTRAINT [FK_ProductReviews_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ProductReviews] CHECK CONSTRAINT [FK_ProductReviews_Users]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Users]
GO
ALTER TABLE [dbo].[UserAddresses]  WITH CHECK ADD  CONSTRAINT [FK_UserAddresses_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[UserAddresses] CHECK CONSTRAINT [FK_UserAddresses_Users]
GO
ALTER TABLE [dbo].[PurchaseReceipts]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReceipts_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[PurchaseReceipts] CHECK CONSTRAINT [FK_PurchaseReceipts_Suppliers]
GO
ALTER TABLE [dbo].[PurchaseReceipts]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReceipts_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[PurchaseReceipts] CHECK CONSTRAINT [FK_PurchaseReceipts_Users]
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReceiptDetails_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] CHECK CONSTRAINT [FK_PurchaseReceiptDetails_Products]
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReceiptDetails_Receipts] FOREIGN KEY([PurchaseReceiptID])
REFERENCES [dbo].[PurchaseReceipts] ([PurchaseReceiptID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] CHECK CONSTRAINT [FK_PurchaseReceiptDetails_Receipts]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY([OrderID])
REFERENCES [dbo].[Orders] ([OrderID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Orders]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Products]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [FK_CartItems_Carts] FOREIGN KEY([CartID])
REFERENCES [dbo].[Carts] ([CartID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [FK_CartItems_Carts]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [FK_CartItems_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [FK_CartItems_Products]
GO
ALTER TABLE [dbo].[Promotions]  WITH CHECK ADD  CONSTRAINT [CK_Promotions_DateRange] CHECK  (([EndAt]>=[StartAt]))
GO
ALTER TABLE [dbo].[Promotions] CHECK CONSTRAINT [CK_Promotions_DateRange]
GO
ALTER TABLE [dbo].[MonthlyExpenses]  WITH CHECK ADD CHECK  (([Month]>=(1) AND [Month]<=(12)))
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_ImportPrice] CHECK  (([ImportPrice]>=(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_ImportPrice]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_Price] CHECK  (([Price]>=(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_Price]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_StockQuantity] CHECK  (([StockQuantity]>=(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_StockQuantity]
GO
ALTER TABLE [dbo].[PromotionProducts]  WITH CHECK ADD  CONSTRAINT [CK_PromotionProducts_SalePrice] CHECK  (([SalePrice]>=(0)))
GO
ALTER TABLE [dbo].[PromotionProducts] CHECK CONSTRAINT [CK_PromotionProducts_SalePrice]
GO
ALTER TABLE [dbo].[ProductReviews]  WITH CHECK ADD CHECK  (([Rating]>=(1) AND [Rating]<=(5)))
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_ShippingFee] CHECK  (([ShippingFee]>=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_ShippingFee]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_Subtotal] CHECK  (([Subtotal]>=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_Subtotal]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_TotalAmount]
GO
ALTER TABLE [dbo].[PurchaseReceipts]  WITH CHECK ADD  CONSTRAINT [CK_PurchaseReceipts_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[PurchaseReceipts] CHECK CONSTRAINT [CK_PurchaseReceipts_TotalAmount]
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails]  WITH CHECK ADD  CONSTRAINT [CK_PurchaseReceiptDetails_ImportPrice] CHECK  (([ImportPrice]>=(0)))
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] CHECK CONSTRAINT [CK_PurchaseReceiptDetails_ImportPrice]
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails]  WITH CHECK ADD  CONSTRAINT [CK_PurchaseReceiptDetails_LineTotal] CHECK  (([LineTotal]>=(0)))
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] CHECK CONSTRAINT [CK_PurchaseReceiptDetails_LineTotal]
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails]  WITH CHECK ADD  CONSTRAINT [CK_PurchaseReceiptDetails_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] CHECK CONSTRAINT [CK_PurchaseReceiptDetails_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_LineTotal] CHECK  (([LineTotal]>=(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_LineTotal]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_UnitPrice] CHECK  (([UnitPrice]>=(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_UnitPrice]
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD  CONSTRAINT [CK_CartItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[CartItems] CHECK CONSTRAINT [CK_CartItems_Quantity]
GO
/****** Object:  Trigger [dbo].[trg_CapNhatTonKho_SauNhap]    Script Date: 13/12/2026 15:18:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

-- ============================================================
-- 13. TRIGGER: Tá»± cáº­p nháº­t tá»“n kho khi nháº­p hÃ ng
-- ============================================================
CREATE   TRIGGER trg_CapNhatTonKho_SauNhap
ON PurchaseReceiptDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p
    SET p.StockQuantity = p.StockQuantity + i.Quantity
    FROM Products p
    INNER JOIN inserted i ON p.ProductID = i.ProductID;
END

GO
ALTER TABLE [dbo].[PurchaseReceiptDetails] ENABLE TRIGGER [trg_CapNhatTonKho_SauNhap]
GO
