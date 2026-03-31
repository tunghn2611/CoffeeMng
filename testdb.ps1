$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()

$cmd.CommandText = "SELECT COUNT(*) FROM BILL b WHERE b.CREATE_AT >= '2026-02-27' AND b.CREATE_AT < '2026-02-28' AND b.IS_DELETED=0"
$count1 = $cmd.ExecuteScalar()
Write-Output "Number of Bills on 27/02: $count1"

$cmd.CommandText = "SELECT COUNT(*) FROM BILL_INFO bi INNER JOIN BILL b ON bi.BILL_ID=b.BILL_ID WHERE b.CREATE_AT >= '2026-02-27' AND b.CREATE_AT < '2026-02-28' AND b.IS_DELETED=0 AND bi.IS_DELETED=0"
$count2 = $cmd.ExecuteScalar()
Write-Output "Number of Bill Items on 27/02: $count2"

$cmd.CommandText = "SELECT ROUND(SUM(CAST(bi.QUANTITY AS float) * pi.QUANTITY), 3) FROM BILL_INFO bi INNER JOIN BILL b ON bi.BILL_ID=b.BILL_ID INNER JOIN PRODUCT_INGREDIENT pi ON bi.PRO_ID=pi.PRO_ID INNER JOIN INGREDIENT i ON pi.ING_ID=i.ING_ID WHERE b.CREATE_AT >= '2026-02-27' AND b.CREATE_AT < '2026-02-28' AND b.IS_DELETED=0 AND bi.IS_DELETED=0"
$sum = $cmd.ExecuteScalar()
Write-Output "Total ingredient sum: $sum"

$cmd.CommandText = "SELECT COUNT(*) FROM INGREDIENT"
$ingCount = $cmd.ExecuteScalar()
Write-Output "Total Ingredients: $ingCount"

$conn.Close()
