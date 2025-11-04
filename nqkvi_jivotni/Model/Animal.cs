using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public abstract class Animal
    {
        public Animal(string name, int age, string ownerName)
        {
            Name = name;
            Age = age;
            OwnerName = ownerName;
        }
        public string Name { get; set; }
        public int Age { get; set; }
        public string OwnerName { get; set; }
        public abstract string MakeSound();
        public override string ToString()
        {
            return $"{Name} - {Age} - {OwnerName}";
        }
    }
}
