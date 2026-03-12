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
        dgvReps = New DataGridView()
        lblRepType = New Label()
        cmbRepType = New ComboBox()
        btnGenerateRep = New Button()
        Panel1.SuspendLayout()
        CType(dgvReps, ComponentModel.ISupportInitialize).BeginInit()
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
        lblHeader.Size = New Size(398, 60)
        lblHeader.TabIndex = 0
        lblHeader.Text = "📚LIBRARY  MANAGEMENT  SYSTEM" & vbCrLf & "Reports" & vbCrLf
        lblHeader.TextAlign = ContentAlignment.TopCenter
        ' 
        ' dgvReps
        ' 
        dgvReps.AllowUserToAddRows = False
        dgvReps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReps.Dock = DockStyle.Bottom
        dgvReps.Location = New Point(0, 315)
        dgvReps.Name = "dgvReps"
        dgvReps.RowHeadersWidth = 62
        dgvReps.Size = New Size(1214, 350)
        dgvReps.TabIndex = 9
        ' 
        ' lblRepType
        ' 
        lblRepType.AutoSize = True
        lblRepType.Location = New Point(364, 131)
        lblRepType.Name = "lblRepType"
        lblRepType.Size = New Size(107, 25)
        lblRepType.TabIndex = 10
        lblRepType.Text = "Report Type"
        ' 
        ' cmbRepType
        ' 
        cmbRepType.FormattingEnabled = True
        cmbRepType.Items.AddRange(New Object() {"All Borrowing Records", "Currently Borrowed", "Returned"})
        cmbRepType.Location = New Point(522, 128)
        cmbRepType.Name = "cmbRepType"
        cmbRepType.Size = New Size(328, 33)
        cmbRepType.TabIndex = 11
        cmbRepType.Text = "All Borrowing Records"
        ' 
        ' btnGenerateRep
        ' 
        btnGenerateRep.BackColor = Color.SteelBlue
        btnGenerateRep.FlatAppearance.BorderSize = 0
        btnGenerateRep.FlatStyle = FlatStyle.Flat
        btnGenerateRep.ForeColor = Color.White
        btnGenerateRep.Location = New Point(364, 220)
        btnGenerateRep.Name = "btnGenerateRep"
        btnGenerateRep.Size = New Size(486, 72)
        btnGenerateRep.TabIndex = 12
        btnGenerateRep.Text = "Generate Report"
        btnGenerateRep.UseVisualStyleBackColor = False
        ' 
        ' Reports
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightGray
        ClientSize = New Size(1214, 665)
        Controls.Add(btnGenerateRep)
        Controls.Add(cmbRepType)
        Controls.Add(lblRepType)
        Controls.Add(dgvReps)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Name = "Reports"
        Text = "Reports"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(dgvReps, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents dgvReps As DataGridView
    Friend WithEvents lblRepType As Label
    Friend WithEvents cmbRepType As ComboBox
    Friend WithEvents btnGenerateRep As Button
End Class
