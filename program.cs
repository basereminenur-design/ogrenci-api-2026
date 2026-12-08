var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Öğrenci bilgileri
app.MapGet("/", () =>
{
    return "Öğrenci API çalışıyor!";
});

// Öğrenci bilgilerini getir
app.MapGet("/ogrenci", () =>
{
    return new
    {
        Numara = 101,
        Ad = "Ahmet",
        Soyad = "Yılmaz",
        Bolum = "Bilgisayar Programcılığı"
    };
});

app.Run();
