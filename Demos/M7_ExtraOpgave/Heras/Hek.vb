Imports System
Imports Standaarden

Public Class Hek
    Implements IDevice

    Public Sub Activate() Implements IDevice.Activate
        Open()
    End Sub

    Public Sub Open()
        Console.WriteLine("Het hek gaar open")
    End Sub
End Class
