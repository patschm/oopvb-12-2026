Imports Standaarden

Public Class Camera
    Implements IDevice
    Sub Start()
        Console.WriteLine("De camera start de live stream")
    End Sub

    Public Sub Activate() Implements IDevice.Activate
        Start()
    End Sub
End Class
