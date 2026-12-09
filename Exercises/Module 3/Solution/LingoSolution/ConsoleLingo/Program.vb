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
        ' TODO 5b: Change the string to LingoWord
        Dim wordToBeGuessed As LingoWord = GenerateWord()
        Console.WriteLine(wordToBeGuessed.internalWord Is Nothing)
#If DEBUG Then
        ' TODO 6: Use the Show method here
        wordToBeGuessed.Show()
#End If
        Dim attempt As Integer
        For attempt = 1 To MAX_ATTEMPTS
            ' TODO 7c: Change the string to LingoWord
            Dim guess As LingoWord = AskWord(attempt)
            If Not IsValidInput(guess) Then Continue For
            ' TODO 8: Use the AreEqual method from LingoWord here
            If wordToBeGuessed.AreEqual(guess) Then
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
        ' TODO 2: Rewrite this code by using the IQ enumeration in IQ.cs
        If attempt <= 5 Then
            Dim level As IQ = CType(attempt, IQ)
            Console.WriteLine($"Your IQ level is {level} ")
        Else
            Console.WriteLine("Your IQ level is so low that it cannot be expressed ")
        End If
    End Sub
    ' TODO 9: Remove this method

    ' TODO 7b: Change the string argument into LingoWord and modify the body accordingly
    Private Function IsValidInput(guess As LingoWord) As Boolean
        If guess.internalWord.Length <> MAX_WORD_LENGTH Then
            Console.WriteLine("Ongeldig woord")
            Return False
        End If
        Return True
    End Function

    ' TODO 7a: Change the return type of this method from string to LingoWord and change the code accordingly
    Private Function AskWord(attempt As Integer) As LingoWord
        Console.WriteLine("{0}e beurt. Geef een woord", attempt)
        Dim userWord As String = Console.ReadLine()
        Return New LingoWord(userWord)
    End Function

    ' TODO 5a: Change the return type of this method from string to LingoWord and modify the code accordingly.
    Private Function GenerateWord() As LingoWord
        Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
        Dim word As String = wordlist(idx)
        Return New LingoWord(word)
    End Function

End Module
