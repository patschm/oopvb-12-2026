Imports LingoGame

Module Program

    Private wordlist As String() = {"appel", "actie", "breed", "blind", "cadet", "creme",
                                    "deren", "dweil", "elven", "engel", "feest", "flora", "grote",
                                    "gebak", "hamer", "hoofd", "index", "icoon", "jawel", "japon",
                                    "kraan", "kleur", "licht", "laser", "motor", "markt", "nodig", "neven",
                                    "oases", "onwel", "polis", "preek", "quota", "quark", "ruzie", "schat",
                                    "treur", "typen", "uniek", "ultra", "vloer", "vorst", "wreed", "wazig",
                                    "xenon", "yacht", "yucca", "zomer", "zagen"}

    Private Const MAX_WORD_LENGTH As Integer = 5
    Private Const MAX_ATTEMPTS As Integer = 5

    Sub Main(args As String())
        ' TODO 5: Create an instance of ConsoleDevice and pass the instance
        ' to the Show method.
        Dim device As New ConsoleDevice()
        Dim wordToBeGuessed As LingoWord = GenerateWord()
#If DEBUG Then
        wordToBeGuessed.Show(device)
        Console.WriteLine()
#End If
        Dim attempt As Integer
        For attempt = 1 To MAX_ATTEMPTS
            Dim guess As LingoWord = AskWord(attempt)
            If Not IsValidInput(guess) Then Continue For
            LingoWord.Examine(wordToBeGuessed, guess)
            Dim isGuessed As Boolean = guess.IsGuessed()
            guess.Show(device)
            Console.WriteLine()
            If isGuessed Then
                Console.WriteLine("Geraden")
                Exit For
            Else
                Console.WriteLine("Niet juist")
            End If
        Next
        ShowIQ(attempt)

        Console.ReadLine()
    End Sub

    Private Sub ShowIQ(attempt As Integer)
        If attempt <= 5 Then
            Dim level As IQ = CType(attempt, IQ)
            Console.WriteLine("Your IQ level is {0} ", level)
        Else
            Console.WriteLine("Your IQ level is so low that it cannot be expressed ")
        End If
    End Sub

    Private Function IsValidInput(guess As LingoWord) As Boolean
        If guess.Count <> MAX_WORD_LENGTH Then
            Console.WriteLine("Ongeldig woord")
            guess.TrimToMaxLength(MAX_WORD_LENGTH)
            Return False
        End If
        Return True
    End Function

    Private Function AskWord(attempt As Integer) As LingoWord
        Console.WriteLine("{0}e beurt. Geef een woord", attempt)
        Dim userWord As String = Console.ReadLine()
        Return New LingoWord(userWord)
    End Function

    Private Function GenerateWord() As LingoWord
        Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
        Return New LingoWord(wordlist(idx))
    End Function

End Module
