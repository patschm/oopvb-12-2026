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
        ' TODO 1: Put the word generation in a function that returns the word.
        ' Call the function here
        Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
        Dim wordToBeGuessed As String = wordlist(idx)

#If DEBUG Then
        Console.WriteLine(wordToBeGuessed)
#End If
        Dim attempt As Integer
        For attempt = 1 To MAX_ATTEMPTS
            ' TODO 2: Create a function to handle the user input
            Console.WriteLine($"{attempt}e beurt. Geef een woord")
            Dim guess As String = Console.ReadLine()

            ' TODO 3: Create a function to validate the input
            If guess Is Nothing OrElse guess.Length <> MAX_WORD_LENGTH Then
                Console.WriteLine("Ongeldig woord")
                Continue For
            End If

            ' TODO 4: Create a function to check if the words are equal
            If guess = wordToBeGuessed Then
                Console.WriteLine("Geraden")
                Exit For
            Else
                Console.WriteLine("Niet juist")
            End If
        Next

        ' TODO 5: Create a function that shows the IQ level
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

        Console.ReadLine()
    End Sub

End Module
