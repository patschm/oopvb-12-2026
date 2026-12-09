Imports LingoGame

' Game logic for one Lingo game, built on top of the LingoGame library.
Public Class LingoRound

    Public Const WORD_LENGTH As Integer = 5
    Public Const MAX_ATTEMPTS As Integer = 5

    Private Shared ReadOnly _wordlist As String() = {"appel", "actie", "breed", "blind", "cadet", "creme",
                                      "deren", "dweil", "elven", "engel", "feest", "flora", "grote",
                                      "gebak", "hamer", "hoofd", "index", "icoon", "jawel", "japon",
                                      "kraan", "kleur", "licht", "laser", "motor", "markt", "nodig", "neven",
                                      "oases", "onwel", "polis", "preek", "quota", "quark", "ruzie", "schat",
                                      "treur", "typen", "uniek", "ultra", "vloer", "vorst", "wreed", "wazig",
                                      "xenon", "yacht", "yucca", "zomer", "zagen"}

    Public ReadOnly Property Guesses As New List(Of LingoWord)
    Public ReadOnly Property WordToBeGuessed As LingoWord
    Public ReadOnly Property IsGuessed As Boolean
    Public ReadOnly Property Status As String = ""

    Public ReadOnly Property Attempt As Integer
        Get
            Return Guesses.Count
        End Get
    End Property

    Public ReadOnly Property IsFinished As Boolean
        Get
            Return IsGuessed OrElse Guesses.Count >= MAX_ATTEMPTS
        End Get
    End Property

    Public Sub New()
        WordToBeGuessed = New LingoWord(_wordlist(Random.Shared.Next(0, _wordlist.Length)))
    End Sub

    ' Returns False (and does not use up an attempt) when the input is not a valid guess.
    Public Function Guess(text As String) As Boolean
        If IsFinished Then Return False

        text = If(text, "").Trim()
        Dim word As LingoWord

        If text.Length <> WORD_LENGTH OrElse Not text.All(AddressOf Char.IsLetter) Then
            ' Invalid word: it still costs an attempt. It is shown in the row anyway
            ' (cut off or padded with spaces to fit) but is not examined.
            word = New LingoWord(text)
            word.TrimToMaxLength(WORD_LENGTH)
            Guesses.Add(word)
            _Status = $"Invalid word, you lost an attempt"
        Else
            word = New LingoWord(text)
            LingoWord.Examine(WordToBeGuessed, word)
            Guesses.Add(word)
            _IsGuessed = word.IsGuessed()
            _Status = "Not correct, try again"
        End If

        If IsGuessed Then
            _Status = $"Correct! Your IQ is {CType(Attempt, IQ)}"
        ElseIf IsFinished Then
            _Status = $"Game over! The word was {WordToBeGuessed}. Your IQ must be expressed in decimal numbers"
        End If
        Return True
    End Function

End Class
