Imports System.Data.OleDb
Public Class Users
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")

    Private Sub Users_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadUsers()
    End Sub
    Private Sub loadUsers()
        Try
            Dim sql As String
            sql = "SELECT" &
                " s.[StudentID]," &
                " s.[fullName]," &
                "(SELECT COUNT(*) FROM TblBorrowing WHERE [StudentName] = s.[FullName]) AS [Total Borrowings], " &
                "(SELECT COUNT(*) FROM TblBorrowing WHERE [StudentName] = s.[FullName] AND [Status] = 'Borrowed') AS [Currently Borrowed]" &
                "FROM TblStudents s"


            Dim cmd As New OleDb.OleDbCommand
            Dim da As New OleDbDataAdapter(cmd)
            Dim dt As New DataTable()
            con.Open()
            cmd.CommandText = sql
            cmd.Connection = con
            da.Fill(dt)
            dgvUsers.DataSource = dt
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        loadUsers()
    End Sub
End Class