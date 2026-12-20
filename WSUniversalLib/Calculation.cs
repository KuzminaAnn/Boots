using System;
using System.Collections.Generic;

namespace WSUniversalLib
{
    public class Calculation
    {
        private static readonly Dictionary<int, double> CategoryCoefficients = new Dictionary<int, double>
        {
            { 1, 1.15 },
            { 2, 1.4 },
            { 3, 2.05 }
        };

        private static readonly Dictionary<int, double> SupplierLossPercentages = new Dictionary<int, double>
        {
            { 1, 0.003 },
            { 2, 0.0012 }
        };

        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0)
                return -1;

            if (discount < 0 || discount >= 1)
                return -1;

            if (!CategoryCoefficients.ContainsKey(categoryId))
                return -1;

            if (!SupplierLossPercentages.ContainsKey(supplierId))
                return -1;

            double categoryCoefficient = CategoryCoefficients[categoryId];
            double supplierLoss = SupplierLossPercentages[supplierId];

            double baseVolume = count * (price * (1 - discount)) * categoryCoefficient;
            double totalVolume = baseVolume / (1 - supplierLoss);

            return (int)Math.Ceiling(totalVolume);
        }
    }
}