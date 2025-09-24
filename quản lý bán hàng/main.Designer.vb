<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class main
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(main))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.CàiĐặtToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ĐăngXuấtToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ThoátToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýHàngHóaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TạoĐơnHàngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LịchSửĐơnHàngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CàiĐặtToolStripMenuItem, Me.QuảnLýHàngHóaToolStripMenuItem, Me.TạoĐơnHàngToolStripMenuItem, Me.LịchSửĐơnHàngToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1600, 44)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'CàiĐặtToolStripMenuItem
        '
        Me.CàiĐặtToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ĐăngXuấtToolStripMenuItem, Me.ThoátToolStripMenuItem})
        Me.CàiĐặtToolStripMenuItem.Name = "CàiĐặtToolStripMenuItem"
        Me.CàiĐặtToolStripMenuItem.Size = New System.Drawing.Size(104, 36)
        Me.CàiĐặtToolStripMenuItem.Text = "cài đặt"
        '
        'ĐăngXuấtToolStripMenuItem
        '
        Me.ĐăngXuấtToolStripMenuItem.Name = "ĐăngXuấtToolStripMenuItem"
        Me.ĐăngXuấtToolStripMenuItem.Size = New System.Drawing.Size(253, 44)
        Me.ĐăngXuấtToolStripMenuItem.Text = "đăng xuất"
        '
        'ThoátToolStripMenuItem
        '
        Me.ThoátToolStripMenuItem.Name = "ThoátToolStripMenuItem"
        Me.ThoátToolStripMenuItem.Size = New System.Drawing.Size(253, 44)
        Me.ThoátToolStripMenuItem.Text = "thoát"
        '
        'QuảnLýHàngHóaToolStripMenuItem
        '
        Me.QuảnLýHàngHóaToolStripMenuItem.Name = "QuảnLýHàngHóaToolStripMenuItem"
        Me.QuảnLýHàngHóaToolStripMenuItem.Size = New System.Drawing.Size(229, 36)
        Me.QuảnLýHàngHóaToolStripMenuItem.Text = "Quản Lý hàng hóa"
        '
        'TạoĐơnHàngToolStripMenuItem
        '
        Me.TạoĐơnHàngToolStripMenuItem.Name = "TạoĐơnHàngToolStripMenuItem"
        Me.TạoĐơnHàngToolStripMenuItem.Size = New System.Drawing.Size(178, 36)
        Me.TạoĐơnHàngToolStripMenuItem.Text = "tạo đơn hàng"
        '
        'LịchSửĐơnHàngToolStripMenuItem
        '
        Me.LịchSửĐơnHàngToolStripMenuItem.Name = "LịchSửĐơnHàngToolStripMenuItem"
        Me.LịchSửĐơnHàngToolStripMenuItem.Size = New System.Drawing.Size(212, 36)
        Me.LịchSửĐơnHàngToolStripMenuItem.Text = "lịch sử đơn hàng"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(2, 140)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1596, 725)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1600, 865)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "main"
        Me.Text = "main"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CàiĐặtToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ĐăngXuấtToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThoátToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents QuảnLýHàngHóaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TạoĐơnHàngToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LịchSửĐơnHàngToolStripMenuItem As ToolStripMenuItem
End Class
