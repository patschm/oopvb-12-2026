Imports Standaarden

Public Class Valkuil
    Implements IDevice
    Sub Open()
        Console.WriteLine("De valkuil opent en scherpe spiezen richten zich naar boven")
    End Sub

    Public Sub Activate() Implements IDevice.Activate
        Open()
    End Sub
End Class
