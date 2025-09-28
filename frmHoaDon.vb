
Imports System.Data.SqlClient

Public Class frmHoaDon
        Private dtCT As New DataTable

        Private Sub frmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Khởi tạo DataTable cho chi tiết
            dtCT.Columns.Add("MaSP")
            dtCT.Columns.Add("TenSP")
            dtCT.Columns.Add("SoLuong", GetType(Integer))
            dtCT.Columns.Add("DonGia", GetType(Decimal))
            dtCT.Columns.Add("ThanhTien", GetType(Decimal), "SoLuong * DonGia")
            dgvCTHD.DataSource = dtCT

            LoadKhachHang()
            LoadSanPham()
        End Sub

        Private Sub LoadKhachHang()
            Dim d As DataTable = DB.GetDataTable("SELECT MaKH, TenKH FROM KhachHang")
            cmbKhachHang.DisplayMember = "TenKH"
            cmbKhachHang.ValueMember = "MaKH"
            cmbKhachHang.DataSource = d
        End Sub

        Private Sub LoadSanPham()
            Dim d As DataTable = DB.GetDataTable("SELECT MaSP, TenSP, DonGia, SoLuong FROM SanPham")
            cmbSanPham.DisplayMember = "TenSP"
            cmbSanPham.ValueMember = "MaSP"
            cmbSanPham.DataSource = d
        End Sub

        Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
            If cmbSanPham.SelectedValue Is Nothing Then
                MessageBox.Show("Chọn sản phẩm.")
                Return
            End If

            Dim maSP = cmbSanPham.SelectedValue.ToString()
            Dim ten = cmbSanPham.Text
            Dim donGia = Convert.ToDecimal(CType(cmbSanPham.SelectedItem, DataRowView)("DonGia"))
            Dim soLuong As Integer
            If Not Integer.TryParse(txtSoLuongCT.Text, soLuong) OrElse soLuong <= 0 Then
                MessageBox.Show("Số lượng không hợp lệ.")
                Return
            End If

            ' Kiểm tra tồn kho
            Dim available = Convert.ToInt32(CType(cmbSanPham.SelectedItem, DataRowView)("SoLuong"))
            If soLuong > available Then
                MessageBox.Show($"Không đủ tồn kho. Tồn: {available}")
                Return
            End If

            ' Nếu đã tồn tại MaSP trong dtCT -> cộng dồn
            Dim found As DataRow = dtCT.Select($"MaSP = '{maSP}'").FirstOrDefault()
            If found IsNot Nothing Then
                found("SoLuong") = found.Field(Of Integer)("SoLuong") + soLuong
            Else
                dtCT.Rows.Add(maSP, ten, soLuong, donGia)
            End If
            UpdateTongTien()
        End Sub

        Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
            If dgvCTHD.CurrentRow IsNot Nothing Then
                dgvCTHD.Rows.Remove(dgvCTHD.CurrentRow)
                UpdateTongTien()
            End If
        End Sub

        Private Sub UpdateTongTien()
            Dim tong As Decimal = 0
            For Each r As DataRow In dtCT.Rows
                tong += Convert.ToDecimal(r("ThanhTien"))
            Next
            lblTongTien.Text = tong.ToString("N2")
        End Sub

        Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
            txtMaHD.Clear()
            dtCT.Clear()
            lblTongTien.Text = "0"
        End Sub

        Private Sub btnLuuHD_Click(sender As Object, e As EventArgs) Handles btnLuuHD.Click
            Dim maHD = txtMaHD.Text.Trim()
            If maHD = "" Then
                MessageBox.Show("Nhập Mã Hóa Đơn.")
                Return
            End If
            If cmbKhachHang.SelectedValue Is Nothing Then
                MessageBox.Show("Chọn khách hàng.")
                Return
            End If
            If dtCT.Rows.Count = 0 Then
                MessageBox.Show("Hóa đơn chưa có sản phẩm.")
                Return
            End If

            Dim tong As Decimal = dtCT.AsEnumerable().Sum(Function(r) r.Field(Of Decimal)("ThanhTien"))

            Using cn As SqlConnection = DB.GetConnection()
                cn.Open()
                Dim tran = cn.BeginTransaction()
                Try
                    ' Insert HoaDon
                    Using cmdHd As New SqlCommand("INSERT INTO HoaDon(MaHD, NgayLap, MaKH, TongTien) VALUES(@MaHD, GETDATE(), @MaKH, @Tong)", cn, tran)
                        cmdHd.Parameters.AddWithValue("@MaHD", maHD)
                        cmdHd.Parameters.AddWithValue("@MaKH", cmbKhachHang.SelectedValue.ToString())
                        cmdHd.Parameters.AddWithValue("@Tong", tong)
                        cmdHd.ExecuteNonQuery()
                    End Using

                    ' Insert ChiTiet
                    For Each r As DataRow In dtCT.Rows
                        Using cmdCt As New SqlCommand("INSERT INTO ChiTietHoaDon(MaHD, MaSP, SoLuong, DonGia) VALUES(@MaHD,@MaSP,@SoLuong,@DonGia)", cn, tran)
                            cmdCt.Parameters.AddWithValue("@MaHD", maHD)
                            cmdCt.Parameters.AddWithValue("@MaSP", r("MaSP").ToString())
                            cmdCt.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(r("SoLuong")))
                            cmdCt.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(r("DonGia")))
                            cmdCt.ExecuteNonQuery()
                        End Using

                        ' Cập nhật tồn kho
                        Using cmdUpd As New SqlCommand("UPDATE SanPham SET SoLuong = SoLuong - @SoLuong WHERE MaSP = @MaSP", cn, tran)
                            cmdUpd.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(r("SoLuong")))
                            cmdUpd.Parameters.AddWithValue("@MaSP", r("MaSP").ToString())
                            cmdUpd.ExecuteNonQuery()
                        End Using
                    Next

                    tran.Commit()
                    MessageBox.Show("Lưu hóa đơn thành công.")
                    dtCT.Clear()
                    lblTongTien.Text = "0"
                    LoadSanPham() ' cập nhật combobox tồn kho
                Catch ex As Exception
                    tran.Rollback()
                    MessageBox.Show("Lỗi khi lưu hóa đơn: " & ex.Message)
                End Try
            End Using
        End Sub
End Class