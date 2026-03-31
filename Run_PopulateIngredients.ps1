$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "
DELETE FROM PRODUCT_INGREDIENT;

INSERT INTO PRODUCT_INGREDIENT (PRO_ID, ING_ID, QUANTITY) VALUES
(1, 26, 0.1), (1, 9, 0.05), (1, 2, 0.02),
(2, 21, 0.03), (2, 7, 0.02), (2, 4, 0.1),
(3, 6, 0.02),
(5, 6, 0.02), (5, 7, 0.02), (5, 14, 0.03), (5, 15, 0.005),
(6, 26, 0.1), (6, 19, 0.05), (6, 2, 0.02),
(7, 25, 0.2), (7, 2, 0.02),
(8, 6, 0.015), (8, 7, 0.04), (8, 4, 0.05),
(9, 26, 0.1), (9, 20, 0.05), (9, 2, 0.03),
(10, 23, 0.15), (10, 4, 0.05), (10, 7, 0.02),
(11, 26, 0.1), (11, 22, 0.05), (11, 2, 0.03),
(12, 27, 0.15), (12, 4, 0.05), (12, 7, 0.02),
(13, 4, 0.15), (13, 28, 0.05), (13, 29, 0.05),
(14, 10, 0.2), (14, 4, 0.05), (14, 2, 0.02),
(15, 13, 0.2), (15, 2, 0.02),
(16, 6, 0.025),
(18, 11, 0.2), (18, 2, 0.02),
(19, 24, 0.1), (19, 7, 0.03), (19, 4, 0.05),
(20, 26, 0.1), (20, 21, 0.02), (20, 4, 0.05), (20, 7, 0.02),
(21, 17, 0.1), (21, 18, 0.05), (21, 2, 0.02),
(22, 12, 0.2), (22, 4, 0.05), (22, 7, 0.02);
"
Write-Output "Rows affected: $($cmd.ExecuteNonQuery())"
$conn.Close()
