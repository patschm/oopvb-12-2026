Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Module Program

    Sub Main(args As String())
        Dim builder As WebApplicationBuilder = WebApplication.CreateBuilder(args)

        ' Add services to the container.
        builder.Services.AddSession(Sub(options)
                                        options.IdleTimeout = TimeSpan.FromMinutes(10)
                                        options.Cookie.HttpOnly = True
                                        options.Cookie.IsEssential = True
                                    End Sub)
        builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation()

        Dim app As WebApplication = builder.Build()

        ' Configure the HTTP request pipeline.
        If Not app.Environment.IsDevelopment() Then
            app.UseExceptionHandler("/Home/Error")
            ' The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts()
        End If

        app.UseHttpsRedirection()
        app.UseStaticFiles()
        app.UseSession()
        app.UseRouting()

        app.UseAuthorization()

        app.MapControllerRoute(
            name:="default",
            pattern:="{controller=Home}/{action=Index}/{id?}")

        app.Run()
    End Sub

End Module
