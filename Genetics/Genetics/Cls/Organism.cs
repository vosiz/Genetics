using System;
using System.Collections.Generic;
using System.Text;
using Vosiz.Extends;

namespace Genetics.Cls {

    public enum GameteOrigin { 
    
        Nonspecified,
        Male,
        Female
    }

    public class Organism {

        public static Dictionary<string, OrganismPoolProperty> PropPool =
            new Dictionary<string, OrganismPoolProperty>();

        public Guid Id { private set; get; }
        public uint Generation { private set; get; }
        public Dictionary<int, Organism> Parents { private set; get; }
        public Dictionary<string, object> Properties { private set; get; }

        //public static void PoolProperties(string key, List<object> values) {

        //    //PropPool.TryAdd(key, values);
        //}

        //public static void PoolDefinedProperties(string key, List<object> values) {

        //    foreach (var v in values) {

        //        var defined = new DefinedOrganismPoolProperty() {

        //            .Key = key,
        //        };
        //    }
        //}

        public static void PoolObjects(string id, List<object> objs) {

            throw new NotImplementedException();
        }

        public static void PoolEnum<T>(string key) where T : Enum {

            var pool = GetPool<DefinedOrganismPoolProperty>(key);
            var enums = default(T).GetAll();
            foreach (var e in enums) {

                var id = e.GetDescription();
                pool.AddValue(id, e);
            }
        }

        private static T GetPool<T>(string key) where T : OrganismPoolProperty, new() {

            PropPool.TryAdd(key, new T());
            var v = PropPool.TryGet(key);
            return (T)v;
        }

        public Organism(uint gen = 0) {

            Id = Guid.NewGuid();
            Generation = gen;
            Parents = new Dictionary<int, Organism>();
            Properties = new Dictionary<string, object>();
        }

        public void SetParent(int origin, Organism parent) {

            Parents.TryAdd(origin, parent, true);
        }

        public void AddProperty(string key, object obj) {

            Properties.TryAdd(key, obj);
        }

        public void RandomizeProps() {

            foreach (var prop in PropPool) {

                AddProperty(prop.Key, prop.Value.GetRandom());
            }
        }

    }
}
