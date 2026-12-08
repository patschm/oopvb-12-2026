Imports System

Friend Delegate Function MathDel(ByVal x As Integer, ByVal y As Integer) As Integer

Friend Class WillemKlein
    Public Sub RekenUit(ByVal fun As MathDel, ByVal u As Integer, ByVal v As Integer)
        Console.WriteLine("Willem Klein begint te rekenen...")

        Dim result As Integer = fun(u, v)

        Console.WriteLine($"Willem kraait: Het antwoord is {result}")
    End Sub
End Class
