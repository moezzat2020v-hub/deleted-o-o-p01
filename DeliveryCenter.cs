using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_Opp_01
{
    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[10];

        public Shipment? this[int index]
        {
            get => (index >= 0 && index < _shipments.Length) ? _shipments[index] : null;
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value!;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                foreach (var shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return shipment;
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

    }
}
