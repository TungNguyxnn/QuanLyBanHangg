Imports System.Data.SqlClient

Public Class frmSanPham
        Private Sub frmSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadGrid()
        End Sub

        Private Sub LoadGrid()
            Dim sql = "SELECT MaSP, TenSP, LoaiSP, DonGia, SoLuong FROM SanPham"
            dgvSanPham.DataSource = DB.GetDataTable(sql)
        End Sub

        Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
            LoadGrid()
        End Sub

        Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
            Dim sql = "INSERT INTO SanPham(MaSP, TenSP, LoaiSP, DonGia, SoLuong) VALUES(@MaSP,@TenSP,@LoaiSP,@DonGia,@SoLuong)"
            Dim pr As New List(Of SqlParameter) From {
            New SqlParameter("@MaSP", txtMaSP.Text.Trim()),
            New SqlParameter("@TenSP", txtTenSP.Text.Trim()),
            New SqlParameter("@LoaiSP", txtLoaiSP.Text.Trim()),
            New SqlParameter("@DonGia", Decimal.Parse(txtDonGia.Text)),
            New SqlParameter("@SoLuong", Integer.Parse(txtSoLuong.Text))
        }
            Try
                DB.ExecuteNonQuery(sql, pr)
                MessageBox.Show("Thêm sản phẩm thành công.")
                LoadGrid()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Sub

        Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
            Dim sql = "UPDATE SanPham SET TenSP=@TenSP, LoaiSP=@LoaiSP, DonGia=@DonGia, SoLuong=@SoLuong WHERE MaSP=@MaSP"
            Dim pr As New List(Of SqlParameter) From {
            New SqlParameter("@MaSP", txtMaSP.Text.Trim()),
            New SqlParameter("@TenSP", txtTenSP.Text.Trim()),
            New SqlParameter("@LoaiSP", txtLoaiSP.Text.Trim()),
            New SqlParameter("@DonGia", Decimal.Parse(txtDonGia.Text)),
            New SqlParameter("@SoLuong", Integer.Parse(txtSoLuong.Text))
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
            Dim ma = txtMaSP.Text.Trim()
            If ma = "" Then
                MessageBox.Show("Nhập mã sản phẩm cần xóa.")
                Return
            End If
            Dim sql = "DELETE FROM SanPham WHERE MaSP=@MaSP"
            Dim pr As New List(Of SqlParameter) From {New SqlParameter("@MaSP", ma)}
            If MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xóa", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Try
                    DB.ExecuteNonQuery(sql, pr)
                    MessageBox.Show("Xóa thành công.")
                    LoadGrid()
                Catch ex As Exception
                    MessageBox.Show("Lỗi: " & ex.Message)
                End Try
            End If
        End Sub

        Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellClick
            If e.RowIndex >= 0 Then
                Dim row = dgvSanPham.Rows(e.RowIndex)
                txtMaSP.Text = row.Cells("MaSP").Value.ToString()
                txtTenSP.Text = row.Cells("TenSP").Value.ToString()
                txtLoaiSP.Text = If(row.Cells("LoaiSP").Value IsNot Nothing, row.Cells("LoaiSP").Value.ToString(), "")
                txtDonGia.Text = row.Cells("DonGia").Value.ToString()
                txtSoLuong.Text = row.Cells("SoLuong").Value.ToString()
            End If
        End Sub
    End Class

