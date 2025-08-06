using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoo5_OOP.Interface
{
    internal class TypeA : ISeries
    {
      public int Current {  get; set; }
      public void GetNext()
      {
            Current +=1;
      }

       



    }
}
