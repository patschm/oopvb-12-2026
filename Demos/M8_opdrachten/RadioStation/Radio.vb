Imports System

Friend Delegate Sub OntvangstDel(ByVal msg As String)

Friend Class Radio
    Public Event subscribers As OntvangstDel

    Public Sub Broadcast()
        Console.WriteLine("We gaan uitzenden")
        RaiseEvent subscribers("Hallo luisteraars")
    End Sub
End Class
