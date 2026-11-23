$conStr = "Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=PG_Finder_DB;Integrated Security=True;"
$con = New-Object System.Data.SqlClient.SqlConnection($conStr)
try {
    $con.Open()
    $cmd = $con.CreateCommand()
    $cmd.CommandText = "SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS ORDER BY TABLE_NAME, ORDINAL_POSITION"
    $r = $cmd.ExecuteReader()
    while ($r.Read()) {
        Write-Output "$($r['TABLE_NAME']).$($r['COLUMN_NAME'])"
    }
    $r.Close()
} catch {
    Write-Output "Error: $_"
} finally {
    $con.Close()
}
