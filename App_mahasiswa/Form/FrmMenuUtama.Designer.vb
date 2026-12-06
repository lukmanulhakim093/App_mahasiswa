<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMenuUtama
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
        lblJudul = New Label()
        lblAdmin = New Label()
        btnMahasiswa = New Button()
        btnProdi = New Button()
        btnPendaftaran = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(248, 62)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(307, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "SISTEM INFORMASI MAHASISWA"
        ' 
        ' lblAdmin
        ' 
        lblAdmin.AutoSize = True
        lblAdmin.Location = New Point(324, 100)
        lblAdmin.Name = "lblAdmin"
        lblAdmin.Size = New Size(133, 28)
        lblAdmin.TabIndex = 1
        lblAdmin.Text = "Administrator"
        ' 
        ' btnMahasiswa
        ' 
        btnMahasiswa.Location = New Point(88, 209)
        btnMahasiswa.Name = "btnMahasiswa"
        btnMahasiswa.Size = New Size(141, 102)
        btnMahasiswa.TabIndex = 2
        btnMahasiswa.Text = "Data Mahasiswa"
        btnMahasiswa.UseVisualStyleBackColor = True
        ' 
        ' btnProdi
        ' 
        btnProdi.Location = New Point(281, 209)
        btnProdi.Name = "btnProdi"
        btnProdi.Size = New Size(135, 102)
        btnProdi.TabIndex = 3
        btnProdi.Text = "Program Studi"
        btnProdi.UseVisualStyleBackColor = True
        ' 
        ' btnPendaftaran
        ' 
        btnPendaftaran.Location = New Point(465, 209)
        btnPendaftaran.Name = "btnPendaftaran"
        btnPendaftaran.Size = New Size(142, 102)
        btnPendaftaran.TabIndex = 4
        btnPendaftaran.Text = "Pendaftaran"
        btnPendaftaran.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(667, 209)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(121, 102)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' FrmMenuUtama
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogout)
        Controls.Add(btnPendaftaran)
        Controls.Add(btnProdi)
        Controls.Add(btnMahasiswa)
        Controls.Add(lblAdmin)
        Controls.Add(lblJudul)
        Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "FrmMenuUtama"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmMenuUtama"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblAdmin As Label
    Friend WithEvents btnMahasiswa As Button
    Friend WithEvents btnProdi As Button
    Friend WithEvents btnPendaftaran As Button
    Friend WithEvents btnLogout As Button
End Class
