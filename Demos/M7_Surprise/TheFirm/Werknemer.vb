' Overerving gebruik je om structureringsproblemen op te lossen
' Ze noemen dat ook wel een is-a relatie
' Interfaces gebruik je om interactie tussen willekeurig objecten te ontkoppelen.
' Je erft dan ook niet van de interface, maar je implementeert hem.
' De interface beschrijft een can-do relatie
Friend Class Werknemer
    Inherits Persoon
    Implements IContract

    Public Sub Werk() Implements IContract.Werk
        Werken()
    End Sub

    Public Overridable Sub Werken()

    End Sub
End Class
