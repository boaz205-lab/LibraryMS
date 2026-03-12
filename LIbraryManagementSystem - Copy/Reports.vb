Imports System.Data.OleDb

Public Class Reports
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")

    Private Sub btnGenerateRep_Click(sender As Object, e As EventArgs) Handles btnGenerateRep.Click
        Dim sql As String = ""
        Select Case cmbRepType.SelectedItem.ToString
            Case "All Borrowing Records" 'all records
                sql = "SELECT * FROM TblBorrowing"
            Case "Currently Borrowed" 'borrowed
                sql = "SELECT * FROM TblBorrowing WHERE Status = 'Borrowed'"
            Case "Returned" 'returned
                sql = "SELECT * FROM TblBorrowing WHERE Status = 'Returned'"
        End Select
        Try
            Dim cmd As New OleDb.OleDbCommand
            Dim dt As New DataTable()
            Dim da As New OleDbDataAdapter
            cmd.CommandText = sql
            cmd.Connection = con
            da.SelectCommand = cmd
            con.Open()
            da.Fill(dt)
            dgvReps.DataSource = dt
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub
End Class
