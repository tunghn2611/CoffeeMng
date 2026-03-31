$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT p.PRO_ID, p.PRO_NAME, g.GP_NAME FROM PRODUCT p LEFT JOIN GENRE_PRODUCT g ON p.GP_ID = g.GP_ID WHERE p.IS_DELETED = 0"
$reader = $cmd.ExecuteReader()
$table = New-Object System.Data.DataTable
$table.Load($reader)
$table | Format-Table
$conn.Close()
