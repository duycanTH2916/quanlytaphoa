Imports System.Data.SqlClient
Public Class main
    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Dim thoat As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát chương trình?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If thoat = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub ĐăngXuấtToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐăngXuấtToolStripMenuItem.Click
        Dim dangxuat As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn đăng xuất tài khoản?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If dangxuat = DialogResult.Yes Then
            Me.Hide()
            dangnhap.Show()
        End If
    End Sub


    Private Sub DanhSáchNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Me.Hide()

    End Sub

    Private Sub ThêmNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Me.Hide()

    End Sub

    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ChỉnhSửaThôngTinNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Me.Hide()

    End Sub

    Private Sub QuảnLýHàngHóaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýHàngHóaToolStripMenuItem.Click
        hanghoa.Show()
    End Sub

    Private Sub TạoĐơnHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TạoĐơnHàngToolStripMenuItem.Click
        Dim connectionString As String = "Data Source=NGUYNTHNHNA4447\SA;Initial Catalog=quanlybanhang;Persist Security Info=True;User ID=sa;Password=Konodioda2006@@;TrustServerCertificate=True"
        ' Nhập thông tin khách hàng
        Dim tenKhachHang As String = InputBox("Nhập tên khách hàng:")
        If String.IsNullOrWhiteSpace(tenKhachHang) Then Exit Sub

        Dim sdt As String = InputBox("Nhập số điện thoại:")
        If String.IsNullOrWhiteSpace(sdt) Then Exit Sub

        Dim diaChi As String = InputBox("Nhập địa chỉ giao hàng:")
        If String.IsNullOrWhiteSpace(diaChi) Then Exit Sub

        ' Nhập thông tin hàng hóa
        Dim maHangHoaStr As String = InputBox("Nhập mã hàng hóa:")
        If Not IsNumeric(maHangHoaStr) Then
            MessageBox.Show("Mã hàng hóa không hợp lệ!")
            Exit Sub
        End If
        Dim maHangHoa As Integer = CInt(maHangHoaStr)

        Dim tenHangHoa As String = InputBox("Nhập tên hàng hóa:")
        If String.IsNullOrWhiteSpace(tenHangHoa) Then Exit Sub

        Dim soLuongStr As String = InputBox("Nhập số lượng đặt:")
        If Not IsNumeric(soLuongStr) Then
            MessageBox.Show("Số lượng không hợp lệ!")
            Exit Sub
        End If
        Dim soLuong As Integer = CInt(soLuongStr)

        Dim donGiaStr As String = InputBox("Nhập đơn giá bán:")
        If Not IsNumeric(donGiaStr) Then
            MessageBox.Show("Đơn giá không hợp lệ!")
            Exit Sub
        End If
        Dim donGia As Decimal = CDec(donGiaStr)

        Dim ghiChu As String = InputBox("Nhập ghi chú (nếu có):")

        ' Chèn vào bảng DonDatHang
        Using connection As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO DonDatHang (TenKhachHang, SoDienThoai, DiaChiGiaoHang, MaHangHoa, TenHangHoa, SoLuongDat, DonGiaBan, GhiChu)
                                   VALUES (@TenKH, @SDT, @DiaChi, @MaHH, @TenHH, @SL, @GiaBan, @GhiChu)"
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@TenKH", tenKhachHang)
                command.Parameters.AddWithValue("@SDT", sdt)
                command.Parameters.AddWithValue("@DiaChi", diaChi)
                command.Parameters.AddWithValue("@MaHH", maHangHoa)
                command.Parameters.AddWithValue("@TenHH", tenHangHoa)
                command.Parameters.AddWithValue("@SL", soLuong)
                command.Parameters.AddWithValue("@GiaBan", donGia)
                command.Parameters.AddWithValue("@GhiChu", ghiChu)

                Try
                    connection.Open()
                    command.ExecuteNonQuery()
                    MessageBox.Show("Đơn đặt hàng đã được thêm thành công!")
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi thêm đơn đặt hàng: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub LịchSửĐơnHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LịchSửĐơnHàngToolStripMenuItem.Click
        lichsudonhang.Show()
    End Sub
End Class