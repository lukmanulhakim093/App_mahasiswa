Public Class FrmMenuUtama
    Private Sub btnMahasiswa_Click(sender As Object, e As EventArgs) Handles btnMahasiswa.Click
        FrmMahasiswa.ShowDialog()
    End Sub

    Private Sub btnProdi_Click(sender As Object, e As EventArgs) Handles btnProdi.Click
        FrmProgramStudi.ShowDialog()
    End Sub

    Private Sub btnPendaftaran_Click(sender As Object, e As EventArgs) Handles btnPendaftaran.Click
        FrmPendaftaran.ShowDialog()
    End Sub



    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Menambagkan fitur logout dengan membuat form dialog
        Dim konfirmasi As DialogResult = MessageBox.Show(
        "Apakah Anda yakin ingin logout?",
        "Konfirmasi Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then

            ' Kembali ke form login
            FrmLogin.Show()

            ' Menutup form menu utama
            Me.Close()

        End If
    End Sub
End Class