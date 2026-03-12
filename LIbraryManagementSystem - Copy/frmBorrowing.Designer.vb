<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBorrowing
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
        lblHeader = New Label()
        lblName = New Label()
        txtStudentName = New TextBox()
        GroupBox1 = New GroupBox()
        lblAuthor = New Label()
        txtAuthor = New TextBox()
        lblBookName = New Label()
        txtBookName = New TextBox()
        lblBookID = New Label()
        txtBookID = New TextBox()
        btnBorrow = New Button()
        btnReturn = New Button()
        lstSummary = New ListBox()
        lblStudentID = New Label()
        txtStudentID = New TextBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblHeader
        ' 
        lblHeader.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblHeader.Dock = DockStyle.Top
        lblHeader.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeader.Location = New Point(0, 0)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(1280, 77)
        lblHeader.TabIndex = 0
        lblHeader.Text = "📚Library  Management  System" & vbCrLf & "Borrowing Management"
        lblHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Segoe UI", 10F)
        lblName.ForeColor = Color.Black
        lblName.Location = New Point(30, 84)
        lblName.Margin = New Padding(2, 0, 2, 0)
        lblName.Name = "lblName"
        lblName.Size = New Size(137, 28)
        lblName.TabIndex = 1
        lblName.Text = "Student Name"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 10F)
        txtStudentName.Location = New Point(200, 84)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(453, 34)
        txtStudentName.TabIndex = 2
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblAuthor)
        GroupBox1.Controls.Add(txtAuthor)
        GroupBox1.Controls.Add(lblBookName)
        GroupBox1.Controls.Add(txtBookName)
        GroupBox1.Controls.Add(lblBookID)
        GroupBox1.Controls.Add(txtBookID)
        GroupBox1.Location = New Point(30, 147)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(690, 338)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "Book Details"
        ' 
        ' lblAuthor
        ' 
        lblAuthor.AutoSize = True
        lblAuthor.Font = New Font("Segoe UI", 10F)
        lblAuthor.ForeColor = Color.Black
        lblAuthor.Location = New Point(76, 222)
        lblAuthor.Name = "lblAuthor"
        lblAuthor.Size = New Size(73, 28)
        lblAuthor.TabIndex = 14
        lblAuthor.Text = "Author"
        ' 
        ' txtAuthor
        ' 
        txtAuthor.Font = New Font("Segoe UI", 10F)
        txtAuthor.Location = New Point(208, 222)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(453, 34)
        txtAuthor.TabIndex = 13
        ' 
        ' lblBookName
        ' 
        lblBookName.AutoSize = True
        lblBookName.Font = New Font("Segoe UI", 10F)
        lblBookName.ForeColor = Color.Black
        lblBookName.Location = New Point(35, 142)
        lblBookName.Name = "lblBookName"
        lblBookName.Size = New Size(114, 28)
        lblBookName.TabIndex = 12
        lblBookName.Text = "Book Name"
        ' 
        ' txtBookName
        ' 
        txtBookName.Font = New Font("Segoe UI", 10F)
        txtBookName.Location = New Point(208, 142)
        txtBookName.Name = "txtBookName"
        txtBookName.Size = New Size(453, 34)
        txtBookName.TabIndex = 11
        ' 
        ' lblBookID
        ' 
        lblBookID.AutoSize = True
        lblBookID.Font = New Font("Segoe UI", 10F)
        lblBookID.ForeColor = Color.Black
        lblBookID.Location = New Point(68, 56)
        lblBookID.Name = "lblBookID"
        lblBookID.Size = New Size(81, 28)
        lblBookID.TabIndex = 10
        lblBookID.Text = "Book ID"
        ' 
        ' txtBookID
        ' 
        txtBookID.Font = New Font("Segoe UI", 10F)
        txtBookID.Location = New Point(208, 53)
        txtBookID.Name = "txtBookID"
        txtBookID.Size = New Size(453, 34)
        txtBookID.TabIndex = 9
        ' 
        ' btnBorrow
        ' 
        btnBorrow.BackColor = Color.SteelBlue
        btnBorrow.FlatAppearance.BorderSize = 0
        btnBorrow.FlatStyle = FlatStyle.Flat
        btnBorrow.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnBorrow.Location = New Point(56, 512)
        btnBorrow.Name = "btnBorrow"
        btnBorrow.Size = New Size(171, 55)
        btnBorrow.TabIndex = 4
        btnBorrow.Text = "Borrow"
        btnBorrow.UseVisualStyleBackColor = False
        ' 
        ' btnReturn
        ' 
        btnReturn.BackColor = Color.SteelBlue
        btnReturn.FlatAppearance.BorderSize = 0
        btnReturn.FlatStyle = FlatStyle.Flat
        btnReturn.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnReturn.Location = New Point(318, 512)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(186, 55)
        btnReturn.TabIndex = 5
        btnReturn.Text = "Return"
        btnReturn.UseVisualStyleBackColor = False
        ' 
        ' lstSummary
        ' 
        lstSummary.BackColor = Color.White
        lstSummary.Font = New Font("Segoe UI", 10F)
        lstSummary.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lstSummary.FormattingEnabled = True
        lstSummary.Location = New Point(813, 155)
        lstSummary.Name = "lstSummary"
        lstSummary.Size = New Size(420, 396)
        lstSummary.TabIndex = 6
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 10F)
        lblStudentID.ForeColor = Color.Black
        lblStudentID.Location = New Point(673, 87)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(104, 28)
        lblStudentID.TabIndex = 7
        lblStudentID.Text = "Student ID"
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Segoe UI", 10F)
        txtStudentID.Location = New Point(796, 84)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(243, 34)
        txtStudentID.TabIndex = 8
        ' 
        ' frmBorrowing
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(1280, 583)
        Controls.Add(txtStudentID)
        Controls.Add(lblStudentID)
        Controls.Add(lstSummary)
        Controls.Add(btnReturn)
        Controls.Add(btnBorrow)
        Controls.Add(GroupBox1)
        Controls.Add(txtStudentName)
        Controls.Add(lblName)
        Controls.Add(lblHeader)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ForeColor = Color.White
        Name = "frmBorrowing"
        Text = "Borrowing Management"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblHeader As Label
    Friend WithEvents lblName As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblAuthor As Label
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents lblBookName As Label
    Friend WithEvents txtBookName As TextBox
    Friend WithEvents lblBookID As Label
    Friend WithEvents txtBookID As TextBox
    Friend WithEvents btnBorrow As Button
    Friend WithEvents btnReturn As Button
    Friend WithEvents lstSummary As ListBox
    Friend WithEvents lblStudentID As Label
    Friend WithEvents txtStudentID As TextBox
End Class
