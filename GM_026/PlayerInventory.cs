using System.Collections.Generic;
using UnityEngine;

namespace OzReview.GM025Altars
{
    public class PlayerInventory : MonoBehaviour
    {
        readonly Dictionary<KeyType, int> keys = new Dictionary<KeyType, int>();
        public int HerbCount { get; private set; }

        
        public void AddHerb()
        {
            HerbCount++;
        }







        public void AddKey(KeyType key)
        {
            if (key == KeyType.None) return;
            keys[key] = GetKeyCount(key) + 1;
        }



        public int GetKeyCount(KeyType key)
        {
            int count;
            return keys.TryGetValue(key, out count) ? count : 0;
        }


        public bool HasKey(KeyType key)
        {
            return GetKeyCount(key) > 0;
        }

        public bool UseKey(KeyType key)
        {

            if (!HasKey(key)) return false;



            int remaining = GetKeyCount(key) - 1;
            if (remaining == 0) keys.Remove(key);
            else keys[key] = remaining;


            return true;

        }

    }


}
