using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[10];

        public Shipment this[int index]
        
        {
            get 
            {
                if (index < 0 || index >= shipments.Length)
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
                return shipments[index];
            }

            set
            { 
                if(index < 0 || index >= shipments.Length)
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
                shipments[index] = value;

            }

        }

        public Shipment this[string trackingNumber]
{
    get
    {
        foreach (Shipment shipment in shipments)
        {
            if (shipment != null &&
                shipment.trackingcode == trackingNumber)
            {
                return shipment;
            }
        }

        return null;
    }
}


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;    
                }
            }
            return false;



        }




    }
}
