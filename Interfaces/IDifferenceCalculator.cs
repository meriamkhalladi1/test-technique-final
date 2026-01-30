using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Suggestion.Interfaces
{
    public interface IDifferenceCalculator
    {
        int GetDifferenceScore(string dest, string src);
    }
}
