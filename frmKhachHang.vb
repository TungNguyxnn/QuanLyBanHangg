Imports System.Data.SqlClient

Public Class frmKhachHang
        Private Sub frmKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadGrid()
        End Sub

        Private Sub LoadGrid()
            Dim sql = "SELECT MaKH, TenKH, SDT, DiaChi FROM KhachHang"
            dgvKhachHang.DataSource = DB.GetDataTable(sql)
        End Sub

        Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
            LoadGrid()
        End Sub

        Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
            Dim sql = "INSERT INTO KhachHang(MaKH, TenKH, SDT, DiaChi) VALUES(@MaKH,@TenKH,@SDT,@DiaChi)"
            Dim pr As New List(Of SqlParameter) From {
            New SqlParameter("@MaKH", txtMaKH.Text.Trim()),
            New SqlParameter("@TenKH", txtTenKH.Text.Trim()),
            New SqlParameter("@SDT", txtSDT.Text.Trim()),
            New SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
        }
            Try
                DB.ExecuteNonQuery(sql, pr)
                MessageBox.Show("Thêm khách hàng thành công.")
                LoadGrid()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Sub

        Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
            Dim sql = "UPDATE KhachHang SET TenKH=@TenKH, SDT=@SDT, DiaChi=@DiaChi WHERE MaKH=@MaKH"
            Dim pr As New List(Of SqlParameter) From {
            New SqlParameter("@MaKH", txtMaKH.Text.Trim()),
            New SqlParameter("@TenKH", txtTenKH.Text.Trim()),
            New SqlParameter("@SDT", txtSDT.Text.Trim()),
            New SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
        }
            Try
                DB.ExecuteNonQuery(sql, pr)
                MessageBox.Show("Cập nhật thành công.")
                LoadGrid()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Sub

        Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
            Dim ma = txtMaKH.Text.Trim()
            If ma = "" Then
                MessageBox.Show("Nhập mã khách hàng cần xóa.")
                Return
            End If
            Dim sql = "DELETE FROM KhachHang WHERE MaKH=@MaKH"
            Dim pr As New List(Of SqlParameter) From {New SqlParameter("@MaKH", ma)}
            If MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xóa", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Try
                    DB.ExecuteNonQuery(sql, pr)
                    MessageBox.Show("Xóa thành công.")
                    LoadGrid()
                Catch ex As Exception
                    MessageBox.Show("Lỗi: " & ex.Message)
                End Try
            End If
        End Sub

        Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
            If e.RowIndex >= 0 Then
                Dim row = dgvKhachHang.Rows(e.RowIndex)
                txtMaKH.Text = row.Cells("MaKH").Value.ToString()
                txtTenKH.Text = row.Cells("TenKH").Value.ToString()
                txtSDT.Text = If(row.Cells("SDT").Value IsNot Nothing, row.Cells("SDT").Value.ToString(), "")
                txtDiaChi.Text = If(row.Cells("DiaChi").Value IsNot Nothing, row.Cells("DiaChi").Value.ToString(), "")
            End If
        End Sub
End Class