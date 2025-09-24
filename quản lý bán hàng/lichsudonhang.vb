Imports System.Data.SqlClient
Public Class lichsudonhang
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub lichsudonhang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connectionString As String = "Data Source=NGUYNTHNHNA4447\SA;Initial Catalog=quanlybanhang;Persist Security Info=True;User ID=sa;Password=Konodioda2006@@;TrustServerCertificate=True"
        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT * FROM DonDatHang"
            Dim adapter As New SqlDataAdapter(query, connection)
            Dim table As New DataTable()

            Try
                connection.Open()
                adapter.Fill(table)
                dgvDonDatHang.DataSource = table ' dgvDonDatHang là tên DataGridView trên form
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDonDatHang.CellContentClick

    End Sub
End Class