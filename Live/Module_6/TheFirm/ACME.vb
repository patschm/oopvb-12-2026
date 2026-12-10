Public Class ACME
    Private _werknemers As New List(Of IContract)

    Sub Hire(employee As IContract)
        _werknemers.Add(employee)
    End Sub

    Sub StartProducing()
        Console.WriteLine("ACME starts producing...")
        For Each emp As IContract In _werknemers
            emp.Werk()
        Next
    End Sub
End Class

' De interface is een contract om interactie tussen verschillende objecet
' te ONTKOPPELEN (can-do)
Public Interface IContract
    Sub Werk()
End Interface
