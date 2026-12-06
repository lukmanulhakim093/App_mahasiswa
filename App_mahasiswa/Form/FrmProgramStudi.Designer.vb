<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProgramStudi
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
        Label1 = New Label()
        Label2 = New Label()
        txtKodeProdi = New TextBox()
        Label3 = New Label()
        txtNamaProdi = New TextBox()
        Label4 = New Label()
        cmbJenjang = New ComboBox()
        Label5 = New Label()
        cmbAkreditasi = New ComboBox()
        btnTambah = New Button()
        btnUpdate = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        dgvProdi = New DataGridView()
        CType(dgvProdi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(335, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(152, 25)
        Label1.TabIndex = 0
        Label1.Text = "PROGRAM STUDI"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(35, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 25)
        Label2.TabIndex = 1
        Label2.Text = "Kode Prodi"
        ' 
        ' txtKodeProdi
        ' 
        txtKodeProdi.Location = New Point(35, 113)
        txtKodeProdi.Name = "txtKodeProdi"
        txtKodeProdi.Size = New Size(206, 31)
        txtKodeProdi.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(35, 166)
        Label3.Name = "Label3"
        Label3.Size = New Size(106, 25)
        Label3.TabIndex = 3
        Label3.Text = "Nama Prodi"
        ' 
        ' txtNamaProdi
        ' 
        txtNamaProdi.Location = New Point(35, 194)
        txtNamaProdi.Name = "txtNamaProdi"
        txtNamaProdi.Size = New Size(206, 31)
        txtNamaProdi.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(35, 250)
        Label4.Name = "Label4"
        Label4.Size = New Size(71, 25)
        Label4.TabIndex = 5
        Label4.Text = "Jenjang"
        ' 
        ' cmbJenjang
        ' 
        cmbJenjang.FormattingEnabled = True
        cmbJenjang.Location = New Point(35, 278)
        cmbJenjang.Name = "cmbJenjang"
        cmbJenjang.Size = New Size(206, 33)
        cmbJenjang.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(35, 341)
        Label5.Name = "Label5"
        Label5.Size = New Size(90, 25)
        Label5.TabIndex = 7
        Label5.Text = "Akreditasi"
        ' 
        ' cmbAkreditasi
        ' 
        cmbAkreditasi.FormattingEnabled = True
        cmbAkreditasi.Location = New Point(35, 369)
        cmbAkreditasi.Name = "cmbAkreditasi"
        cmbAkreditasi.Size = New Size(206, 33)
        cmbAkreditasi.TabIndex = 8
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(306, 85)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(124, 76)
        btnTambah.TabIndex = 9
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(446, 85)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(122, 76)
        btnUpdate.TabIndex = 10
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(588, 85)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(117, 76)
        btnHapus.TabIndex = 11
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnBersih
        ' 
        btnBersih.Location = New Point(736, 85)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(130, 76)
        btnBersih.TabIndex = 12
        btnBersih.Text = "Bersih"
        btnBersih.UseVisualStyleBackColor = True
        ' 
        ' dgvProdi
        ' 
        dgvProdi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProdi.Location = New Point(315, 184)
        dgvProdi.Name = "dgvProdi"
        dgvProdi.RowHeadersWidth = 62
        dgvProdi.Size = New Size(811, 225)
        dgvProdi.TabIndex = 13
        ' 
        ' FrmProgramStudi
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1147, 450)
        Controls.Add(dgvProdi)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUpdate)
        Controls.Add(btnTambah)
        Controls.Add(cmbAkreditasi)
        Controls.Add(Label5)
        Controls.Add(cmbJenjang)
        Controls.Add(Label4)
        Controls.Add(txtNamaProdi)
        Controls.Add(Label3)
        Controls.Add(txtKodeProdi)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FrmProgramStudi"
        Text = "FrmProgramStudi"
        WindowState = FormWindowState.Maximized
        CType(dgvProdi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtKodeProdi As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNamaProdi As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbJenjang As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbAkreditasi As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents dgvProdi As DataGridView
End Class
