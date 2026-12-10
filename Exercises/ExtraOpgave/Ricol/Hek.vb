Imports Standaarden

Public Class Hek
    Implements IDevice
    Sub Open()
        Console.WriteLine("Het hek gaat open")
    End Sub

    Public Sub Activate() Implements IDevice.Activate
        Open()
    End Sub
End Class
