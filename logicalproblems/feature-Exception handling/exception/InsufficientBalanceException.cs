using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.exception
{
    internal class InsufficientBalanceException :Exception
    {
        public InsufficientBalanceException( string message) : base(message)
        {

        }
    }
}
