Public Class Brian
    Inherits Employee
    Sub KanAllesEenBeetje()
        Console.WriteLine("Brian doet vanalles een beetje")
    End Sub

    Public Overrides Sub Works()
        KanAllesEenBeetje()
    End Sub
End Class
