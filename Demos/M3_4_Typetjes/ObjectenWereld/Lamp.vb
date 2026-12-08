Imports System

' Blauwdruk van een lamp
Friend Class Lamp
    ' Eigenschappen definieer je in fields
    ' By default zijn alle members private
    Private _intensiteit As Integer = 300
    'Private _kleur As ConsoleColor = ConsoleColor.Gray


    ' Encapsulation. Caveman style want in dotnet doen we dit met properties
    'Public Sub SetIntensiteit(ByVal intensiteit As Integer)
    '    If intensiteit >= 0 AndAlso intensiteit < 2000 Then
    '        _intensiteit = intensiteit
    '    Else
    '        Console.WriteLine($"Ongeldige waarde {intensiteit}")
    '    End If
    'End Sub
    'Public Function GetIntensiteit() As Integer
    '    Return _intensiteit
    'End Function


    ' Auto generating property. Genereert zijn eigen private field
    Public Property Kleur As ConsoleColor = ConsoleColor.Gray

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

    ' Gedrag definieer je in functions/procedures. In deze specifieke sitiuatie noemen we die METHODS
    Public Sub Aan()
        Console.BackgroundColor = Kleur
        Console.WriteLine($"De lampp is nu aan en brand met {Intensiteit} lumen")
        ' Console.ResetColor()
    End Sub

    Public Sub Uit()
        Console.ResetColor()
        Console.WriteLine("De lamp is nu uit.")
    End Sub

    ' Construction.
    ' Het doel is om FIELDS een initiele waarde te geven
    ' VB is niet hoofdlettergevoelig: parameter "kleur" en property "Kleur" zijn dezelfde naam,
    ' dus met Me. aangeven dat we de property bedoelen
    Public Sub New(ByVal kleur As ConsoleColor, ByVal intensiteit As Integer)
        Me.Kleur = kleur
        Me.Intensiteit = intensiteit
    End Sub

    Public Sub New() ': this(ConsoleColor.Yellow, 200)
        ' Me.New(ConsoleColor.Yellow, 200)

    End Sub
End Class
