namespace Assignment_09;

// Shipment types
public class StandardShipment : Shipment
{
    public StandardShipment(string code, decimal weight, DeliveryAddress address, string status)
        : base(code, weight, address, status) { }

    public override string ShipmentType => "Standard";
    public override decimal EstimatedCost => Weight * 10;
}

public class ExpressShipment : Shipment
{
    public ExpressShipment(string code, decimal weight, DeliveryAddress address, string status)
        : base(code, weight, address, status) { }

    public override string ShipmentType => "Express";
    public override decimal EstimatedCost => Weight * 20;
}

public class InternationalShipment : Shipment
{
    public InternationalShipment(string code, decimal weight, DeliveryAddress address, string status)
        : base(code, weight, address, status) { }

    public override string ShipmentType => "International";
    public override decimal EstimatedCost => Weight * 50;
}
