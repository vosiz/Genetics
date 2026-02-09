using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vosiz.Utils;
using Genetics;
using Genetics.Cls;

namespace GeneticsTester {

    public partial class MainForm : Form {

        Reproduction ReproAlg;

        public MainForm() {

            InitializeComponent();

            // ui
            LoadReproMethods();

            // backend
            InitReproduction();
        }

        private void MainForm_Load(object sender, EventArgs e) {

            DisplayText("Loaded");
        }

        private void BtnGen_Click(object sender, EventArgs e) {

            DisplayText("ReproMethod: " + CboxReproMethod.SelectedItem);
            var method = (ReproMethod)CboxReproMethod.SelectedValue;
            int parents_cnt = 0;
            switch (method) {

                case ReproMethod.Asexual:
                    parents_cnt = 1;
                    break;

                case ReproMethod.Sexual:
                    parents_cnt = 2;
                    break;

                case ReproMethod.Orgy:
                    parents_cnt = Randomizer.Next(3, 5);
                    break;

                default:
                    throw new NotImplementedException("Unknown state: " + method);
            }

            List<Organism> orgs = new List<Organism>();
            FlowLayoutInput.Controls.Clear();
            for (int i = 0; i < parents_cnt; i++) {

                // model
                var org = RandomizeOrganism();
                orgs.Add(org);

                // view
                var orgc = new View.OrganismControl();
                orgc.SetName("Parent " + (i+1));
                foreach (var prop in org.Properties) {

                    orgc.AddProperty(prop.Key, prop.Value);
                }

                FlowLayoutInput.Controls.Add(orgc);
            }

            var offspring = ReproAlg.Reproduce(orgs.ToArray());

            FlowLayoutOutput.Controls.Clear();
            var orgc_off = new View.OrganismControl();
            orgc_off.SetName("Offspring");
            foreach (var prop in offspring.Properties) {

                orgc_off.AddProperty(prop.Key, prop.Value);
            }
            FlowLayoutOutput.Controls.Add(orgc_off);
        }


        private Organism RandomizeOrganism() {

            var org = new Organism();
            org.RandomizeProps();

            return org;
        }
    }
}
