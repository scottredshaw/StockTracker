using StockManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Core.InventoryService
{
    public class InventoryService
    {
        private List<StockItem> _stockItems = new List<StockItem>();
        public void AddStock(string name, decimal price, int quantity)
        {
            bool exactMatchExists = _stockItems.Any(item => item.Name == name);
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(name);
            }
            if (quantity < 0) {
                throw new ArgumentOutOfRangeException("Quantity must be greater than 0");
            }
            if (price <= 0.0m)
            {
                throw new ArgumentOutOfRangeException("Price must be greater than 0");
            }
            if (exactMatchExists)
            {
                Console.WriteLine("wh");
                throw new ArgumentException("Item Name must be unique");
            }
            else
            {
                int newId;
                if(_stockItems.Count == 0)
                {
                    newId = 1;
                }
                else
                {
                    newId = _stockItems.Max(item => item.Id) + 1;
                }
                StockItem newItem = new StockItem {Id = newId, Name = name, Price = price, Quantity = quantity };
                _stockItems.Add(newItem);
            }

        }

        public IReadOnlyList<StockItem> ViewStock()
        {
            return _stockItems.AsReadOnly();
        }

        public StockItem? SearchStock(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) {
                throw new ArgumentNullException("Name is empty or null", nameof(name));
            }
            foreach (var item in _stockItems)
            {
                if (item.Name == name)
                {
                    return item;
                }
            }
            throw new KeyNotFoundException("Stock item was not found with that name");
        }

        public void UpdateStock(string name, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Name is empty or null", nameof(name));
            }
            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException("Quantity must be greater than 0");
            }

            StockItem? itemToUpdate = _stockItems.FirstOrDefault(item => item.Name == name);

            // Always check for null in case the user wasn't found
            if (itemToUpdate != null)
            {
                itemToUpdate.Quantity = quantity;
            }
            else
            {
                throw new KeyNotFoundException("Stock item was not found");
            }
        }

        public void DeleteStock(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Name is empty or null", nameof(name));
            }
            StockItem? itemToRemove = _stockItems.FirstOrDefault(item => item.Name == name);
            if (itemToRemove != null) {
                var removedBool = _stockItems.Remove(itemToRemove);
                Console.WriteLine($"Removed {itemToRemove} item");
            }
            else
            {
                throw new KeyNotFoundException("Stock item was not found");
            }
        }
    }
}
