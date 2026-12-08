Imports System.Diagnostics
Imports LingoGame

Public Class Game

    Private _wordlist As String() = {"appel", "actie", "breed", "blind", "cadet", "creme",
                                      "deren", "dweil", "elven", "engel", "feest", "flora", "grote",
                                      "gebak", "hamer", "hoofd", "index", "icoon", "jawel", "japon",
                                      "kraan", "kleur", "licht", "laser", "motor", "markt", "nodig", "neven",
                                      "oases", "onwel", "polis", "preek", "quota", "quark", "ruzie", "schat",
                                      "treur", "typen", "uniek", "ultra", "vloer", "vorst", "wreed", "wazig",
                                      "xenon", "yacht", "yucca", "zomer", "zagen"}

    Private ReadOnly MAX_WORD_LENGTH As Integer
    Public Const MAX_ATTEMPTS As Integer = 5
    Public Property Guesses As List(Of LingoWord) = New List(Of LingoWord)(MAX_ATTEMPTS)
    Public Property WordToBeGuessed As LingoWord

    Public ReadOnly Property Attempt As Integer
        Get
            Return Guesses.Count + 1
        End Get
    End Property

    Public ReadOnly Property IsFinished As Boolean
        Get
            Dim guessed As Boolean = If(Guesses.LastOrDefault()?.IsGuessed(), False)
            Return Guesses.Count >= 5 OrElse guessed
        End Get
    End Property

    Public Sub ResetGame()
        Guesses = New List(Of LingoWord)()
        For idx As Integer = 0 To Guesses.Count - 1
            Guesses(idx) = New LingoWord("     ")
        Next
        RandomWord()
    End Sub

    Public Sub ShowGuesses(device As IDevice)
        For Each word As LingoWord In Guesses
            word.Show(device)
            Console.WriteLine()
        Next
    End Sub

    Public Sub RandomWord()
        Dim idx As Integer = Random.Shared.Next(0, _wordlist.Length)
        WordToBeGuessed = New LingoWord(_wordlist(idx))
        Debug.WriteLine(WordToBeGuessed)
    End Sub

    Public Sub Guess(guess As LingoWord)
        If IsFinished Then Return

        If Not IsValidInput(guess) Then
            Dim message As String = $"{guess} is an invalid word"
            Status = message
            guess.TrimToMaxLength(MAX_WORD_LENGTH)
            Dim tmp As LingoWord = Guesses.LastOrDefault()
            If tmp IsNot Nothing Then
                For idx As Integer = 0 To tmp.Count - 1
                    If TypeOf tmp(idx) Is ExactCharacter Then
                        guess(idx) = ExactCharacter.Create(tmp(idx).Character, tmp(idx).Position)
                        Continue For
                    End If
                    guess(idx) = LingoCharacter.Create(" "c, idx)
                Next
            End If
        End If
        Guesses.Add(guess)
        LingoWord.Examine(WordToBeGuessed, guess)
        If guess.IsGuessed() Then
            Dim message As String = $"Congratulations! You guessed the word!"
            Status = message
        End If
        If IsFinished Then
            ShowIQ()
        End If
    End Sub

    Private Function IsValidInput(guess As LingoWord) As Boolean
        Return guess.Count = MAX_WORD_LENGTH
    End Function

    Private Sub ShowIQ()
        Dim message As String
        If Attempt <= 5 Then
            Dim level As IQ = CType(Attempt, IQ)
            message = $"You guessed the word! Your IQ is {CType(Attempt, IQ)}"
        Else
            message = $"Game over!  Your IQ level must be expressed in decimal numbers"
        End If
        Status = message
    End Sub

    Private _status As String

    Public Property Status As String
        Get
            Return _status
        End Get
        Friend Set(value As String)
            _status = value
        End Set
    End Property

    Public Sub New(Optional maxWordLength As Integer = 5)
        MAX_WORD_LENGTH = maxWordLength
        RandomWord()
    End Sub

End Class
