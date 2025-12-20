using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_exception
{
    internal class InvalidPasswordException:Exception
    {
        public InvalidPasswordException( string message): base (message)
        {

        }
    }
}
