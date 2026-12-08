Imports System
Imports Standaarden

Public Class Valkuil
    Implements IDevice

    Public Sub Activate() Implements IDevice.Activate
        Open()
    End Sub

    Public Sub Open()
        Console.WriteLine("De valkuil opent en scherpe spiezen wordt zichtbaar")
    End Sub
End Class
