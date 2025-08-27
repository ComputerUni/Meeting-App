var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(); //bunu yazdığımızda artık projemize mvc modelini tanımlamış oluruz.

var app = builder.Build();

app.UseStaticFiles(); //wwwroot kısmının algılanmasını sağlar.

app.UseRouting(); //Route yönlendirmesini aktif hale getirmiş oluruz.

//{controller=Home}/{action=Index}/id?
//app.MapDefaultControllerRoute();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Meeting}/{action=Index}/{id?}"
);



app.Run();
