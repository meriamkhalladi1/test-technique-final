using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suggestion.Interfaces;

namespace Suggestion.Services
{
    public class DifferenceCalculator: IDifferenceCalculator
    {
       
            public int GetDifferenceScore(string dest, string src)
            {
                int diff = 0;

                for (int i = 0; i < dest.Length; i++)
                {
                    if (dest[i] != src[i])
                        diff++;
                }

                return diff;
            }
        }
    }
