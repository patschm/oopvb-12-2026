Delegate Function Berekening(a As Integer, b As Integer) As Integer

Module Program
    Sub Main(args As String())
        Dim d1 As Berekening = New Berekening(AddressOf Telop)
        Dim result = d1(1, 2)
        Dim d2 As New Berekening(AddressOf Telop)
        result = d2.Invoke(2, 3)

        Dim d3 As Berekening = AddressOf Telop
        result = d3(3, 4)

        Dim c = 1000

        ' Lambda. Gevolg van inline functions
        Dim d4 As Berekening = Function(a, b) a + b + c
        result = d4(5, 6)
        ' Procedures
        Dim a1 As Action(Of String) = AddressOf Console.WriteLine

        a1("Hoi")
        ' Functions
        Dim f1 As Func(Of Integer, Integer, Integer) = AddressOf Telop
        result = f1(20, 30)
        ' Predicate
        Dim f2 As Func(Of Integer) = Function() 42
        result = f2()

        Console.WriteLine(result)
        Dim list As New List(Of Integer) From {1, 2, 3, 4, 5, 6, 7, 8, 9}

        For Each nr In list.Where(Function(nr2) nr2 > 6)
            Console.WriteLine(nr)
        Next

        Console.WriteLine(result)
    End Sub

    Function Telop(a As Integer, b As Integer)
        Return a + b
    End Function
    Function GetallenGroterDan5(nr As Integer) As Boolean
        Return nr > 5
    End Function
    Function GetallenKleinerDan5(nr As Integer) As Boolean
        Return nr < 5
    End Function
End Module
