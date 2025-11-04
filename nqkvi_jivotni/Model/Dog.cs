using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public class Dog : Animal
    {
        public Dog(string name, int age, string ownerName, string breed) : base(name, age, ownerName)
        {
            Breed = breed;
        }
        public string Breed { get; set; }

        public override string MakeSound()
        {
            return $"Кучето {Name} казва: Бау-бау!";
        }
    }
}
