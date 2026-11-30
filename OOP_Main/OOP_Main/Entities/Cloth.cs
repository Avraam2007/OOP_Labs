using OOP_Main.Attributes;
using OOP_Main.Utilities;
using System;

namespace OOP_Main.Entities {
    public class Cloth : Product {
        private string material;

        [Editable("Cloth material")]
        public string Material {
            get {
                return material;
            }
            protected set {
                if (string.IsNullOrWhiteSpace(value)) {
                    throw new ArgumentException("Material name shouldn\'t be empty");
                }
                material = value;
            }
        }
        public Cloth(
            string article,
            string name,
            double price,
            string material,
            int supplierId
        ) : base(article, name, price, supplierId) {
            this.Material = material;
        }

        public override double CalculateShippingCost() { 
            return PriceTools.RoundPrice(Price * 0.05);
        }
    }
}
