Imports System

' NotInheritable. Kan niet meer van deze class erfen.
Friend NotInheritable Class DimLicht
    Inherits Lamp

    ' Dim is een gereserveerd woord in VB, daarom heet de method hier Dimmen
    Public Sub Dimmen(ByVal amount As Integer)
        Intensiteit += amount
        Console.WriteLine($"Het dimicht is nu aan en brand met {Intensiteit} lumen")
    End Sub

    Public Overrides Sub Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"Het dimicht is nu aan en brand met {Intensiteit} lumen")
    End Sub

    Public Overrides Sub Uit()
        Console.ResetColor()
        Console.WriteLine("Het Dimlicht is nu uit.")
    End Sub
End Class
