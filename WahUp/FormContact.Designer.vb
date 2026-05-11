<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormContact
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.ID_USER = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NAMA = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NOHP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PASSWORD = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnMulaiChat = New System.Windows.Forms.Button()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv
        '
        Me.dgv.AllowUserToAddRows = False
        Me.dgv.AllowUserToDeleteRows = False
        Me.dgv.AllowUserToResizeRows = False
        Me.dgv.BackgroundColor = System.Drawing.Color.White
        Me.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv.ColumnHeadersHeight = 45
        Me.dgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID_USER, Me.NAMA, Me.NOHP, Me.PASSWORD})
        Me.dgv.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv.Location = New System.Drawing.Point(0, 0)
        Me.dgv.Name = "dgv"
        Me.dgv.ReadOnly = True
        Me.dgv.RowHeadersVisible = False
        Me.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv.Size = New System.Drawing.Size(385, 545)
        Me.dgv.TabIndex = 0
        '
        'ID_USER
        '
        Me.ID_USER.DataPropertyName = "ID_USER"
        Me.ID_USER.HeaderText = "ID_USER"
        Me.ID_USER.Name = "ID_USER"
        Me.ID_USER.ReadOnly = True
        Me.ID_USER.Visible = False
        '
        'NAMA
        '
        Me.NAMA.DataPropertyName = "NAMA"
        Me.NAMA.HeaderText = "Nama Kontak"
        Me.NAMA.Name = "NAMA"
        Me.NAMA.ReadOnly = True
        Me.NAMA.Width = 200
        '
        'NOHP
        '
        Me.NOHP.DataPropertyName = "NOHP"
        Me.NOHP.HeaderText = "No. Handphone"
        Me.NOHP.Name = "NOHP"
        Me.NOHP.ReadOnly = True
        Me.NOHP.Width = 150
        '
        'PASSWORD
        '
        Me.PASSWORD.DataPropertyName = "PASSWORD"
        Me.PASSWORD.HeaderText = "PASSWORD"
        Me.PASSWORD.Name = "PASSWORD"
        Me.PASSWORD.ReadOnly = True
        Me.PASSWORD.Visible = False
        '
        'BtnMulaiChat
        '
        Me.BtnMulaiChat.BackColor = System.Drawing.Color.DodgerBlue
        Me.BtnMulaiChat.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BtnMulaiChat.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnMulaiChat.ForeColor = System.Drawing.Color.White
        Me.BtnMulaiChat.Location = New System.Drawing.Point(0, 545)
        Me.BtnMulaiChat.Name = "BtnMulaiChat"
        Me.BtnMulaiChat.Size = New System.Drawing.Size(385, 43)
        Me.BtnMulaiChat.TabIndex = 1
        Me.BtnMulaiChat.Text = "Mulai Chat"
        Me.BtnMulaiChat.UseVisualStyleBackColor = False
        '
        'FormContact
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(385, 588)
        Me.Controls.Add(Me.dgv)
        Me.Controls.Add(Me.BtnMulaiChat)
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "FormContact"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pilih Kontak"
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgv As DataGridView
    Friend WithEvents BtnMulaiChat As Button
    Friend WithEvents ID_USER As DataGridViewTextBoxColumn
    Friend WithEvents NAMA As DataGridViewTextBoxColumn
    Friend WithEvents NOHP As DataGridViewTextBoxColumn
    Friend WithEvents PASSWORD As DataGridViewTextBoxColumn
End Class
