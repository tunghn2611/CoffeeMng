$connStr = 'Data Source=DESKTOP-AFRH7TF\SQLEXPRESS02;Initial Catalog=CoffeeShopDB;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = '
    SELECT 
        i.ING_ID   AS IngId,
        i.ING_NAME AS IngName,
        i.ING_UNIT AS Unit,
        ROUND(SUM(CAST(bi.QUANTITY AS float) * pi.QUANTITY), 3) AS TotalUsed
    FROM BILL_INFO bi
    INNER JOIN BILL               b  ON bi.BILL_ID = b.BILL_ID
    INNER JOIN PRODUCT_INGREDIENT pi ON bi.PRO_ID  = pi.PRO_ID
    INNER JOIN INGREDIENT         i  ON pi.ING_ID  = i.ING_ID
    WHERE b.CREATE_AT >= @from AND b.CREATE_AT <= @to
      AND b.IS_DELETED = 0 AND bi.IS_DELETED = 0
    GROUP BY i.ING_ID, i.ING_NAME, i.ING_UNIT
    ORDER BY i.ING_NAME
'
$pFrom = $cmd.CreateParameter()
$pFrom.ParameterName = "@from"
$pFrom.Value = [datetime]"2026-01-26 00:00:00"
$cmd.Parameters.Add($pFrom) | Out-Null

$pTo = $cmd.CreateParameter()
$pTo.ParameterName = "@to"
$pTo.Value = ([datetime]"2026-02-28 00:00:00").AddDays(1).AddSeconds(-1)
$cmd.Parameters.Add($pTo) | Out-Null

$reader = $cmd.ExecuteReader()
$count = 0
while ($reader.Read()) {
    $count++
}
Write-Output "Results with date filter: $count"
$conn.Close()
