' Dirty trick. Better would be serializing game objects in session state.
Public Class GameContainer

    Private ReadOnly _games As Dictionary(Of String, Game) = New Dictionary(Of String, Game)()

    Public Function NewGame(userid As String) As Game
        Dim game As New Game()
        If Not _games.TryAdd(userid, game) Then
            _games(userid) = game
        End If
        Return game
    End Function

    Public Function GetGame(userId As String) As Game
        Dim game As Game = Nothing
        If _games.TryGetValue(userId, game) Then
            Return game
        End If
        Return Nothing
    End Function

    Public Sub ClearFinished()
        Dim toBeDeleted As IEnumerable(Of KeyValuePair(Of String, Game)) = _games.Where(Function(g) g.Value.IsFinished = True)
        For Each item As KeyValuePair(Of String, Game) In toBeDeleted
            _games.Remove(item.Key)
        Next
    End Sub

End Class
