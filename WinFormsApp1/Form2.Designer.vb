<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmlogin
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
        lblTitle = New Label()
        lblManagement = New Label()
        PictureBox1 = New PictureBox()
        lblUsername = New Label()
        lblPassword = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        lblSlogan = New Label()
        btnExit = New Button()
        btnClear = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.Blue
        lblTitle.Location = New Point(251, 108)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(251, 45)
        lblTitle.TabIndex = 0
        lblTitle.Text = "CITY HOSPITAL"
        ' 
        ' lblManagement
        ' 
        lblManagement.AutoSize = True
        lblManagement.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblManagement.ForeColor = Color.Blue
        lblManagement.Location = New Point(177, 153)
        lblManagement.Name = "lblManagement"
        lblManagement.Size = New Size(403, 37)
        lblManagement.TabIndex = 1
        lblManagement.Text = "Hospital Management System"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.download__28_
        PictureBox1.Location = New Point(301, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(125, 86)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUsername.Location = New Point(173, 255)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(101, 25)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.Location = New Point(177, 303)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(97, 25)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(342, 260)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(360, 23)
        TextBox1.TabIndex = 5
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(342, 303)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(360, 23)
        TextBox2.TabIndex = 6
        ' 
        ' lblSlogan
        ' 
        lblSlogan.AutoSize = True
        lblSlogan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSlogan.ForeColor = Color.Black
        lblSlogan.Location = New Point(301, 199)
        lblSlogan.Name = "lblSlogan"
        lblSlogan.Size = New Size(110, 15)
        lblSlogan.TabIndex = 7
        lblSlogan.Text = "Quality Healthcare"
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(342, 368)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(113, 30)
        btnExit.TabIndex = 8
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.Location = New Point(205, 368)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(88, 32)
        btnClear.TabIndex = 9
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' frmlogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnClear)
        Controls.Add(btnExit)
        Controls.Add(lblSlogan)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Controls.Add(PictureBox1)
        Controls.Add(lblManagement)
        Controls.Add(lblTitle)
        Name = "frmlogin"
        Text = "Loginform.vb"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblManagement As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents lblSlogan As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClear As Button
End Class
