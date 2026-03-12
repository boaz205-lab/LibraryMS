<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Panel1 = New Panel()
        Label1 = New Label()
        btnTabLogin = New Button()
        btnTabRegister = New Button()
        pnlTabLine = New Panel()
        pnlLogin = New Panel()
        lblLoginStatus = New Label()
        btnLogin = New Button()
        txtLoginID = New TextBox()
        lblLoginPass = New Label()
        txtLoginName = New TextBox()
        lblLoginName = New Label()
        pnlRegister = New Panel()
        btnRegister = New Button()
        txtRegEmail = New TextBox()
        Label2 = New Label()
        txtRegID = New TextBox()
        lblStudentID = New Label()
        txtRegFname = New TextBox()
        lblName = New Label()
        btnExit = New Button()
        Panel1.SuspendLayout()
        pnlLogin.SuspendLayout()
        pnlRegister.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(605, 100)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Transparent
        Label1.Location = New Point(131, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(312, 56)
        Label1.TabIndex = 0
        Label1.Text = "📚Library Management System" & vbCrLf & "Login or Create Account"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnTabLogin
        ' 
        btnTabLogin.BackColor = Color.SteelBlue
        btnTabLogin.FlatAppearance.BorderSize = 0
        btnTabLogin.FlatStyle = FlatStyle.Flat
        btnTabLogin.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabLogin.ForeColor = Color.White
        btnTabLogin.Location = New Point(40, 115)
        btnTabLogin.Name = "btnTabLogin"
        btnTabLogin.Size = New Size(180, 36)
        btnTabLogin.TabIndex = 1
        btnTabLogin.Text = "Login"
        btnTabLogin.UseVisualStyleBackColor = False
        ' 
        ' btnTabRegister
        ' 
        btnTabRegister.BackColor = Color.FromArgb(CByte(208), CByte(220), CByte(232))
        btnTabRegister.FlatAppearance.BorderSize = 0
        btnTabRegister.FlatStyle = FlatStyle.Flat
        btnTabRegister.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabRegister.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnTabRegister.Location = New Point(370, 112)
        btnTabRegister.Name = "btnTabRegister"
        btnTabRegister.Size = New Size(180, 36)
        btnTabRegister.TabIndex = 1
        btnTabRegister.Text = "Add User"
        btnTabRegister.UseVisualStyleBackColor = False
        ' 
        ' pnlTabLine
        ' 
        pnlTabLine.BackColor = Color.SteelBlue
        pnlTabLine.Location = New Point(40, 151)
        pnlTabLine.Name = "pnlTabLine"
        pnlTabLine.Size = New Size(180, 3)
        pnlTabLine.TabIndex = 2
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.Transparent
        pnlLogin.Controls.Add(lblLoginStatus)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(txtLoginID)
        pnlLogin.Controls.Add(lblLoginPass)
        pnlLogin.Controls.Add(txtLoginName)
        pnlLogin.Controls.Add(lblLoginName)
        pnlLogin.Location = New Point(91, 160)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(410, 410)
        pnlLogin.TabIndex = 3
        ' 
        ' lblLoginStatus
        ' 
        lblLoginStatus.ForeColor = Color.Red
        lblLoginStatus.Location = New Point(0, 288)
        lblLoginStatus.Name = "lblLoginStatus"
        lblLoginStatus.Size = New Size(400, 22)
        lblLoginStatus.TabIndex = 5
        lblLoginStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(0, 245)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(400, 40)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' txtLoginID
        ' 
        txtLoginID.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoginID.Location = New Point(0, 160)
        txtLoginID.Name = "txtLoginID"
        txtLoginID.Size = New Size(400, 34)
        txtLoginID.TabIndex = 3
        ' 
        ' lblLoginPass
        ' 
        lblLoginPass.AutoSize = True
        lblLoginPass.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoginPass.Location = New Point(3, 118)
        lblLoginPass.Name = "lblLoginPass"
        lblLoginPass.Size = New Size(103, 25)
        lblLoginPass.TabIndex = 2
        lblLoginPass.Text = "Student ID"
        ' 
        ' txtLoginName
        ' 
        txtLoginName.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoginName.Location = New Point(0, 67)
        txtLoginName.Name = "txtLoginName"
        txtLoginName.Size = New Size(400, 34)
        txtLoginName.TabIndex = 1
        ' 
        ' lblLoginName
        ' 
        lblLoginName.AutoSize = True
        lblLoginName.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoginName.Location = New Point(3, 22)
        lblLoginName.Name = "lblLoginName"
        lblLoginName.Size = New Size(134, 25)
        lblLoginName.TabIndex = 0
        lblLoginName.Text = "Student Name"
        ' 
        ' pnlRegister
        ' 
        pnlRegister.BackColor = Color.Transparent
        pnlRegister.Controls.Add(btnRegister)
        pnlRegister.Controls.Add(txtRegEmail)
        pnlRegister.Controls.Add(Label2)
        pnlRegister.Controls.Add(txtRegID)
        pnlRegister.Controls.Add(lblStudentID)
        pnlRegister.Controls.Add(txtRegFname)
        pnlRegister.Controls.Add(lblName)
        pnlRegister.Location = New Point(88, 160)
        pnlRegister.Name = "pnlRegister"
        pnlRegister.Size = New Size(410, 413)
        pnlRegister.TabIndex = 6
        pnlRegister.Visible = False
        ' 
        ' btnRegister
        ' 
        btnRegister.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnRegister.FlatAppearance.BorderSize = 0
        btnRegister.FlatStyle = FlatStyle.Flat
        btnRegister.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRegister.ForeColor = Color.White
        btnRegister.Location = New Point(3, 349)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(400, 40)
        btnRegister.TabIndex = 13
        btnRegister.Text = "Register"
        btnRegister.UseVisualStyleBackColor = False
        ' 
        ' txtRegEmail
        ' 
        txtRegEmail.Location = New Point(0, 257)
        txtRegEmail.Name = "txtRegEmail"
        txtRegEmail.Size = New Size(400, 31)
        txtRegEmail.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(3, 218)
        Label2.Name = "Label2"
        Label2.Size = New Size(124, 25)
        Label2.TabIndex = 4
        Label2.Text = "Email Address"
        ' 
        ' txtRegID
        ' 
        txtRegID.Location = New Point(0, 161)
        txtRegID.Name = "txtRegID"
        txtRegID.Size = New Size(400, 31)
        txtRegID.TabIndex = 3
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Location = New Point(3, 121)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(96, 25)
        lblStudentID.TabIndex = 2
        lblStudentID.Text = "Student ID"
        ' 
        ' txtRegFname
        ' 
        txtRegFname.Location = New Point(0, 71)
        txtRegFname.Name = "txtRegFname"
        txtRegFname.Size = New Size(400, 31)
        txtRegFname.TabIndex = 1
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(1, 31)
        lblName.Name = "lblName"
        lblName.Size = New Size(91, 25)
        lblName.TabIndex = 0
        lblName.Text = "Full Name"
        ' 
        ' btnExit
        ' 
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.ForeColor = Color.OrangeRed
        btnExit.Location = New Point(235, 658)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(105, 34)
        btnExit.TabIndex = 7
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(605, 741)
        Controls.Add(btnExit)
        Controls.Add(pnlRegister)
        Controls.Add(pnlLogin)
        Controls.Add(pnlTabLine)
        Controls.Add(btnTabRegister)
        Controls.Add(btnTabLogin)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LibraryManagementSystem-Login"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        pnlRegister.ResumeLayout(False)
        pnlRegister.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTabLogin As Button
    Friend WithEvents btnTabRegister As Button
    Friend WithEvents pnlTabLine As Panel
    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblLoginPass As Label
    Friend WithEvents txtLoginName As TextBox
    Friend WithEvents lblLoginName As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtLoginID As TextBox
    Friend WithEvents lblLoginStatus As Label
    Friend WithEvents pnlRegister As Panel
    Friend WithEvents txtRegFname As TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents txtRegEmail As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtRegID As TextBox
    Friend WithEvents lblStudentID As Label
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnExit As Button
End Class
