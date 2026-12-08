Module Program
    Sub Main(args As String())
        ToonGetal(43)
        Dim uitkomst = TelOp(3.5, 4.2)
        uitkomst = TelOp(4, 5, 6, 7, 8)
        ToonGetal(uitkomst)

        Dim x = 10

        ToonGetal(x)
        DoeIets(x)
        ToonGetal(x)
    End Sub

    Private Sub DoeIets(ByRef y As Integer)
        y = 200
    End Sub

    ' Procedure
    Sub ToonGetal(Optional number As Integer = 42)
        Console.WriteLine($"Het getal is {number}")
    End Sub
    Sub ToonGetal(number As Single)
        Console.WriteLine($"Het getal is {number}")
    End Sub
    ''' <summary>
    ''' Telt twee getallen op
    ''' <code>
    ''' Dim result = TelOp(3,4)
    ''' </code>
    ''' </summary>
    ''' <param name="a">Getal a</param>
    ''' <param name="b">Getal b</param>
    ''' <returns></returns>
    ' Function
    Function TelOp(a As Integer, b As Integer) As Integer
        Return a + b
    End Function

    Function TelOp(a As Integer, b As Integer, c As Integer) As Integer
        Return a + b + c
    End Function

    Function TelOp(ParamArray a As Integer()) As Integer
        Return a.Sum()

    End Function
    ' Overload
    Function TelOp(a As Single, b As Single) As Single
        Return a + b
    End Function
End Module
