<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BookManagement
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
        txtQty = New TextBox()
        cmbCategory = New ComboBox()
        txtAuthor = New TextBox()
        txtTitle = New TextBox()
        txtBookId = New TextBox()
        lblQty = New Label()
        lblCategory = New Label()
        lblAuthor = New Label()
        lblTitle = New Label()
        lblBookId = New Label()
        GroupBox2 = New GroupBox()
        btnSearch = New Button()
        txtSearch = New TextBox()
        cmbSearchBy = New ComboBox()
        lblSearch = New Label()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDel = New Button()
        btnClr = New Button()
        dgvBooks = New DataGridView()
        btnLoad = New Button()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(dgvBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        Panel1.Controls.Add(lblHeader)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1202, 116)
        Panel1.TabIndex = 0
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.BackColor = Color.Transparent
        lblHeader.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeader.ForeColor = Color.Transparent
        lblHeader.Location = New Point(421, 24)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(398, 60)
        lblHeader.TabIndex = 0
        lblHeader.Text = "📚LIBRARY  MANAGEMENT  SYSTEM" & vbCrLf & "Book Management"
        lblHeader.TextAlign = ContentAlignment.TopCenter
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(txtQty)
        GroupBox1.Controls.Add(cmbCategory)
        GroupBox1.Controls.Add(txtAuthor)
        GroupBox1.Controls.Add(txtTitle)
        GroupBox1.Controls.Add(txtBookId)
        GroupBox1.Controls.Add(lblQty)
        GroupBox1.Controls.Add(lblCategory)
        GroupBox1.Controls.Add(lblAuthor)
        GroupBox1.Controls.Add(lblTitle)
        GroupBox1.Controls.Add(lblBookId)
        GroupBox1.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        GroupBox1.Location = New Point(32, 132)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1128, 211)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "BOOK DETAILS"
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(845, 109)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(124, 34)
        txtQty.TabIndex = 10
        ' 
        ' cmbCategory
        ' 
        cmbCategory.FormattingEnabled = True
        cmbCategory.Items.AddRange(New Object() {"Technology", "Fiction", "Fantasy", "Adventure", "History "})
        cmbCategory.Location = New Point(738, 39)
        cmbCategory.Name = "cmbCategory"
        cmbCategory.Size = New Size(182, 36)
        cmbCategory.TabIndex = 9
        cmbCategory.Text = "Select Category"
        ' 
        ' txtAuthor
        ' 
        txtAuthor.Location = New Point(226, 165)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(626, 34)
        txtAuthor.TabIndex = 7
        ' 
        ' txtTitle
        ' 
        txtTitle.Location = New Point(226, 109)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(277, 34)
        txtTitle.TabIndex = 6
        ' 
        ' txtBookId
        ' 
        txtBookId.Location = New Point(226, 47)
        txtBookId.Name = "txtBookId"
        txtBookId.Size = New Size(198, 34)
        txtBookId.TabIndex = 5
        ' 
        ' lblQty
        ' 
        lblQty.AutoSize = True
        lblQty.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblQty.ForeColor = Color.Black
        lblQty.Location = New Point(708, 109)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(97, 25)
        lblQty.TabIndex = 4
        lblQty.Text = "Quantity :"
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblCategory.ForeColor = Color.Black
        lblCategory.Location = New Point(617, 45)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(100, 25)
        lblCategory.TabIndex = 3
        lblCategory.Text = "Category :"
        ' 
        ' lblAuthor
        ' 
        lblAuthor.AutoSize = True
        lblAuthor.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblAuthor.ForeColor = Color.Black
        lblAuthor.Location = New Point(52, 168)
        lblAuthor.Name = "lblAuthor"
        lblAuthor.Size = New Size(82, 25)
        lblAuthor.TabIndex = 2
        lblAuthor.Text = "Author :"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTitle.ForeColor = Color.Black
        lblTitle.Location = New Point(74, 109)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(60, 25)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Title :"
        ' 
        ' lblBookId
        ' 
        lblBookId.AutoSize = True
        lblBookId.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblBookId.ForeColor = Color.Black
        lblBookId.Location = New Point(44, 53)
        lblBookId.Name = "lblBookId"
        lblBookId.Size = New Size(90, 25)
        lblBookId.TabIndex = 0
        lblBookId.Text = "Book ID :"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.White
        GroupBox2.Controls.Add(btnSearch)
        GroupBox2.Controls.Add(txtSearch)
        GroupBox2.Controls.Add(cmbSearchBy)
        GroupBox2.Controls.Add(lblSearch)
        GroupBox2.Location = New Point(32, 400)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(1128, 93)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.SteelBlue
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearch.ForeColor = Color.Transparent
        btnSearch.Location = New Point(955, 27)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(112, 54)
        btnSearch.TabIndex = 3
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(183, 36)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(370, 31)
        txtSearch.TabIndex = 2
        txtSearch.Text = "Search term.."
        ' 
        ' cmbSearchBy
        ' 
        cmbSearchBy.FormattingEnabled = True
        cmbSearchBy.Location = New Point(617, 36)
        cmbSearchBy.Name = "cmbSearchBy"
        cmbSearchBy.Size = New Size(182, 33)
        cmbSearchBy.TabIndex = 1
        cmbSearchBy.Text = "By Title"
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSearch.Location = New Point(44, 42)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(79, 25)
        lblSearch.TabIndex = 0
        lblSearch.Text = "Search :"
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.SteelBlue
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnAdd.ForeColor = Color.Transparent
        btnAdd.Location = New Point(35, 349)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(146, 45)
        btnAdd.TabIndex = 3
        btnAdd.Text = "➕Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.SteelBlue
        btnUpdate.FlatAppearance.BorderSize = 0
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnUpdate.ForeColor = Color.Transparent
        btnUpdate.Location = New Point(234, 349)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(146, 45)
        btnUpdate.TabIndex = 4
        btnUpdate.Text = "✏️Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnDel
        ' 
        btnDel.BackColor = Color.DarkRed
        btnDel.FlatAppearance.BorderSize = 0
        btnDel.FlatStyle = FlatStyle.Flat
        btnDel.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnDel.ForeColor = Color.Transparent
        btnDel.Location = New Point(413, 349)
        btnDel.Name = "btnDel"
        btnDel.Size = New Size(146, 45)
        btnDel.TabIndex = 5
        btnDel.Text = "🗑️Delete"
        btnDel.UseVisualStyleBackColor = False
        ' 
        ' btnClr
        ' 
        btnClr.BackColor = Color.DarkSeaGreen
        btnClr.FlatAppearance.BorderSize = 0
        btnClr.FlatStyle = FlatStyle.Flat
        btnClr.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnClr.ForeColor = Color.Transparent
        btnClr.Location = New Point(605, 349)
        btnClr.Name = "btnClr"
        btnClr.Size = New Size(146, 45)
        btnClr.TabIndex = 6
        btnClr.Text = "❌Clear"
        btnClr.UseVisualStyleBackColor = False
        ' 
        ' dgvBooks
        ' 
        dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBooks.Location = New Point(172, 499)
        dgvBooks.Name = "dgvBooks"
        dgvBooks.RowHeadersWidth = 62
        dgvBooks.Size = New Size(813, 162)
        dgvBooks.TabIndex = 7
        ' 
        ' btnLoad
        ' 
        btnLoad.BackColor = Color.OrangeRed
        btnLoad.FlatStyle = FlatStyle.Flat
        btnLoad.Location = New Point(32, 514)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(123, 45)
        btnLoad.TabIndex = 8
        btnLoad.Text = "Load"
        btnLoad.UseVisualStyleBackColor = False
        ' 
        ' BookManagement
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightGray
        ClientSize = New Size(1208, 675)
        Controls.Add(btnLoad)
        Controls.Add(dgvBooks)
        Controls.Add(btnClr)
        Controls.Add(btnDel)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        Name = "BookManagement"
        Text = "BookManagement"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(dgvBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtBookId As TextBox
    Friend WithEvents lblQty As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblAuthor As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblBookId As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents cmbSearchBy As ComboBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents lblHeader As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDel As Button
    Friend WithEvents btnClr As Button
    Friend WithEvents dgvBooks As DataGridView
    Friend WithEvents btnLoad As Button
    Friend WithEvents txtQty As TextBox
End Class
