using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment1Oop.Models
{
    public struct Shipment
    {
        private string description;
        private double weight;
        private decimal deliveryFee;

        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    throw new ArgumentException("Weight must be greater than Zero.");           
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value >= 0)
                    deliveryFee = value;
                else
                    throw new ArgumentException("Deliver Fee Cannot be Negative.");
            }
        }
    }
}
