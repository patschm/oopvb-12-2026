' TODO 4: Define a class LingoWord with the following members
' - field internalWord of type array of LingoCharacters
' - Method Show which draws all individual LingoCharacters
' - AreEqual which basically does the same as the AreEqual function in the Program class.
' - Constructor which accepts a variable of type string. Convert each character to a LingoChar
'   and assigns it to the array of LingoCharacters (internalWord)
Public Class LingoWord

    Public internalWord As LingoCharacter()

    Public Sub Show()
        For Each c As LingoCharacter In internalWord
            c.Draw()
        Next
        'for(int i = 0; i < internalWord.Length; i++)
        '{
        '    this.internalWord[i].Draw();
        '}
        Console.WriteLine()
    End Sub

    Public Function AreEqual(guess As LingoWord) As Boolean
        For i As Integer = 0 To internalWord.Length - 1
            If guess.internalWord(i).character <> Me.internalWord(i).character Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Sub New(word As String)
        ' VB array sizes are upper bounds, hence Length - 1
        Me.internalWord = New LingoCharacter(word.Length - 1) {}

        For i As Integer = 0 To word.Length - 1
            Dim ch As New LingoCharacter(word(i), i)
            Me.internalWord(i) = ch
        Next
    End Sub

End Class
