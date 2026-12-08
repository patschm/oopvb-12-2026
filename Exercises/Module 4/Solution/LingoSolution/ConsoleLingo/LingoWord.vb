Public Class LingoWord

    ' TODO 4a: Make this field private
    Private ReadOnly internalWord As LingoCharacter()

    ' TODO 4b: Define a readonly Count property which returns
    ' the length of internalWord array.
    Public ReadOnly Property Count As Integer
        Get
            Return internalWord.Length
        End Get
    End Property

    Public Sub Show()
        For i As Integer = 0 To Count - 1
            Me.internalWord(i).Draw()
        Next
        Console.WriteLine()
    End Sub

    Public Function AreEqual(guess As LingoWord) As Boolean
        For i As Integer = 0 To Count - 1
            If guess.internalWord(i).Character <> Me.internalWord(i).Character Then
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
