Imports System

Friend Delegate Function MathDel(ByVal a As Integer, ByVal b As Integer) As Integer

Friend Module Program

    Public Sub Main(ByVal args As String())
        ' 2002/2003. Framework 1.0/1.1
        Dim m1 As MathDel = New MathDel(AddressOf Add)
        Dim result As Integer = m1(1, 2)

        ' 2005. Framework 2.0
        Dim m2 As MathDel = AddressOf Add
        result = m2(2, 3)

        ' In C# een anonieme methode (delegate), in VB een Function zonder naam (lambda)
        Dim c As Integer = 100
        Dim m3 As MathDel = Function(ByVal a As Integer, ByVal b As Integer) As Integer
                                Return a + b + c
                            End Function

        result = m3(3, 4)


        ' 2007/2008. Framework 3.0/3.5
        ' delegate is => (goes to)
        Dim m4a As MathDel = Function(ByVal a As Integer, ByVal b As Integer) As Integer
                                 Return a + b
                             End Function

        Dim m4 As MathDel = Function(a, b) a + b

        result = m4(4, 5)

        ' Procedure
        Dim a1 As Action(Of String) = AddressOf DoeIets
        a1("Hoi")

        a1 = Sub(obj) Console.WriteLine($"Wederom {obj}")
        a1("hoi")

        ' Funtions

        Dim m5 As Func(Of Integer, Integer, Integer) = AddressOf Add

        result = m5(5, 6)



        Console.WriteLine(result)


        ' 2018
        ' VB kent geen lokale functies (local functions), dus een Function-lambda in een variabele
        Dim TelOp As Func(Of Integer, Integer, Integer) = Function(ByVal a As Integer, ByVal b As Integer) As Integer
                                                              Return a + b
                                                          End Function

    End Sub

    Private Sub DoeIets(ByVal obj As String)
        Console.WriteLine(obj)
    End Sub

    Private Function Add(ByVal a As Integer, ByVal b As Integer) As Integer
        Return a + b
    End Function

End Module
