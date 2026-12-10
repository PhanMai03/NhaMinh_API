USE NhaMinhDB;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Categories
IF NOT EXISTS (SELECT 1 FROM TBL_CATEGORIES WHERE IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_CATEGORIES (NAME, DESCRIPTION, IS_ACTIVE, CREATED_DATE, IS_DELETED)
    VALUES
        (N'Cà Phê', N'Cà phê rang mộc pha phin và espresso thủ công', 1, GETDATE(), 0),
        (N'Trà Sữa', N'Trà sữa nguyên lá thơm béo, ngọt thanh', 1, GETDATE(), 0),
        (N'Trà Trái Cây', N'Trà thanh mát kết hợp trái cây tươi theo mùa', 1, GETDATE(), 0),
        (N'Đá Xay & Matcha', N'Matcha Nhật Bản và thức uống đá xay mịn', 1, GETDATE(), 0);
END
GO

-- 2. Drinks + Sizes
IF NOT EXISTS (SELECT 1 FROM TBL_DRINKS WHERE IS_DELETED = 0)
BEGIN
    DECLARE @CatCafe INT = (SELECT TOP 1 ID FROM TBL_CATEGORIES WHERE NAME = N'Cà Phê' AND IS_DELETED = 0);
    DECLARE @CatMilkTea INT = (SELECT TOP 1 ID FROM TBL_CATEGORIES WHERE NAME = N'Trà Sữa' AND IS_DELETED = 0);
    DECLARE @CatFruitTea INT = (SELECT TOP 1 ID FROM TBL_CATEGORIES WHERE NAME = N'Trà Trái Cây' AND IS_DELETED = 0);
    DECLARE @CatMatcha INT = (SELECT TOP 1 ID FROM TBL_CATEGORIES WHERE NAME = N'Đá Xay & Matcha' AND IS_DELETED = 0);

    INSERT INTO TBL_DRINKS (CATEGORY_ID, NAME, DESCRIPTION, BASE_PRICE, IMAGE_URL, IS_AVAILABLE, CREATED_DATE, IS_DELETED)
    VALUES
        (@CatCafe, N'Cà Phê Sữa Đá Nhà Mình', N'Cà phê phin truyền thống đậm đà hòa quyện sữa đặc.', 35000, N'https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatCafe, N'Bạc Xỉu Kem Muối', N'Sữa tươi béo nhẹ kết hợp cà phê và lớp kem muối mặn dịu.', 42000, N'https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatCafe, N'Cold Brew Cam Sả', N'Cà phê ủ lạnh 16 giờ cùng cam vàng tươi và hương sả dịu.', 48000, N'https://images.unsplash.com/photo-1517701550927-30cf4ba1dba5?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatMilkTea, N'Trà Sữa Ô Long Nướng', N'Hương ô long rang thơm nồng cùng sữa tươi thanh béo.', 45000, N'https://images.unsplash.com/photo-1558857563-b371033873b8?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatMilkTea, N'Trà Sữa Gạo Rang', N'Vị gạo rang bùi thơm đặc trưng, dễ uống mọi lúc.', 45000, N'https://images.unsplash.com/photo-1571934811356-5cc061b6821f?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatFruitTea, N'Trà Đào Cam Sả', N'Trà đen ủ lạnh cùng miếng đào giòn ngọt và cam vàng.', 42000, N'https://images.unsplash.com/photo-1556679343-c7306c1976bc?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatFruitTea, N'Trà Vải Hoa Hồng', N'Hương hoa hồng dịu nhẹ hòa quyện cùng vải thiều mọng nước.', 45000, N'https://images.unsplash.com/photo-1544145945-f90425340c7e?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0),
        (@CatMatcha, N'Matcha Latte Kem Sữa', N'Bột matcha Uji nguyên chất đánh mịn cùng sữa tươi.', 52000, N'https://images.unsplash.com/photo-1515823064-d6e0c04616a7?auto=format&fit=crop&w=800&q=80', 1, GETDATE(), 0);

    INSERT INTO TBL_DRINK_SIZES (DRINK_ID, SIZE_NAME, EXTRA_PRICE, CREATED_DATE, IS_DELETED)
    SELECT ID, 'M', 0, GETDATE(), 0 FROM TBL_DRINKS WHERE IS_DELETED = 0;

    INSERT INTO TBL_DRINK_SIZES (DRINK_ID, SIZE_NAME, EXTRA_PRICE, CREATED_DATE, IS_DELETED)
    SELECT ID, 'L', 8000, GETDATE(), 0 FROM TBL_DRINKS WHERE IS_DELETED = 0;
END
GO

-- 3. Toppings
IF NOT EXISTS (SELECT 1 FROM TBL_TOPPINGS WHERE IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_TOPPINGS (NAME, PRICE, IS_AVAILABLE, CREATED_DATE, IS_DELETED)
    VALUES
        (N'Trân châu đen đường nâu', 8000, 1, GETDATE(), 0),
        (N'Trân châu trắng giòn', 8000, 1, GETDATE(), 0),
        (N'Kem phô mai (Macchiato)', 12000, 1, GETDATE(), 0),
        (N'Thạch dừa vị đào', 7000, 1, GETDATE(), 0),
        (N'Pudding trứng mềm', 10000, 1, GETDATE(), 0);
END
GO

-- 4. Tables
IF NOT EXISTS (SELECT 1 FROM TBL_TABLES WHERE IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_TABLES (TABLE_NAME, STATUS, IS_ACTIVE, CREATED_DATE, IS_DELETED)
    VALUES
        (N'Bàn 01', 'Available', 1, GETDATE(), 0),
        (N'Bàn 02', 'Available', 1, GETDATE(), 0),
        (N'Bàn 03', 'Available', 1, GETDATE(), 0),
        (N'Bàn 04', 'Available', 1, GETDATE(), 0),
        (N'Bàn 05', 'Occupied', 1, GETDATE(), 0),
        (N'Bàn 06', 'Available', 1, GETDATE(), 0);
END
GO

-- 5. Demo Users (Password: 123456)
DECLARE @DemoPasswordHash NVARCHAR(255) = N'$2a$11$bWH47wufJuNDbZ/uKqF44ezGBeKDqe/mbug08WIKZunCr/V5V0dGW';

IF NOT EXISTS (SELECT 1 FROM TBL_USERS WHERE EMAIL = 'admin@nhaminh.vn' AND IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_USERS (FULL_NAME, EMAIL, PASSWORD_HASH, PHONE_NUMBER, ADDRESS, ROLE, IS_ACTIVE, CREATED_DATE, IS_DELETED)
    VALUES (N'Quản Trị Viên', 'admin@nhaminh.vn', @DemoPasswordHash, '0901000001', N'Chi nhánh chính Nhà Mình', 'Admin', 1, GETDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM TBL_USERS WHERE EMAIL = 'staff@nhaminh.vn' AND IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_USERS (FULL_NAME, EMAIL, PASSWORD_HASH, PHONE_NUMBER, ADDRESS, ROLE, IS_ACTIVE, CREATED_DATE, IS_DELETED)
    VALUES (N'Nhân Viên Pha Chế', 'staff@nhaminh.vn', @DemoPasswordHash, '0901000002', N'Quầy pha chế Nhà Mình', 'Staff', 1, GETDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM TBL_USERS WHERE EMAIL = 'customer@nhaminh.vn' AND IS_DELETED = 0)
BEGIN
    INSERT INTO TBL_USERS (FULL_NAME, EMAIL, PASSWORD_HASH, PHONE_NUMBER, ADDRESS, ROLE, IS_ACTIVE, CREATED_DATE, IS_DELETED)
    VALUES (N'Khách Hàng Nhà Mình', 'customer@nhaminh.vn', @DemoPasswordHash, '0901000003', N'Quận 1, TP.HCM', 'Customer', 1, GETDATE(), 0);
END
GO
