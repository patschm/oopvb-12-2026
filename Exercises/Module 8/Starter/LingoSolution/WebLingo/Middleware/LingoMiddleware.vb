Imports System.Runtime.CompilerServices
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Http

Namespace Middleware

    ' You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    Public Class LingoMiddleware

        Private ReadOnly _next As RequestDelegate

        ' Next is a reserved word in VB, so the parameter is called nextDelegate
        Public Sub New(nextDelegate As RequestDelegate)
            _next = nextDelegate
        End Sub

        Public Function Invoke(httpContext As HttpContext) As Task

            Return _next(httpContext)
        End Function

    End Class

    ' Extension method used to add the middleware to the HTTP request pipeline.
    Public Module LingoMiddlewareExtensions

        <Extension()>
        Public Function UseLingoMiddleware(builder As IApplicationBuilder) As IApplicationBuilder
            Return builder.UseMiddleware(Of LingoMiddleware)()
        End Function

    End Module

End Namespace
