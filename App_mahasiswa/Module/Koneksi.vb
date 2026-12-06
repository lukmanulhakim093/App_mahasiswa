Imports MySql.Data.MySqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Text
Module Koneksi

    ' Variabel koneksi database
    Public Conn As MySqlConnection

    ' Membuka koneksi database
    Public Sub BukaKoneksi()

        Try
            ' Membaca connection string dari App.config
            Dim connectionString As String =
                ConfigurationManager.ConnectionStrings("KoneksiMySQL").ConnectionString

            ' Membuat objek koneksi
            If Conn Is Nothing Then
                Conn = New MySqlConnection(connectionString)
            End If

            ' Membuka koneksi jika belum terbuka
            If Conn.State = ConnectionState.Closed Then
                Conn.Open()
            End If

        Catch ex As Exception

            MessageBox.Show(
                "Koneksi database gagal: " & ex.Message,
                "Kesalahan Koneksi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    Public Function VerifyPassword(password As String, passwordHash As String) As Boolean

        Using sha256 As SHA256 = SHA256.Create()

            Dim passwordBytes As Byte() =
            Encoding.UTF8.GetBytes(password)

            Dim hashBytes As Byte() =
            sha256.ComputeHash(passwordBytes)

            Dim hashString As String =
            BitConverter.ToString(hashBytes).
            Replace("-", "").
            ToLowerInvariant()

            Return hashString = passwordHash.ToLowerInvariant()

        End Using

    End Function

    ' Menutup koneksi database
    Public Sub TutupKoneksi()

        If Conn IsNot Nothing AndAlso
           Conn.State <> ConnectionState.Closed Then

            Conn.Close()

        End If

    End Sub

End Module