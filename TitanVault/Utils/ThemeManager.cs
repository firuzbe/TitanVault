using System.Drawing;
using System.Windows.Forms;

namespace TitanVault.Utils
{
    public static class ThemeManager
    {
        public static readonly Color LightBackColor = Color.FromArgb(240, 241, 242);
        public static readonly Color DarkBackColor = Color.FromArgb(66, 69, 73);

        private static string _currentTheme = "Light";

        public static string CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    ApplyThemeToAllForms();
                }
            }
        }

        public static void ApplyThemeToAllForms()
        {
            foreach (Form form in Application.OpenForms)
                ApplyThemeToForm(form);
        }

        public static void ApplyThemeToForm(Form form)
        {
            if (CurrentTheme == "Dark")
            {
                form.BackColor = DarkBackColor;
                SetControlsColor(form, true);
            }
            else
            {
                form.BackColor = LightBackColor;
                SetControlsColor(form, false);
            }
        }

        private static void SetControlsColor(Control parent, bool dark)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (dark)
                {
                    if (ctrl is Label) ctrl.ForeColor = Color.White;
                    else if (ctrl is Button btn)
                    {
                        btn.BackColor = Color.FromArgb(70, 70, 70);
                        btn.ForeColor = Color.White;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
                    }
                    else if (ctrl is TextBox txt)
                    {
                        txt.BackColor = Color.FromArgb(50, 50, 50);
                        txt.ForeColor = Color.White;
                        txt.BorderStyle = BorderStyle.FixedSingle;
                    }
                    else if (ctrl is LinkLabel link)
                        link.LinkColor = Color.LightBlue;
                    else if (ctrl is Panel pnl)
                        pnl.BackColor = Color.FromArgb(56, 59, 63);
                }
                else
                {
                    if (ctrl is Label) ctrl.ForeColor = SystemColors.ControlText;
                    else if (ctrl is Button btn)
                    {
                        btn.BackColor = SystemColors.Control;
                        btn.ForeColor = SystemColors.ControlText;
                        btn.FlatStyle = FlatStyle.Standard;
                    }
                    else if (ctrl is TextBox txt)
                    {
                        txt.BackColor = SystemColors.Window;
                        txt.ForeColor = SystemColors.WindowText;
                        txt.BorderStyle = BorderStyle.Fixed3D;
                    }
                    else if (ctrl is LinkLabel link)
                        link.LinkColor = Color.Blue;
                    else if (ctrl is Panel pnl)
                        pnl.BackColor = SystemColors.Control;
                }

                if (ctrl.HasChildren)
                    SetControlsColor(ctrl, dark);
            }
        }

        public static void ToggleTheme()
        {
            CurrentTheme = (CurrentTheme == "Light") ? "Dark" : "Light";
        }
    }
}