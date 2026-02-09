using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneticsTester {

    partial class MainForm {

        private void BtnClear_Click(object sender, EventArgs e) {

            TboxInfo.Text = string.Empty;
        }

        private void DisplayText(string text) {

            TboxInfo.Text += string.Format("{0}{1}", text, Environment.NewLine);
            TboxInfo.ScrollToCaret();
        }

        private void Error(string text) {

            DisplayText(string.Format("[Error]: " + text));
        }

        private void Exception(Exception exc) {

            Error($"{exc.GetType().ToString()}: " + exc.Message);
        }
    }
}
