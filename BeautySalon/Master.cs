using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon
{
    public class Master
    {
        public string FullName { get; set; }
        public string Specialization { get; set; }

        public override string ToString()
        {
            return FullName;
        }
    }
}
