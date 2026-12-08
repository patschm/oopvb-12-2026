Imports System
Imports System.Collections.Generic

Friend Class ACME

    Private werknemers As List(Of IContract) = New List(Of IContract)()

    Public Sub Hire(ByVal werknemer As IContract)
        werknemers.Add(werknemer)
    End Sub

    Public Sub Fire(ByVal werknemer As IContract)
        werknemers.Remove(werknemer)
    End Sub

    Public Sub Start()
        Console.WriteLine("ACME gaat produceren.")
        Console.Beep(2000, 1000)
        For Each wn As IContract In werknemers
            wn.Werk()
        Next

    End Sub
End Class
