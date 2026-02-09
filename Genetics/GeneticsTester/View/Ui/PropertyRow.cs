using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeneticsTester.View.Ui {
    public partial class PropertyRow : UserControl {
        
        public PropertyRow() {

            InitializeComponent();
        }

        public void Init(string name, object value) {

            LblName.Text = name;
            LblValue.Text = value.ToString();
        }
    }
}
