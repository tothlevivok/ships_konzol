using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ships
{
    public class Ship
    {
        public int id { get; set; }
        public string name { get; set; }
        public double length { get; set; }
        public int ownerId { get; set; }

        public Ship(string name, double length)
        {
            this.name = name;
            this.length = length;
        }

        public override string ToString()
        {
            return $"ID: {id} - Hajó neve: {name} - hossz: {length}";
        }
    }
}
