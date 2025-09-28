<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHoaDon
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.cmbKhachHang = New System.Windows.Forms.ComboBox()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.cmbSanPham = New System.Windows.Forms.ComboBox()
        Me.txtMaHD = New System.Windows.Forms.TextBox()
        Me.txtSoLuongCT = New System.Windows.Forms.TextBox()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.btnRemoveItem = New System.Windows.Forms.Button()
        Me.btnLuuHD = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.dgvCTHD = New System.Windows.Forms.DataGridView()
        Me.lblTongTien = New System.Windows.Forms.Label()
        CType(Me.dgvCTHD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbKhachHang
        '
        Me.cmbKhachHang.FormattingEnabled = True
        Me.cmbKhachHang.Location = New System.Drawing.Point(1009, 169)
        Me.cmbKhachHang.Name = "cmbKhachHang"
        Me.cmbKhachHang.Size = New System.Drawing.Size(121, 21)
        Me.cmbKhachHang.TabIndex = 0
        '
        'cmbSanPham
        '
        Me.cmbSanPham.FormattingEnabled = True
        Me.cmbSanPham.Location = New System.Drawing.Point(1229, 169)
        Me.cmbSanPham.Name = "cmbSanPham"
        Me.cmbSanPham.Size = New System.Drawing.Size(121, 21)
        Me.cmbSanPham.TabIndex = 1
        '
        'txtMaHD
        '
        Me.txtMaHD.Location = New System.Drawing.Point(84, 424)
        Me.txtMaHD.Name = "txtMaHD"
        Me.txtMaHD.Size = New System.Drawing.Size(100, 20)
        Me.txtMaHD.TabIndex = 2
        '
        'txtSoLuongCT
        '
        Me.txtSoLuongCT.Location = New System.Drawing.Point(271, 424)
        Me.txtSoLuongCT.Name = "txtSoLuongCT"
        Me.txtSoLuongCT.Size = New System.Drawing.Size(100, 20)
        Me.txtSoLuongCT.TabIndex = 3
        '
        'btnAddItem
        '
        Me.btnAddItem.Location = New System.Drawing.Point(84, 73)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(75, 23)
        Me.btnAddItem.TabIndex = 4
        Me.btnAddItem.Text = "AddItem"
        Me.btnAddItem.UseVisualStyleBackColor = True
        '
        'btnRemoveItem
        '
        Me.btnRemoveItem.Location = New System.Drawing.Point(271, 73)
        Me.btnRemoveItem.Name = "btnRemoveItem"
        Me.btnRemoveItem.Size = New System.Drawing.Size(75, 23)
        Me.btnRemoveItem.TabIndex = 5
        Me.btnRemoveItem.Text = "RemoveItem"
        Me.btnRemoveItem.UseVisualStyleBackColor = True
        '
        'btnLuuHD
        '
        Me.btnLuuHD.Location = New System.Drawing.Point(460, 73)
        Me.btnLuuHD.Name = "btnLuuHD"
        Me.btnLuuHD.Size = New System.Drawing.Size(75, 23)
        Me.btnLuuHD.TabIndex = 6
        Me.btnLuuHD.Text = "Lưu HĐ"
        Me.btnLuuHD.UseVisualStyleBackColor = True
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(646, 73)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(75, 23)
        Me.btnNew.TabIndex = 7
        Me.btnNew.Text = "New"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'dgvCTHD
        '
        Me.dgvCTHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCTHD.Location = New System.Drawing.Point(84, 129)
        Me.dgvCTHD.Name = "dgvCTHD"
        Me.dgvCTHD.Size = New System.Drawing.Size(637, 254)
        Me.dgvCTHD.TabIndex = 8
        '
        'lblTongTien
        '
        Me.lblTongTien.AutoSize = True
        Me.lblTongTien.Location = New System.Drawing.Point(785, 172)
        Me.lblTongTien.Name = "lblTongTien"
        Me.lblTongTien.Size = New System.Drawing.Size(56, 13)
        Me.lblTongTien.TabIndex = 9
        Me.lblTongTien.Text = "Tổng Tiền"
        '
        'frmHoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1410, 596)
        Me.Controls.Add(Me.lblTongTien)
        Me.Controls.Add(Me.dgvCTHD)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.btnLuuHD)
        Me.Controls.Add(Me.btnRemoveItem)
        Me.Controls.Add(Me.btnAddItem)
        Me.Controls.Add(Me.txtSoLuongCT)
        Me.Controls.Add(Me.txtMaHD)
        Me.Controls.Add(Me.cmbSanPham)
        Me.Controls.Add(Me.cmbKhachHang)
        Me.Name = "frmHoaDon"
        Me.Text = "frmHoaDon"
        CType(Me.dgvCTHD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbKhachHang As ComboBox
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents cmbSanPham As ComboBox
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents txtSoLuongCT As TextBox
    Friend WithEvents btnAddItem As Button
    Friend WithEvents btnRemoveItem As Button
    Friend WithEvents btnLuuHD As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents dgvCTHD As DataGridView
    Friend WithEvents lblTongTien As Label
End Class
