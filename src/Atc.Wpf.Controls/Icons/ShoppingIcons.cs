namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for shopping and e-commerce: a bag, a basket, cart actions, a parcel, a delivery, a coupon, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ShoppingIcons
{
    /// <summary>Gets a shopping bag with handles.</summary>
    public static Geometry ShoppingBag { get; } = IconGeometries.Create("M5,8 H19 L18,21 H6 Z M9,11 V6 A3,3 0 0 1 15,6 V11");

    /// <summary>Gets a shopping basket.</summary>
    public static Geometry Basket { get; } = IconGeometries.Create("M3,10 H21 L19,20 H5 Z M7,10 L10,4 M17,10 L14,4 M9,13 V17 M12,13 V17 M15,13 V17");

    /// <summary>Gets a shopping cart with a plus (add to cart).</summary>
    public static Geometry CartAdd { get; } = IconGeometries.Create("M2,3 H5 L8,15 H19 L21,7 H6 M9,17.5 A1.5,1.5 0 1 1 8.99,17.5 Z M18,17.5 A1.5,1.5 0 1 1 17.99,17.5 Z M13.5,8.5 V13 M11.25,10.75 H15.75");

    /// <summary>Gets a shopping cart with a minus (remove from cart).</summary>
    public static Geometry CartRemove { get; } = IconGeometries.Create("M2,3 H5 L8,15 H19 L21,7 H6 M9,17.5 A1.5,1.5 0 1 1 8.99,17.5 Z M18,17.5 A1.5,1.5 0 1 1 17.99,17.5 Z M11,10.75 H16");

    /// <summary>Gets a shopping cart with a check mark.</summary>
    public static Geometry CartCheck { get; } = IconGeometries.Create("M2,3 H5 L8,15 H19 L21,7 H6 M9,17.5 A1.5,1.5 0 1 1 8.99,17.5 Z M18,17.5 A1.5,1.5 0 1 1 17.99,17.5 Z M10.5,10.5 L12.5,12.5 L16.5,8.5");

    /// <summary>Gets a parcel taped across the top.</summary>
    public static Geometry Package { get; } = IconGeometries.Create("M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M4,7.5 L12,12 L20,7.5 M12,12 V21 M8,5.25 L16,9.75 V13");

    /// <summary>Gets an open box with the flaps folded out.</summary>
    public static Geometry PackageOpen { get; } = IconGeometries.Create("M5,11 H19 V21 H5 Z M5,11 L2,6.5 H7 L9.5,11 M19,11 L22,6.5 H17 L14.5,11");

    /// <summary>Gets a parcel on the move with speed lines (delivery).</summary>
    public static Geometry Delivery { get; } = IconGeometries.Create("M9,5 H21 V19 H9 Z M13,5 V10 H17 V5 M2,8 H5.5 M3,12 H5.5 M2,16 H5.5");

    /// <summary>Gets a parcel with an arrow turning back (return).</summary>
    public static Geometry ReturnPackage { get; } = IconGeometries.Create("M10,12 H21 V21 H10 Z M14,12 V15 H17 V12 M7,3 L4,6 L7,9 M4,6 H12.5 A3,3 0 0 1 15.5,9");

    /// <summary>Gets a coupon: a ticket with a percent sign.</summary>
    public static Geometry Coupon { get; } = IconGeometries.Create("M3,6 H21 V10 A2,2 0 0 0 21,14 V18 H3 V14 A2,2 0 0 0 3,10 Z M14.5,9.5 L9.5,14.5 M9.5,9.5 H9.6 M14.5,14.5 H14.6");

    /// <summary>Gets a gift card with a ribbon and a bow.</summary>
    public static Geometry GiftCard { get; } = IconGeometries.Create("M2,8 H22 V20 H2 Z M8,8 V20 M8,8 C6,3.5 2.5,4.5 4,6.5 C5,7.8 8,8 8,8 M8,8 C10,3.5 13.5,4.5 12,6.5 C11,7.8 8,8 8,8 M12,16 H18");

    /// <summary>Gets a till receipt with a check mark (checkout).</summary>
    public static Geometry Checkout { get; } = IconGeometries.Create("M5,3 H19 V21 L16.67,19.5 L14.33,21 L12,19.5 L9.67,21 L7.33,19.5 L5,21 Z M8.5,11 L11,13.5 L15.5,9");

    /// <summary>Gets a shopping bag with a heart (wish list).</summary>
    public static Geometry Wishlist { get; } = IconGeometries.Create("M5,8 H19 L18,21 H6 Z M9,11 V6 A3,3 0 0 1 15,6 V11 M12,18.5 L9.5,16 A1.6,1.6 0 0 1 12,13.6 A1.6,1.6 0 0 1 14.5,16 Z");

    /// <summary>Gets a hanging sale label with a percent sign.</summary>
    public static Geometry Sale { get; } = IconGeometries.Create("M7,8 L12,3 L17,8 V21 H7 Z M12,6.5 H12.1 M14.5,11 L9.5,18 M9.8,11.5 H9.9 M14.2,17.5 H14.3");

    /// <summary>Gets an order: a clipboard with a list.</summary>
    public static Geometry Order { get; } = IconGeometries.Create("M9,4 H6 V21 H18 V4 H15 M9,2 H15 V6 H9 Z M9,11 H9.1 M12,11 H15 M9,15.5 H9.1 M12,15.5 H15");

    /// <summary>Gets boxes stacked in stock.</summary>
    public static Geometry Stock { get; } = IconGeometries.Create("M3,14 H10.5 V21 H3 Z M13.5,14 H21 V21 H13.5 Z M8.25,4 H15.75 V11 H8.25 Z M6.75,14 V16 M17.25,14 V16 M12,4 V6");

    /// <summary>Gets three stars (a rating).</summary>
    public static Geometry Rating { get; } = IconGeometries.Create("M12,2.4 L13.22,5.33 L16.37,5.58 L13.97,7.64 L14.7,10.72 L12,9.07 L9.3,10.72 L10.03,7.64 L7.63,5.58 L10.78,5.33 Z M6.5,12.3 L7.61,14.97 L10.49,15.2 L8.3,17.08 L8.97,19.9 L6.5,18.39 L4.03,19.9 L4.7,17.08 L2.51,15.2 L5.39,14.97 Z M17.5,12.3 L18.61,14.97 L21.49,15.2 L19.3,17.08 L19.97,19.9 L17.5,18.39 L15.03,19.9 L15.7,17.08 L13.51,15.2 L16.39,14.97 Z");

    /// <summary>Gets a speech bubble with a star (a review).</summary>
    public static Geometry Review { get; } = IconGeometries.Create("M3,4 H21 V17 H10 L5,21 V17 H3 Z M12,6.5 L13.06,9.04 L15.8,9.26 L13.71,11.06 L14.35,13.74 L12,12.3 L9.65,13.74 L10.29,11.06 L8.2,9.26 L10.94,9.04 Z");

    /// <summary>Gets a shopping bag with a check mark (order placed).</summary>
    public static Geometry BagCheck { get; } = IconGeometries.Create("M5,8 H19 L18,21 H6 Z M9,11 V6 A3,3 0 0 1 15,6 V11 M9,15 L11,17 L15,13");

    /// <summary>Gets a loyalty card with a star.</summary>
    public static Geometry LoyaltyCard { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M8,8.2 L9.01,10.62 L11.61,10.83 L9.63,12.53 L10.23,15.07 L8,13.71 L5.77,15.07 L6.37,12.53 L4.39,10.83 L6.99,10.62 Z M14,10 H19 M14,14 H18");

    /// <summary>Gets a parcel with a map marker (shipment tracking).</summary>
    public static Geometry Tracking { get; } = IconGeometries.Create("M3,12 H13 V21 H3 Z M6.5,12 V15 H9.5 V12 M17,12 C17,12 21,8.5 21,6 A4,4 0 0 0 13,6 C13,8.5 17,12 17,12 Z M17,6 H17.1");
}