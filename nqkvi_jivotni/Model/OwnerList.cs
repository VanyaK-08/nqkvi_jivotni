using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.Model
{
    public class OwnerList
    {
        public OwnerList()
        {
            Owners = new List<Owner>();
        }
        public List<Owner> Owners { get; set; }
    }
}
