using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Genetics {

    public class Config {

        private static readonly float BASE_MUTATION_CHANCE = 0.1f;
        private static readonly float BASE_GENE_STRENGTH = 0.5f;

        public float Mutation = BASE_MUTATION_CHANCE;
        public float GeneStrength = BASE_GENE_STRENGTH;

        public Config() { }

        public void Normalize() {

            Mutation = Clampf(0.0f, 1.0f, Mutation);
            GeneStrength = Clampf(0.5f, 1.0f, GeneStrength);
        }

        private float Clampf(float min, float max, float value) {

            if (value > max)
                return max;
            if (value < min)
                return min;

            return value;
        }

        private int Clamp(int min, int max, int value) {

            return (int)Clampf((float)min, (float)max, (float)value);
        }
    }

}
