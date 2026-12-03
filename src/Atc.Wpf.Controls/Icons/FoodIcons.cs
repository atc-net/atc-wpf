namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of food and drink: fruit, vegetables, bread, a pizza, a burger, coffee, a cake, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class FoodIcons
{
    /// <summary>Gets an apple.</summary>
    public static Geometry Apple { get; } = IconGeometries.Create("M12,7.5 C9,5.5 4,6.5 4,12.5 C4,17.5 8,21 10,21 C11,21 11.5,20.5 12,20.5 C12.5,20.5 13,21 14,21 C16,21 20,17.5 20,12.5 C20,6.5 15,5.5 12,7.5 Z M12,7.5 C12,5.5 12.5,4 14,3 M12,7 C10,6.5 8.5,5 8.5,3 C10.5,3 12,4.5 12,7 Z");

    /// <summary>Gets a pear.</summary>
    public static Geometry Pear { get; } = IconGeometries.Create("M12,6 C10,6 9.5,8 9.5,10 C9.5,12 5.5,13 5.5,16.5 C5.5,19.5 8.5,21 12,21 C15.5,21 18.5,19.5 18.5,16.5 C18.5,13 14.5,12 14.5,10 C14.5,8 14,6 12,6 Z M12,6 C12,4.5 12.5,3.5 13.5,2.5");

    /// <summary>Gets two cherries on their stalks.</summary>
    public static Geometry Cherry { get; } = IconGeometries.Create("M7.5,14 A3.5,3.5 0 1 1 7.49,14 Z M16.5,13 A3.5,3.5 0 1 1 16.49,13 Z M7.5,14 C8,9 11,5 15,3 M16.5,13 C16,9 15.5,6 15,3 M15,3 C17,2.5 19.5,3 20,5 C18,6 16,5 15,3 Z");

    /// <summary>Gets a bunch of grapes.</summary>
    public static Geometry Grapes { get; } = IconGeometries.Create("M12,5.8 A2.2,2.2 0 1 1 11.99,5.8 Z M7.5,5.8 A2.2,2.2 0 1 1 7.49,5.8 Z M16.5,5.8 A2.2,2.2 0 1 1 16.49,5.8 Z M9.75,10.3 A2.2,2.2 0 1 1 9.74,10.3 Z M14.25,10.3 A2.2,2.2 0 1 1 14.24,10.3 Z M12,14.8 A2.2,2.2 0 1 1 11.99,14.8 Z M12,5.8 V2.5");

    /// <summary>Gets a banana.</summary>
    public static Geometry Banana { get; } = IconGeometries.Create("M4,8 C4,16 10,21 19,18.5 C20,18 20,16.5 19,16.5 C12,17 8,12 7,5.5 Z M7,5.5 L6,3");

    /// <summary>Gets a lemon.</summary>
    public static Geometry Lemon { get; } = IconGeometries.Create("M3,12 L5,10.5 C6,7 9,5.5 12,5.5 C15,5.5 18,7 19,10.5 L21,12 L19,13.5 C18,17 15,18.5 12,18.5 C9,18.5 6,17 5,13.5 Z", angleDeg: -35);

    /// <summary>Gets an orange with a leaf.</summary>
    public static Geometry Orange { get; } = IconGeometries.Create("M12,5 A8,8 0 1 1 11.99,5 Z M12,5 C13,3 15.5,2.5 17,3 C16,5 14,5.5 12,5 Z M12,10 H12.1");

    /// <summary>Gets a strawberry.</summary>
    public static Geometry Strawberry { get; } = IconGeometries.Create("M12,21 C7,19 4,14 4,10.5 C4,8 7,7.5 12,8.5 C17,7.5 20,8 20,10.5 C20,14 17,19 12,21 Z M7,6 C9,6 11,7 12,8.5 C13,7 15,6 17,6 M12,8.5 V3.5 M9,12 H9.1 M15,12 H15.1 M12,15.5 H12.1");

    /// <summary>Gets a slice of watermelon.</summary>
    public static Geometry Watermelon { get; } = IconGeometries.Create("M3,7.5 A9,9 0 0 0 21,7.5 Z M6.5,7.5 A5.5,5.5 0 0 0 17.5,7.5 M10,10.5 H10.1 M14,10.5 H14.1 M12,13 H12.1");

    /// <summary>Gets a carrot.</summary>
    public static Geometry Carrot { get; } = IconGeometries.Create("M8,8 H16 L12,21 Z M12,8 V3 M10,8 L8,4 M14,8 L16,4 M9.5,12 H12 M11,16 H13", angleDeg: 45);

    /// <summary>Gets a chili pepper.</summary>
    public static Geometry Pepper { get; } = IconGeometries.Create("M5,9 C3,15 8,21 19,21 C14,18 11,14 10,9 Z M5,9 C6,7 9,7 10,9 M7.5,7.5 C7.5,5 9,3 11,3");

    /// <summary>Gets a mushroom.</summary>
    public static Geometry Mushroom { get; } = IconGeometries.Create("M3,12 A9,8 0 0 1 21,12 Z M9,12 V19 A2,2 0 0 0 11,21 H13 A2,2 0 0 0 15,19 V12 M8.5,8 H8.6 M15,7 H15.1");

    /// <summary>Gets half an avocado with its stone.</summary>
    public static Geometry Avocado { get; } = IconGeometries.Create("M12,3 C15,3 16,8 17.5,11 C19,14 19,21 12,21 C5,21 5,14 6.5,11 C8,8 9,3 12,3 Z M12,12 A3,3 0 1 1 11.99,12 Z");

    /// <summary>Gets a slice of bread.</summary>
    public static Geometry Bread { get; } = IconGeometries.Create("M6,20 V11.5 A4,4 0 0 1 8,4 H16 A4,4 0 0 1 18,11.5 V20 Z");

    /// <summary>Gets a croissant.</summary>
    public static Geometry Croissant { get; } = IconGeometries.Create("M3,17 C3,11 7,7 12,7 C17,7 21,11 21,17 L17.5,14 C16,12 14,11 12,11 C10,11 8,12 6.5,14 Z M8,8.5 L10,11.3 M16,8.5 L14,11.3");

    /// <summary>Gets a wedge of cheese.</summary>
    public static Geometry Cheese { get; } = IconGeometries.Create("M3,11 L17,5 L21,11 Z M3,11 V19 H21 V11 M8,15 H8.1 M13,14 H13.1 M17,16 H17.1");

    /// <summary>Gets an egg.</summary>
    public static Geometry Egg { get; } = IconGeometries.Create("M12,3 C16,3 19,10 19,14 A7,7 0 0 1 5,14 C5,10 8,3 12,3 Z");

    /// <summary>Gets a fried egg.</summary>
    public static Geometry FriedEgg { get; } = IconGeometries.Create("M12,3 C16,3 17,6 19,8 C22,11 20,15 19,17 C17,21 13,20 11,20.5 C7,21 4,19 4,15 C4,12 3,10 5,7 C7,4 9,3 12,3 Z M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a burger.</summary>
    public static Geometry Burger { get; } = IconGeometries.Create("M4,10 C4,6 8,4 12,4 C16,4 20,6 20,10 Z M3,13.5 C5,12 7,15 9,13.5 C11,12 13,15 15,13.5 C17,12 19,15 21,13.5 M4,17 H20 V18 A2,2 0 0 1 18,20 H6 A2,2 0 0 1 4,18 Z");

    /// <summary>Gets a hot dog.</summary>
    public static Geometry HotDog { get; } = IconGeometries.Create("M6,8 H18 A3,3 0 0 1 18,14 H6 A3,3 0 0 1 6,8 Z M3,11 V13 A5,5 0 0 0 8,18 H16 A5,5 0 0 0 21,13 V11 M8,11 L10,10 L12,12 L14,10 L16,11", angleDeg: -30);

    /// <summary>Gets a taco.</summary>
    public static Geometry Taco { get; } = IconGeometries.Create("M3,19 A9,9 0 0 1 21,19 Z M3,19 C3,15 5,12 7,11 M6,9 C7,7.5 8,8 9,7 C10,6 11,6.5 12,6 C13,6.5 14,6 15,7 C16,8 17,7.5 18,9");

    /// <summary>Gets a bowl of noodles with chopsticks.</summary>
    public static Geometry Noodles { get; } = IconGeometries.Create("M3,12 H21 C21,17 17,20 12,20 C7,20 3,17 3,12 Z M7,12 C7,9 9,9 9,12 M10,12 C10,9 12,9 12,12 M14,9 L20,3 M16,10 L21,6");

    /// <summary>Gets a bowl of rice.</summary>
    public static Geometry Rice { get; } = IconGeometries.Create("M3,12 H21 C21,17 17,20 12,20 C7,20 3,17 3,12 Z M5,12 C6,7.5 18,7.5 19,12 M10,21 H14");

    /// <summary>Gets a chicken drumstick.</summary>
    public static Geometry Drumstick { get; } = IconGeometries.Create("M10.5,13.5 C8,11 9,5 13,3.5 C17,2 22,7 20.5,11 C19,15 13,16 10.5,13.5 Z M10.5,13.5 L6.5,17.5 M6.5,17.5 C5,16 3,17 3.5,18.5 C2.5,19.5 4,21.5 5.5,20.5 C7,21 8,19 6.5,17.5 Z");

    /// <summary>Gets a cup of hot coffee.</summary>
    public static Geometry Coffee { get; } = IconGeometries.Create("M4,10 H16 V15 A4,4 0 0 1 12,19 H8 A4,4 0 0 1 4,15 Z M16,11 H17.5 A2.5,2.5 0 0 1 17.5,16 H16 M8,3 C7,4.5 9,5.5 8,7 M12,3 C11,4.5 13,5.5 12,7 M3,21.5 H17");

    /// <summary>Gets a mug.</summary>
    public static Geometry Mug { get; } = IconGeometries.Create("M5,5 H16 V19 A2,2 0 0 1 14,21 H7 A2,2 0 0 1 5,19 Z M16,8 H18 A2,2 0 0 1 20,10 V14 A2,2 0 0 1 18,16 H16");

    /// <summary>Gets a teapot.</summary>
    public static Geometry Teapot { get; } = IconGeometries.Create("M5,11 C5,17 8,20 12,20 C16,20 19,17 19,11 Z M8,11 C8,8.5 16,8.5 16,11 M12,8.6 V6.5 M5.5,14 C4,14 3,12 2.5,10 M18.5,13 C21,13 21.5,16 18,17.5");

    /// <summary>Gets a takeaway cup with a lid.</summary>
    public static Geometry TakeawayCup { get; } = IconGeometries.Create("M5,7 H19 M6,7 L6.5,4.5 H17.5 L18,7 M6.5,7 L8,21 H16 L17.5,7 M7.3,12 H16.7");

    /// <summary>Gets a wine glass.</summary>
    public static Geometry WineGlass { get; } = IconGeometries.Create("M7,3 H17 C17,9 15,12 12,12 C9,12 7,9 7,3 Z M12,12 V21 M8,21 H16 M7.3,7 H16.7");

    /// <summary>Gets a mug of beer.</summary>
    public static Geometry Beer { get; } = IconGeometries.Create("M5,8 H15 V20 H5 Z M15,10 H17 A2,2 0 0 1 19,12 V15 A2,2 0 0 1 17,17 H15 M5,8 C4.5,5.5 7,4 9,5 C10,3.5 13,3.5 14,5 C15.5,5 16,6.5 15,8 M8.5,11 V17 M11.5,11 V17");

    /// <summary>Gets a cocktail glass.</summary>
    public static Geometry Cocktail { get; } = IconGeometries.Create("M4,4 H20 L12,13 Z M12,13 V21 M8,21 H16 M6.7,7 H17.3");

    /// <summary>Gets a bottle.</summary>
    public static Geometry Bottle { get; } = IconGeometries.Create("M10,2.5 H14 V7 C16.5,8 17,9.5 17,11 V21 H7 V11 C7,9.5 7.5,8 10,7 Z M7,13 H17 M7,18 H17");

    /// <summary>Gets a baby bottle.</summary>
    public static Geometry BabyBottle { get; } = IconGeometries.Create("M10.5,6 C10.5,3 13.5,3 13.5,6 M8,6 H16 V8.5 H8 Z M8.5,8.5 V20 A1,1 0 0 0 9.5,21 H14.5 A1,1 0 0 0 15.5,20 V8.5 M8.5,13 H11 M8.5,16.5 H11");

    /// <summary>Gets a juice box with a straw.</summary>
    public static Geometry Juice { get; } = IconGeometries.Create("M6,7 H18 V21 H6 Z M14,7 V3 L17,2 M12,11 A3,3 0 1 1 11.99,11 Z");

    /// <summary>Gets an ice cream cone.</summary>
    public static Geometry IceCream { get; } = IconGeometries.Create("M7,10 L12,21 L17,10 Z M7,10 A5,5 0 0 1 17,10 M8.5,13.5 L13,17.5 M15.5,13.5 L11,17.5");

    /// <summary>Gets a birthday cake with candles.</summary>
    public static Geometry Cake { get; } = IconGeometries.Create("M4,12 H20 V21 H4 Z M4,15.5 C6,17 8,14 10,15.5 C12,17 14,14 16,15.5 C18,17 20,14 20,15.5 M8,9 V12 M12,9 V12 M16,9 V12 M8,6 H8.1 M12,6 H12.1 M16,6 H16.1");

    /// <summary>Gets a cupcake.</summary>
    public static Geometry Cupcake { get; } = IconGeometries.Create("M6,13 H18 L16.5,21 H7.5 Z M10,13 L10.5,21 M14,13 L13.5,21 M6,13 C3.5,13 4,9 7,9.5 C7,6 10,5 12,6 C14,5 17,6 17,9.5 C20,9 20.5,13 18,13 M12,6 V3.5");

    /// <summary>Gets a cookie with a bite taken out.</summary>
    public static Geometry Cookie { get; } = IconGeometries.Create("M20.5,11 A9,9 0 1 1 13,3 C13,5 14.5,6.5 16.5,6.5 C16.5,9 18.5,11 20.5,11 Z M8,9 H8.1 M9,15 H9.1 M14,13 H14.1 M14,17.5 H14.1");

    /// <summary>Gets a wrapped sweet.</summary>
    public static Geometry Candy { get; } = IconGeometries.Create("M12,8 A4,4 0 1 1 11.99,8 Z M8.5,10 L4,7 V17 L8.5,14 M15.5,10 L20,7 V17 L15.5,14", angleDeg: -30);

    /// <summary>Gets a lollipop.</summary>
    public static Geometry Lollipop { get; } = IconGeometries.Create("M12,3 A6,6 0 1 1 11.99,3 Z M12,15 V22 M12,9 A1,1 0 0 1 14,9 A2,2 0 0 1 10,9 A3,3 0 0 1 16,9");

    /// <summary>Gets a donut with sprinkles.</summary>
    public static Geometry Donut { get; } = IconGeometries.Create("M12,4 A8,8 0 1 1 11.99,4 Z M12,9 A3,3 0 1 1 11.99,9 Z M7,9 L8,8 M16,8 L17,9 M7.5,15 L8.5,16 M15.5,16 L16.5,15");

    /// <summary>Gets a bucket of popcorn.</summary>
    public static Geometry Popcorn { get; } = IconGeometries.Create("M5,9 H19 L17,21 H7 Z M10,9 L10.5,21 M14,9 L13.5,21 M5,9 C3.5,6 6,4 8,5.5 C9,3 12,2.5 13,4.5 C15,3 18,4 17.5,6 C19.5,6.5 20,8 19,9");

    /// <summary>Gets a fork and a knife (restaurant).</summary>
    public static Geometry ForkKnife { get; } = IconGeometries.Create("M5,3 V8 C5,9.5 6,10.5 7,10.5 C8,10.5 9,9.5 9,8 V3 M7,3 V21 M17,21 V3 C15,4 14,7 14,11 C14,13 15,14 17,14");

    /// <summary>Gets a spoon.</summary>
    public static Geometry Spoon { get; } = IconGeometries.Create("M12,3 C14.5,3 15.5,5.5 15.5,7.5 C15.5,10 14,11.5 12,11.5 C10,11.5 8.5,10 8.5,7.5 C8.5,5.5 9.5,3 12,3 Z M12,11.5 V21");

    /// <summary>Gets a cooking pot with a lid.</summary>
    public static Geometry CookingPot { get; } = IconGeometries.Create("M5,10 H19 V18 A3,3 0 0 1 16,21 H8 A3,3 0 0 1 5,18 Z M2,12 H5 M19,12 H22 M4,7.5 H20 M12,7.5 V5 M10,5 H14");

    /// <summary>Gets a chef's hat.</summary>
    public static Geometry ChefHat { get; } = IconGeometries.Create("M7,14 C4,14 2.5,11 3.5,9 C4.5,6.5 7,6 8.5,7 C9,4.5 10.5,3.5 12,3.5 C13.5,3.5 15,4.5 15.5,7 C17,6 19.5,6.5 20.5,9 C21.5,11 20,14 17,14 V20 H7 Z M7,17 H17");

    /// <summary>Gets a corn cob in its husk.</summary>
    public static Geometry Corn { get; } = IconGeometries.Create("M12,2.5 C14.5,2.5 15.5,6 15.5,10 C15.5,14 14,16 12,16 C10,16 8.5,14 8.5,10 C8.5,6 9.5,2.5 12,2.5 Z M12,21 C8,20 5,16 5.5,10 C8,12 9,14 10,16 M12,21 C16,20 19,16 18.5,10 C16,12 15,14 14,16 M8.6,7 H15.4 M8.6,11 H15.4");

    /// <summary>Gets a slice of pizza.</summary>
    public static Geometry Pizza { get; } = IconGeometries.Create("M12,21 L3,6 C9,2 15,2 21,6 Z M4.7,8.8 C9,6 15,6 19.3,8.8 M9.5,11.5 H9.6 M14.5,11.5 H14.6 M12,16 H12.1");
}