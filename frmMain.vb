Public Class frmMain
    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        Dim f As New frmSanPham()
        f.ShowDialog()
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Dim f As New frmKhachHang()
        f.ShowDialog()
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Dim f As New frmHoaDon()
        f.ShowDialog()
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Quản lý bán hàng - Main"
    End Sub
End Class

