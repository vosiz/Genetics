using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Genetics.Cls {

    public class Gene {

        public Dictionary<object, float> Strengths;
        public string Name { private set; get; }

        public Gene(string name) {

            Name = name;
            Strengths = new Dictionary<object, float>();
        }
    }
}
