using CefSharp.Wpf;
using CefSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace DemoWpf
{
    /// <summary>
    /// Interação lógica para App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var settings = new CefSettings();

            // Allow autoplay of audio without a user gesture (needed for automatic TTS playback)
            settings.CefCommandLineArgs.Add("autoplay-policy", "no-user-gesture-required");

            // Optional: set BrowserSubprocessPath if required by your setup
            Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null);

            var main = new MainWindow();
            main.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            CefSharp.Cef.Shutdown();
        }
    }
}
