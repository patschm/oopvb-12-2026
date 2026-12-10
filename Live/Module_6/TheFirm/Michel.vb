Public Class Michel
    Inherits Employee
    Sub KanVanallesEenNiets()
        Console.WriteLine("Michel kan iets")

    End Sub

    Public Overrides Sub Works()
        KanVanallesEenNiets()
    End Sub
End Class
