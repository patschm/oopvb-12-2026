Imports Standaarden

Public Class Lamp
    Implements IDevice
    Sub Aan()
        Console.WriteLine("De lamp gaat aan")
    End Sub

    Public Sub Activate() Implements IDevice.Activate
        Aan()
    End Sub
End Class
