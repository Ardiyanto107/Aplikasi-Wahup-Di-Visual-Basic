Public Class FormRegister

    Private Rand As New Random()

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' 1. SIAPKAN VARIABLE YANG DI BUTUHKAN (ID_USER,NAMA,NOHP,PASSWORD)
        Dim id_user, nama, nohp, password, passwordulang As String

        id_user = Rand.Next(1, 99999).ToString("00000") ' 00007, 00917, 00024
        nama = txtNama.Text.Trim()
        nohp = txtNoHp.Text.Trim()
        password = txtPasssword.Text.Trim()
        passwordulang = txtPasswordUlang.Text.Trim()

        If (nama = "") Then
            txtNama.Focus()
            Return
        ElseIf (nohp = "") Then
            txtNoHp.Focus()
            Return
        ElseIf (password = "") Then
            txtPasssword.Focus()
            Return
        ElseIf (passwordulang = "") Then
            txtPasswordUlang.Focus()
            Return
        ElseIf (password <> passwordulang) Then
            MessageBox.Show("Password ulang tidak valid !")
            txtPasswordUlang.Text = ""
            txtPasswordUlang.Focus()
            Return
        ElseIf (pbProfile.Image Is Nothing) Then
            pbProfile_Click(Nothing, Nothing)
            Return
        End If

        ' 2. SIAPKAN SINTAX YANG DI BUTUHKAN (INSERT INTO)
        Dim text As String
        text = $"INSERT INTO TBL_USER (ID_USER,NAMA,NOHP,PASSWORD) " +
               $"VALUES ('{id_user}','{nama}','{nohp}','{password}')"

        ' 3. EKSEKUSI SINTAX.
        Dim sql As SQL
        sql = New SQL()
        sql.Execute(text)

        ' 4. SIMPAN GAMBAR PROFILE KE LOKASI BIN\DEBUG\
        pbProfile.Image.Save($"{id_user}.png")

        MessageBox.Show("Register berhasil !")
    End Sub

    Private Sub pbProfile_Click(sender As Object, e As EventArgs) Handles pbProfile.Click
        ' panggil Form untuk browse file, yaitu OpenFileDialog, ini sudah di sediakan oleh visual studio...

        Dim frm As OpenFileDialog
        frm = New OpenFileDialog()
        If (frm.ShowDialog() = DialogResult.OK) Then
            ' ini arti nya user sudah memilih salah satu gambar, lakukan proses berikut nya...

            pbProfile.Image = Image.FromFile(frm.FileName)
        End If
    End Sub
End Class