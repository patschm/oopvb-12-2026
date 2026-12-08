Imports System.Diagnostics
Imports LingoGame
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.Extensions.Logging
Imports Newtonsoft.Json
Imports WebLingo.Models

Namespace Controllers

    Public Class HomeController
        Inherits Controller

        Private ReadOnly _logger As ILogger(Of HomeController)

        Private Shared wordlist As String() = {"appel", "actie", "breed", "blind", "cadet", "creme",
                                               "deren", "dweil", "elven", "engel", "feest", "flora", "grote",
                                               "gebak", "hamer", "hoofd", "index", "icoon", "jawel", "japon",
                                               "kraan", "kleur", "licht", "laser", "motor", "markt", "nodig", "neven",
                                               "oases", "onwel", "polis", "preek", "quota", "quark", "ruzie", "schat",
                                               "treur", "typen", "uniek", "ultra", "vloer", "vorst", "wreed", "wazig",
                                               "xenon", "yacht", "yucca", "zomer", "zagen"}

        Public Sub New(logger As ILogger(Of HomeController))
            _logger = logger
        End Sub

        Public Function Index() As IActionResult
            Dim model As New LingoModel()
            model.WordToBeGuessed = GenerateWord()
            model.Finished = False
            model.Attempt = 1
            HttpContext.Session.SetString("game", JsonConvert.SerializeObject(model))
            Return View(model)

        End Function

        <HttpPost>
        Public Function Index(guess As String()) As ActionResult
            ' C# String.Join(null, guess) picks the String separator overload; in VB Nothing would pick the Char one (a NUL separator)
            Dim sguess As String = String.Join("", guess)
            Dim sModel As String = HttpContext.Session.GetString("game")
            If String.IsNullOrEmpty(sModel) Then
                Return RedirectToAction("Index")
            End If
            Dim model As LingoModel = JsonConvert.DeserializeObject(Of LingoModel)(sModel)
            If model Is Nothing Then
                Return RedirectToAction("Index")
            End If
            Dim theguess As New LingoWord(sguess)
            model.WordToBeGuessed?.CompareTo(theguess)
            model.Guesses.Add(theguess)

            If theguess.IsGuessed() OrElse model.Attempt >= 5 Then
                Dim level As IQ = CType(model.Attempt, IQ)
                model.YourIQ = level.ToString()
                model.Finished = True
            End If
            model.Attempt += 1
            HttpContext.Session.SetString("game", JsonConvert.SerializeObject(model))
            Return View(model)
        End Function

        Private Shared Function GenerateWord() As LingoWord
            Dim idx As Integer = Random.Shared.Next(0, wordlist.Length)
            Return New LingoWord(wordlist(idx))
        End Function

        ' Error is a reserved word in VB, so the action is called ErrorPage but keeps the action name Error
        <ResponseCache(Duration:=0, Location:=ResponseCacheLocation.None, NoStore:=True)>
        <ActionName("Error")>
        Public Function ErrorPage() As IActionResult
            Return View("Error", New ErrorViewModel With {.RequestId = If(Activity.Current?.Id, HttpContext.TraceIdentifier)})
        End Function

    End Class

End Namespace
