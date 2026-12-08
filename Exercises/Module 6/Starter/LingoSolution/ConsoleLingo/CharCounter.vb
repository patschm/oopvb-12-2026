Friend Class CharCounter

    Private charCount As Dictionary(Of Char, Integer) = New Dictionary(Of Char, Integer)()

    Private Sub InitCharCount(word As LingoWord)
        If word Is Nothing Then Return
        If charCount Is Nothing Then
            charCount = New Dictionary(Of Char, Integer)()
        End If
        For i As Integer = 0 To word.Count - 1
            Dim character As Char = word(i).Character
            If charCount.ContainsKey(character) Then
                charCount(character) += 1
            Else
                charCount.Add(character, 1)
            End If
        Next
    End Sub

    Public Sub DecrementCharacterCount(character As LingoCharacter)
        If charCount.ContainsKey(character.Character) AndAlso charCount(character.Character) > 0 Then
            charCount(character.Character) -= 1
        End If
    End Sub

    Public Function IsCharacterInWord(character As LingoCharacter) As Boolean
        Return charCount.ContainsKey(character.Character) AndAlso charCount(character.Character) > 0
    End Function

    Public Sub New(word As LingoWord)
        InitCharCount(word)
    End Sub

End Class
