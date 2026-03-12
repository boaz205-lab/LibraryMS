Imports System.Data.OleDb
Imports System.Drawing.Text



Public Class MDIParent
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")
    Public CurrentUser As String = ""
    Public CurrentID As String = ""
    Private Sub MDIParent_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            con.Open()
            If con.State = ConnectionState.Open Then
                MsgBox("Connected")
            Else
                MsgBox("Connection Failed")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
        Timer1.Start()
    End Sub


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnQuickBooks_Click(sender As Object, e As EventArgs) Handles btnQuickBooks.Click
        Dim frm As New BookManagement
        frm.Show()
    End Sub

    Private Sub BookManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BookManagementToolStripMenuItem.Click
        Dim frm As New BookManagement
        frm.Show()
    End Sub

    Private Sub mnuBorrowing_Click(sender As Object, e As EventArgs) Handles mnuBorrowing.Click
        Dim frm As New frmBorrowing
        frm.LoggedUser = CurrentUser
        frm.LoggedID = CurrentID
        frm.Show()
    End Sub

    Private Sub mnuReports_Click(sender As Object, e As EventArgs) Handles mnuReports.Click
        Dim frm As New Reports
        frm.Show()
    End Sub

    Private Sub btnQuickBorrowing_Click(sender As Object, e As EventArgs) Handles btnQuickBorrowing.Click
        Dim frm As New frmBorrowing
        frm.LoggedUser = CurrentUser
        frm.LoggedID = CurrentID
        frm.Show()
    End Sub

    Private Sub btnQuickReports_Click(sender As Object, e As EventArgs) Handles btnQuickReports.Click
        Dim frm As New Reports
        frm.Show()
    End Sub

    Private Sub dgvhBooks_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvhBooks.CellContentClick
        ' Selecting a cell loads the borrowing form with the selected book's details
        If e.RowIndex > 0 Then
            Dim row As DataGridViewRow = dgvhBooks.Rows(e.RowIndex)

            Dim frm As New frmBorrowing()
            frm.SelectedBookID = row.Cells("BookID").Value.ToString()
            frm.SelectedBookTitle = row.Cells("Title").Value.ToString()
            frm.SelectedBookAuthor = row.Cells("Author").Value.ToString()
            frm.LoggedUser = CurrentUser
            frm.Show()
        End If
    End Sub

    Private Sub ViewUsersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewUsersToolStripMenuItem.Click
        Dim frm As New Users
        frm.Show()
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnhSearch.Click
        Try
            Dim query As String = ""
            Dim cmd As New OleDb.OleDbCommand
            Dim dt As New DataTable
            Dim da As New OleDb.OleDbDataAdapter

            con.Open()

            If txthSearch.Text <> "" And cmbSearchBy.SelectedItem = "Search by title" Then
                query = "SELECT * FROM TblBooks WHERE Title LIKE '%" & txthSearch.Text & "%'"
            ElseIf txthSearch.Text <> "" And cmbSearchBy.SelectedItem = "Search by author" Then
                query = "SELECT * FROM TblBooks WHERE Author LIKE '%" & txthSearch.Text & "%'"
            ElseIf txthSearch.Text <> "" And cmbSearchBy.SelectedItem = "Search by category" Then
                query = "SELECT * FROM TblBooks WHERE Category LIKE '%" & txthSearch.Text & "%'"
            ElseIf txthSearch.Text <> "" And cmbSearchBy.SelectedItem = "Search by book ID" Then
                query = "SELECT * FROM TblBooks WHERE BookID LIKE '%" & txthSearch.Text & "%'"
            Else
                query = "SELECT * FROM TblBooks" ' Show all if search box is empty
            End If

            cmd.Connection = con
            cmd.CommandText = query
            da.SelectCommand = cmd
            da.Fill(dt)
            dgvhBooks.DataSource = dt

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub NewSessionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NewSessionToolStripMenuItem.Click
        Dim confirm As MsgBoxResult = MsgBox("New session?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "New session")
        If confirm = MsgBoxResult.Yes Then
            For Each child In Me.MdiChildren
                child.Close()
            Next
            Me.Hide()


            Dim loginform As New LoginForm
            loginform.Show()
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class