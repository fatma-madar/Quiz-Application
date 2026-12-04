using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizApplication
{
    class FormHelper
    {
        public static void KeepCentered(Form form, Control panel)
        {
            EventHandler centerPanel = (sender, e) =>
            {
                panel.Left = (form.ClientSize.Width - panel.Width) / 2;
                panel.Top = (form.ClientSize.Height - panel.Height) / 2;
            };
            form.Load += centerPanel;
            form.Resize += centerPanel;
        }
    }
}
