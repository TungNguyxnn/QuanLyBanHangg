Imports System.Data.SqlClient

Module DB
    Dim connectionString As String = "Data Source=LAPTOP-HKUH8AS1;Initial Catalog=QuanLyBanHangg;User ID=sa; Password=123456"

    ' Hàm mở kết nối
    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(connectionString)
    End Function

    ' Hàm chạy SELECT trả về DataTable
    Public Function GetDataTable(sql As String, Optional params As List(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable
        Using con As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' Hàm chạy INSERT/UPDATE/DELETE
    Public Function ExecuteNonQuery(sql As String, Optional params As List(Of SqlParameter) = Nothing) As Integer
        Dim result As Integer = 0
        Using con As SqlConnection = GetConnection()
            con.Open()
            Using cmd As New SqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                result = cmd.ExecuteNonQuery()
            End Using
        End Using
        Return result
    End Function
End Module