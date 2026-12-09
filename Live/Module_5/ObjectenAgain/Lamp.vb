MustInherit Class Lamp
    Private _intensiteit As Integer = 200
    Property Kleur As ConsoleColor = ConsoleColor.Blue
    Property Intensiteit As Integer
        Get
            Return _intensiteit
        End Get
        Set(value As Integer)
            If (value >= 0 And value < 1000) Then
                _intensiteit = value
            End If
        End Set
    End Property

    ' Met overridable geef ik aan dat dit gedrag polymorf-ready is
    ' Overridable is optioneel polymorfisme
    Public Overridable Sub Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De lamp brandt met {Intensiteit} lumen")
        Console.ResetColor()
    End Sub
    Public MustOverride Sub Uit()

End Class
