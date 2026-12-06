Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class FrmMahasiswa

    Sub TampilData()

        BukaKoneksi()

        Dim da As New MySqlDataAdapter(
            "SELECT * FROM Mahasiswa", Conn)

        Dim dt As New DataTable

        da.Fill(dt)

        dgvMahasiswa.DataSource = dt

        Conn.Close()

    End Sub

    Private Sub FrmMahasiswa_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        cmbJK.Items.Add("Laki-laki")
        cmbJK.Items.Add("Perempuan")

        TampilData()

    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try
            BukaKoneksi()

            Dim cmd As New MySqlCommand(
            "INSERT INTO Mahasiswa
        (nim, nama_mahasiswa, jenis_kelamin,
         tempat_lahir, tanggal_lahir,
         alamat, no_hp, email)
        VALUES
        (@nim, @nama, @jk, @tempat,
         @tanggal, @alamat, @hp, @email)", Conn)

            cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@jk", cmbJK.Text)
            cmd.Parameters.AddWithValue("@tempat", txtTempatLahir.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtpTanggalLahir.Value.Date)
            cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            cmd.Parameters.AddWithValue("@hp", txtNoHP.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)

            cmd.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data mahasiswa berhasil ditambahkan")

            TampilData()

        Catch ex As Exception

            If Conn IsNot Nothing AndAlso
               Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Dim idMahasiswa As Integer
    Private Sub dgvMahasiswa_CellClick(
    sender As Object,
    e As DataGridViewCellEventArgs
) Handles dgvMahasiswa.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = dgvMahasiswa.Rows(e.RowIndex)

        idMahasiswa = CInt(row.Cells("mahasiswa_id").Value)

        txtNIM.Text = row.Cells("nim").Value.ToString()
        txtNama.Text = row.Cells("nama_mahasiswa").Value.ToString()
        cmbJK.Text = row.Cells("jenis_kelamin").Value.ToString()

        txtTempatLahir.Text = row.Cells("tempat_lahir").Value.ToString()

        If Not IsDBNull(row.Cells("tanggal_lahir").Value) Then
            dtpTanggalLahir.Value =
            CDate(row.Cells("tanggal_lahir").Value)
        End If

        txtAlamat.Text = row.Cells("alamat").Value.ToString()
        txtNoHP.Text = row.Cells("no_hp").Value.ToString()
        txtEmail.Text = row.Cells("email").Value.ToString()

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            BukaKoneksi()

            Dim cmd As New MySqlCommand(
            "UPDATE Mahasiswa SET
        nim=@nim,
        nama_mahasiswa=@nama,
        jenis_kelamin=@jk,
        tempat_lahir=@tempat,
        tanggal_lahir=@tanggal,
        alamat=@alamat,
        no_hp=@hp,
        email=@email
        WHERE mahasiswa_id=@id", Conn)

            cmd.Parameters.AddWithValue("@id", idMahasiswa)
            cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
            cmd.Parameters.AddWithValue("@nama", txtNama.Text)
            cmd.Parameters.AddWithValue("@jk", cmbJK.Text)
            cmd.Parameters.AddWithValue("@tempat", txtTempatLahir.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtpTanggalLahir.Value.Date)
            cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            cmd.Parameters.AddWithValue("@hp", txtNoHP.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)

            cmd.ExecuteNonQuery()

            Conn.Close()

            MessageBox.Show("Data berhasil diupdate")

            TampilData()

        Catch ex As Exception

            If Conn.State = ConnectionState.Open Then Conn.Close()

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idMahasiswa = 0 Then
            MessageBox.Show("Pilih data mahasiswa terlebih dahulu")
            Return
        End If

        If MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data?",
            "Konfirmasi",
            MessageBoxButtons.YesNo
        ) = DialogResult.Yes Then

            Try

                BukaKoneksi()

                Dim cmd As New MySqlCommand(
                    "DELETE FROM Mahasiswa
                 WHERE mahasiswa_id=@id", Conn)

                cmd.Parameters.AddWithValue("@id", idMahasiswa)

                cmd.ExecuteNonQuery()

                Conn.Close()

                MessageBox.Show("Data berhasil dihapus")

                TampilData()

            Catch ex As Exception

                If Conn.State = ConnectionState.Open Then Conn.Close()

                MessageBox.Show(
                    "Data tidak dapat dihapus. Periksa apakah mahasiswa sudah memiliki data pendaftaran.")

            End Try

        End If
    End Sub

    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        txtNIM.Clear()
        txtNama.Clear()

        cmbJK.SelectedIndex = -1

        txtTempatLahir.Clear()

        dtpTanggalLahir.Value = Date.Today

        txtAlamat.Clear()
        txtNoHP.Clear()
        txtEmail.Clear()

        idMahasiswa = 0

        txtNIM.Focus()
    End Sub
End Class