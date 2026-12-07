<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplashScreen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblTitle = New Label()
        PictureBox1 = New PictureBox()
        lblClinicalManagement = New Label()
        lblWelcome = New Label()
        lblSlogan = New Label()
        ProgressBar1 = New ProgressBar()
        lblLoading = New Label()
        Timer1 = New Timer(components)
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(516, 94)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(165, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "CITY HOSPITAL"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Hospital_cartoon_picture
        PictureBox1.Location = New Point(-6, 42)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(357, 409)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' lblClinicalManagement
        ' 
        lblClinicalManagement.AutoSize = True
        lblClinicalManagement.Font = New Font("Book Antiqua", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblClinicalManagement.ForeColor = Color.White
        lblClinicalManagement.Location = New Point(493, 124)
        lblClinicalManagement.Name = "lblClinicalManagement"
        lblClinicalManagement.Size = New Size(188, 23)
        lblClinicalManagement.TabIndex = 2
        lblClinicalManagement.Text = "Management System"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = SystemColors.ActiveCaptionText
        lblWelcome.Location = New Point(493, 208)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(173, 21)
        lblWelcome.TabIndex = 3
        lblWelcome.Text = "Welcome to our system"
        ' 
        ' lblSlogan
        ' 
        lblSlogan.AutoSize = True
        lblSlogan.Location = New Point(531, 147)
        lblSlogan.Name = "lblSlogan"
        lblSlogan.Size = New Size(108, 15)
        lblSlogan.TabIndex = 4
        lblSlogan.Text = ".Quality Healthcare"
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(364, 341)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(424, 22)
        ProgressBar1.Step = 5
        ProgressBar1.Style = ProgressBarStyle.Continuous
        ProgressBar1.TabIndex = 5
        ' 
        ' lblLoading
        ' 
        lblLoading.AutoSize = True
        lblLoading.Location = New Point(516, 301)
        lblLoading.Name = "lblLoading"
        lblLoading.Size = New Size(123, 15)
        lblLoading.TabIndex = 6
        lblLoading.Text = "Loading please wait...."
        ' 
        ' frmSplashScreen
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DeepSkyBlue
        ClientSize = New Size(800, 450)
        Controls.Add(lblLoading)
        Controls.Add(ProgressBar1)
        Controls.Add(lblSlogan)
        Controls.Add(lblWelcome)
        Controls.Add(lblClinicalManagement)
        Controls.Add(PictureBox1)
        Controls.Add(lblTitle)
        Name = "frmSplashScreen"
        Text = "SplashScreen"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblClinicalManagement As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblSlogan As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblLoading As Label
    Friend WithEvents Timer1 As Timer

End Class
