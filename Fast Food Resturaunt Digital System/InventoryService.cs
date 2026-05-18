using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fast_Food_Resturaunt_Digital_System
{
    internal static class InventoryService
    {
        public static List<Item> LoadFromCSV(string filePath) 
        {
            List<Item> items = new List<Item>();
            if (!File.Exists(filePath)) return items;

            var lines = File.ReadAllLines(filePath).Skip(1);

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if(parts.Length >= 3)
                {
                    try
                    {
                        int id = int.Parse(parts[0]);
                        string name = parts[1];
                        decimal price = decimal.Parse(parts[2]);

                        int quantity = 0;

                        items.Add(new Item(id, name, price, quantity));
                    }
                    catch{}
                }
            }
            return items;
        }

        public static void SaveToCSV(string filepath, List<Item> items)
        {
            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine("ID,Name,UnitPrice,Quantity");

                foreach( var p in items)
                {
                    string line = $"{p.ProductID},{p.ProductName},{p.UnitPrice},{p.UnitQuantity}";
                    writer.WriteLine(line);
                }
            }
        }
    }
}
