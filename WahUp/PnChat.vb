
Public Class PnChat
    Private Filename_ As String = ""
    Public Property Filename As String
        Set(value As String)
            Filename_ = value

            Me.Filenames = {}
            If (Filename_.Trim() <> "") Then
                Me.Filenames = {Filename_} ' Filenames = {"D:\3.png"}
                Me.Chat = ""
            End If

            Me.RefreshPosition()
        End Set
        Get
            Return Filename_
        End Get
    End Property





    Private Filenames_ As String() = {}
    Public Property Filenames As String()
        Set(value As String())
            Filenames_ = value

            Dim count As Integer
            count = Filenames_.Length

            pn1.Visible = False
            pn2.Visible = False
            pn3.Visible = False
            pns.Visible = False
            pns.Size = New Size(0, 0)
            lblChat.Location = New Point(10, 10)
            pnMain.Size = New Size(0, 0)


            If (count > 0) Then
                pns.Visible = True
                pns.Size = New Size(320, 170)
                lblChat.Location = New Point(10, pns.Height + 10 + 5) ' ini arti nya lblChat ada di bawah pns.

                If (count = 1) Then
                    pn1.Visible = True
                    pb1.Image = Image.FromFile(Filenames_(0))
                ElseIf (count = 2) Then
                    pn1.Visible = True
                    pn2.Visible = True
                    pn2.Size = New Size(pns.Width / 2, 0)

                    pb1.Image = Image.FromFile(Filenames_(0))
                    pb2.Image = Image.FromFile(Filenames_(1))
                Else
                    pn2.Visible = True
                    pn3.Visible = True
                    pn2.Size = New Size(pns.Width / 2, 0)
                    pn3.Size = New Size(pns.Width / 2, 0)


                    pb2.Image = Image.FromFile(Filenames_(0))
                    pb31.Image = Image.FromFile(Filenames_(1))
                    pb32.Image = Image.FromFile(Filenames_(2))
                End If
            End If

        End Set
        Get
            Return Filenames_
        End Get
    End Property






    Private Chat_ As String = "..."
    Public Property Chat As String
        Set(value As String)
            Chat_ = value

            ' berikan efek perubahan pada lblChat...
            lblChat.Text = Chat_
            Me.RefreshPosition()
        End Set
        Get
            Return Chat_
        End Get
    End Property


    Private IsLeft_ As Boolean = True
    Public Property IsLeft As Boolean
        Set(value As Boolean)
            IsLeft_ = value

            ' berikan efek perubahan pada lblChat (BackColor,Location)
            Me.RefreshPosition()

        End Set
        Get
            Return IsLeft_
        End Get
    End Property

    Private Sub RefreshPosition()
        If (IsLeft = True) Then
            ' ini adalah mode (kiri)
            pnMain.BackColor = Color.FromArgb(255, 192, 192) 'pink
            pnMain.Location = New Point(10, 10)
        Else
            ' ini adalah mode (kanan)
            pnMain.BackColor = Color.FromArgb(192, 255, 192) 'hijau
            pnMain.Location = New Point(Me.Width - pnMain.Width - 10, 10)
        End If

        pnMain.BorderStyle = BorderStyle.FixedSingle
        If (Filename.Trim() <> "") Then
            ' jika alamat sticker (Filename) tidak kosong 
            pnMain.BorderStyle = BorderStyle.None
            pnMain.BackColor = Color.Transparent
        End If

        pnMain.Size = New Size(0, 0)
    End Sub

    Private Sub PnChat_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        Me.RefreshPosition()
    End Sub

    Private Sub lblChat_SizeChanged(sender As Object, e As EventArgs) Handles lblChat.SizeChanged
        Me.RefreshPosition()
    End Sub
End Class
