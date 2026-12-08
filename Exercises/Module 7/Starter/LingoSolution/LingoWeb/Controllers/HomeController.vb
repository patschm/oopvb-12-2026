Imports LingoGame
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.Extensions.Caching.Distributed

Namespace Controllers

    Public Class HomeController
        Inherits Controller

        Private _cache As IDistributedCache
        Private ReadOnly _games As GameContainer

        Public Sub New(cache As IDistributedCache, games As GameContainer)
            _cache = cache
            _games = games
        End Sub

        Public Function Index() As IActionResult
            _games.ClearFinished()
            Dim userId As String = _cache.GetString("userId")
            If String.IsNullOrEmpty(userId) Then
                userId = Guid.NewGuid().ToString()
                _cache.SetString("userId", userId)
            End If
            Dim game As Game = _games.NewGame(userId)
            Return View(game)
        End Function

        <HttpPost>
        Public Function Index(guess As String()) As IActionResult
            Dim userId As String = _cache.GetString("userId")
            If String.IsNullOrEmpty(userId) Then
                Return RedirectToAction(NameOf(Index))
            End If
            Dim game As Game = _games.GetGame(userId)

            If game.IsFinished Then Return View(game)
            Dim word As New LingoWord(String.Join("", guess))
            Try
                game?.Guess(word)
            Catch

            End Try
            Return View(game)
        End Function

    End Class

End Namespace
