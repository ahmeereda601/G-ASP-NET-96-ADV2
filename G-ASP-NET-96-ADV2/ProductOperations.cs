using System;
using System.Collections.Generic;
using System.Text;

namespace G_ASP_NET_96_ADV2
{
    public static class ProductOperations
    {
        // Task 01
        // Func<Product, bool> is used because
        // the filter receives a Product and returns true or false.
        public static List<Product> SearchProducts(
            List<Product> products,
            Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }


        // Task 03.1
        // Action<Product> is used because
        // we want to perform an action on every product
        // without returning a value.
        public static void PrintReport(
            List<Product> products,
            Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }


        // Task 03.2
        // Func<Product, T> is used because
        // each Product is transformed into another type T.
        public static List<T> TransformProducts<T>(
            List<Product> products,
            Func<Product, T> transform)
        {
            List<T> result = new List<T>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }


        // Task 03.3
        // Predicate<Product> is used because
        // the condition checks a Product and returns true or false.
        public static List<Product> FilterProducts(
            List<Product> products,
            Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (predicate(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }
}
