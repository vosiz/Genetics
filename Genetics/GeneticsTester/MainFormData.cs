using Genetics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vosiz.Extends;

namespace GeneticsTester {

    public enum ReproMethod {

        Asexual = 1,
        Sexual = 2,
        Orgy = 10,
    }

    enum PoolPropertiesKey { 
    
        [Description("color")]
        ColorTint,
    }

    partial class MainForm {

        public void InitReproduction() {

            // pool organism properties
            Genetics.Cls.Organism.PoolEnum<Data.ColorTint>(PoolPropertiesKey.ColorTint.GetDescription());

            var config = new Genetics.Config();
            ReproAlg = new Reproduction(config);
        }
    }
}
