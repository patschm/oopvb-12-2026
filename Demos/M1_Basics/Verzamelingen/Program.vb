Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Text

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim array As Integer()
        array = New Integer() {1, 2, 3, 4, 5, 6, 7, 8, 9, 10}
        array(0) = 1
        array(1) = 2
        array(2) = 3

        Console.WriteLine(array(2))

        ' In VB geef je bij New de hoogste index op, niet het aantal: (1, 2) is 2 x 3
        Dim matrix As Integer(,) = New Integer(1, 2) {{1, 2, 3}, {4, 5, 6}}

        Console.WriteLine(matrix(0, 1))

        ' 5 plaatsen (index 0 t/m 4), de binnenste arrays zijn nog Nothing
        Dim jagged As Integer()() = New Integer(4)() {}
        jagged(0) = New Integer() {1, 2, 3, 4}
        jagged(1) = New Integer() {1, 2, 3, 4, 5, 6, 7, 8, 9}

        For i As Integer = 0 To array.Length - 1
            Dim tmp As Integer = array(i)
            Console.WriteLine(tmp)
        Next

        For Each tmp As Integer In array
            Console.WriteLine(tmp)
        Next

        Dim list As List(Of Integer) = New List(Of Integer)()

        list.AddRange(New Integer() {1, 2, 3})
        list.Add(2)

        Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
        dictionary.Add("een", 1)
        dictionary.Add("twee", 2)

        Console.WriteLine(dictionary("twee"))



        Dim watch As Stopwatch = New Stopwatch()
        watch.Start()
        'Dim data As String = ""
        Dim data As StringBuilder = New StringBuilder()

        For i As Integer = 0 To 1_000_000 - 1
            ' data &= i.ToString()
            data.Append(i.ToString())
        Next
        watch.Stop()
        Console.WriteLine(watch.Elapsed)

    End Sub

End Module
