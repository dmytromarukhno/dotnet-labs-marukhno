namespace ParcelTracking;

record Parcel(
    string TrackingNumber,
    string Carrier,
    string City,
    string Status,
    double WeightKg,
    int DaysInTransit);

record Order(string OrderId, string Customer, string TrackingNumber);
