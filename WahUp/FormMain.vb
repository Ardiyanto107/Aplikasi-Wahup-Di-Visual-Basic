Imports System.IO

Public Class FormMain
    Private ID_User1_ As String = ""
    Public Property ID_User1 As String
        Set(value As String)
            ID_User1_ = value

            pbProfile1.Image = Image.FromFile($"{ID_User1_}.png")
        End Set
        Get
            Return ID_User1_
        End Get
    End Property
    Private ID_User2_ As String = ""
    Public Property ID_User2 As String
        Set(value As String)
            ID_User2_ = value

            pbProfile2.Image = Image.FromFile($"{ID_User2_}.png")


            ''lblnama2=
            ''siapkan sintak 
            Dim teks As String
            teks = $"select * from TBL_USER where ID_USER = {ID_User2}"

            Dim dt As DataTable
            Dim sql As SQL
            sql = New SQL()
            dt = sql.Execute(teks)

            If (dt.Rows.Count > 0) Then
                lblnama2.Text = dt.Rows(0)("NAMA").ToString()
            End If

        End Set
        Get
            Return ID_User2_
        End Get
    End Property


    Private Sub btnSend1_Click(sender As Object, e As EventArgs) Handles btnSend1.Click
        Me.Send(True)
    End Sub

    Private Sub btnSend2_Click(sender As Object, e As EventArgs) Handles btnSend2.Click
        Me.Send(False)
    End Sub


    Private Sub Send(isleft As Boolean)
        ' generate PnChat baru, set property Chat (txtChat.Text), Dock (Top), IsLeft (true), setelah itu tancapkan ke pnChats


        Dim pn As PnChat                    '1. Deklarasi variable
        pn = New PnChat()                   '2. Inisialisasi awal
        pn.Chat = txtChat.Text              '3. Set

        If (Filename.Trim() <> "") Then
            pn.Filename = Filename
        Else
            pn.Filenames = Filenames        '3. Set
        End If


        pn.IsLeft = isleft                  '3. Set
        pn.Dock = DockStyle.Top             '3. Set
        pnChats.Controls.Add(pn)            '4. Tancapkan ke panel yang di inginkan.
        pn.BringToFront()                   '5. Lakukan bringtofront jika ingin urutan nya benar..
        pn.Focus()

        txtChat.Text = ""
        txtChat.Focus()

        Me.Clear()
    End Sub


    Private Filenames As String() = {}
    Private Filename As String = ""


    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Me.ClearAll()
        ' lakukan pemanggilan ke OpenFileDialog..

        Dim frm As OpenFileDialog
        frm = New OpenFileDialog()
        frm.Multiselect = True
        If (frm.ShowDialog() = DialogResult.OK) Then
            ' lakukan proses berikut nya....

            Filenames = frm.FileNames
            pnFooter1.Visible = True

            Dim i As Integer
            For i = 0 To frm.FileNames.Length - 1
                Dim filename As String
                filename = frm.FileNames(i)

                ' lakukan generate PictureBox baru dan tancap ke pnImages...
                Dim pb As PictureBox
                pb = New PictureBox()
                pb.Dock = DockStyle.Left
                pb.Size = New Size(50, 50)
                pb.BorderStyle = BorderStyle.FixedSingle
                pb.SizeMode = PictureBoxSizeMode.Zoom
                pb.Image = Image.FromFile(filename)
                pnImages.Controls.Add(pb)
                pb.BringToFront() ' ini biar urutan benar..
            Next
        End If
    End Sub

    Private Sub btnClear1_Click(sender As Object, e As EventArgs) Handles btnClear1.Click
        Me.Clear()
    End Sub

    Private Sub Clear()
        Filenames = {}
        Filename = ""
        pnImages.Controls.Clear()
        Me.ClearAll()
    End Sub

    Private Sub ClearAll()
        pnFooter1.Visible = False
        pnFooter3.Visible = False
        pnFooter4.Visible = False

    End Sub

    Private Sub btnSticker_Click(sender As Object, e As EventArgs) Handles btnSticker.Click
        Me.ClearAll()
        pnFooter3.Visible = True
    End Sub

    Private Sub btnClear3_Click(sender As Object, e As EventArgs) Handles btnClear3.Click
        pnFooter3.Visible = False
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' baca filename yang ada di folder Stickers, dan lakukan pengulangan untuk menggenerate picturebox dan di tancap ke pnStickers..

        Dim filenames = Directory.GetFiles(".\Stickers\")

        Dim i As Integer
        For i = 0 To filenames.Length - 1
            Dim filename = filenames(i)

            ' lakukan generate PictureBox baru dan tancap ke pnImages...
            Dim pb As PictureBox
            pb = New PictureBox()
            pb.Name = filename
            pb.Dock = DockStyle.Left
            pb.Size = New Size(50, 50)
            pb.BorderStyle = BorderStyle.FixedSingle
            pb.SizeMode = PictureBoxSizeMode.Zoom
            pb.Image = Image.FromFile(filename)
            pnStickers.Controls.Add(pb)
            pb.BringToFront() ' ini biar urutan benar..

            AddHandler pb.Click, AddressOf Sticker_Click
        Next


        filenames = Directory.GetFiles(".\Gifs\")
        For i = 0 To filenames.Length - 1
            Dim filename = filenames(i)

            ' lakukan generate PictureBox baru dan tancap ke pnImages...
            Dim pb As PictureBox
            pb = New PictureBox()
            pb.Name = filename
            pb.Dock = DockStyle.Left
            pb.Size = New Size(50, 50)
            pb.BorderStyle = BorderStyle.FixedSingle
            pb.SizeMode = PictureBoxSizeMode.Zoom
            pb.Image = Image.FromFile(filename)
            pnGifs.Controls.Add(pb)
            pb.BringToFront() ' ini biar urutan benar..

            AddHandler pb.Click, AddressOf Gif_Click
        Next


    End Sub


    Private Sub Sticker_Click(sender As Object, e As EventArgs)
        Dim pb As PictureBox
        pb = DirectCast(sender, PictureBox)

        Me.Filename = pb.Name
        Me.Send(True)
    End Sub

    Private Sub Gif_Click(sender As Object, e As EventArgs)
        Dim pb As PictureBox
        pb = DirectCast(sender, PictureBox)

        Me.Filename = pb.Name
        Me.Send(True)
    End Sub

    Private Sub btnClear4_Click(sender As Object, e As EventArgs) Handles btnClear4.Click
        pnFooter4.Visible = False
    End Sub

    Private Sub btnGif_Click(sender As Object, e As EventArgs) Handles btnGif.Click
        Me.ClearAll()
        pnFooter4.Visible = True
    End Sub

    Private Sub pbAdd_Click(sender As Object, e As EventArgs) Handles pbAdd.Click
        Dim frm As FormContact
        frm = New FormContact()
        If (frm.ShowDialog() = DialogResult.OK) Then
            MessageBox.Show("kontak terpilih!")
            Me.ID_User2 = frm.ID_User2
            MessageBox.Show(ID_User2)



        End If
    End Sub


End Class
