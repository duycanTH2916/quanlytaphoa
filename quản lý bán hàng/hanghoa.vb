Imports System.Data.SqlClient

Public Class hanghoa
    Dim connectionString As String = "Data Source=NGUYNTHNHNA4447\SA;Initial Catalog=quanlybanhang;Persist Security Info=True;User ID=sa;Password=Konodioda2006@@;TrustServerCertificate=True"

    Private Sub hanghoa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadHangHoa()
        Catch ex As Exception
            LogError("Lỗi khi load form: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadHangHoa()
        Dim query As String = "SELECT * FROM HangHoa"
        Dim dt As DataTable = ExecuteSelectQuery(query)
        dgvHangHoa.DataSource = dt
    End Sub

    Private Sub btn_xoa_Click(sender As Object, e As EventArgs) Handles btn_xoa.Click
        If dgvHangHoa.SelectedRows.Count = 0 Then
            MessageBox.Show("Vui lòng chọn một hàng để xóa.")
            Exit Sub
        End If

        Dim maHangHoa As Integer = Convert.ToInt32(dgvHangHoa.SelectedRows(0).Cells("MaHangHoa").Value)
        Dim result As DialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa hàng hóa này?", "Xác nhận", MessageBoxButtons.YesNo)

        If result = DialogResult.Yes Then
            Dim query As String = "DELETE FROM HangHoa WHERE MaHangHoa = @MaHangHoa"
            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@MaHangHoa", maHangHoa)
            }
            If ExecuteNonQuery(query, parameters) > 0 Then
                MessageBox.Show("Xóa thành công.")
                LoadHangHoa()
            Else
                MessageBox.Show("Xóa thất bại hoặc không tìm thấy hàng.")
            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim ten As String = InputBox("Nhập tên hàng hóa:")
            If String.IsNullOrWhiteSpace(ten) Then Exit Sub

            Dim dvt As String = InputBox("Nhập đơn vị tính:")
            Dim sl As Integer = Integer.Parse(InputBox("Nhập số lượng:"))
            Dim giaNhap As Decimal = Decimal.Parse(InputBox("Nhập đơn giá nhập:"))
            Dim giaBan As Decimal = Decimal.Parse(InputBox("Nhập đơn giá bán:"))
            Dim maNCC As Integer = Integer.Parse(InputBox("Nhập mã nhà cung cấp:"))
            Dim ghiChu As String = InputBox("Ghi chú:")
            Dim ngayNhap As Date = Date.Today

            Dim query As String = "INSERT INTO HangHoa (TenHangHoa, DonViTinh, SoLuong, DonGiaNhap, DonGiaBan, MaNhaCungCap, NgayNhapHang, GhiChu) 
                                   VALUES (@Ten, @DVT, @SL, @GiaNhap, @GiaBan, @MaNCC, @NgayNhap, @GhiChu)"
            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@Ten", ten),
                New SqlParameter("@DVT", dvt),
                New SqlParameter("@SL", sl),
                New SqlParameter("@GiaNhap", giaNhap),
                New SqlParameter("@GiaBan", giaBan),
                New SqlParameter("@MaNCC", maNCC),
                New SqlParameter("@NgayNhap", ngayNhap),
                New SqlParameter("@GhiChu", ghiChu)
            }

            If ExecuteNonQuery(query, parameters) > 0 Then
                MessageBox.Show("Thêm hàng hóa thành công.")
                LoadHangHoa()
            End If

        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim keyword As String = TextBox1.Text.Trim()
        If keyword = "" Then
            MessageBox.Show("Vui lòng nhập từ khóa.")
            Exit Sub
        End If

        Dim query As String = "SELECT * FROM HangHoa WHERE TenHangHoa LIKE @kw OR MaHangHoa LIKE @kw"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@kw", "%" & keyword & "%")
        }

        Dim resultTable As DataTable = ExecuteSelectQuery(query, parameters)

        If resultTable.Rows.Count > 0 Then
            dgvHangHoa.DataSource = resultTable
        Else
            MessageBox.Show("Không tìm thấy kết quả.")
            dgvHangHoa.DataSource = Nothing
        End If
    End Sub

    ' ====== Lớp chức năng CSDL =======
    Private Function ExecuteSelectQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Private Function ExecuteNonQuery(query As String, parameters As List(Of SqlParameter)) As Integer
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddRange(parameters.ToArray())
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Private Sub LogError(message As String)
        ' Có thể ghi vào file hoặc database
        Console.WriteLine("[ERROR] " & message)
    End Sub
End Class
