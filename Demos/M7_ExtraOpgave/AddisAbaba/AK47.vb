Imports System
Imports Standaarden

Public Class AK47
    Implements IDevice

    Public Sub Activate() Implements IDevice.Activate
        Schiet()
    End Sub

    Public Sub Schiet()
        Console.WriteLine("De AK47 maait overlevenden neer")
    End Sub
End Class
