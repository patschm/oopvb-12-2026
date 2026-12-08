Imports LingoGame
Imports Microsoft.AspNetCore.Razor.TagHelpers
Imports WebLingo.Device

Namespace Helpers

    <HtmlTargetElement("lingo-word")>
    Public Class LingoTagHelper
        Inherits TagHelper

        Public Property Word As LingoWord

        Public Overrides Sub Process(context As TagHelperContext, output As TagHelperOutput)
            Dim webDev As New WebDevice()
            output.TagName = "div"
            output.Attributes.Add("class", "word")
            Word?.Show(webDev)
            output.Content.SetHtmlContent(webDev.ToString())
        End Sub

    End Class

End Namespace
