Imports Standaarden

Public Class Detectielus
    Private actions As ActionHandler
    Public Event Detect As ActionHandler
    Private devices As New List(Of IDevice)
    Private delegates As New List(Of ActionHandler)

    Public Sub Connect(action As ActionHandler)
        actions = [Delegate].Combine(actions, action)
        delegates.Add(action)
    End Sub
    Public Sub Connect(device As IDevice)
        devices.Add(device)
    End Sub

    Sub Detecteert()
        Console.WriteLine("Hmmm, ik zie boze cursisten")
        Console.WriteLine("Via rauwe delegates")
        actions()
        Console.WriteLine(New String("=", 80))
        Console.WriteLine("Via events")
        RaiseEvent Detect()
        Console.WriteLine(New String("=", 80))
        Console.WriteLine("Via interfaces")
        For Each device In devices
            device.Activate()
        Next
        Console.WriteLine(New String("=", 80))
        Console.WriteLine("Via zelf geactiveerde delegates")
        For Each del In delegates
            del()
        Next
        Console.WriteLine(New String("=", 80))

    End Sub
End Class
