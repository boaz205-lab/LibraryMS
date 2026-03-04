<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reports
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
        lblHeader = New Label()
        GroupBox1 = New GroupBox()
        dtpTo = New DateTimePicker()
        dtpFrom = New DateTimePicker()
        cmbType = New ComboBox()
        lblType = New Label()
        lblFromDate = New Label()
        lblToDate = New Label()
        lblTotal = New Label()
        lblBorrowed = New Label()
        lblReturned = New Label()
        btnGenerate = New Button()
        btnPrint = New Button()
        btnExport = New Button()
        btnClear = New Button()
        DataGridView1 = New DataGridView()
        ColID = New DataGridViewTextBoxColumn()
        ColName = New DataGridViewTextBoxColumn()
        ColBookTitle = New DataGridViewTextBoxColumn()
        ColBorrowDate = New DataGridViewTextBoxColumn()
        ColReturnDate = New DataGridViewTextBoxColumn()
        ColStatus = New DataGridViewTextBoxColumn()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        Panel1.Controls.Add(lblHeader)
        Panel1.Location = New Point(1, -3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1212, 89)
        Panel1.TabIndex = 0
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeader.ForeColor = Color.Transparent
        lblHeader.Location = New Point(415, 16)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(367, 60)
        lblHeader.TabIndex = 0
        lblHeader.Text = "LIBRARY  MANAGEMENT  SYSTEM" & vbCrLf & "Reports" & vbCrLf
        lblHeader.TextAlign = ContentAlignment.TopCenter
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(dtpTo)
        GroupBox1.Controls.Add(dtpFrom)
        GroupBox1.Controls.Add(cmbType)
        GroupBox1.Controls.Add(lblType)
        GroupBox1.Controls.Add(lblFromDate)
        GroupBox1.Controls.Add(lblToDate)
        GroupBox1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        GroupBox1.Location = New Point(34, 107)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1156, 92)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "REPORT FILTERS"
        ' 
        ' dtpTo
        ' 
        dtpTo.Location = New Point(897, 36)
        dtpTo.Name = "dtpTo"
        dtpTo.Size = New Size(225, 31)
        dtpTo.TabIndex = 7
        ' 
        ' dtpFrom
        ' 
        dtpFrom.Location = New Point(524, 34)
        dtpFrom.Name = "dtpFrom"
        dtpFrom.Size = New Size(225, 31)
        dtpFrom.TabIndex = 6
        ' 
        ' cmbType
        ' 
        cmbType.FormattingEnabled = True
        cmbType.Location = New Point(155, 36)
        cmbType.Name = "cmbType"
        cmbType.Size = New Size(182, 33)
        cmbType.TabIndex = 5
        ' 
        ' lblType
        ' 
        lblType.AutoSize = True
        lblType.ForeColor = Color.Black
        lblType.Location = New Point(22, 39)
        lblType.Name = "lblType"
        lblType.Size = New Size(127, 25)
        lblType.TabIndex = 2
        lblType.Text = "Report Type :"
        ' 
        ' lblFromDate
        ' 
        lblFromDate.AutoSize = True
        lblFromDate.ForeColor = Color.Black
        lblFromDate.Location = New Point(408, 39)
        lblFromDate.Name = "lblFromDate"
        lblFromDate.Size = New Size(110, 25)
        lblFromDate.TabIndex = 3
        lblFromDate.Text = "Date From :"
        ' 
        ' lblToDate
        ' 
        lblToDate.AutoSize = True
        lblToDate.ForeColor = Color.Black
        lblToDate.Location = New Point(806, 39)
        lblToDate.Name = "lblToDate"
        lblToDate.Size = New Size(85, 25)
        lblToDate.TabIndex = 4
        lblToDate.Text = "Date to :"
        ' 
        ' lblTotal
        ' 
        lblTotal.BackColor = Color.White
        lblTotal.Location = New Point(227, 221)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(168, 100)
        lblTotal.TabIndex = 2
        lblTotal.Text = "Total Books"
        lblTotal.TextAlign = ContentAlignment.BottomCenter
        ' 
        ' lblBorrowed
        ' 
        lblBorrowed.BackColor = Color.White
        lblBorrowed.Location = New Point(558, 221)
        lblBorrowed.Name = "lblBorrowed"
        lblBorrowed.Size = New Size(168, 100)
        lblBorrowed.TabIndex = 3
        lblBorrowed.Text = "Borrowed"
        lblBorrowed.TextAlign = ContentAlignment.BottomCenter
        ' 
        ' lblReturned
        ' 
        lblReturned.BackColor = Color.White
        lblReturned.BorderStyle = BorderStyle.Fixed3D
        lblReturned.Location = New Point(840, 221)
        lblReturned.Name = "lblReturned"
        lblReturned.Size = New Size(168, 100)
        lblReturned.TabIndex = 4
        lblReturned.Text = "Returned"
        lblReturned.TextAlign = ContentAlignment.BottomCenter
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.SteelBlue
        btnGenerate.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.Transparent
        btnGenerate.Location = New Point(56, 342)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(222, 53)
        btnGenerate.TabIndex = 5
        btnGenerate.Text = "📊Generate"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.Green
        btnPrint.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnPrint.ForeColor = Color.Transparent
        btnPrint.Location = New Point(657, 342)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(139, 47)
        btnPrint.TabIndex = 6
        btnPrint.Text = "💾Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.OrangeRed
        btnExport.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnExport.ForeColor = Color.Transparent
        btnExport.Location = New Point(816, 342)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(192, 47)
        btnExport.TabIndex = 7
        btnExport.Text = "📁Export CSV"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.SeaGreen
        btnClear.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnClear.ForeColor = Color.Transparent
        btnClear.Location = New Point(1031, 342)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(139, 47)
        btnClear.TabIndex = 8
        btnClear.Text = "❌Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {ColID, ColName, ColBookTitle, ColBorrowDate, ColReturnDate, ColStatus})
        DataGridView1.Location = New Point(118, 428)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(965, 225)
        DataGridView1.TabIndex = 9
        ' 
        ' ColID
        ' 
        ColID.HeaderText = "ID"
        ColID.MinimumWidth = 8
        ColID.Name = "ColID"
        ColID.Width = 150
        ' 
        ' ColName
        ' 
        ColName.HeaderText = "Student Name"
        ColName.MinimumWidth = 8
        ColName.Name = "ColName"
        ColName.Width = 150
        ' 
        ' ColBookTitle
        ' 
        ColBookTitle.HeaderText = "Book Title"
        ColBookTitle.MinimumWidth = 8
        ColBookTitle.Name = "ColBookTitle"
        ColBookTitle.Width = 150
        ' 
        ' ColBorrowDate
        ' 
        ColBorrowDate.HeaderText = "Borrow Title"
        ColBorrowDate.MinimumWidth = 8
        ColBorrowDate.Name = "ColBorrowDate"
        ColBorrowDate.Width = 150
        ' 
        ' ColReturnDate
        ' 
        ColReturnDate.HeaderText = "Return Date"
        ColReturnDate.MinimumWidth = 8
        ColReturnDate.Name = "ColReturnDate"
        ColReturnDate.Width = 150
        ' 
        ' ColStatus
        ' 
        ColStatus.HeaderText = "Status"
        ColStatus.MinimumWidth = 8
        ColStatus.Name = "ColStatus"
        ColStatus.Width = 150
        ' 
        ' Reports
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightGray
        ClientSize = New Size(1214, 665)
        Controls.Add(DataGridView1)
        Controls.Add(btnClear)
        Controls.Add(btnExport)
        Controls.Add(btnPrint)
        Controls.Add(btnGenerate)
        Controls.Add(lblReturned)
        Controls.Add(lblBorrowed)
        Controls.Add(lblTotal)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Name = "Reports"
        Text = "Reports"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents cmbType As ComboBox
    Friend WithEvents lblType As Label
    Friend WithEvents lblFromDate As Label
    Friend WithEvents lblToDate As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblBorrowed As Label
    Friend WithEvents lblReturned As Label
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ColID As DataGridViewTextBoxColumn
    Friend WithEvents ColName As DataGridViewTextBoxColumn
    Friend WithEvents ColBookTitle As DataGridViewTextBoxColumn
    Friend WithEvents ColBorrowDate As DataGridViewTextBoxColumn
    Friend WithEvents ColReturnDate As DataGridViewTextBoxColumn
    Friend WithEvents ColStatus As DataGridViewTextBoxColumn
End Class
