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
        Dim wordToBeGuessed As String = GenerateWord()
#If DEBUG Then
        ' TODO 6: Use the Show method here
        Console.WriteLine(wordToBeGuessed)
#End If
        Dim attempt As Integer
        For attempt = 1 To MAX_ATTEMPTS
            ' TODO 7c: Change the string to LingoWord
            Dim guess As String = AskWord(attempt)
            If Not IsValidInput(guess) Then Continue For
            ' TODO 8: Use the AreEqual method from LingoWord here
            If AreEqual(guess, wordToBeGuessed) Then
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
        Select Case attempt
            Case 1
                Console.WriteLine("Your IQ level is brilliant")
            Case 2
                Console.WriteLine("Your IQ level is bright")
            Case 3
                Console.WriteLine("Your IQ level is average")
            Case 4
                Console.WriteLine("Your IQ level is mediocre")
            Case 5
                Console.WriteLine("Your IQ level is stupid")
            Case Else
                Console.WriteLine("Your IQ level is so low that it cannot be expressed ")
        End Select
    End Sub

    ' TODO 9: Remove this method
    Private Function AreEqual(guess As String, wordToBeGuessed As String) As Boolean
        If guess = wordToBeGuessed Then
            Return True
        End If
        Return False
    End Function

    ' TODO 7b: Change the string argument into LingoWord and modify the body accordingly
    Private Function IsValidInput(guess As String) As Boolean
        If guess.Length <> MAX_WORD_LENGTH Then
            Console.WriteLine("Ongeldig woord")
            Return False
        End If
        Return True
    End Function

    ' TODO 7a: Change the return type of this method from string to LingoWord and change the code accordingly
    Private Function AskWord(attempt As Integer) As String
        Console.WriteLine("{0}e beurt. Geef een woord", attempt)
        Dim userWord As String = Console.ReadLine()
        Return userWord
    End Function

    ' TODO 5a: Change the return type of this method from string to LingoWord and modify the code accordingly.
    Private Function GenerateWord() As String
        Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
        Return wordlist(idx)
    End Function

End Module
