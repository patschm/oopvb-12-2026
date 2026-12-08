Imports System
Imports System.Diagnostics
Imports System.Linq

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim res As Double = TelOp(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15)
        Console.WriteLine(res)

        ToonWelkomsScherm()
        Dim a As Double = GeefEenGetal(labeltext:="Give number")
        Dim b As Double = GeefEenGetal("B")
        Dim bla As Double = TelOp(a, b)
        ToonResultaat(bla)
        ToonAfscheidsScherm()
    End Sub

    ''' <summary>
    ''' Toont het afscheidsscherm
    ''' <code>
    ''' ToonAfscheidsScherm()
    ''' </code>
    ''' </summary>
    Private Sub ToonAfscheidsScherm()
        Console.WriteLine("Nou! Tot ziens maar weer")
    End Sub


    ' Procedure
    ''' <summary>
    ''' Toont welkomsscherm
    ''' </summary>
    Private Sub ToonWelkomsScherm()
        Console.ForegroundColor = ConsoleColor.Red
        Console.WriteLine("Welkom rekenwonder.")
        Console.ResetColor()
    End Sub

    Private Function GeefEenGetal(Optional ByVal label As String = "A", Optional ByVal labeltext As String = "Geeft getal") As Double
        Dim value As Integer
        Dim gelukt As Boolean
        Do
            Console.WriteLine($"{labeltext} {label}")
            Dim sGetal As String = Console.ReadLine()
            gelukt = ConvertInput(sGetal, value)
            If Not gelukt Then
                Console.WriteLine("Foutieve invoer")
            End If
        Loop Until gelukt
        Return value
    End Function

    ' out bestaat niet in VB: ByRef doet hetzelfde (de aanroeper geeft een variabele mee)
    Private Function ConvertInput(ByVal sGetal As String, ByRef nummer As Integer) As Boolean
        nummer = 0
        Try
            nummer = Integer.Parse(sGetal)
            Return True
        Catch e As Exception
            Debug.WriteLine(e)
        End Try
        Return False
    End Function

    ''' <summary>
    ''' Telt twee integers op
    ''' </summary>
    ''' <param name="a">Eerste getal</param>
    ''' <param name="b">Tweede getal</param>
    ''' <returns>De som van de twee getallen</returns>
    Private Function TelOp(ByVal a As Integer, ByVal b As Integer) As Integer
        Console.WriteLine("We gaan optellen...")
        Return a + b
    End Function

    ' Overload
    Private Function TelOp(ByVal a As Double, ByVal b As Double) As Double
        Return a + b
    End Function

    Private Function TelOp(ByVal ParamArray getallen As Double()) As Double
        Return getallen.Sum()
    End Function

    Private Sub ToonResultaat(ByVal result As Integer)
        Console.WriteLine($"Het resultaat is {result}")
    End Sub

    Private Sub ToonResultaat(ByVal result As Double)
        Console.WriteLine($"Het resultaat is {result}")
    End Sub

End Module
