using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeneticsTester.View {
    public partial class OrganismControl : UserControl {

        public OrganismControl() {

            InitializeComponent();

            LblName.Text = string.Empty;
        }

        public void SetName(string name) {

            LblName.Text = name;
        }

        public void AddProperty(string name, object value) {

            var row = new Ui.PropertyRow();
            row.Init(name, value);
            FlowPanelPanel.Controls.Add(row);
        }
    }
}
