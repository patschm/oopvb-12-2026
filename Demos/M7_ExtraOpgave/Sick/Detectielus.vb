Imports System
Imports System.Collections.Generic
Imports Standaarden

Public Delegate Sub SignalHandler()


Public Class Detectielus

    Public Event Detect As SignalHandler
    Private devices As List(Of IDevice) = New List(Of IDevice)()

    Public Sub Connect(ByVal del As SignalHandler)
        AddHandler Detect, del
    End Sub

    Public Sub Connect(ByVal device As IDevice)
        devices.Add(device)
    End Sub

    Public Sub Detecteer()
        Console.WriteLine("De detectielus detecteert iets")
        ' RaiseEvent controleert zelf of er luisteraars zijn (zoals Detect?.Invoke() in C#)
        RaiseEvent Detect()

        For Each dev As IDevice In devices
            dev.Activate()
        Next
    End Sub
End Class
