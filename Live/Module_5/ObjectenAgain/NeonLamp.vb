' Kan niet meer erfen van deze class
'NotInheritable Class NeonLamp
Class NeonLamp
    Inherits Lamp

    Property DisplayText As String

    ' Vanaf nu is hij niet meer overridable
    Public NotOverridable Overrides Sub Aan()
        'MyBase.Knipper()
        MyBase.Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De neonbak brandt met {Intensiteit} lumen en schreeuwt {DisplayText} de ruimte in")
        Console.ResetColor()
    End Sub

    Public Overrides Sub Uit()
        Console.WriteLine("Neon uit")
    End Sub
End Class
