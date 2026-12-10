Public Class Remco
    Inherits Employee
    Sub SnelleCodeTypen()
        Console.WriteLine("Remco typt heeeeel snel code")
    End Sub

    Public Overrides Sub Works()
        SnelleCodeTypen()
    End Sub
End Class
