// ============================================================================
// LESSON 2 NOTES — variables, built-in types, var vs explicit typing
// ============================================================================
//
// BUILT-IN TYPES USED HERE
//   string  — text (productName)
//   decimal — exact base-10 numbers, the right choice for money (price, tax,
//             totals) — see "decimal vs double" below
//   int     — whole numbers, no fractional part (quantity)
//   bool    — true/false (isGift)
//
// const vs variable
// `const decimal TaxRate = 0.075m;` is a compile-time constant: its value is
// baked into the code and can never change while the program runs. Use
// `const` for values that are genuinely fixed (a tax rate, a max attempt
// count), and a regular variable (`decimal subtotal = ...`) for anything
// that gets computed or can change.
// The `m` suffix on `0.075m` / `49.99m` tells the compiler "treat this
// literal as a decimal," not a double — without it, C# defaults numeric
// literals with a decimal point to `double`.
//
// var vs explicit type
// `var isGift = false;` and `bool isGift = false;` compile to IDENTICAL IL.
// `var` is NOT dynamic typing — the compiler still determines a single,
// fixed, static type at compile time (here, `bool`), it just infers it from
// the right-hand side instead of you spelling it out. `isGift` can never
// hold anything but a bool after this line, exactly as if you'd written
// `bool` explicitly. (Diagram: https://claude.ai/artifact/X11w581kTjzzpXTtUgUHdU#lesson-02)
//
// WHY decimal AND NOT double FOR MONEY
// `double` stores numbers in binary floating point, which cannot represent
// most base-10 fractions (like 0.1) exactly — the classic example is
// `0.10 + 0.20 != 0.30` when using doubles, because of tiny binary rounding
// error. `decimal` stores numbers in base-10 internally, so it represents
// amounts like $49.99 and 7.5% tax exactly, with no rounding surprises.
// Rule of thumb: money and anything that must match human-expected decimal
// arithmetic → `decimal`. Scientific/graphics calculations where tiny
// rounding error is acceptable and speed matters more → `double`.
// (Diagram: https://claude.ai/artifact/X11w581kTjzzpXTtUgUHdU#lesson-02b)
//
// STRING INTERPOLATION + FORMAT SPECIFIER
// `{total:C}` — the `:C` after the expression is a format specifier that
// renders the decimal as currency (adds the currency symbol, two decimal
// places) instead of printing the raw number.
//
// WHY THE FIRST ATTEMPT FAILED (kept here as a reminder of the reasoning)
// The original draft used `TaxRate = 1.075m` (a tax-inclusive multiplier)
// directly as "the total," with no separate tax-amount step, and declared
// `productName`/`isGift` without ever using them in output — which produced
// CS0219 "assigned but never used" warnings. Unused-variable warnings are a
// signal worth taking seriously: they usually mean either dead code, or (as
// here) a variable you meant to actually use somewhere. The fix was to name
// TaxRate as the real 7.5% rate, compute `taxAmount` as its own step, and
// make sure every declared variable appears in the output.
// ============================================================================

const decimal TaxRate = 0.075m;

string productName="iphone 14 pro max";
decimal price = 49.99m;
int quantity = 3;
var isGift = false; // compiler infers bool — fixed, same as writing `bool isGift`
decimal subtotal = price * quantity;
decimal taxAmount = subtotal * TaxRate;
decimal total = subtotal + taxAmount;
Console.WriteLine($"The total is: {total:C} for a {productName} with a quantity of {quantity}. Is it a gift? {isGift}");

