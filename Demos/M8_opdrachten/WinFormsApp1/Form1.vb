Imports System

Public Class Form1

    Public Sub New()
        InitializeComponent()
    End Sub

    ' In VB koppel je de event met Handles aan het control (C# doet dat in de Designer met +=)
    Private Sub button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles button1.Click
        label1.Text = textBox1.Text
    End Sub

End Class
