IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Vouchers')
BEGIN
    CREATE TABLE Vouchers (
        VoucherID INT IDENTITY(1,1) PRIMARY KEY,
        Code NVARCHAR(50) NOT NULL UNIQUE,
        Title NVARCHAR(255) NOT NULL,
        VoucherType NVARCHAR(20) NOT NULL,
        DiscountType NVARCHAR(20) NOT NULL DEFAULT 'FIXED',
        DiscountValue DECIMAL(18,2) NOT NULL,
        MinOrderAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        MaxDiscount DECIMAL(18,2) NULL,
        TotalQuantity INT NOT NULL DEFAULT 100,
        RemainingQuantity INT NOT NULL DEFAULT 100,
        MaxPerUser INT NOT NULL DEFAULT 3,
        StartDate DATETIME NULL,
        EndDate DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserVouchers')
BEGIN
    CREATE TABLE UserVouchers (
        UserVoucherID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        VoucherID INT NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,
        ClaimedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_UserVouchers_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
        CONSTRAINT FK_UserVouchers_Vouchers FOREIGN KEY (VoucherID) REFERENCES Vouchers(VoucherID) ON DELETE CASCADE,
        CONSTRAINT UQ_User_Voucher UNIQUE (UserID, VoucherID)
    );
END

IF NOT EXISTS (SELECT 1 FROM Vouchers WHERE Code = 'TAPHOA20K')
BEGIN
    INSERT INTO Vouchers (Code, Title, VoucherType, DiscountType, DiscountValue, MinOrderAmount, MaxDiscount, TotalQuantity, RemainingQuantity, MaxPerUser, StartDate, EndDate, IsActive)
    VALUES 
    (N'TAPHOA20K', N'Giảm 20.000₫ cho đơn từ 100k', 'PRODUCT', 'FIXED', 20000, 100000, NULL, 200, 195, 3, GETDATE(), DATEADD(day, 60, GETDATE()), 1),
    (N'GIAM10', N'Giảm 10% tối đa 30.000₫ cho mọi đơn', 'PRODUCT', 'PERCENT', 10, 50000, 30000, 300, 290, 3, GETDATE(), DATEADD(day, 60, GETDATE()), 1),
    (N'TAPHOA5K', N'Giảm 5.000₫ đơn bất kỳ', 'PRODUCT', 'FIXED', 5000, 0, NULL, 500, 480, 5, GETDATE(), DATEADD(day, 60, GETDATE()), 1),
    (N'FREESHIP', N'Miễn phí vận chuyển toàn quốc (Giảm 15.000₫ ship)', 'SHIPPING', 'FIXED', 15000, 50000, NULL, 500, 450, 3, GETDATE(), DATEADD(day, 60, GETDATE()), 1),
    (N'FREESHIPMAX', N'Miễn phí vận chuyển 100% cho đơn từ 150k', 'SHIPPING', 'FIXED', 30000, 150000, NULL, 200, 180, 2, GETDATE(), DATEADD(day, 60, GETDATE()), 1);
END
