using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fast_Food_Resturaunt_Digital_System
{
    internal class InventoryService
    {
        public static List<Item> LoadFromCSV(string filePath) 
        {
            List<Item> items = new List<Item>();
            if (!File.Exists(filePath)) return items;
        }
    }
}
