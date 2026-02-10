using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace AM26_E_2_ResetHasła
{
    internal class Program : MauiApplication
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        static void Main(string[] args)
        {
            var app = new Program();
            app.Run(args);
        }
    }
}
