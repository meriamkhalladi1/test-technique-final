using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suggestion.Interfaces
{
  
        public interface IComparableTerm
        {
            IEnumerable<string> Filter(string term, IEnumerable<string> choices);
        }
    }


