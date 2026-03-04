Imports System.CodeDom
Imports System.Data.OleDb


Public Class BorrowingManagement
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")
    Public SelectedBookID As String = ""
    Public SelectedBookTitle As String = ""

    Private Sub BorrowingManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If SelectedBookID <> "" Then
            txtBookId.Text = SelectedBookID
            txtBookTitle.Text = SelectedBookTitle
        End If
        dtpBorrowDate.Value = DateTime.Now
        loadBorrowingRecords()
    End Sub
    Private Sub loadBorrowingRecords()
        Try
            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            Dim dt As New DataTable
            Dim da As New OleDb.OleDbDataAdapter
            con.Open()
            sql = "SELECT * FROM TblBorrowing"
            cmd.Connection = con
            cmd.CommandText = sql
            da.SelectCommand = cmd
            da.Fill(dt)
            dgvBorrowing.DataSource = dt
        Catch ex As Exception
            MsgBox("Error Loading records: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnBorrow_Click(sender As Object, e As EventArgs) Handles btnBorrow.Click
        If txtStudentName.Text.Trim() = "" OrElse txtBookId.Text.Trim() = "" OrElse txtBookTitle.Text.Trim() = "" Then
            MsgBox("Please fill in all fields.")
            Exit Sub
        End If
        Try
            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            Dim qty As Integer
            con.Open()
            ' Check if the book is available
            sql = "SELECT Quantity FROM TblBooks WHERE BookID = " & txtBookId.Text & ""
            cmd.Connection = con
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text)
            qty = Convert.ToInt32(cmd.ExecuteScalar())
            If qty < 0 Then
                MsgBox("Sorry, this book is currently unavailable.")
                Exit Sub
            End If
            ' Insert borrowing record
            sql = "INSERT INTO TblBorrowing ([StudentName], [BookID], [BorrowDate], [ReturnDate])" &
                  "VALUES (?, ?, ?, ?)"
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text)
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text)
            cmd.Parameters.AddWithValue("@BorrowDate", dtpBorrowDate.Value)
            cmd.Parameters.AddWithValue("@Status", "Borrowed")

            cmd.ExecuteNonQuery()
            'decrease book quantity
            cmd.Parameters.Clear()
            sql = "UPDATE TblBooks SET [Quantity] = ? WHERE [BookID] = ?"
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@Quantity", qty - 1)
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text)
            cmd.ExecuteNonQuery()
            MsgBox("Book borrowed successfully.")
            loadBorrowingRecords()


        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub txtBookId_TextChanged(sender As Object, e As EventArgs) Handles txtBookId.TextChanged
        If txtBookId.Text.Trim() = "" Then
            txtBookTitle.Clear()
            Exit Sub
        End If

        Try
            Dim sql As String
            Dim cmd As New OleDbCommand
            con.Open()
            sql = "SELECT Title FROM [TblBooks] WHERE [BookID] = ?"
            cmd.Connection = con
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text.Trim())
            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                txtBookTitle.Text = result.ToString()
            Else
                txtBookTitle.Text = "Book not found"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnClr_Click(sender As Object, e As EventArgs) Handles btnClr.Click
        txtStudentName.Clear()
        txtBookId.Clear()
        txtBookTitle.Clear()
        dtpBorrowDate.Value = DateTime.Now
        SelectedBookID = ""
        SelectedBookTitle = ""
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        If txtStudentName.Text.Trim() = "" OrElse txtBookId.Text.Trim() = "" Then
            MsgBox("Please fill in the student name and book ID.")
            Exit Sub
        End If
        Try
            Dim sql As String
            Dim cmd As New OleDbCommand
            con.Open()
            ' Update borrowing record to mark as returned
            sql = "UPDATE TblBorrowing SET [Status] = ? , [ReturnDate] = ? WHERE [StudentName] = ? AND [BookID] = ? AND [Status] = 'Borrowed'"
            cmd.Connection = con
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@Status", "Returned")
            cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now)
            cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text.Trim())
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text.Trim())
            cmd.ExecuteNonQuery()

            ' Increase book quantity
            cmd.Parameters.Clear()
            sql = "UPDATE TblBooks SET [Quantity] = [Quantity] + 1 WHERE [BookID] = ?"
            cmd.CommandText = sql
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text.Trim())
            cmd.ExecuteNonQuery()
            MsgBox("Book returned successfully.")
            loadBorrowingRecords()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub
End Class
