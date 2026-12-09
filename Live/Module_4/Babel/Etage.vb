Public Class Etage
    Property EtageNummer = 0
    ' Shared is een gedeeld member
    ' Geen enkele instantie van Etage kan claimen dat elevator van hem is
    ' Me.elevator heeft geen betekenis meer (elevator is een instance member)
    ' Om te benaderen moet je de class naam gebruiken (elevator is een class member)
    Private Shared elevator As New Lift()

    Sub CallElevator()
        elevator.Call(EtageNummer)
    End Sub
    Sub ShowStatus()
        Console.WriteLine($"De lift is op de {Etage.elevator.HuidigeEtage}e verdieping")

    End Sub
End Class
