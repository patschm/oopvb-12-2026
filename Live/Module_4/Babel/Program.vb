Imports System

Module Program
    Sub Main(args As String())
        'DemoToren()
        DemoPunt()

    End Sub

    Private Sub DemoPunt()
        Dim p1 As New Punt With {.Y = 20, .X = 10}
        Dim p2 As New Punt With {.Y = 200, .X = 100}

        p1.Toon()
        p2.Toon()

        Dim p3 = p1 + p2
        p3.Toon()

        Console.WriteLine(p1 <> p2)
    End Sub

    Private Sub DemoToren()
        Dim toren As Etage() = New Etage(39) {}

        For idx = 0 To toren.Length - 1
            toren(idx) = New Etage() With {.EtageNummer = idx}
        Next


        toren(24).CallElevator()

        For Each el As Etage In toren
            el.ShowStatus()
        Next
    End Sub
End Module
