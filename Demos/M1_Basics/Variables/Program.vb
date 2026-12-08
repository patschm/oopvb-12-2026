Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim age As Integer = 42
        Dim name As String
        name = "Patrick"
        Dim isMale As Boolean = True

        ' Een los blok { } bestaat niet in VB; If True geeft hetzelfde bereik (scope)
        If True Then
            Dim salary As Single
        End If

        ' age = age + 2

        Console.WriteLine(isMale)

        ' VB kent geen ++, dus eerst ophogen en dan afdrukken
        age += 1
        Console.WriteLine(age)
        Console.WriteLine(age)

        Dim res As Single = 3 / 4.0F
        Console.WriteLine(res)

        Dim a As Integer = 1  ' 0001
        Dim b As Integer = 2  ' 0010

        Dim c As Integer = a Xor b

        Console.WriteLine(c)


        Dim d As Boolean = (a = b)


        Dim x As Integer? = Nothing

        Dim y As Integer = If(x, 100)

        Dim first As String = Nothing

        Console.WriteLine(first?.Length)


        Dim waarde As Long = 100_000_000_000L
        ' CInt geeft hier een OverflowException (C# knipt de bits gewoon af),
        ' daarom de onderste 4 bytes van de Long zelf pakken
        Dim w2 As Integer = BitConverter.ToInt32(BitConverter.GetBytes(waarde), 0)

        Console.WriteLine(w2)

        Dim isInt As Boolean = TypeOf CObj(w2) Is Integer
        ' int w3 = waarde as int; (kan niet: TryCast werkt alleen op referentietypes)


    End Sub

End Module
