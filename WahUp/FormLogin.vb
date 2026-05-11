Public Class FormLogin
    Private Sub lblRegister_Click(sender As Object, e As EventArgs) Handles lblRegister.Click
        ' panggil FormRegister

        Dim frm As FormRegister
        frm = New FormRegister()
        frm.ShowDialog()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        '1. SIAPKAN VARIABLE YANG DI BUTUHKAN (NOHP,PASSWORD)
        Dim nohp, password As String
        nohp = txtNoHp.Text.Trim()
        password = txtPasssword.Text.Trim()

        '2. SIAPKAN SINTAX YANG DI BUTUHKAN (SELECT)
        Dim text As String
        text = $"SELECT *FROM TBL_USER WHERE NOHP = '{nohp}' AND PASSWORD = '{password}'"

        '3. EKSEKUSI SINTAX.
        Dim dt As DataTable
        Dim sql As SQL
        sql = New SQL()
        dt = sql.Execute(text)

        If (dt.Rows.Count = 0) Then
            MessageBox.Show("Login gagal !")
        Else
            Dim id_user, nama As String
            id_user = dt.Rows(0)("ID_USER").ToString()
            nama = dt.Rows(0)("NAMA").ToString()


            Dim frm As FormMain
            frm = New FormMain()
            frm.ID_User1 = id_user
            frm.ShowDialog()
        End If
    End Sub
End Class