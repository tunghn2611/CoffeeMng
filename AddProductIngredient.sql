-- =============================================
-- SCRIPT: Thêm bảng PRODUCT_INGREDIENT (Công thức nguyên liệu)
-- Chạy file này trên SQL Server Management Studio (SSMS)
-- =============================================

USE CoffeeShopDB
GO

-- Tạo bảng PRODUCT_INGREDIENT
CREATE TABLE PRODUCT_INGREDIENT (
    PRO_ID   int NOT NULL,
    ING_ID   int NOT NULL,
    QUANTITY float NOT NULL DEFAULT 1,  -- Lượng nguyên liệu dùng cho 1 ly (theo đơn vị của nguyên liệu)
    CONSTRAINT pk_PROIND PRIMARY KEY (PRO_ID, ING_ID),
    CONSTRAINT fk_PROIND_PRO FOREIGN KEY (PRO_ID) REFERENCES PRODUCT(PRO_ID),
    CONSTRAINT fk_PROIND_ING FOREIGN KEY (ING_ID) REFERENCES INGREDIENT(ING_ID)
)
GO

-- =============================================
-- DỮ LIỆU MẪU CÔNG THỨC
-- INGREDIENT IDs:
--   1 = Bột mì (Kg)     2 = Đường (Kg)    3 = Muối (Kg)
--   4 = Sữa (Lít)       5 = Trứng (Chục)  6 = Cà phê (Kg)
--   7 = Sữa đặc (Lon)   8 = Siro (Lít)
--
-- PRODUCT IDs:
--   1  = Trà đào         2  = Cacao sữa xay    3  = Espresso
--   4  = Trà sữa pudding 5  = Coffee muối      6  = Trà ổi
--   7  = Ép cam          8  = Bạc xỉu          9  = Trà chanh
--   10 = Sinh tố xoài    11 = Trà tắc          12 = Sinh tố dâu
--   13 = Sữa tươi đường đen  14 = Sinh tố dưa hấu  15 = Ép táo
--   16 = Coffee          17 = Sinh tố mãng cầu 18 = Ép lê
--   19 = Trà sữa thái xanh   20 = Trà sữa socola   21 = Trà sen
--   22 = Sinh tố dừa
-- =============================================

INSERT INTO PRODUCT_INGREDIENT (PRO_ID, ING_ID, QUANTITY) VALUES
-- Espresso (3): 25g cà phê
(3, 6, 0.025),

-- Cacao sữa xay (2): 20g cà phê + 0.12L sữa + 5g đường
(2, 6, 0.020),
(2, 4, 0.12),
(2, 2, 0.005),

-- Coffee muối (5): 25g cà phê + 3g muối + 5g đường
(5, 6, 0.025),
(5, 3, 0.003),
(5, 2, 0.005),

-- Bạc xỉu (8): 20g cà phê + 0.15L sữa + 0.5 lon sữa đặc
(8, 6, 0.020),
(8, 4, 0.15),
(8, 7, 0.5),

-- Coffee (16): 25g cà phê + 5g đường
(16, 6, 0.025),
(16, 2, 0.005),

-- Trà sữa pudding (4): 0.15L sữa + 5g đường + 0.02L siro
(4, 4, 0.15),
(4, 2, 0.005),
(4, 8, 0.020),

-- Trà sữa thái xanh (19): 0.15L sữa + 0.03L siro + 5g đường
(19, 4, 0.15),
(19, 8, 0.030),
(19, 2, 0.005),

-- Trà sữa socola (20): 0.15L sữa + 0.03L siro + 10g đường
(20, 4, 0.15),
(20, 8, 0.030),
(20, 2, 0.010),

-- Sữa tươi đường đen (13): 0.2L sữa + 0.02L siro + 10g đường
(13, 4, 0.20),
(13, 8, 0.020),
(13, 2, 0.010),

-- Trà đào (1): 0.03L siro + 5g đường
(1, 8, 0.030),
(1, 2, 0.005),

-- Trà ổi (6): 0.02L siro + 5g đường
(6, 8, 0.020),
(6, 2, 0.005),

-- Trà chanh (9): 0.02L siro + 5g đường
(9, 8, 0.020),
(9, 2, 0.005),

-- Trà tắc (11): 0.02L siro + 5g đường
(11, 8, 0.020),
(11, 2, 0.005),

-- Trà sen (21): 0.02L siro + 5g đường
(21, 8, 0.020),
(21, 2, 0.005),

-- Sinh tố xoài (10): 5g đường + 0.05L siro
(10, 2, 0.005),
(10, 8, 0.050),

-- Sinh tố dâu (12): 5g đường + 0.05L siro
(12, 2, 0.005),
(12, 8, 0.050),

-- Sinh tố dưa hấu (14): 5g đường + 0.05L siro
(14, 2, 0.005),
(14, 8, 0.050),

-- Sinh tố mãng cầu (17): 5g đường + 0.05L siro
(17, 2, 0.005),
(17, 8, 0.050),

-- Sinh tố dừa (22): 0.1L sữa + 5g đường
(22, 4, 0.10),
(22, 2, 0.005),

-- Ép cam (7): 5g đường
(7, 2, 0.005),

-- Ép táo (15): 5g đường
(15, 2, 0.005),

-- Ép lê (18): 5g đường
(18, 2, 0.005)

GO

PRINT 'Tao bang PRODUCT_INGREDIENT thanh cong!'
PRINT 'Them du lieu mau cong thuc thanh cong!'
GO
