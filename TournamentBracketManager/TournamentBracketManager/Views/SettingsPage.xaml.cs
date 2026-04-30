using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;

namespace TournamentBracketManager.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void LoadCurrentSettings()
        {
            // Default theme selection
            if (App.CurrentWindow?.Content is FrameworkElement rootElement)
            {
                if (rootElement.RequestedTheme == ElementTheme.Light)
                    ThemeRadioButtons.SelectedIndex = 0;
                else if (rootElement.RequestedTheme == ElementTheme.Dark)
                    ThemeRadioButtons.SelectedIndex = 1;
                else
                    ThemeRadioButtons.SelectedIndex = 2; // Default
            }

            // Material selection
            if (App.CurrentWindow?.SystemBackdrop is MicaBackdrop micaBackdrop)
            {
                if (micaBackdrop.Kind == Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt)
                    MaterialCombo.SelectedIndex = 0;
                else
                    MaterialCombo.SelectedIndex = 1;
            }
            else if (App.CurrentWindow?.SystemBackdrop is DesktopAcrylicBackdrop)
            {
                MaterialCombo.SelectedIndex = 2;
            }
        }

        private void ThemeRadioButtons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (App.CurrentWindow?.Content is FrameworkElement rootElement && ThemeRadioButtons.SelectedItem is RadioButton selectedRadio)
            {
                string tag = selectedRadio.Tag?.ToString() ?? "Default";
                
                if (tag == "Light")
                    rootElement.RequestedTheme = ElementTheme.Light;
                else if (tag == "Dark")
                    rootElement.RequestedTheme = ElementTheme.Dark;
                else
                    rootElement.RequestedTheme = ElementTheme.Default;
            }
        }

        private void MaterialCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (App.CurrentWindow == null || MaterialCombo.SelectedItem is not ComboBoxItem selectedItem)
                return;

            string tag = selectedItem.Tag?.ToString() ?? "";

            if (tag == "MicaAlt")
                App.CurrentWindow.SystemBackdrop = new MicaBackdrop { Kind = Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt };
            else if (tag == "Mica")
                App.CurrentWindow.SystemBackdrop = new MicaBackdrop { Kind = Microsoft.UI.Composition.SystemBackdrops.MicaKind.Base };
            else if (tag == "Acrylic")
                App.CurrentWindow.SystemBackdrop = new DesktopAcrylicBackdrop();
        }

        private void ColorBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string tag = btn.Tag?.ToString() ?? "";
                if (tag == "System")
                {
                    // Can't easily revert to system without app restart, but we can try to remove the overrides
                    Application.Current.Resources.Remove("SystemAccentColor");
                    Application.Current.Resources.Remove("SystemAccentColorLight1");
                    Application.Current.Resources.Remove("SystemAccentColorLight2");
                    Application.Current.Resources.Remove("SystemAccentColorLight3");
                    Application.Current.Resources.Remove("SystemAccentColorDark1");
                    Application.Current.Resources.Remove("SystemAccentColorDark2");
                    Application.Current.Resources.Remove("SystemAccentColorDark3");
                }
                else
                {
                    var color = HexToColor(tag);
                    ApplyAccentColor(color);
                }
                
                ColorChangeInfo.IsOpen = true;
            }
        }

        private void ApplyAccentColor(Windows.UI.Color color)
        {
            Application.Current.Resources["SystemAccentColor"] = color;
            Application.Current.Resources["SystemAccentColorLight1"] = color;
            Application.Current.Resources["SystemAccentColorLight2"] = color;
            Application.Current.Resources["SystemAccentColorLight3"] = color;
            Application.Current.Resources["SystemAccentColorDark1"] = color;
            Application.Current.Resources["SystemAccentColorDark2"] = color;
            Application.Current.Resources["SystemAccentColorDark3"] = color;

            // Optional: force an element theme refresh if possible to apply the new resources immediately
            if (App.CurrentWindow?.Content is FrameworkElement rootElement)
            {
                var currentTheme = rootElement.RequestedTheme;
                rootElement.RequestedTheme = currentTheme == ElementTheme.Dark ? ElementTheme.Light : ElementTheme.Dark;
                rootElement.RequestedTheme = currentTheme;
            }
        }

        private Windows.UI.Color HexToColor(string hex)
        {
            hex = hex.Replace("#", "");
            byte a = 255;
            byte r = 255, g = 255, b = 255;
            
            if (hex.Length == 6)
            {
                r = Convert.ToByte(hex.Substring(0, 2), 16);
                g = Convert.ToByte(hex.Substring(2, 2), 16);
                b = Convert.ToByte(hex.Substring(4, 2), 16);
            }
            else if (hex.Length == 8)
            {
                a = Convert.ToByte(hex.Substring(0, 2), 16);
                r = Convert.ToByte(hex.Substring(2, 2), 16);
                g = Convert.ToByte(hex.Substring(4, 2), 16);
                b = Convert.ToByte(hex.Substring(6, 2), 16);
            }
            return Windows.UI.Color.FromArgb(a, r, g, b);
        }
    }
}
