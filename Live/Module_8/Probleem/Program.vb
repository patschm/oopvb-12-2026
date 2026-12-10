Option Strict On

Module Program
    Sub Main(args As String())
        'Dim a As Decimal = 1
        'Dim b As Decimal = 2
        Dim a As New Punt With {.X = 10, .Y = 20}
        Dim b As New Punt With {.X = 100, .Y = 200}
        Console.WriteLine($"a={a}, b={b}")
        Swap(Of Punt)(a, b)
        Console.WriteLine($"a={a}, b={b}")

        Console.WriteLine(b)
        ' pp = b
        DoeIets(b)
        Console.WriteLine(b)
    End Sub

    Private Sub Swap(ByRef aaaa As Integer, ByRef bbbb As Integer)
        Dim tmp As Integer = bbbb
        bbbb = aaaa
        aaaa = tmp
    End Sub
    Private Sub Swap(ByRef aaaa As Long, ByRef bbbb As Long)
        Dim tmp As Long = bbbb
        bbbb = aaaa
        aaaa = tmp
    End Sub
    Private Sub Swap(ByRef aaaa As Single, ByRef bbbb As Single)
        Dim tmp As Single = bbbb
        bbbb = aaaa
        aaaa = tmp
    End Sub
    Private Sub Swap(ByRef aaaa As Double, ByRef bbbb As Double)
        Dim tmp As Double = bbbb
        bbbb = aaaa
        aaaa = tmp
    End Sub
    Private Sub Swap(Of Tito)(ByRef aaaa As Tito, ByRef bbbb As Tito)
        Dim tmp As Tito = bbbb
        bbbb = aaaa
        aaaa = tmp
    End Sub

    Sub DoeIets(pp As Punt)
        pp.X = 20000
        pp.Y = 400000
    End Sub
End Module
