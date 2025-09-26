Imports System.Data.SqlClient

Public Class Form1
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Dim cmd As SqlCommand
    Dim connStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=QLSinhVien;Integrated Security=True"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection(connStr)
        LoadData()
    End Sub

    Private Sub LoadData()
        da = New SqlDataAdapter("SELECT * FROM SinhVien", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvSinhVien.DataSource = dt
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim sql As String = "INSERT INTO SinhVien VALUES (@MaSV,@HoTen,@Tuoi,@Lop,@Diem)"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@Tuoi", Integer.Parse(txtTuoi.Text))
            cmd.Parameters.AddWithValue("@Lop", txtLop.Text)
            cmd.Parameters.AddWithValue("@Diem", Double.Parse(txtDiem.Text))
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, Tuoi=@Tuoi, Lop=@Lop, Diem=@Diem WHERE MaSV=@MaSV"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@Tuoi", Integer.Parse(txtTuoi.Text))
            cmd.Parameters.AddWithValue("@Lop", txtLop.Text)
            cmd.Parameters.AddWithValue("@Diem", Double.Parse(txtDiem.Text))
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
            cmd = New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub
End Class
