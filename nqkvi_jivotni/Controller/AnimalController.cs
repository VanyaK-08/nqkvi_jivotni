using nqkvi_jivotni.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Controller
{
    public class AnimalController
    {
         OwnerList owners;
         Clinic clinic;
        public AnimalController(string clinicName)
        {
            owners = new OwnerList();
            clinic = new Clinic(clinicName);
        }
        public string AddOwner(string name, string phonenumber)
        {
            Owner owner = new Owner(name, phonenumber);
            owners.Owners.Add(owner);
            return "Owner added!";
        }
        public string RegisterDog(string ownerName, string ownerPhone, string dogName, int dogAge, string dogBreed)
        {
            var search = owners.Owners.FirstOrDefault(x => x.PhoneNumber == ownerPhone);
            Dog dog = new Dog(dogName, dogAge, ownerName, dogBreed);
            if (search == null)
            {
                Owner owner = new Owner(ownerName, ownerName);
                owners.Owners.Add(owner);
                owner.AddAnimal(dog);
            }
            else
            {
                search.AddAnimal(dog);
            }
            clinic.RegisteredAnimals.Add(dog);
            return "Dog added.";
        }
        public string RegisterCat(string ownerName, string ownerPhone, string catName, int catAge)
        {
            var search = owners.Owners.FirstOrDefault(x => x.PhoneNumber == ownerPhone);
            Cat cat = new Cat(catName, catAge, ownerName);
            if (search == null)
            {
                Owner owner = new Owner(ownerName, ownerName);
                owners.Owners.Add(owner);
                owner.AddAnimal(cat);
            }
            else
            {
                search.AddAnimal(cat);
            }
            clinic.RegisteredAnimals.Add(cat);
            return "Dog added.";
        }
        public string ListAllAnimals()
        {
            string res = "";
            foreach (var item in clinic.RegisteredAnimals)
            {
                res += $"{item.ToString()}\n";
            }
            return res;
        }
        public string ListAllAnimalsByOwner(string ownerName)
        {
            var search = owners.Owners.FirstOrDefault(x => x.Name == ownerName);
            string res = "";
            foreach (var item in search.Animals)
            {
                res += $"{item.ToString()}\n";
            }
            return res;
        }
        public string MakeAllSound()
        {
            string res = "";
            foreach (var item in clinic.RegisteredAnimals)
            {
                res += $"{item.MakeSound()}\n";
            }
            return res;
        }
    }
}
