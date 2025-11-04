using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public class Owner
    {
        public Owner(string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Animals = new List<Animal>();
        }

        public List<Animal> Animals { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }

        public void AddAnimal(Animal a)
        {
            Animals.Add(a);
        }
    }
}
