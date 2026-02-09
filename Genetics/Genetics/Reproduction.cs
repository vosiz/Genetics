using Genetics.Cls;
using System;
using System.Collections.Generic;
using System.Linq;
using Vosiz.Extends;

namespace Genetics {

    public class Reproduction {

        Config ReproCfg;

        public Reproduction(Config config) {

            ReproCfg = config;
        }


        public Organism Reproduce(params Organism[] participents) {

            var cnt = participents.Count();
            if (cnt < 1)
                throw new ArgumentException("Not enought participients: found " + cnt);

            if (cnt == 1) { // asexual reprodution

                var assexual = participents[0];
                return MixProps(assexual, assexual);

            } else { // 2 or more partic.

                return MixProps(participents);
            }

        }

        /*
         * Mixing properties with probability
         * Example:
         * Gen 0) 50 %
         * Gen 1) 75 %
         * 75% = 50 % * (1 + 50 %)^diff(0-1) 
         */
        private Organism MixProps(params Organism[] participents) {

            double str_base = ReproCfg.GeneStrength; // gene strength

            var highest_gen = participents.Select(x => x.Generation).Max();
            var org = new Organism(highest_gen + 1);
            
            // collect all genes
            var genes = new Dictionary<string, Gene>();
            foreach (var part in participents) {

                var gen_diff = highest_gen - part.Generation;
                foreach (var prop in part.Properties) {

                    var name = prop.Key;
                    var g = genes.Keys.Contains(name) ? genes[name] : new Gene(name);
                    var strength = str_base * Math.Pow((1 + str_base), gen_diff);
                    if (g.Strengths.Keys.Contains(prop.Value)) {
                        g.Strengths[prop.Value] += (float)(strength);
                    } else {
                        g.Strengths.Add(prop.Value, (float)strength);
                    }
                    
                    genes.TryAdd(name, g);
                }
            }

            // Mix it
            foreach (var gene in genes) {

                try {

                    var strength = float.MinValue;
                    var prefereds = new List<object>();
                    foreach (var s in gene.Value.Strengths) {

                        if (s.Value > strength) {

                            strength = s.Value;
                            prefereds.Clear();
                            prefereds.Add(s.Key);
                        }
                    }

                    // random from prefered (if same chance)
                    var value = prefereds.RandomValue();

                    // pooled property template
                    var pool = Organism.PropPool[gene.Key];
                    var selected = pool.GetValue(value, prefereds, strength);

                    org.AddProperty(gene.Key, selected);

                } catch (Exception exc) {

                    throw exc;
                }


            }

            return org;
        }
    }
}
