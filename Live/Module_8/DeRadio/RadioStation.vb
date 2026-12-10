Public Delegate Sub OntvangstMethode(msg As String)

Public Class RadioStation

    Public Event Message As OntvangstMethode

    Sub Broadcast()
        Console.WriteLine("We gaan beginnen")
        'If Not Subscribers = Nothing Then
        RaiseEvent Message("Hallo luisteraars")
        'End If

    End Sub
End Class
