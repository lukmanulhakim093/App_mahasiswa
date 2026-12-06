Imports MySql.Data.MySqlClient

Public Class FrmProgramStudi
    Dim idProdi As Integer = 0
    Sub TampilProdi()

        BukaKoneksi()

        Dim da As New MySqlDataAdapter(
        "SELECT * FROM Program_Studi", Conn)

        Dim dt As New DataTable

        da.Fill(dt)

        dgvProdi.DataSource = dt

        Conn.Close()

    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub FrmProgramStudi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbJenjang.Items.Add("D3")
        cmbJenjang.Items.Add("S1")
        cmbJenjang.Items.Add("S2")

        cmbAkreditasi.Items.Add("Unggul")
        cmbAkreditasi.Items.Add("Baik Sekali")
        cmbAkreditasi.Items.Add("Baik")

        TampilProdi()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try

            BukaKoneksi()

            Dim cmd As New MySqlCommand(
            "INSERT INTO Program_Studi
        (kode_prodi, nama_prodi, jenjang, akreditasi)
        VALUES (@kode, @nama, @jenjang, @akreditasi)", Conn)

            cmd.Parameters.AddWithValue("@kode", txtKodeProdi.Text)
            cmd.Parameters.AddWithValue("@nama", txtNamaProdi.Text)
            cmd.Parameters.AddWithValue("@jenjang", cmbJenjang.Text)
            cmd.Parameters.AddWithValue("@akreditasi", cmbAkreditasi.Text)

            cmd.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Program studi berhasil ditambahkan")

            TampilProdi()

        Catch ex As Exception

            If Conn.State = ConnectionState.Open Then Conn.Close()

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        txtKodeProdi.Clear()
        txtNamaProdi.Clear()

        cmbJenjang.SelectedIndex = -1
        cmbAkreditasi.SelectedIndex = -1

        idProdi = 0

        txtKodeProdi.Focus()
    End Sub



    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idProdi = 0 Then

            MessageBox.Show(
        "Pilih program studi yang ingin dihapus terlebih dahulu.",
        "Peringatan",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning
    )

            Return

        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
    "Apakah Anda yakin ingin menghapus program studi ini?",
    "Konfirmasi Hapus",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
)

        If konfirmasi = DialogResult.Yes Then

            Try

                BukaKoneksi()

                If Conn Is Nothing OrElse Conn.State <> ConnectionState.Open Then
                    Return
                End If

                Dim query As String =
            "DELETE FROM Program_Studi WHERE prodi_id = @id"

                Using cmd As New MySqlCommand(query, Conn)

                    cmd.Parameters.AddWithValue("@id", idProdi)

                    cmd.ExecuteNonQuery()

                End Using

                MessageBox.Show(
            "Program studi berhasil dihapus.",
            "Informasi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

                TutupKoneksi()

                idProdi = 0

                TampilProdi()

                btnBersih.PerformClick()

            Catch ex As Exception

                MessageBox.Show(
            "Data gagal dihapus: " & ex.Message,
            "Kesalahan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

            Finally

                TutupKoneksi()

            End Try

        End If
    End Sub

    Private Sub dgvProgramStudi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProdi.CellClick

        If e.RowIndex >= 0 Then

            idProdi = Convert.ToInt32(
                dgvProdi.Rows(e.RowIndex).Cells("prodi_id").Value
            )

            txtKodeProdi.Text =
                dgvProdi.Rows(e.RowIndex).Cells("kode_prodi").Value.ToString()

            txtNamaProdi.Text =
                dgvProdi.Rows(e.RowIndex).Cells("nama_prodi").Value.ToString()

            cmbJenjang.Text =
                dgvProdi.Rows(e.RowIndex).Cells("jenjang").Value.ToString()

            cmbAkreditasi.Text =
                dgvProdi.Rows(e.RowIndex).Cells("akreditasi").Value.ToString()

        End If

    End Sub

End Class