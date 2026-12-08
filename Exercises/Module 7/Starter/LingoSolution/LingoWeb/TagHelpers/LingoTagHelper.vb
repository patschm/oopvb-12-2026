Imports LingoGame
Imports Microsoft.AspNetCore.Razor.TagHelpers

Namespace TagHelpers

    <HtmlTargetElement("lingo-word")>
    Public Class LingoTagHelper
        Inherits TagHelper

        Public Property Word As LingoWord

        Public Overrides Sub Process(context As TagHelperContext, output As TagHelperOutput)
            Dim device As New WebDevice()
            Word?.Show(device)
            output.TagName = "div"
            output.Content.SetHtmlContent(device.ToString())
        End Sub

    End Class

End Namespace
