<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPendaftaran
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
        cmbMahasiswa = New ComboBox()
        Label3 = New Label()
        cmbProdi = New ComboBox()
        Label4 = New Label()
        dtpDaftar = New DateTimePicker()
        Label5 = New Label()
        txtTahunAkademik = New TextBox()
        Label6 = New Label()
        cmbStatus = New ComboBox()
        btnTambah = New Button()
        btnUpdate = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        dgvPendaftaran = New DataGridView()
        CType(dgvPendaftaran, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(409, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(245, 25)
        Label1.TabIndex = 0
        Label1.Text = "PENDAFTARAN MAHASISWA"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(44, 113)
        Label2.Name = "Label2"
        Label2.Size = New Size(98, 25)
        Label2.TabIndex = 1
        Label2.Text = "Mahasiswa"
        ' 
        ' cmbMahasiswa
        ' 
        cmbMahasiswa.FormattingEnabled = True
        cmbMahasiswa.Location = New Point(44, 150)
        cmbMahasiswa.Name = "cmbMahasiswa"
        cmbMahasiswa.Size = New Size(182, 33)
        cmbMahasiswa.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(44, 200)
        Label3.Name = "Label3"
        Label3.Size = New Size(126, 25)
        Label3.TabIndex = 3
        Label3.Text = "Program Studi"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(44, 228)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(182, 33)
        cmbProdi.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(44, 283)
        Label4.Name = "Label4"
        Label4.Size = New Size(127, 25)
        Label4.TabIndex = 5
        Label4.Text = "Tanggal Daftar"
        ' 
        ' dtpDaftar
        ' 
        dtpDaftar.Location = New Point(43, 311)
        dtpDaftar.Name = "dtpDaftar"
        dtpDaftar.Size = New Size(183, 31)
        dtpDaftar.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(280, 113)
        Label5.Name = "Label5"
        Label5.Size = New Size(142, 25)
        Label5.TabIndex = 7
        Label5.Text = "Tahun Akademik"
        ' 
        ' txtTahunAkademik
        ' 
        txtTahunAkademik.Location = New Point(280, 150)
        txtTahunAkademik.Name = "txtTahunAkademik"
        txtTahunAkademik.Size = New Size(183, 31)
        txtTahunAkademik.TabIndex = 8
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(280, 200)
        Label6.Name = "Label6"
        Label6.Size = New Size(159, 25)
        Label6.TabIndex = 9
        Label6.Text = "Status Pendaftaran"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Location = New Point(280, 228)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(182, 33)
        cmbStatus.TabIndex = 10
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(534, 120)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(120, 54)
        btnTambah.TabIndex = 11
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(675, 122)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(123, 52)
        btnUpdate.TabIndex = 12
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(833, 122)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(124, 52)
        btnHapus.TabIndex = 13
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnBersih
        ' 
        btnBersih.Location = New Point(975, 121)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(123, 53)
        btnBersih.TabIndex = 14
        btnBersih.Text = "Bersih"
        btnBersih.UseVisualStyleBackColor = True
        ' 
        ' dgvPendaftaran
        ' 
        dgvPendaftaran.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPendaftaran.Location = New Point(534, 180)
        dgvPendaftaran.Name = "dgvPendaftaran"
        dgvPendaftaran.RowHeadersWidth = 62
        dgvPendaftaran.Size = New Size(607, 225)
        dgvPendaftaran.TabIndex = 15
        ' 
        ' FrmPendaftaran
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1153, 450)
        Controls.Add(dgvPendaftaran)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUpdate)
        Controls.Add(btnTambah)
        Controls.Add(cmbStatus)
        Controls.Add(Label6)
        Controls.Add(txtTahunAkademik)
        Controls.Add(Label5)
        Controls.Add(dtpDaftar)
        Controls.Add(Label4)
        Controls.Add(cmbProdi)
        Controls.Add(Label3)
        Controls.Add(cmbMahasiswa)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FrmPendaftaran"
        Text = "FrmPendaftaran"
        WindowState = FormWindowState.Maximized
        CType(dgvPendaftaran, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbMahasiswa As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpDaftar As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTahunAkademik As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents dgvPendaftaran As DataGridView
End Class
