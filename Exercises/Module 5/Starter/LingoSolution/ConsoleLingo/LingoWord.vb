Public Class LingoWord

    Public ReadOnly internalWord As LingoCharacter()

    ''' <summary>
    ''' Indexer to make LingoWord behave like an array
    ''' </summary>
    ''' <param name="idx">index of collection</param>
    ''' <returns>LingoCharacter</returns>
    Default Public Property Item(idx As Integer) As LingoCharacter
        Get
            If idx >= 0 AndAlso idx < internalWord.Length Then
                Return internalWord(idx)
            End If
            Return Nothing
        End Get
        Set(value As LingoCharacter)
            If idx >= 0 AndAlso idx < internalWord.Length Then
                internalWord(idx) = value
            End If
        End Set
    End Property

    Public ReadOnly Property Count As Integer
        Get
            Return internalWord.Length
        End Get
    End Property

    Public Sub Show()
        For Each lg As LingoCharacter In internalWord
            lg.Draw()
        Next
        Console.WriteLine()
    End Sub

    ' TODO 3: Since the AreEqual technically doesn't belong to a specific
    ' LingoWord (just like the + sign doesn't belong to any number) remodel
    ' this method to a static one
    Public Function AreEqual(guess As LingoWord) As Boolean
        Dim correctPositions As Boolean() = New Boolean(Me.Count - 1) {}
        For i As Integer = 0 To guess.Count - 1
            ' Object.Equals keeps the C# null semantics (null = null is True)
            correctPositions(i) = Object.Equals(guess(i)?.Character, Me(i)?.Character)
        Next
        Return IsWordCorrect(correctPositions)
    End Function

    Private Shared Function IsWordCorrect(correctPositions As Boolean()) As Boolean
        For Each isGuessed As Boolean In correctPositions
            If Not isGuessed Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Sub New(word As String)
        ' VB array sizes are upper bounds, hence Length - 1
        internalWord = New LingoCharacter(word.Length - 1) {}
        For i As Integer = 0 To word.Length - 1
            Dim ch As New LingoCharacter(word(i), i)
            internalWord(i) = ch
        Next
    End Sub

End Class
