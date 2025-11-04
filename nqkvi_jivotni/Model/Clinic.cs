using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public class Clinic
    {
        public Clinic(string clinicName)
        {
            ClinicName = clinicName;
            RegisteredAnimals = new List<Animal>();
        }
        public List<Animal> RegisteredAnimals { get; set; }
        public string ClinicName { get; set; }
        
    }
}
