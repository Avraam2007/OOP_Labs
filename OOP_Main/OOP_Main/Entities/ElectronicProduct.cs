using OOP_Main.Attributes;
using OOP_Main.Utilities;

namespace OOP_Main.Entities {
    public class ElectronicProduct : Product {
        private int power;
        private int maxVoltage;

        [Editable("Electronic power")]
        public int Power {
            get {
                return power;
            }
            protected set {
                power = value;
            }
        }

        [Editable("Electronic max voltage")]
        public int MaxVoltage {
            get {
                return maxVoltage;
            }
            protected set {
                maxVoltage = value;
            }
        }
        public ElectronicProduct(
            string article,
            string name,
            double price,
            int power,
            int maxVoltage,
            int supplierId
        ) : base(article, name, price, supplierId) {
            this.Power = power;
            this.MaxVoltage = maxVoltage;
        }

        public override double CalculateShippingCost() {
            return PriceTools.RoundPrice(0.1 + (Power * 0.005));
        }
    }
}
