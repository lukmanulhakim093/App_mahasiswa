Imports MySql.Data.MySqlClient

Public Class FrmPendaftaran

    Dim idPendaftaran As Integer = 0
    Sub TampilMahasiswa()

        BukaKoneksi()

        Dim da As New MySqlDataAdapter(
        "SELECT mahasiswa_id, nim, nama_mahasiswa
         FROM Mahasiswa", Conn)

        Dim dt As New DataTable

        da.Fill(dt)

        cmbMahasiswa.DataSource = dt
        cmbMahasiswa.DisplayMember = "nama_mahasiswa"
        cmbMahasiswa.ValueMember = "mahasiswa_id"

        Conn.Close()

    End Sub

    Sub TampilProgramStudi()

        BukaKoneksi()

        Dim da As New MySqlDataAdapter(
        "SELECT prodi_id, nama_prodi
         FROM Program_Studi", Conn)

        Dim dt As New DataTable

        da.Fill(dt)

        cmbProdi.DataSource = dt
        cmbProdi.DisplayMember = "nama_prodi"
        cmbProdi.ValueMember = "prodi_id"

        Conn.Close()

    End Sub

    Sub TampilPendaftaran()

        BukaKoneksi()

        Dim query As String =
    "SELECT
        d.pendaftaran_id,
        m.nim,
        m.nama_mahasiswa,
        p.nama_prodi,
        d.tanggal_daftar,
        d.tahun_akademik,
        d.status_pendaftaran
    FROM Pendaftaran d
    INNER JOIN Mahasiswa m
        ON d.mahasiswa_id = m.mahasiswa_id
    INNER JOIN Program_Studi p
        ON d.prodi_id = p.prodi_id"

        Dim da As New MySqlDataAdapter(query, Conn)

        Dim dt As New DataTable

        da.Fill(dt)

        dgvPendaftaran.DataSource = dt

        Conn.Close()

    End Sub
    Private Sub FrmPendaftaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilMahasiswa()

        TampilProgramStudi()

        cmbStatus.Items.Add("Menunggu")
        cmbStatus.Items.Add("Diterima")
        cmbStatus.Items.Add("Aktif")
        cmbStatus.Items.Add("Ditolak")

        TampilPendaftaran()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try

            BukaKoneksi()

            Dim query As String =
            "INSERT INTO Pendaftaran
        (mahasiswa_id, prodi_id,
         tanggal_daftar, tahun_akademik,
         status_pendaftaran)
        VALUES
        (@mahasiswa, @prodi,
         @tanggal, @tahun, @status)"

            Dim cmd As New MySqlCommand(query, Conn)

            cmd.Parameters.AddWithValue(
                "@mahasiswa", cmbMahasiswa.SelectedValue)

            cmd.Parameters.AddWithValue(
                "@prodi", cmbProdi.SelectedValue)

            cmd.Parameters.AddWithValue(
                "@tanggal", dtpDaftar.Value.Date)

            cmd.Parameters.AddWithValue(
                "@tahun", txtTahunAkademik.Text)

            cmd.Parameters.AddWithValue(
                "@status", cmbStatus.Text)

            cmd.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show(
                "Pendaftaran mahasiswa berhasil disimpan")

            TampilPendaftaran()

        Catch ex As Exception

            If Conn.State = ConnectionState.Open Then Conn.Close()

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            BukaKoneksi()

            Dim cmd As New MySqlCommand(
            "UPDATE Pendaftaran SET
        mahasiswa_id=@mahasiswa,
        prodi_id=@prodi,
        tanggal_daftar=@tanggal,
        tahun_akademik=@tahun,
        status_pendaftaran=@status
        WHERE pendaftaran_id=@id", Conn)

            cmd.Parameters.AddWithValue(
                "@mahasiswa", cmbMahasiswa.SelectedValue)

            cmd.Parameters.AddWithValue(
                "@prodi", cmbProdi.SelectedValue)

            cmd.Parameters.AddWithValue(
                "@tanggal", dtpDaftar.Value.Date)

            cmd.Parameters.AddWithValue(
                "@tahun", txtTahunAkademik.Text)

            cmd.Parameters.AddWithValue(
                "@status", cmbStatus.Text)

            cmd.Parameters.AddWithValue(
                "@id", idPendaftaran)

            cmd.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data pendaftaran berhasil diupdate")

            TampilPendaftaran()

        Catch ex As Exception

            If Conn.State = ConnectionState.Open Then Conn.Close()

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idPendaftaran = 0 Then
            MessageBox.Show("Pilih data pendaftaran terlebih dahulu")
            Return
        End If

        If MessageBox.Show(
            "Hapus data pendaftaran?",
            "Konfirmasi",
            MessageBoxButtons.YesNo
        ) = DialogResult.Yes Then

            Try

                BukaKoneksi()

                Dim cmd As New MySqlCommand(
                    "DELETE FROM Pendaftaran
                 WHERE pendaftaran_id=@id", Conn)

                cmd.Parameters.AddWithValue(
                    "@id", idPendaftaran)

                cmd.ExecuteNonQuery()

                Conn.Close()

                MessageBox.Show("Pendaftaran berhasil dihapus")

                TampilPendaftaran()

            Catch ex As Exception

                If Conn.State = ConnectionState.Open Then Conn.Close()

                MessageBox.Show(ex.Message)

            End Try

        End If
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        cmbMahasiswa.SelectedIndex = -1
        cmbProdi.SelectedIndex = -1

        dtpDaftar.Value = Date.Today

        txtTahunAkademik.Clear()

        cmbStatus.SelectedIndex = -1

        idPendaftaran = 0

        cmbMahasiswa.Focus()
    End Sub

    Private Sub dgvPendaftaran_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPendaftaran.CellClick

        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow =
                dgvPendaftaran.Rows(e.RowIndex)

            idPendaftaran = Convert.ToInt32(
                row.Cells("pendaftaran_id").Value
            )

            cmbMahasiswa.Text =
                row.Cells("nama_mahasiswa").Value.ToString()

            cmbProdi.Text =
                row.Cells("nama_prodi").Value.ToString()

            dtpDaftar.Value =
                Convert.ToDateTime(row.Cells("tanggal_daftar").Value)

            txtTahunAkademik.Text =
                row.Cells("tahun_akademik").Value.ToString()

            cmbStatus.Text =
                row.Cells("status_pendaftaran").Value.ToString()

        End If

    End Sub

End Class