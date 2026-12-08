Imports System
Imports System.ComponentModel

Module Program
    Sub Main(args As String())
        Dim age As Integer = 20
        Dim age2 = 42
        Dim soorten As Decimal

        Dim a As Integer = 0
        Dim b As Integer = 3
        Dim Result As Integer '= a / b

        Dim text As Char
        Dim isOld As Boolean = True
        Dim str As String = Nothing
        str = Console.ReadLine()

        Console.WriteLine(Result)



        If a < 3 Then
            Console.WriteLine("True")
        End If

        Select Case b
            Case 3
                Console.WriteLine("Drie")
            Case 4
                Console.WriteLine("Vier")
            Case Else
                Console.WriteLine("Anders")
        End Select

        For i As Integer = 1 To 10

            If i = 5 Then
                'Continue For
                Exit For
            End If
            Console.WriteLine(i)

        Next

        ' 0 of meer keer
        'While a < 10

        'End While

        '' 1 of meer keer
        'Do

        'Loop While a < 20

        Dim array As Integer() = New Integer(10) {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11}
        Dim array2(10) As Integer
        'array(0) = 5
        'array2(10) = 42


        Dim matrix As Integer(,) = New Integer(2, 3) {{1, 2, 3, 4}, {5, 6, 7, 8}, {9, 10, 11, 12}}

        Dim kubus As Integer(,,) = New Integer(3, 3, 3) {}

        kubus(0, 1, 2) = 42


        For idx = 0 To array.Length - 1
            Dim val As Integer = array(idx)
            Console.WriteLine(val)
        Next

        For Each val As Integer In array
            Console.WriteLine(val)
        Next

        Dim list As List(Of Integer) = New List(Of Integer)(2)
        list.AddRange({1, 2, 3, 4, 5})
        Console.WriteLine(list.Count)
        list.Add(6)
        Console.WriteLine(list(3))


        Dim dict As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
        dict.Add("een", 42)

        Console.WriteLine(dict("een"))

        '  Console.WriteLine(array2(10))
    End Sub
End Module
