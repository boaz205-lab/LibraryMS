<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MDIParent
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
        components = New ComponentModel.Container()
        Panel1 = New Panel()
        GroupBox2 = New GroupBox()
        lbSearch = New Label()
        cmbSearchBy = New ComboBox()
        txthSearch = New TextBox()
        btnhSearch = New Button()
        GroupBox1 = New GroupBox()
        btnExit = New Button()
        Label2 = New Label()
        Label1 = New Label()
        btnQuickReports = New Button()
        btnQuickBorrowing = New Button()
        btnQuickBooks = New Button()
        mnuMain = New MenuStrip()
        mnuFile = New ToolStripMenuItem()
        ViewUsersToolStripMenuItem = New ToolStripMenuItem()
        mnuBooks = New ToolStripMenuItem()
        BookManagementToolStripMenuItem = New ToolStripMenuItem()
        mnuBorrowing = New ToolStripMenuItem()
        mnuReports = New ToolStripMenuItem()
        mnuHelp = New ToolStripMenuItem()
        NewSessionToolStripMenuItem = New ToolStripMenuItem()
        Timer1 = New Timer(components)
        dgvhBooks = New DataGridView()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        Panel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        mnuMain.SuspendLayout()
        CType(dgvhBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(mnuMain)
        Panel1.ForeColor = Color.Transparent
        Panel1.Location = New Point(1, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1213, 582)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        GroupBox2.Controls.Add(lbSearch)
        GroupBox2.Controls.Add(cmbSearchBy)
        GroupBox2.Controls.Add(txthSearch)
        GroupBox2.Controls.Add(btnhSearch)
        GroupBox2.Location = New Point(2, 34)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(1211, 81)
        GroupBox2.TabIndex = 3
        GroupBox2.TabStop = False
        ' 
        ' lbSearch
        ' 
        lbSearch.AutoSize = True
        lbSearch.ForeColor = Color.Black
        lbSearch.Location = New Point(42, 32)
        lbSearch.Name = "lbSearch"
        lbSearch.Size = New Size(106, 25)
        lbSearch.TabIndex = 3
        lbSearch.Text = "Find a Book"
        ' 
        ' cmbSearchBy
        ' 
        cmbSearchBy.FormattingEnabled = True
        cmbSearchBy.Items.AddRange(New Object() {"Search by author", "Search by name", "Search by ID", "Search by category"})
        cmbSearchBy.Location = New Point(768, 24)
        cmbSearchBy.Name = "cmbSearchBy"
        cmbSearchBy.Size = New Size(182, 33)
        cmbSearchBy.TabIndex = 2
        ' 
        ' txthSearch
        ' 
        txthSearch.Location = New Point(178, 26)
        txthSearch.Name = "txthSearch"
        txthSearch.Size = New Size(554, 31)
        txthSearch.TabIndex = 1
        ' 
        ' btnhSearch
        ' 
        btnhSearch.BackColor = Color.Navy
        btnhSearch.FlatAppearance.BorderSize = 0
        btnhSearch.FlatStyle = FlatStyle.Flat
        btnhSearch.Location = New Point(1007, 18)
        btnhSearch.Name = "btnhSearch"
        btnhSearch.Size = New Size(177, 46)
        btnhSearch.TabIndex = 0
        btnhSearch.Text = "Search"
        btnhSearch.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.SteelBlue
        GroupBox1.Controls.Add(btnExit)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(btnQuickReports)
        GroupBox1.Controls.Add(btnQuickBorrowing)
        GroupBox1.Controls.Add(btnQuickBooks)
        GroupBox1.Location = New Point(263, 121)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(689, 379)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.OrangeRed
        btnExit.FlatAppearance.BorderSize = 0
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Location = New Point(275, 321)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(112, 34)
        btnExit.TabIndex = 5
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.Transparent
        Label2.Location = New Point(133, 70)
        Label2.Name = "Label2"
        Label2.Size = New Size(452, 25)
        Label2.TabIndex = 4
        Label2.Text = "Welcome! Use the menu or quick access buttons below."
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Transparent
        Label1.Location = New Point(202, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(323, 30)
        Label1.TabIndex = 3
        Label1.Text = "Library  Management  System"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnQuickReports
        ' 
        btnQuickReports.BackColor = Color.DeepSkyBlue
        btnQuickReports.FlatAppearance.BorderSize = 0
        btnQuickReports.FlatStyle = FlatStyle.Flat
        btnQuickReports.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnQuickReports.ForeColor = Color.Transparent
        btnQuickReports.Location = New Point(477, 193)
        btnQuickReports.Name = "btnQuickReports"
        btnQuickReports.Size = New Size(143, 99)
        btnQuickReports.TabIndex = 2
        btnQuickReports.Text = "Reports"
        btnQuickReports.UseVisualStyleBackColor = False
        ' 
        ' btnQuickBorrowing
        ' 
        btnQuickBorrowing.BackColor = Color.DeepSkyBlue
        btnQuickBorrowing.FlatAppearance.BorderSize = 0
        btnQuickBorrowing.FlatStyle = FlatStyle.Flat
        btnQuickBorrowing.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnQuickBorrowing.ForeColor = Color.Transparent
        btnQuickBorrowing.Location = New Point(261, 193)
        btnQuickBorrowing.Name = "btnQuickBorrowing"
        btnQuickBorrowing.Size = New Size(143, 99)
        btnQuickBorrowing.TabIndex = 1
        btnQuickBorrowing.Text = "Borrowing"
        btnQuickBorrowing.UseVisualStyleBackColor = False
        ' 
        ' btnQuickBooks
        ' 
        btnQuickBooks.BackColor = Color.DeepSkyBlue
        btnQuickBooks.FlatAppearance.BorderSize = 0
        btnQuickBooks.FlatStyle = FlatStyle.Flat
        btnQuickBooks.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnQuickBooks.ForeColor = Color.Transparent
        btnQuickBooks.Location = New Point(54, 193)
        btnQuickBooks.Name = "btnQuickBooks"
        btnQuickBooks.Size = New Size(143, 99)
        btnQuickBooks.TabIndex = 0
        btnQuickBooks.Text = "Books"
        btnQuickBooks.UseVisualStyleBackColor = False
        ' 
        ' mnuMain
        ' 
        mnuMain.BackColor = Color.Cyan
        mnuMain.ImageScalingSize = New Size(24, 24)
        mnuMain.Items.AddRange(New ToolStripItem() {mnuFile, mnuBooks, mnuBorrowing, mnuReports, mnuHelp, NewSessionToolStripMenuItem})
        mnuMain.Location = New Point(0, 0)
        mnuMain.Name = "mnuMain"
        mnuMain.Size = New Size(1213, 33)
        mnuMain.TabIndex = 0
        mnuMain.Text = "MenuStrip1"
        ' 
        ' mnuFile
        ' 
        mnuFile.DropDownItems.AddRange(New ToolStripItem() {ViewUsersToolStripMenuItem, ExitToolStripMenuItem})
        mnuFile.Name = "mnuFile"
        mnuFile.Size = New Size(54, 29)
        mnuFile.Text = "File"
        ' 
        ' ViewUsersToolStripMenuItem
        ' 
        ViewUsersToolStripMenuItem.Name = "ViewUsersToolStripMenuItem"
        ViewUsersToolStripMenuItem.Size = New Size(270, 34)
        ViewUsersToolStripMenuItem.Text = "View Students"
        ' 
        ' mnuBooks
        ' 
        mnuBooks.DropDownItems.AddRange(New ToolStripItem() {BookManagementToolStripMenuItem})
        mnuBooks.Name = "mnuBooks"
        mnuBooks.Size = New Size(77, 29)
        mnuBooks.Text = "Books"
        ' 
        ' BookManagementToolStripMenuItem
        ' 
        BookManagementToolStripMenuItem.Name = "BookManagementToolStripMenuItem"
        BookManagementToolStripMenuItem.Size = New Size(270, 34)
        BookManagementToolStripMenuItem.Text = "Book Management"
        ' 
        ' mnuBorrowing
        ' 
        mnuBorrowing.Name = "mnuBorrowing"
        mnuBorrowing.Size = New Size(110, 29)
        mnuBorrowing.Text = "Borrowing"
        ' 
        ' mnuReports
        ' 
        mnuReports.Name = "mnuReports"
        mnuReports.Size = New Size(89, 29)
        mnuReports.Text = "Reports"
        ' 
        ' mnuHelp
        ' 
        mnuHelp.Name = "mnuHelp"
        mnuHelp.Size = New Size(65, 29)
        mnuHelp.Text = "Help"
        ' 
        ' NewSessionToolStripMenuItem
        ' 
        NewSessionToolStripMenuItem.Name = "NewSessionToolStripMenuItem"
        NewSessionToolStripMenuItem.Size = New Size(128, 29)
        NewSessionToolStripMenuItem.Text = "New Session"
        ' 
        ' dgvhBooks
        ' 
        dgvhBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvhBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvhBooks.Location = New Point(1, 524)
        dgvhBooks.MultiSelect = False
        dgvhBooks.Name = "dgvhBooks"
        dgvhBooks.ReadOnly = True
        dgvhBooks.RowHeadersWidth = 62
        dgvhBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvhBooks.Size = New Size(1213, 264)
        dgvhBooks.TabIndex = 2
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(270, 34)
        ExitToolStripMenuItem.Text = "Exit "
        ' 
        ' MDIParent
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1216, 791)
        Controls.Add(dgvhBooks)
        Controls.Add(Panel1)
        IsMdiContainer = True
        Name = "MDIParent"
        Text = "MDIParent"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        mnuMain.ResumeLayout(False)
        mnuMain.PerformLayout()
        CType(dgvhBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents mnuMain As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuBooks As ToolStripMenuItem
    Friend WithEvents mnuBorrowing As ToolStripMenuItem
    Friend WithEvents mnuReports As ToolStripMenuItem
    Friend WithEvents mnuHelp As ToolStripMenuItem
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnQuickReports As Button
    Friend WithEvents btnQuickBorrowing As Button
    Friend WithEvents btnQuickBooks As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents BookManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnExit As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnhSearch As Button
    Friend WithEvents txthSearch As TextBox
    Friend WithEvents lbSearch As Label
    Friend WithEvents cmbSearchBy As ComboBox
    Friend WithEvents dgvhBooks As DataGridView
    Friend WithEvents ViewUsersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NewSessionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
End Class
