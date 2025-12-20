using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_Implementation_collection
{
    internal class Node<T>
    {
        public T data;
        public Node<T> Next;
            public Node( T data)
        {
            this.data = data;
            this.Next = null ;
        }
    }

}
