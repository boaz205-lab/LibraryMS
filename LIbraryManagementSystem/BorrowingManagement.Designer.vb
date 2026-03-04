<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BorrowingManagement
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
        Panel1 = New Panel()
        lblHeader = New Label()
        GroupBox1 = New GroupBox()
        dtpReturnDate = New DateTimePicker()
        dtpBorrowDate = New DateTimePicker()
        txtStatus = New TextBox()
        txtBookTitle = New TextBox()
        txtBookId = New TextBox()
        txtStudentName = New TextBox()
        lblStatus = New Label()
        lblReturnDate = New Label()
        lblBorrowDate = New Label()
        lblBookTitle = New Label()
        lblBookId = New Label()
        lblStudentname = New Label()
        btnBorrow = New Button()
        btnReturn = New Button()
        btnClr = New Button()
        Label7 = New Label()
        dgvBorrowing = New DataGridView()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(dgvBorrowing, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        Panel1.Controls.Add(lblHeader)
        Panel1.Location = New Point(-2, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1218, 86)
        Panel1.TabIndex = 0
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.BackColor = Color.Transparent
        lblHeader.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeader.ForeColor = Color.Transparent
        lblHeader.Location = New Point(436, 9)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(398, 60)
        lblHeader.TabIndex = 0
        lblHeader.Text = "📚LIBRARY  MANAGEMENT  SYSTEM" & vbCrLf & "Borrowing Management" & vbCrLf
        lblHeader.TextAlign = ContentAlignment.TopCenter
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(dtpReturnDate)
        GroupBox1.Controls.Add(dtpBorrowDate)
        GroupBox1.Controls.Add(txtStatus)
        GroupBox1.Controls.Add(txtBookTitle)
        GroupBox1.Controls.Add(txtBookId)
        GroupBox1.Controls.Add(txtStudentName)
        GroupBox1.Controls.Add(lblStatus)
        GroupBox1.Controls.Add(lblReturnDate)
        GroupBox1.Controls.Add(lblBorrowDate)
        GroupBox1.Controls.Add(lblBookTitle)
        GroupBox1.Controls.Add(lblBookId)
        GroupBox1.Controls.Add(lblStudentname)
        GroupBox1.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        GroupBox1.Location = New Point(29, 136)
        GroupBox1.Margin = New Padding(5)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1159, 212)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Borrowing Details"
        ' 
        ' dtpReturnDate
        ' 
        dtpReturnDate.Location = New Point(813, 93)
        dtpReturnDate.Name = "dtpReturnDate"
        dtpReturnDate.Size = New Size(272, 34)
        dtpReturnDate.TabIndex = 11
        ' 
        ' dtpBorrowDate
        ' 
        dtpBorrowDate.Location = New Point(813, 35)
        dtpBorrowDate.Name = "dtpBorrowDate"
        dtpBorrowDate.Size = New Size(281, 34)
        dtpBorrowDate.TabIndex = 10
        ' 
        ' txtStatus
        ' 
        txtStatus.BackColor = SystemColors.Menu
        txtStatus.Location = New Point(813, 159)
        txtStatus.Name = "txtStatus"
        txtStatus.ReadOnly = True
        txtStatus.Size = New Size(150, 34)
        txtStatus.TabIndex = 9
        ' 
        ' txtBookTitle
        ' 
        txtBookTitle.BackColor = SystemColors.Menu
        txtBookTitle.Location = New Point(172, 156)
        txtBookTitle.Name = "txtBookTitle"
        txtBookTitle.ReadOnly = True
        txtBookTitle.Size = New Size(329, 34)
        txtBookTitle.TabIndex = 8
        ' 
        ' txtBookId
        ' 
        txtBookId.BackColor = SystemColors.Menu
        txtBookId.Location = New Point(172, 88)
        txtBookId.Name = "txtBookId"
        txtBookId.Size = New Size(329, 34)
        txtBookId.TabIndex = 7
        ' 
        ' txtStudentName
        ' 
        txtStudentName.BackColor = SystemColors.Menu
        txtStudentName.Location = New Point(172, 30)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(329, 34)
        txtStudentName.TabIndex = 6
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblStatus.ForeColor = Color.Black
        lblStatus.Location = New Point(697, 168)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(75, 25)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Status :"
        ' 
        ' lblReturnDate
        ' 
        lblReturnDate.AutoSize = True
        lblReturnDate.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblReturnDate.ForeColor = Color.Black
        lblReturnDate.Location = New Point(647, 94)
        lblReturnDate.Name = "lblReturnDate"
        lblReturnDate.Size = New Size(125, 25)
        lblReturnDate.TabIndex = 4
        lblReturnDate.Text = "Return Date :"
        ' 
        ' lblBorrowDate
        ' 
        lblBorrowDate.AutoSize = True
        lblBorrowDate.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblBorrowDate.ForeColor = Color.Black
        lblBorrowDate.Location = New Point(643, 40)
        lblBorrowDate.Name = "lblBorrowDate"
        lblBorrowDate.Size = New Size(129, 25)
        lblBorrowDate.TabIndex = 3
        lblBorrowDate.Text = "Borrow Date :"
        ' 
        ' lblBookTitle
        ' 
        lblBookTitle.AutoSize = True
        lblBookTitle.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblBookTitle.ForeColor = Color.Black
        lblBookTitle.Location = New Point(56, 157)
        lblBookTitle.Name = "lblBookTitle"
        lblBookTitle.Size = New Size(109, 25)
        lblBookTitle.TabIndex = 2
        lblBookTitle.Text = "Book Title :"
        ' 
        ' lblBookId
        ' 
        lblBookId.AutoSize = True
        lblBookId.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblBookId.ForeColor = Color.Black
        lblBookId.Location = New Point(70, 95)
        lblBookId.Name = "lblBookId"
        lblBookId.Size = New Size(90, 25)
        lblBookId.TabIndex = 1
        lblBookId.Text = "Book ID :"
        ' 
        ' lblStudentname
        ' 
        lblStudentname.AutoSize = True
        lblStudentname.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblStudentname.ForeColor = Color.Black
        lblStudentname.Location = New Point(21, 33)
        lblStudentname.Name = "lblStudentname"
        lblStudentname.Size = New Size(144, 25)
        lblStudentname.TabIndex = 0
        lblStudentname.Text = "Student Name :"
        ' 
        ' btnBorrow
        ' 
        btnBorrow.BackColor = Color.DodgerBlue
        btnBorrow.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnBorrow.ForeColor = Color.Transparent
        btnBorrow.Location = New Point(31, 354)
        btnBorrow.Margin = New Padding(4)
        btnBorrow.Name = "btnBorrow"
        btnBorrow.Size = New Size(184, 50)
        btnBorrow.TabIndex = 2
        btnBorrow.Text = "📖Borrow Book"
        btnBorrow.UseVisualStyleBackColor = False
        ' 
        ' btnReturn
        ' 
        btnReturn.BackColor = Color.Green
        btnReturn.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnReturn.ForeColor = Color.Transparent
        btnReturn.Location = New Point(277, 354)
        btnReturn.Margin = New Padding(4)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(184, 50)
        btnReturn.TabIndex = 3
        btnReturn.Text = "✅Return Book"
        btnReturn.UseVisualStyleBackColor = False
        ' 
        ' btnClr
        ' 
        btnClr.BackColor = Color.DarkSeaGreen
        btnClr.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnClr.ForeColor = Color.Transparent
        btnClr.Location = New Point(512, 354)
        btnClr.Margin = New Padding(4)
        btnClr.Name = "btnClr"
        btnClr.Size = New Size(184, 50)
        btnClr.TabIndex = 4
        btnClr.Text = "❌Clear"
        btnClr.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(29, 99)
        Label7.Name = "Label7"
        Label7.Size = New Size(63, 25)
        Label7.TabIndex = 5
        Label7.Text = "Label7"
        ' 
        ' dgvBorrowing
        ' 
        dgvBorrowing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBorrowing.Location = New Point(29, 420)
        dgvBorrowing.Name = "dgvBorrowing"
        dgvBorrowing.RowHeadersWidth = 62
        dgvBorrowing.Size = New Size(1159, 246)
        dgvBorrowing.TabIndex = 6
        ' 
        ' BorrowingManagement
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightGray
        ClientSize = New Size(1217, 668)
        Controls.Add(dgvBorrowing)
        Controls.Add(Label7)
        Controls.Add(btnClr)
        Controls.Add(btnReturn)
        Controls.Add(btnBorrow)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        Name = "BorrowingManagement"
        Text = "Borrowing Management"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgvBorrowing, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblReturnDate As Label
    Friend WithEvents lblBorrowDate As Label
    Friend WithEvents lblBookTitle As Label
    Friend WithEvents lblBookId As Label
    Friend WithEvents lblStudentname As Label
    Friend WithEvents btnBorrow As Button
    Friend WithEvents btnReturn As Button
    Friend WithEvents btnClr As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents dtpReturnDate As DateTimePicker
    Friend WithEvents dtpBorrowDate As DateTimePicker
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents txtBookTitle As TextBox
    Friend WithEvents txtBookId As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents lblHeader As Label
    Friend WithEvents dgvBorrowing As DataGridView

End Class
