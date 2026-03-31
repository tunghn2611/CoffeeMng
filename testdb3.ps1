$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = 'SELECT MIN(CREATE_AT) as MinDate, MAX(CREATE_AT) as MaxDate FROM BILL'
$reader = $cmd.ExecuteReader()
if ($reader.Read()) {
    Write-Output "Min Date: $($reader["MinDate"]), Max Date: $($reader["MaxDate"])"
}
$conn.Close()
