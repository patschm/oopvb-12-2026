Public Class LingoWord
    Inherits List(Of LingoCharacter)

    Public Sub Show(device As IDevice)
        For Each lc As LingoCharacter In Me
            lc.Draw(device)
        Next
    End Sub

    Public Sub CompareTo(guess As LingoWord)
        ' TODO 2: Use the generic method where needed.
        Dim counter As New CharCounter(Me)
        For i As Integer = 0 To guess.Count - 1
            Dim guessChar As LingoCharacter = guess(i)
            For Each targetChar As LingoCharacter In Me
                If LingoCharacter.ExactlyEqual(targetChar, guessChar) Then
                    counter.DecrementCharacterCount(targetChar)
                    guess(i) = guessChar.ConvertTo(Of ExactCharacter)()
                End If
            Next
        Next
        For i As Integer = 0 To guess.Count - 1
            Dim guessChar As LingoCharacter = guess(i)
            For Each thisChar As LingoCharacter In Me
                If Not guessChar.IsExact() AndAlso
                    counter.IsCharacterInWord(guessChar) AndAlso
                    LingoCharacter.PartialEqual(thisChar, guessChar) Then
                    counter.DecrementCharacterCount(thisChar)
                    guess(i) = guessChar.ConvertTo(Of PartialCharacter)()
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
            Me.Add(New LingoCharacter With {
                .Character = word(i),
                .Position = i
            })
        Next
    End Sub

    Public Sub New()

    End Sub

End Class
