using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using WinRT;

namespace TournamentBracketManager
{
    public static class Program
    {
        [DllImport("Microsoft.ui.xaml.dll")]
        private static extern void XamlCheckProcessRequirements();

        [STAThread]
        static void Main(string[] args)
        {
            ComWrappersSupport.InitializeComWrappers();

            try
            {
                // This is required for unpackaged WinUI 3 apps to ensure the process meets XAML requirements
                XamlCheckProcessRequirements();

                Application.Start((p) =>
                {
                    var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
                    SynchronizationContext.SetSynchronizationContext(context);
                    new App();
                });
            }
            catch (Exception ex)
            {
                // If it crashes before the UI can even start, show a native Win32 MessageBox
                // This is the ONLY way to see errors on machines without a debugger
                string message = $"A fatal error occurred during startup:\n\n{ex.Message}\n\n{ex.StackTrace}";
                if (ex.InnerException != null)
                {
                    message += $"\n\nInner Exception: {ex.InnerException.Message}";
                }
                
                MessageBox(IntPtr.Zero, message, "Tournament Bracket Manager - Startup Error", 0x00000010);
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);
    }
}
