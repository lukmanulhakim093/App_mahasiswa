<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMahasiswa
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
        txtNIM = New TextBox()
        Label3 = New Label()
        txtNama = New TextBox()
        Label4 = New Label()
        cmbJK = New ComboBox()
        Label5 = New Label()
        txtTempatLahir = New TextBox()
        Label6 = New Label()
        dtpTanggalLahir = New DateTimePicker()
        Label7 = New Label()
        txtAlamat = New TextBox()
        Label8 = New Label()
        txtNoHP = New TextBox()
        Label9 = New Label()
        txtEmail = New TextBox()
        btnTambah = New Button()
        btnUpdate = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        dgvMahasiswa = New DataGridView()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(444, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(167, 25)
        Label1.TabIndex = 0
        Label1.Text = "DATA MAHASISWA"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(31, 127)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 25)
        Label2.TabIndex = 1
        Label2.Text = "NIM"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(31, 155)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(237, 31)
        txtNIM.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(31, 189)
        Label3.Name = "Label3"
        Label3.Size = New Size(150, 25)
        Label3.TabIndex = 3
        Label3.Text = "Nama mahasiswa"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(31, 217)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(237, 31)
        txtNama.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(31, 251)
        Label4.Name = "Label4"
        Label4.Size = New Size(116, 25)
        Label4.TabIndex = 5
        Label4.Text = "Jenis Kelamin"
        ' 
        ' cmbJK
        ' 
        cmbJK.FormattingEnabled = True
        cmbJK.Location = New Point(31, 279)
        cmbJK.Name = "cmbJK"
        cmbJK.Size = New Size(237, 33)
        cmbJK.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(31, 315)
        Label5.Name = "Label5"
        Label5.Size = New Size(112, 25)
        Label5.TabIndex = 7
        Label5.Text = "Tempat Lahir"
        ' 
        ' txtTempatLahir
        ' 
        txtTempatLahir.Location = New Point(31, 343)
        txtTempatLahir.Name = "txtTempatLahir"
        txtTempatLahir.Size = New Size(237, 31)
        txtTempatLahir.TabIndex = 8
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(31, 377)
        Label6.Name = "Label6"
        Label6.Size = New Size(115, 25)
        Label6.TabIndex = 9
        Label6.Text = "Tanggal Lahir"
        ' 
        ' dtpTanggalLahir
        ' 
        dtpTanggalLahir.Location = New Point(31, 405)
        dtpTanggalLahir.Name = "dtpTanggalLahir"
        dtpTanggalLahir.Size = New Size(237, 31)
        dtpTanggalLahir.TabIndex = 10
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(317, 127)
        Label7.Name = "Label7"
        Label7.Size = New Size(68, 25)
        Label7.TabIndex = 11
        Label7.Text = "Alamat"
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(317, 155)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(294, 31)
        txtAlamat.TabIndex = 12
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(317, 189)
        Label8.Name = "Label8"
        Label8.Size = New Size(64, 25)
        Label8.TabIndex = 13
        Label8.Text = "No HP"
        ' 
        ' txtNoHP
        ' 
        txtNoHP.Location = New Point(317, 217)
        txtNoHP.Name = "txtNoHP"
        txtNoHP.Size = New Size(294, 31)
        txtNoHP.TabIndex = 14
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(317, 251)
        Label9.Name = "Label9"
        Label9.Size = New Size(54, 25)
        Label9.TabIndex = 15
        Label9.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(317, 279)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(294, 31)
        txtEmail.TabIndex = 16
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(483, 343)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(128, 72)
        btnTambah.TabIndex = 17
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(667, 127)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(128, 72)
        btnUpdate.TabIndex = 18
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(831, 127)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(128, 72)
        btnHapus.TabIndex = 19
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnBersih
        ' 
        btnBersih.Location = New Point(989, 127)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(128, 72)
        btnBersih.TabIndex = 20
        btnBersih.Text = "Bersihkan"
        btnBersih.UseVisualStyleBackColor = True
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMahasiswa.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(667, 205)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.RowHeadersWidth = 62
        dgvMahasiswa.Size = New Size(800, 281)
        dgvMahasiswa.TabIndex = 21
        ' 
        ' FrmMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1245, 505)
        Controls.Add(dgvMahasiswa)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUpdate)
        Controls.Add(btnTambah)
        Controls.Add(txtEmail)
        Controls.Add(Label9)
        Controls.Add(txtNoHP)
        Controls.Add(Label8)
        Controls.Add(txtAlamat)
        Controls.Add(Label7)
        Controls.Add(dtpTanggalLahir)
        Controls.Add(Label6)
        Controls.Add(txtTempatLahir)
        Controls.Add(Label5)
        Controls.Add(cmbJK)
        Controls.Add(Label4)
        Controls.Add(txtNama)
        Controls.Add(Label3)
        Controls.Add(txtNIM)
        Controls.Add(Label2)
        Controls.Add(Label1)
        HelpButton = True
        Name = "FrmMahasiswa"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmMahasiswa"
        WindowState = FormWindowState.Maximized
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbJK As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTempatLahir As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents dtpTanggalLahir As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNoHP As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents dgvMahasiswa As DataGridView
End Class
