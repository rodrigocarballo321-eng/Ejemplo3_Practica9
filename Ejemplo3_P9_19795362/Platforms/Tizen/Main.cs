using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace Ejemplo3_P9_19795362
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
