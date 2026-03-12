Imports System.Data.OleDb
Public Class BookManagement
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")
    Private selectedBookID As String = ""
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Try
            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            Dim dt As New DataTable
            Dim da As New OleDb.OleDbDataAdapter
            con.Open()
            sql = "SELECT * FROM TblBooks"
            cmd.Connection = con
            cmd.CommandText = sql
            da.SelectCommand = cmd
            da.Fill(dt)

            dgvBooks.DataSource = dt

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtBookId.Text.Trim() = "" OrElse txtTitle.Text.Trim() = "" OrElse txtAuthor.Text.Trim() = "" Then
            MsgBox("Please fill in all fields.")
            Exit Sub
        End If
        If Not IsNumeric(txtQty.Text) Then
            MsgBox("Please enter a valid number for quantity.")
            Exit Sub
        End If
        Try
            Dim sql As String = "INSERT INTO TblBooks ([BookID], [Title], [Author], [Category], [Quantity])" &
                  "VALUES (@BookID, @Title, @Author, @Category, @Quantity)"
            Dim cmd As New OleDb.OleDbCommand
            Dim i As Integer
            con.Open()
            cmd.CommandText = sql
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@BookID", txtBookId.Text)
            cmd.Parameters.AddWithValue("@Title", txtTitle.Text)
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text)
            cmd.Parameters.AddWithValue("@Category", cmbCategory.Text)
            cmd.Parameters.AddWithValue("@Quantity", CInt(txtQty.Text))
            i = cmd.ExecuteNonQuery()
            MsgBox("Book added successfully")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub dgvBooks_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellContentClick
        Me.Text = dgvBooks.CurrentRow.Cells(0).Value
        txtBookId.Text = dgvBooks.CurrentRow.Cells(0).Value
        txtTitle.Text = dgvBooks.CurrentRow.Cells(1).Value
        txtAuthor.Text = dgvBooks.CurrentRow.Cells(2).Value
        cmbCategory.Text = dgvBooks.CurrentRow.Cells(3).Value
        txtQty.Text = dgvBooks.CurrentRow.Cells(4).Value
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            Dim i As Integer
            con.Open()
            sql = "UPDATE TblBooks SET Title='" & txtTitle.Text & "', Author='" & txtAuthor.Text & "', Category='" & cmbCategory.Text & "', Quantity='" & txtQty.Text & "' WHERE BookID='" & txtBookId.Text & "';"
            cmd.Connection = con
            cmd.CommandText = sql
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MsgBox("Book Updated Successfully")
            Else
                MsgBox("Failed to Update Book")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Try
            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            Dim i As Integer
            con.Open()
            sql = "DELETE * FROM TblBooks WHERE BookID='" & txtBookId.Text & "';"
            cmd.Connection = con
            cmd.CommandText = sql
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MsgBox("Book Deleted Successfully")
            Else
                MsgBox("Failed to Delete Book")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnClr_Click(sender As Object, e As EventArgs) Handles btnClr.Click
        txtAuthor.Clear()
        txtBookId.Clear()
        txtTitle.Clear()
        cmbCategory.SelectedIndex = -1
        txtQty.Clear()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim query As String
            con.Open()
            If txtSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by title" Then
                query = "SELECT * FROM TblBooks WHERE Title LIKE  " & txtSearch.Text & ";"
            ElseIf txtSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by author" Then
                query = "SELECT * FROM  TblBooks  WHERE Author LIKE  " & txtSearch.Text & ";"
            ElseIf txtSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by category" Then
                query = "SELECT * FROM TblBooks  WHERE Category LIKE  " & txtSearch.Text & ";"
            ElseIf txtSearch.Text = "" And cmbSearchBy.SelectedItem = "Search by book ID" Then
                query = "SELECT * FROM TblBooks WHERE BookID LIKE  " & txtSearch.Text & ";"
            Else
                MsgBox("Please enter a search term and select a search criteria.")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try


    End Sub

    Private Sub nudQty_ValueChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        Dim qty As Integer
        qty = Val(txtQty.Text)
    End Sub


End Class