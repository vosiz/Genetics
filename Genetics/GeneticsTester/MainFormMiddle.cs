using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vosiz.Extends;

namespace GeneticsTester {

    partial class MainForm {

        public void LoadReproMethods() {

            CboxReproMethod.DataSource = default(ReproMethod).GetAll().ToList();
        }
    }
}
