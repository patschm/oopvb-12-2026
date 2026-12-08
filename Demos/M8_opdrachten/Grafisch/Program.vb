Imports System
Imports System.Drawing
Imports System.Windows.Forms

Friend Module Program

    ''' <summary>
    '''  The main entry point for the application.
    ''' </summary>
    <STAThread()>
    Public Sub Main()
        Dim f1 As Form = New Form()
        f1.Text = "Hello World"
        f1.Width = 800
        f1.Height = 600

        Dim b1 As Button = New Button()
        b1.Text = "Click me!"
        b1.Width = 140
        b1.Height = 60
        b1.Location = New Point(100, 200)

        f1.Controls.Add(b1)

        AddHandler b1.Click, AddressOf SetRed
        AddHandler b1.Click, AddressOf SetButtonGreen

        f1.ShowDialog()
    End Sub

    Private Sub SetButtonGreen(ByVal sender As Object, ByVal e As EventArgs)
        Dim button As Button = TryCast(sender, Button)
        button.BackColor = Color.Green
    End Sub

    Private Sub SetRed(ByVal sender As Object, ByVal e As EventArgs)
        Dim button As Button = TryCast(sender, Button)
        button.Parent.BackColor = Color.Red
    End Sub

End Module
