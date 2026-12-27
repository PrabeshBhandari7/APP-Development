using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;

namespace MauiApp1;

public partial class App : Application
{
    public App(IDbContextFactory<AppDbContext> dbFactory)
    {
        InitializeComponent();

        try
        {
            using var db = dbFactory.CreateDbContext();

            db.Database.EnsureCreated();

            System.Diagnostics.Debug.WriteLine(
                "SQLite database initialized successfully!"
            );
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());

            throw new InvalidOperationException(
                "SQLite database initialization failed.",
                ex
            );
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = "Student Assessment System"
        };
    }
}