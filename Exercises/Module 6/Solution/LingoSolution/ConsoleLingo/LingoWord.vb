Imports System.Collections

Public Class LingoWord
    Implements IEnumerable

    Private ReadOnly internalWord As LingoCharacter()

    Default Public Property Item(i As Integer) As LingoCharacter
        Get
            If i >= 0 AndAlso i < internalWord.Length Then
                Return internalWord(i)
            End If
            Return Nothing
        End Get
        Set(value As LingoCharacter)
            If value Is Nothing Then Return
            If i >= 0 AndAlso i < internalWord.Length Then
                internalWord(i) = value
            End If
        End Set
    End Property

    Public ReadOnly Property Count As Integer
        Get
            Return internalWord.Length
        End Get
    End Property

    Public Sub Show()
        For Each c As LingoCharacter In internalWord
            c.Draw()
        Next
        Console.WriteLine()
    End Sub

    Public Shared Sub Examine(targetWord As LingoWord, guess As LingoWord)
        ' CharCounter is class that keeps list of all characters in a LingoWord and how often they appear.
        ' Use IsCharacterInWord(lingCharacter) to test if a character exists in the list.
        ' Use DecrementCharacterCount(lingoCharacter) to lower the character count for the character
        ' Of course you can use your own strategy if you like.
        Dim counter As New CharCounter(targetWord)

        ' TODO 4: Complete this method to examine the guess. LingoWord is a reference type, so the changes made here are visible to the caller.
        ' If the character is correct and in the right place then you place an ExactCharacter at that position in the guess LingoWord
        ' If the character is part of the word but not in the right place a PartialCharacter at that position in the guess LingoWord
        ' If the character is not part of the word the LingoCharacter stays at that position in the guess LingoWord
        ' Hint: First check for the exact characters, then for the partial characters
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

    ''' <summary>
    ''' Method required by IEnumarable.
    ''' It makes LingoWord useable in foreach
    ''' We'll talk about this later
    ''' </summary>
    ''' <returns></returns>
    Public Function GetEnumerator() As IEnumerator Implements IEnumerable.GetEnumerator
        Return internalWord.GetEnumerator()
    End Function

    Public Overrides Function ToString() As String
        Dim chars As Char() = New Char(internalWord.Length - 1) {}
        For i As Integer = 0 To internalWord.Length - 1
            chars(i) = internalWord(i).Character
        Next
        Return New String(chars)
    End Function

    Public Sub New(word As String)
        ' VB array sizes are upper bounds, hence Length - 1
        Me.internalWord = New LingoCharacter(word.Length - 1) {}
        For i As Integer = 0 To word.Length - 1
            Dim ch As LingoCharacter = LingoCharacter.Create(word(i), i)
            Me.internalWord(i) = ch
        Next
    End Sub

End Class
