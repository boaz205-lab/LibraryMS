Imports System.Data.OleDb

Public Class frmBorrowing
    Public SelectedBookID As String = ""
    Public SelectedBookTitle As String = ""
    Public SelectedBookAuthor As String = ""
    Public LoggedUser As String = ""
    Public LoggedID As String = ""
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")

    Private Sub txtBookID_Leave(sender As Object, e As EventArgs) Handles txtBookID.Leave
        Try
            con.Open()
            Dim cmd As New OleDbCommand
            cmd.Connection = con
            cmd.CommandText = "SELECT Title, Author FROM TblBooks WHERE BookID = ?"
            cmd.Parameters.AddWithValue("?", CInt(txtBookID.Text.Trim()))

            Dim reader = cmd.ExecuteReader()
            If reader.Read() Then
                txtBookName.Text = reader("Title")
                txtAuthor.Text = reader("Author")
            Else
                MsgBox("Not found")
                txtBookName.Text = ""
                txtAuthor.Text = ""
            End If

            reader.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try

    End Sub

    Private Sub frmBorrowing_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtStudentName.Text = LoggedUser
        txtStudentID.Text = LoggedID
        txtStudentName.Enabled = False
        txtStudentID.Enabled = False
        txtBookID.Text = SelectedBookID
        txtBookName.Text = SelectedBookTitle
        txtAuthor.Text = SelectedBookAuthor
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        If txtStudentName.Text.Trim() = "" Or txtBookID.Text.Trim() = "" Then
            MsgBox("Student Name and Book ID cannot be null")
            Exit Sub
        End If
        Try
            con.Open()
            Dim cmdCheck As New OleDbCommand
            cmdCheck.Connection = con
            cmdCheck.CommandText = "SELECT BorrowID FROM TblBorrowing WHERE StudentName = ? AND BookID = ? AND Status = 'Borrowed'"
            cmdCheck.Parameters.AddWithValue("?", txtStudentName.Text.Trim())
            cmdCheck.Parameters.AddWithValue("?", CInt(txtBookID.Text.Trim()))

            Dim borrowID = cmdCheck.ExecuteScalar()
            If borrowID Is Nothing Then
                MsgBox("No active borrow record for this student or book")
                con.Close()
                Exit Sub
            End If
            'update record
            Dim cmdReturn As New OleDbCommand
            cmdReturn.Connection = con
            cmdReturn.CommandText = "UPDATE TblBorrowing SET [Status] = 'Returned', ReturnDate = ? WHERE BorrowID = ?"
            cmdReturn.Parameters.AddWithValue("?", DateTime.Now)
            cmdReturn.Parameters.AddWithValue("?", borrowID)
            cmdReturn.ExecuteNonQuery()

            'restore qty
            Dim cmdQty As New OleDbCommand
            cmdQty.Connection = con
            cmdQty.CommandText = "UPDATE TblBooks SET Quantity = Quantity +1 WHERE BookID = ?"
            cmdQty.Parameters.AddWithValue("?", CInt(txtBookID.Text.Trim()))
            cmdQty.ExecuteNonQuery()

            con.Close()
            MsgBox("Return Successful")
            LoadSummary()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadSummary()
        Try
            lstSummary.Items.Clear()
            If txtStudentName.Text.Trim() = "" Then Exit Sub

            con.Open()
            Dim cmd As New OleDbCommand
            cmd.Connection = con
            cmd.CommandText = "SELECT Title, BorrowDate, ReturnDate, [Status] FROM TblBorrowing " &
                "INNER JOIN TblBooks ON TblBorrowing.BookID = TblBooks.BookID " &
                "WHERE StudentName = ?"
            cmd.Parameters.AddWithValue("?", txtStudentName.Text.Trim())

            Dim reader = cmd.ExecuteReader()

            While reader.Read()
                Dim line1 = "Book: " & reader("Title").ToString()
                Dim line2 = "Borrowed: " & CDate(reader("BorrowDate")).ToString("MM/dd/yyyy")
                Dim line3 = "Status: " & reader("Status").ToString()
                Dim line4 = "_____________________"

                lstSummary.Items.Add(line1)
                lstSummary.Items.Add(line2)
                If Not IsDBNull(reader("ReturnDate")) Then
                    lstSummary.Items.Add("Returned: " & CDate(reader("ReturnDate")).ToString("MM/dd/yyyy"))
                End If
                lstSummary.Items.Add(line3)
                lstSummary.Items.Add(line4)
            End While

            reader.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
    End Sub


    Private Sub btnBorrow_Click(sender As Object, e As EventArgs) Handles btnBorrow.Click
        ' Basic validation
        If txtStudentName.Text = "" Or txtStudentID.Text = "" Or txtBookID.Text = "" Then
            MsgBox("Fill in all fields")
            Exit Sub
        End If

        ' Validate BookID is numeric
        Dim bookId As Integer
        If Not Integer.TryParse(txtBookID.Text, bookId) Then
            MsgBox("Book ID must be a number")
            Exit Sub
        End If

        Try
            Using con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")
                con.Open()

                ' Check quantity
                Using qty As New OleDbCommand("SELECT Quantity FROM TblBooks WHERE BookID = ?", con)
                    qty.Parameters.AddWithValue("?", bookId)
                    Dim result = qty.ExecuteScalar()

                    If result Is Nothing Then
                        MsgBox("Book ID not found")
                        Exit Sub
                    End If

                    If CInt(result) = 0 Then
                        MsgBox("Out of stock")
                        Exit Sub
                    End If
                End Using

                ' Insert borrowing record
                Using ins As New OleDbCommand("INSERT INTO TblBorrowing(StudentName, StudentID, BookID, BorrowDate, [Status]) VALUES (?, ?, ?, ?, ?)", con)
                    ins.Parameters.AddWithValue("?", txtStudentName.Text)
                    ins.Parameters.AddWithValue("?", txtStudentID.Text)
                    ins.Parameters.AddWithValue("?", bookId)
                    ins.Parameters.AddWithValue("?", DateTime.Now)
                    ins.Parameters.AddWithValue("?", "Borrowed")
                    ins.ExecuteNonQuery()
                End Using

                ' Update quantity
                Using upd As New OleDbCommand("UPDATE TblBooks SET Quantity = Quantity - 1 WHERE BookID = ?", con)
                    upd.Parameters.AddWithValue("?", bookId)
                    upd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Borrow Successful")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class