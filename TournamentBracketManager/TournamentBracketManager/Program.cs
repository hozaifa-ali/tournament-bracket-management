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
        [STAThread]
        static void Main(string[] args)
        {
            ComWrappersSupport.InitializeComWrappers();

            // Self-Contained Unpackaged initialization logic
            // This avoids the "Runtime Required" popup by not using the default bootstrapper
            try
            {
                Application.Start((p) =>
                {
                    var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
                    SynchronizationContext.SetSynchronizationContext(context);
                    new App();
                });

                // Force exit once the application loop ends
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                // Fallback for extreme cases
                MessageBox(IntPtr.Zero, ex.Message, "Fatal Error", 0x00000010);
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);
    }
}
