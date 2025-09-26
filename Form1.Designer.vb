<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private Sub InitializeComponent()
        Me.txtMaSV = New System.Windows.Forms.TextBox()
        Me.txtHoTen = New System.Windows.Forms.TextBox()
        Me.txtTuoi = New System.Windows.Forms.TextBox()
        Me.txtLop = New System.Windows.Forms.TextBox()
        Me.txtDiem = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.dgvSinhVien = New System.Windows.Forms.DataGridView()
        CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtMaSV
        '
        Me.txtMaSV.Location = New System.Drawing.Point(12, 12)
        Me.txtMaSV.Name = "txtMaSV"
        Me.txtMaSV.Size = New System.Drawing.Size(150, 22)
        '
        'txtHoTen
        '
        Me.txtHoTen.Location = New System.Drawing.Point(12, 40)
        Me.txtHoTen.Name = "txtHoTen"
        Me.txtHoTen.Size = New System.Drawing.Size(150, 22)
        '
        'txtTuoi
        '
        Me.txtTuoi.Location = New System.Drawing.Point(12, 68)
        Me.txtTuoi.Name = "txtTuoi"
        Me.txtTuoi.Size = New System.Drawing.Size(150, 22)
        '
        'txtLop
        '
        Me.txtLop.Location = New System.Drawing.Point(12, 96)
        Me.txtLop.Name = "txtLop"
        Me.txtLop.Size = New System.Drawing.Size(150, 22)
        '
        'txtDiem
        '
        Me.txtDiem.Location = New System.Drawing.Point(12, 124)
        Me.txtDiem.Name = "txtDiem"
        Me.txtDiem.Size = New System.Drawing.Size(150, 22)
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(180, 12)
        Me.btnThem.Text = "Thêm"
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(180, 40)
        Me.btnSua.Text = "Sửa"
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(180, 68)
        Me.btnXoa.Text = "Xóa"
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(180, 96)
        Me.btnLoad.Text = "Load"
        '
        'dgvSinhVien
        '
        Me.dgvSinhVien.Location = New System.Drawing.Point(12, 160)
        Me.dgvSinhVien.Size = New System.Drawing.Size(500, 200)
        '
        'Form1
        '
        Me.ClientSize = New System.Drawing.Size(600, 400)
        Me.Controls.Add(Me.txtMaSV)
        Me.Controls.Add(Me.txtHoTen)
        Me.Controls.Add(Me.txtTuoi)
        Me.Controls.Add(Me.txtLop)
        Me.Controls.Add(Me.txtDiem)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnLoad)
        Me.Controls.Add(Me.dgvSinhVien)
        Me.Name = "Form1"
        Me.Text = "Quản lý sinh viên"
        CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents txtMaSV As System.Windows.Forms.TextBox
    Friend WithEvents txtHoTen As System.Windows.Forms.TextBox
    Friend WithEvents txtTuoi As System.Windows.Forms.TextBox
    Friend WithEvents txtLop As System.Windows.Forms.TextBox
    Friend WithEvents txtDiem As System.Windows.Forms.TextBox
    Friend WithEvents btnThem As System.Windows.Forms.Button
    Friend WithEvents btnSua As System.Windows.Forms.Button
    Friend WithEvents btnXoa As System.Windows.Forms.Button
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents dgvSinhVien As System.Windows.Forms.DataGridView
End Class
