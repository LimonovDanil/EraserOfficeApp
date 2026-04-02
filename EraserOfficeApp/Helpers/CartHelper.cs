using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EraserOfficeApp.DB;
using EraserOfficeApp.Models;

namespace EraserOfficeApp.Helpers
{
    public static class CartHelper
    {
        public static List<CartItem> Items { get; private set; } = new List<CartItem>();

        public static void AddToCart(Products product, int quantity = 1)  // или Products product
        {
            var existing = Items.FirstOrDefault(i => i.ProductID == product.ProductID);
            if (existing != null)
                existing.Quantity += quantity;
            else
                Items.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity
                });
        }

        public static void Clear() => Items.Clear();

        public static decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);
    }
}
