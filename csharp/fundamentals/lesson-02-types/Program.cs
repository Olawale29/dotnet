const decimal TaxRate = 0.075m;  

string productName="iphone 14 pro max";
decimal price = 49.99m;
int quantity = 3;
var isGift = false; // compiler infers bool — fixed, same as writing `bool isGift`
decimal subtotal = price * quantity;
decimal taxAmount = subtotal * TaxRate;
decimal total = subtotal + taxAmount;
Console.WriteLine($"The total is: {total:C} for a {productName} with a quantity of {quantity}. Is it a gift? {isGift}");