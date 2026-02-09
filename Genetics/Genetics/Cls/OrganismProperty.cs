using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vosiz.Extends;
using Vosiz.Utils;

namespace Genetics.Cls {

    public abstract class OrganismPoolProperty {
    
        public string Key { set; get; }

        public abstract object GetRandom();
        public abstract object GetValue(params object[] pars);
    }

    // for enums and string (strictly defined array of values)
    public class DefinedOrganismPoolProperty : OrganismPoolProperty {

        public Dictionary<string, object> Definitions { private set; get; }

        public DefinedOrganismPoolProperty() {

            Definitions = new Dictionary<string, object>();
        }


        public override object GetRandom() {

            var key = Definitions.Keys.ToList().RandomValue();
            return Definitions[key];
        }

        public override object GetValue(params object[] pars) {

            try {

                var def_key = pars[0].ToString();
                return Definitions[def_key];

            } catch (Exception exc) {

                throw exc;
            }
        }


        public void AddValue(string key, object value) {

            Definitions.Add(key, value);
        }

    }

    // for numerical min-max
    //public class RangedOrganismPoolProperty : OrganismPoolProperty { 
    
    //    public double Min { private set; get; }
    //    public double Max { private set; get; }
    //    public double Step { private set; get; }

    //    public RangedOrganismPoolProperty(double min, double max, double step) {

    //        Min = min;
    //        Max = max;
    //        Step = step;
    //    }
    //}

}
