Imports System.Runtime.CompilerServices

Public Module LingoExtension

    <Extension()>
    Public Function IsGuessed(guess As LingoWord) As Boolean
        Dim isExact As Boolean() = New Boolean(guess.Count - 1) {}
        For i As Integer = 0 To guess.Count - 1
            If TypeOf guess(i) Is ExactCharacter Then
                isExact(i) = True
            End If
        Next
        Return Not isExact.Contains(False)
    End Function

    <Extension()>
    Public Sub TrimToMaxLength(word As LingoWord, Optional maxLength As Integer = 5)
        If word.Count < maxLength Then
            For i As Integer = word.Count To maxLength - 1
                word.Add(LingoCharacter.Create(" "c, i))
            Next
        ElseIf word.Count > maxLength Then
            word.RemoveRange(maxLength, word.Count - maxLength)
        End If
    End Sub

    <Extension()>
    Public Function IsExact(character As LingoCharacter) As Boolean
        Return TypeOf character Is ExactCharacter
    End Function

End Module
