namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for money and finance: coins, a banknote, currency signs, a bank, a piggy bank, a receipt, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class FinanceIcons
{
    /// <summary>Gets a coin.</summary>
    public static Geometry Coin { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,6.5 A5.5,5.5 0 1 1 11.99,6.5 Z");

    /// <summary>Gets two coins.</summary>
    public static Geometry Coins { get; } = IconGeometries.Create("M9,3 A6,6 0 1 1 8.99,3 Z M15.5,9.2 A6,6 0 1 1 9.2,15.5");

    /// <summary>Gets a banknote.</summary>
    public static Geometry Banknote { get; } = IconGeometries.Create("M2,6 H22 V18 H2 Z M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z M6,12 H6.1 M18,12 H18.1");

    /// <summary>Gets a dollar sign.</summary>
    public static Geometry Dollar { get; } = IconGeometries.Create("M16,7 C16,5 14,4 12,4 C9.5,4 8,5.3 8,7.5 C8,12 16,10 16,15.5 C16,18 14,19 12,19 C9.5,19 8,18 8,16 M12,2 V21");

    /// <summary>Gets a euro sign.</summary>
    public static Geometry Euro { get; } = IconGeometries.Create("M17,6.27 A7,7 0 1 0 17,17.73 M4,10 H13 M4,14 H13");

    /// <summary>Gets a pound sign.</summary>
    public static Geometry Pound { get; } = IconGeometries.Create("M17,20 H7 C9,18 9.5,16 9.5,13 V8 A4,4 0 0 1 17,7 M6,13 H14");

    /// <summary>Gets a yen sign.</summary>
    public static Geometry Yen { get; } = IconGeometries.Create("M6,3 L12,11 L18,3 M12,11 V21 M7,13 H17 M7,17 H17");

    /// <summary>Gets a krone sign (kr).</summary>
    public static Geometry Krone { get; } = IconGeometries.Create("M5,4 V20 M5,15 L11,9 M7.5,12.5 L11,20 M14,9 V20 M14,13 C14,10.5 16,9 19,9");

    /// <summary>Gets a crypto currency sign.</summary>
    public static Geometry Crypto { get; } = IconGeometries.Create("M7,4 V20 M7,4 H13.5 A3.75,3.75 0 0 1 13.5,11.5 H7 M7,11.5 H14.25 A4.25,4.25 0 0 1 14.25,20 H7 M10,2 V4 M13,2 V4 M10,20 V22 M13,20 V22");

    /// <summary>Gets a bank building with columns.</summary>
    public static Geometry Bank { get; } = IconGeometries.Create("M3,9 H21 L12,3 Z M6,11 V17 M10,11 V17 M14,11 V17 M18,11 V17 M3,20 H21");

    /// <summary>Gets a piggy bank.</summary>
    public static Geometry PiggyBank { get; } = IconGeometries.Create("M19,10 C18,7 15.5,6 12.5,6 C8,6 5,8.5 5,12 C5,14.5 6.5,16 8,17 V20 H11 V18.5 H14 V20 H17 V17 C18,16.3 18.7,15.5 19,14.5 H21 V10 Z M11,9 H15 M16,11.5 H16.1 M5,11 C3.5,11 3,10 3.5,9");

    /// <summary>Gets a receipt.</summary>
    public static Geometry Receipt { get; } = IconGeometries.Create("M5,3 H19 V21 L16.67,19.5 L14.33,21 L12,19.5 L9.67,21 L7.33,19.5 L5,21 Z M8,8 H16 M8,12 H16 M8,15.5 H13");

    /// <summary>Gets an invoice.</summary>
    public static Geometry Invoice { get; } = IconGeometries.Create("M5,3 H15 L19,7 V21 H5 Z M15,3 V7 H19 M8,10 H11 M14,10 H16 M8,13.5 H11 M14,13.5 H16 M13,17.5 H16");

    /// <summary>Gets a percent sign.</summary>
    public static Geometry Percent { get; } = IconGeometries.Create("M19,5 L5,19 M7,4.5 A2.5,2.5 0 1 1 6.99,4.5 Z M17,14.5 A2.5,2.5 0 1 1 16.99,14.5 Z");

    /// <summary>Gets a money bag.</summary>
    public static Geometry MoneyBag { get; } = IconGeometries.Create("M10,7 C5,10 4,14 4,16.5 C4,19.5 6.5,21 12,21 C17.5,21 20,19.5 20,16.5 C20,14 19,10 14,7 M9.5,3 H14.5 L13.5,7 H10.5 Z M14,12.5 C14,11.7 13.2,11.3 12,11.3 C10.8,11.3 10,11.8 10,12.6 C10,14.5 14,13.7 14,15.6 C14,16.4 13.2,17 12,17 C10.8,17 10,16.5 10,15.7 M12,10 V18.3");

    /// <summary>Gets a balance (pair of scales).</summary>
    public static Geometry Balance { get; } = IconGeometries.Create("M12,3 V20 M7,20 H17 M5,7 H19 M5,7 L2,14 Q5,17.5 8,14 Z M19,7 L16,14 Q19,17.5 22,14 Z");

    /// <summary>Gets a currency exchange (two coins and arrows).</summary>
    public static Geometry Exchange { get; } = IconGeometries.Create("M7,3 A4,4 0 1 1 6.99,3 Z M17,13 A4,4 0 1 1 16.99,13 Z M13,5 H17 A2,2 0 0 1 19,7 V10 M17,8 L19,10 L21,8 M11,19 H7 A2,2 0 0 1 5,17 V14 M7,16 L5,14 L3,16");

    /// <summary>Gets a cash register.</summary>
    public static Geometry CashRegister { get; } = IconGeometries.Create("M3,14 H21 V21 H3 Z M5,14 L6,8 H18 L19,14 M9,8 V4 H15 V8 M9,11 H9.1 M12,11 H12.1 M15,11 H15.1 M10,17.5 H14");

    /// <summary>Gets a discount badge with a percent sign.</summary>
    public static Geometry Discount { get; } = IconGeometries.Create("M12,2.5 L14.98,4.79 L18.72,5.28 L19.21,9.02 L21.5,12 L19.21,14.98 L18.72,18.72 L14.98,19.21 L12,21.5 L9.02,19.21 L5.28,18.72 L4.79,14.98 L2.5,12 L4.79,9.02 L5.28,5.28 L9.02,4.79 Z M15,9 L9,15 M9.5,9.5 H9.6 M14.5,14.5 H14.6");

    /// <summary>Gets a price tag.</summary>
    public static Geometry PriceTag { get; } = IconGeometries.Create("M3,12 V4 A1,1 0 0 1 4,3 H12 L21,12 L12,21 Z M7.5,7.5 H7.6");

    /// <summary>Gets a cheque.</summary>
    public static Geometry Cheque { get; } = IconGeometries.Create("M2,6 H22 V18 H2 Z M5,10 H12 M5,14.5 C6.5,12.5 7.5,16 9,14 C10,13 10.5,15 12,14.5 M15,14 H19");

    /// <summary>Gets a cash machine (ATM).</summary>
    public static Geometry Atm { get; } = IconGeometries.Create("M3,4 H21 V12 H3 Z M7,8 H17 M6,12 V21 H18 V12 M9,15 H15");

    /// <summary>Gets a candlestick price chart.</summary>
    public static Geometry Candlestick { get; } = IconGeometries.Create("M5,3 V21 M3.5,7 H6.5 V15 H3.5 Z M12,3 V21 M10.5,6 H13.5 V11 H10.5 Z M19,3 V21 M17.5,10 H20.5 V18 H17.5 Z");
}