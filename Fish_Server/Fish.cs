using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fish_Server
{
    public class Fish
    {
        public int id { get; set; }
        public string type { get; set; }
        public double weight { get; set; }

        public Fish(string type, double weight)
        {
            this.type = type;
            this.weight = weight;
        }

        public override string ToString() 
        {
            return $"Id: {id},type: {type},weight: w{weight}";
        }
    }
}
