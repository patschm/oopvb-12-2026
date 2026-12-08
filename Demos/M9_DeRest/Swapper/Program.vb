Imports System
Imports System.Collections
Imports System.Collections.Generic

Friend Module Program

    Public Sub Main(ByVal args As String())
        Dim lijst As Object() = New Object(4) {1, 2, 3, 4, 5}

        'Dim list As ArrayList = New ArrayList()
        'list.Add(1)
        'list.Add(2)
        'list.Add(3)
        'list.Add("4")

        Dim list As List(Of Integer) = New List(Of Integer)()
        list.Add(1)
        list.Add(2)
        list.Add(3)
        ' list.Add("4")

        For Each i As Integer In list
            Console.WriteLine(i)
        Next


        ' Generics
        Dim point As Point(Of Integer) = New Point(Of Integer) With {.X = 10, .Y = 20}
        Console.WriteLine(point)




        Dim a As Decimal = 10
        Dim b As Decimal = 20

        Console.WriteLine($"a={a}, b={b}")
        Swap(a, b)
        Console.WriteLine($"a={a}, b={b}")
    End Sub

    Private Sub Swap(Of T As IFormattable)(ByRef aa As T, ByRef bb As T)
        Dim tmp As T = aa
        aa = bb
        bb = tmp
    End Sub

    Private Sub Swap(ByRef aa As Double, ByRef bb As Double)
        Dim tmp As Double = aa
        aa = bb
        bb = tmp
    End Sub

    Private Sub Swap(ByRef aa As Single, ByRef bb As Single)
        Dim tmp As Single = aa
        aa = bb
        bb = tmp
    End Sub

    Private Sub Swap(ByRef aa As Long, ByRef bb As Long)
        Dim tmp As Long = aa
        aa = bb
        bb = tmp
    End Sub

    Private Sub Swap(ByRef aa As Integer, ByRef bb As Integer)
        Dim tmp As Integer = aa
        aa = bb
        bb = tmp
    End Sub

End Module
