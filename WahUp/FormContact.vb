Public Class FormContact
    Private ID_User2_ As String = ""
    Public Property ID_User2 As String
        Set(value As String)
            ID_User2_ = value

        End Set
        Get
            Return ID_User2_
        End Get
    End Property
    Private Sub FormContact_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '2. SIAPKAN SINTAX
        Dim text As String
        text = $"SELECT *FROM TBL_USER ORDER BY NAMA"

        '3. EKSEKUSI SINTAX.
        Dim dt As DataTable
        Dim sql As SQL
        sql = New SQL()
        dt = sql.Execute(text)

        dgv.DataSource = dt
    End Sub

    Private Sub BtnMulaiChat_Click(sender As Object, e As EventArgs) Handles BtnMulaiChat.Click
        Dim id_user, nama As String

        id_user = dgv("ID_USER", dgv.CurrentCell.RowIndex).Value.ToString
        nama = dgv("NAMA", dgv.CurrentCell.RowIndex).Value.ToString
        Me.DialogResult = DialogResult.OK
        Me.ID_User2 = id_user
        Me.Close()

    End Sub
End Class