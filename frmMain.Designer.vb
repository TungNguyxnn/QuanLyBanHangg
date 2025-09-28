<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.btnSanPham = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.btnKhachHang = New System.Windows.Forms.Button()
        Me.btnHoaDon = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnSanPham
        '
        Me.btnSanPham.Location = New System.Drawing.Point(115, 68)
        Me.btnSanPham.Name = "btnSanPham"
        Me.btnSanPham.Size = New System.Drawing.Size(75, 23)
        Me.btnSanPham.TabIndex = 0
        Me.btnSanPham.Text = " SanPham"
        Me.btnSanPham.UseVisualStyleBackColor = True
        '
        'btnKhachHang
        '
        Me.btnKhachHang.Location = New System.Drawing.Point(431, 68)
        Me.btnKhachHang.Name = "btnKhachHang"
        Me.btnKhachHang.Size = New System.Drawing.Size(75, 23)
        Me.btnKhachHang.TabIndex = 1
        Me.btnKhachHang.Text = "KhachHang"
        Me.btnKhachHang.UseVisualStyleBackColor = True
        '
        'btnHoaDon
        '
        Me.btnHoaDon.Location = New System.Drawing.Point(748, 68)
        Me.btnHoaDon.Name = "btnHoaDon"
        Me.btnHoaDon.Size = New System.Drawing.Size(75, 23)
        Me.btnHoaDon.TabIndex = 2
        Me.btnHoaDon.Text = "HoaDon"
        Me.btnHoaDon.UseVisualStyleBackColor = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1419, 547)
        Me.Controls.Add(Me.btnHoaDon)
        Me.Controls.Add(Me.btnKhachHang)
        Me.Controls.Add(Me.btnSanPham)
        Me.Name = "frmMain"
        Me.Text = "frmMain"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnSanPham As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnHoaDon As Button
End Class
