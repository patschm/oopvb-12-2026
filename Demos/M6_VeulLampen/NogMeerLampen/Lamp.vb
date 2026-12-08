Imports System

Friend MustInherit Class Lamp
    Protected _intensiteit As Integer = 300
    Public Property Kleur As ConsoleColor = ConsoleColor.Cyan

    Public Property Intensiteit As Integer
        Get
            Return _intensiteit
        End Get
        Set(ByVal value As Integer)
            If value >= 0 AndAlso value < 2000 Then
                _intensiteit = value
            Else
                Console.WriteLine($"Ongeldige waarde {value}")
            End If
        End Set
    End Property


    ' Met Overridable maak ik dit gedrag polymorf-ready
    Public Overridable Sub Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De lampp is nu aan en brand met {Intensiteit} lumen")
    End Sub

    ' Met MustOverride MOET een afgeleide class een Overrides doen.
    Public MustOverride Sub Uit()
    '{
    '    Console.ResetColor()
    '    Console.WriteLine("De lamp is nu uit.")
    '}
End Class
