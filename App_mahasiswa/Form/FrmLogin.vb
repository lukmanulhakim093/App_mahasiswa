
Imports MySql.Data.MySqlClient
Public Class FrmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try

            BukaKoneksi()

            Dim cmd As New MySqlCommand(
                "SELECT admin_id, username,
                 password_hash, nama_admin
                 FROM Admin
                 WHERE username=@user", Conn)

            cmd.Parameters.AddWithValue(
                "@user", TxtUsername.Text)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                Dim hash As String =
                    reader("password_hash").ToString()

                Dim nama As String =
                    reader("nama_admin").ToString()

                Dim valid As Boolean =
                    VerifyPassword(TxtPassword.Text, hash)

                reader.Close()
                Conn.Close()

                If valid Then

                    MessageBox.Show(
                        "Login berhasil. Selamat datang " & nama)

                    Me.Hide()

                    FrmMenuUtama.ShowDialog()

                    Me.Show()

                Else

                    MessageBox.Show(
                        "Password yang Anda masukkan salah")

                End If

            Else

                reader.Close()
                Conn.Close()

                MessageBox.Show(
                    "Username tidak ditemukan")

            End If

        Catch ex As Exception

            If Conn.State = ConnectionState.Open Then Conn.Close()

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Application.Exit()
    End Sub
End Class