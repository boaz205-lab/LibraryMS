Imports System.Data.OleDb
Imports Mysqlx.XDevAPI.Common


Public Class LoginForm
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADMIN\OneDrive\Documents\LibraryManagementSystem\LibraryManagementSystemDB1.accdb")
    Private Sub btnTabLogin_Click(sender As Object, e As EventArgs) Handles btnTabLogin.Click
        pnlLogin.Visible = True
        pnlRegister.Visible = False
        btnTabLogin.BackColor = Color.FromArgb(70, 130, 180)
        btnTabLogin.ForeColor = Color.White
        btnTabRegister.BackColor = Color.FromArgb(208, 220, 232)
        btnTabRegister.ForeColor = Color.FromArgb(0, 51, 102)
        pnlTabLine.Left = 40 'UNDERLINE MOVES TO LOGIN BUTTON
    End Sub
    Private Sub btnTabRegister_Click(sender As Object, e As EventArgs) Handles btnTabRegister.Click
        pnlLogin.Visible = False
        pnlRegister.Visible = True
        btnTabRegister.BackColor = Color.FromArgb(70, 130, 180)
        btnTabRegister.ForeColor = Color.White
        btnTabLogin.BackColor = Color.FromArgb(208, 220, 232)
        btnTabLogin.ForeColor = Color.FromArgb(0, 51, 102)
        pnlTabLine.Left = 245 'UNDERLINE MOVES TO REGISTER BUTTON
    End Sub
    Private Sub btnLogin_click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblLoginStatus.Text = ""

        Dim StudentName As String = txtLoginName.Text.Trim()
        Dim StudentID As String = txtLoginID.Text.Trim()

        If StudentName = "" OrElse StudentID = "" Then
            lblLoginStatus.Text = "Invalid credentials."
            Return
        End If
        Try

            Dim sql As String
            Dim cmd As New OleDb.OleDbCommand
            con.Open()
            sql = "SELECT FullName FROM TblStudents WHERE [fullName] = @fullName AND [StudentID] = @StudentID"
            cmd.Parameters.AddWithValue("@fullName", StudentName)
            cmd.Parameters.AddWithValue("@StudentID", StudentID)
            cmd.CommandText = sql
            cmd.Connection = con
            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                lblLoginStatus.ForeColor = Color.Green
                lblLoginStatus.Text = $"Welcome, {result.ToString()}!"
                Dim mainForm As New MDIParent()
                mainForm.CurrentUser = txtLoginName.Text
                mainForm.CurrentID = txtLoginID.Text
                mainForm.Show()
                Me.Hide()
            Else
                lblLoginStatus.ForeColor = Color.Red
                lblLoginStatus.Text = "Incorrect username or password."
            End If
        Catch ex As Exception
            lblLoginStatus.ForeColor = Color.Red
            lblLoginStatus.Text = $"Error: {ex.Message}"
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim fullName As String = txtRegFname.Text.Trim()
        Dim studentID As String = txtRegID.Text.Trim()
        Dim email As String = txtRegEmail.Text.Trim()

        'Validation
        If fullName = "" OrElse studentID = "" OrElse email = "" Then
            MsgBox("All fields are required")
            Return
        End If

        con.Open()
        'Check if the username is taken
        Dim sql As String
        Dim cmd As New OleDb.OleDbCommand
        sql = "SELECT COUNT(*) FROM TblStudents WHERE [Username] = @username"
        cmd.CommandText = sql
        cmd.Connection = con
        'Inserting new student

        sql = "INSERT INTO TblStudents ([StudentID], [fullName], [Email])" &
        "VALUES(@studentID, @fullName, @email)"
        cmd.Connection = con
        cmd.CommandText = sql
        cmd.Parameters.AddWithValue("@studentID", studentID)
        cmd.Parameters.AddWithValue("@fullName", fullName)
        cmd.Parameters.AddWithValue("@email", email)
        cmd.ExecuteNonQuery()
        MsgBox("User added successfully. Please login")
        txtRegFname.Clear()
        txtRegID.Clear()
        txtRegEmail.Clear()
        con.Close()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub lblLoginStatus_Click(sender As Object, e As EventArgs) Handles lblLoginStatus.Click
        Dim frm As New MDIParent
        frm.Show()
    End Sub
End Class