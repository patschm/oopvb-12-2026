Imports LingoGame

Namespace Models

    Public Class LingoModel

        Public Property Guesses As List(Of LingoWord) = New List(Of LingoWord)()
        Public Property Attempt As Integer
        Public Property YourIQ As String
        Public Property Finished As Boolean

        Public Property WordToBeGuessed As LingoWord

    End Class

End Namespace
