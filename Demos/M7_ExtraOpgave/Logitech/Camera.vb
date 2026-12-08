Imports System
Imports Standaarden

Public Class Camera
    Implements IDevice

    Public Sub Activate() Implements IDevice.Activate
        Start()
    End Sub

    Public Sub Start()
        Console.WriteLine("De camera start de live stream")
    End Sub
End Class
