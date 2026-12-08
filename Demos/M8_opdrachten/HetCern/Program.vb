Imports System

' In C# staat deze code los in het bestand (top-level statements).
' In VB hoort het in een Sub Main.
Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim willem As WillemKlein = New WillemKlein()
        Dim simon As SimonVDMeer = New SimonVDMeer()

        willem.RekenUit(AddressOf simon.Add, 4, 5)
        willem.RekenUit(AddressOf simon.Subtract, 4, 5)

        ' Type varnaam = initialisatie
        Dim del As MathDel = AddressOf simon.Add
        ' VB heeft geen += voor delegates (alleen voor events), dus Delegate.Combine
        del = DirectCast([Delegate].Combine(del, New MathDel(AddressOf simon.Add)), MathDel)
        del = DirectCast([Delegate].Combine(del, New MathDel(AddressOf simon.Subtract)), MathDel)
        del = DirectCast([Delegate].Combine(del, New MathDel(AddressOf simon.Add)), MathDel)
        del = DirectCast([Delegate].Combine(del, New MathDel(AddressOf simon.Subtract)), MathDel)

        For Each item As [Delegate] In del.GetInvocationList()
            Console.WriteLine(item.Method.Name)
        Next


        Dim result As Integer = del.Invoke(1, 2)
        Console.WriteLine(result)
    End Sub

End Module
