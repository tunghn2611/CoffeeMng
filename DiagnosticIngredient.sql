-- =============================================
-- CHẠY FILE NÀY ĐỂ KIỂM TRA DỮ LIỆU
-- =============================================
USE CoffeeShopDB
GO

-- 1. Kiểm tra bảng PRODUCT_INGREDIENT đã có dữ liệu chưa
PRINT '=== 1. Cong thuc da nhap ==='
SELECT 
    p.PRO_NAME AS SanPham,
    i.ING_NAME AS NguyenLieu,
    pi.QUANTITY AS SoLuong,
    i.ING_UNIT  AS DonVi
FROM PRODUCT_INGREDIENT pi
JOIN PRODUCT    p ON pi.PRO_ID = p.PRO_ID
JOIN INGREDIENT i ON pi.ING_ID = i.ING_ID
ORDER BY p.PRO_NAME

-- 2. Kiểm tra có bill nào trong khoảng ngày hiện tại không
PRINT '=== 2. Bill trong 30 ngay gan nhat ==='
SELECT TOP 10
    b.BILL_ID,
    b.CREATE_AT,
    bi.PRO_ID,
    p.PRO_NAME,
    bi.QUANTITY
FROM BILL b
JOIN BILL_INFO bi ON b.BILL_ID = bi.BILL_ID
JOIN PRODUCT   p  ON bi.PRO_ID = p.PRO_ID
WHERE b.CREATE_AT >= DATEADD(DAY, -30, GETDATE())
  AND b.IS_DELETED  = 0
  AND bi.IS_DELETED = 0
ORDER BY b.CREATE_AT DESC

-- 3. Thử chạy query thống kê trực tiếp (không giới hạn ngày)
PRINT '=== 3. Thong ke nguyen lieu (tat ca thoi gian) ==='
SELECT 
    i.ING_NAME AS IngName,
    i.ING_UNIT AS Unit,
    ROUND(SUM(CAST(bi.QUANTITY AS float) * pi.QUANTITY), 3) AS TotalUsed
FROM BILL_INFO bi
JOIN BILL               b  ON bi.BILL_ID = b.BILL_ID
JOIN PRODUCT_INGREDIENT pi ON bi.PRO_ID  = pi.PRO_ID
JOIN INGREDIENT         i  ON pi.ING_ID  = i.ING_ID
WHERE b.IS_DELETED  = 0
  AND bi.IS_DELETED = 0
GROUP BY i.ING_NAME, i.ING_UNIT
ORDER BY i.ING_NAME
GO
