Module Program

    Private wordlist As String() = {"appel", "actie", "breed", "blind", "cadet", "creme",
                                    "deren", "dweil", "elven", "engel", "feest", "flora", "grote",
                                    "gebak", "hamer", "hoofd", "index", "icoon", "jawel", "japon",
                                    "kraan", "kleur", "licht", "laser", "motor", "markt", "nodig", "neven",
                                    "oases", "onwel", "polis", "preek", "quota", "quark", "ruzie", "schat",
                                    "treur", "typen", "uniek", "ultra", "vloer", "vorst", "wreed", "wazig",
                                    "xenon", "yacht", "yucca", "zomer", "zagen"}

    Sub Main(args As String())
        Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
        Dim wordToBeGuessed As String = wordlist(idx)
#If DEBUG Then
        Console.WriteLine(wordToBeGuessed)
#End If
        ' TODO 1: A player has to guess the generated word. In order to do that he has 5 attempts
        ' In each attempt the user must enter a word with 5 characters. If the input doesn't meet this
        ' requirement the attempt is failed and the user continues with the next attempt
        ' If the player guesses the word the game stops and an IQ level is presented based on the number
        ' of attempts.
        ' The following IQ levels are presented:
        '   1: Your IQ level is brilliant
        '   2: Your IQ level is bright
        '   3: Your IQ level is average
        '   4: Your IQ level is mediocre
        '   5: Your IQ level is stupid
        '   more: Your IQ level is so low that it cannot be expressed
        ' Write the program.



        Console.ReadLine()
    End Sub

End Module
