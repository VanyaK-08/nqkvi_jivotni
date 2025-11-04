using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public class Cat : Animal
    {
        public Cat(string name, int age, string ownerName) : base(name, age, ownerName)
        {
        }

        public override string MakeSound()
        {
            return $"Котката {Name} казва: Мяу!";
        }
    }
}
