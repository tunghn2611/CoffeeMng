$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT ING_ID, ING_NAME, ING_UNIT, IS_DELETED FROM INGREDIENT"
$reader = $cmd.ExecuteReader()
$table = New-Object System.Data.DataTable
$table.Load($reader)
$table | Format-Table
$conn.Close()
