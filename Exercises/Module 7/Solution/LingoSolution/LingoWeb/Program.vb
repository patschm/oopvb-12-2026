Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Module Program

    Sub Main(args As String())
        Dim builder As WebApplicationBuilder = WebApplication.CreateBuilder(args)
        builder.Services.AddSingleton(Of GameContainer)() ' Dirty..
        builder.Services.AddDistributedMemoryCache()
        builder.Services.AddSession()
        builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation()
        Dim app As WebApplication = builder.Build()

        If Not app.Environment.IsDevelopment() Then
            app.UseExceptionHandler("/Error")
            app.UseHsts()
        End If

        app.UseHttpsRedirection()
        app.UseStaticFiles()
        app.UseRouting()
        app.UseAuthorization()
        app.UseSession()
        app.MapDefaultControllerRoute()
        app.Run()
    End Sub

End Module
