Public Class LingoWord
    Inherits List(Of LingoCharacter)

    ' TODO 3: Modify the Show method to accept an argument of type IDevice
    ' pass the argument to the Draw method
    ' Now we're ready. The game is device independent.
    ' Continue with the ConsoleLingo project
    Public Sub Show(device As IDevice)
        For Each lc As LingoCharacter In Me
            lc.Draw(device)
        Next
    End Sub

    Public Shared Sub Examine(targetWord As LingoWord, guess As LingoWord)
        Dim counter As New CharCounter(targetWord)

        For i As Integer = 0 To guess.Count - 1
            Dim guessChar As LingoCharacter = guess(i)
            For Each targetChar As LingoCharacter In targetWord
                If LingoCharacter.ExactlyEqual(targetChar, guessChar) Then
                    counter.DecrementCharacterCount(targetChar)
                    guess(i) = ExactCharacter.Create(guessChar.Character, guessChar.Position)
                End If
            Next
        Next
        For i As Integer = 0 To guess.Count - 1
            Dim guessChar As LingoCharacter = guess(i)
            For Each thisChar As LingoCharacter In targetWord
                If Not guessChar.IsExact() AndAlso
                    counter.IsCharacterInWord(guessChar) AndAlso
                    LingoCharacter.PartialEqual(thisChar, guessChar) Then
                    counter.DecrementCharacterCount(thisChar)
                    guess(i) = PartialCharacter.Create(guessChar.Character, guessChar.Position)
                    ' Stop after the first match, otherwise one guessed character uses up several occurrences in the target word
                    Exit For
                End If
            Next
        Next
    End Sub

    Public Overrides Function ToString() As String
        Dim chars As Char() = New Char(Me.Count - 1) {}
        For i As Integer = 0 To Me.Count - 1
            chars(i) = Me(i).Character
        Next
        Return New String(chars)
    End Function

    Public Sub New(word As String)
        ' The C# loop condition (i < word?.Length) is simply false for a null word
        If word Is Nothing Then Return
        For i As Integer = 0 To word.Length - 1
            Dim ch As LingoCharacter = LingoCharacter.Create(word(i), i)
            Me.Add(ch)
        Next
    End Sub

    Public Sub New()

    End Sub

End Class
