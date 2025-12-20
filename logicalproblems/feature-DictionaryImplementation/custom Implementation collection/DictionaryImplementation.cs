using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_collection
{
    public class DictionaryImplementation<Tkey,Tvalue>
    {
        private class Entry
        {
            public Tkey key;
            public Tvalue value;
            public int HashCode;
            public Entry Next;
             
            public Entry (Tkey key,Tvalue value,int hash)
            {
                this.key = key;
                this.value = value;
                this.HashCode = hash;
            }

        }

        private Entry[] buckets;
        private int count;
        private const float LoadFactor = 0.75f;
        public DictionaryImplementation(int capacity = 16)
        {
            buckets = new Entry[capacity];
        }

        private int GetBucketIndex(int hash)
        {
            return Math.Abs(hash % buckets.Length);
        }

        private void Resize()
        {
            int newSize = buckets.Length * 2;
            Entry[] newBuckets = new Entry[newSize];

            foreach (var bucket in buckets)
            {
                Entry current = bucket;

                while (current != null)
                {
                    int newIndex = Math.Abs(current.HashCode % newSize);

                    // reinsert into new table
                    Entry nextNode = current.Next;
                    current.Next = newBuckets[newIndex];
                    newBuckets[newIndex] = current;

                    current = nextNode;
                }
            }

            buckets = newBuckets;
        }

        public void Add(Tkey key, Tvalue value)
        {
            int hash = key.GetHashCode();
            int index = GetBucketIndex(hash);

            Entry head = buckets[index];

           
            Entry current = head;
            while (current != null)
            {
                if (current.key.Equals(key))
                    throw new Exception("Key already exists");

                current = current.Next;
            }

           
            Entry newEntry = new Entry(key, value, hash);
            newEntry.Next = head;
            buckets[index] = newEntry;
            count++;

           
            if (count >= buckets.Length * LoadFactor)
            {
                Resize();
            }
        }

        public Tvalue Get(Tkey key)
        {
            int hash = key.GetHashCode();
            int index = GetBucketIndex(hash);

            Entry current = buckets[index];

            while (current != null)
            {
                if (current.key.Equals(key))
                    return current.value;

                current = current.Next;
            }

            throw new KeyNotFoundException("Key not found!");
        }

        public bool ContainsKey(Tkey key)
        {
            int hash = key.GetHashCode();
            int index = GetBucketIndex(hash);

            Entry current = buckets[index];

            while (current != null)
            {
                if (current.key.Equals(key))
                    return true;

                current = current.Next;
            }

            return false;
        }

        public bool Remove(Tkey key)
        {
            int hash = key.GetHashCode();
            int index = GetBucketIndex(hash);

            Entry current = buckets[index];
            Entry prev = null;

            while (current != null)
            {
                if (current.key.Equals(key))
                {
                    if (prev == null)
                        buckets[index] = current.Next;
                    else
                        prev.Next = current.Next;

                    return true;
                }

                prev = current;
                current = current.Next;
            }

            return false;
        }
    }

}

