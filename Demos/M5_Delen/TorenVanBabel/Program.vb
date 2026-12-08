Imports System

Friend Module Program

    Public Sub Main(ByVal args As String())
        Console.WriteLine("Oerknal")

        Dim flat As Etage() = New Etage(49) {}
        For i As Integer = 0 To flat.Length - 1
            flat(i) = New Etage With {.EtageNummer = i}
        Next

        flat(34).RoepLift()


        For Each et As Etage In flat
            et.ToonLiftStatus()
        Next

        'flat = Nothing

        'Console.WriteLine(Etage.lift.CurrentFloor)
        'Etage.lift = Nothing

    End Sub

End Module
