Imports System

Friend Class Etage
    ' Shared betekent dat dit field gedeeld is door alle etage objecten
    ' Shared members worden ook wel class members genoemd
    ' Niet shared members worden instance members genoemd
    Public Shared lift As Lift = New Lift()
    Public Property EtageNummer As Integer = 0

    Public Sub RoepLift()
        lift.CallLift(EtageNummer)
    End Sub

    Public Sub ToonLiftStatus()
        'Console.WriteLine(Me.EtageNummer)
        Console.WriteLine($"De lift staat op de {Etage.lift.CurrentFloor}e verdieping")
    End Sub

End Class
