Imports System
Imports System.Threading.Channels

Friend Module Program

    Public Sub Main(ByVal args As String())
        If args.Length > 0 Then
            Console.WriteLine("Waar")
        ElseIf args.Length = 5 Then

        Else

        End If

        Dim x As Integer = 2

        Select Case x
            Case 0
                Console.WriteLine("nul")
            Case 1
                Console.WriteLine("een")
            Case 2
                Console.WriteLine("twee")

            Case Else
                Console.WriteLine("anders")
        End Select

        Dim s As Integer = 0
        Console.WriteLine("init")
        'For s As Integer = 1 To 10
        For s = 1 To 10
            If s = 5 Then Exit For
            Console.WriteLine(s)
            Console.WriteLine("Einde iteratie")
        Next
        Console.WriteLine(s)


        ' wordt 0 of meer keer uitgevoerd
        While s < 10
            s += 1
            Console.WriteLine($"While.... {s}")
        End While


        Dim name As String = Nothing

        ' Wordt 1 of meer keer uitgevoerd
        Do

            Console.WriteLine($"Do... {s}")
            s += 1
        Loop While s < 10
    End Sub

End Module
