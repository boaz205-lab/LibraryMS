Imports System.Data.OleDb
Imports System.Drawing.Text
Imports Windows.Win32.System


Public Class MDIParent

    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")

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
    Private Sub SearchBooksToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SearchBooksToolStripMenuItem.Click

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnhSearch_Click(sender As Object, e As EventArgs) Handles btnhSearch.Click
        Try
            Dim query As String
            Dim cmd As New OleDb.OleDbCommand
            Dim dt As New DataTable
            Dim da As New OleDb.OleDbDataAdapter
            query = "SELECT * FROM TblBooks"
            cmd.Connection = con
            cmd.CommandText = query
            da.SelectCommand = cmd
            da.Fill(dt)
            dgvhBooks.DataSource = dt
            con.Open()
            If txthSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by title" Then
                query = "SELECT * FROM TblBooks WHERE Title LIKE  " & txthSearch.Text & ";"
            ElseIf txthSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by author" Then
                query = "SELECT * FROM TblBooks WHERE Author LIKE  " & txthSearch.Text & ";"
            ElseIf txthSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by category" Then
                query = "SELECT * FROM TblBooks WHERE Category LIKE  " & txthSearch.Text & ";"
            ElseIf txthSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by book ID" Then
                query = "SELECT * FROM TblBooks WHERE BookID LIKE  " & txthSearch.Text & ";"
            Else
                MsgBox("Please enter a search term and select a search criteria.")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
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
        Dim frm As New BorrowingManagement
        frm.Show()
    End Sub

    Private Sub mnuReports_Click(sender As Object, e As EventArgs) Handles mnuReports.Click
        Dim frm As New Reports
        frm.Show()
    End Sub

    Private Sub btnQuickBorrowing_Click(sender As Object, e As EventArgs) Handles btnQuickBorrowing.Click
        Dim frm As New BorrowingManagement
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

            Dim frm As New BorrowingManagement()
            frm.SelectedBookID = row.Cells("BookID").Value.ToString()
            frm.SelectedBookTitle = row.Cells("Title").Value.ToString()
            frm.Show()
        End If
    End Sub
End Class