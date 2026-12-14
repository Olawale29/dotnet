// ============================================================================
// LESSON 3 NOTES — conditionals, switch, and choosing a loop
// ============================================================================
//
// if / else
// Straightforward branching — but C# requires the condition to actually be
// a `bool`. `if (someInt)` does not compile the way `if ($someInt)` does in
// PHP, where any non-zero value is treated as true. C# forces you to write
// the comparison explicitly (e.g. `if (someInt > 0)`), which protects you
// from accidentally treating "a count" as "whether something exists."
//
// switch expression (`attempts switch { 0 => ..., 1 => ..., _ => ... }`)
// Matches a value against patterns and evaluates to a result directly —
// no `break` needed, and no implicit fall-through risk. This is different
// from PHP/C's classic `switch` statement, where forgetting a `break` lets
// execution silently continue into the next case. C#'s switch (statement
// OR expression form) never falls through by default — the compiler
// enforces it, so that specific class of bug simply can't happen here.
// `_` is the catch-all pattern, equivalent to `default`.
//
// while vs do-while vs for — which loop, and why
// `while` checks its condition BEFORE running the body, so the body can run
// zero times if the condition is false immediately. `do-while` checks AFTER
// running the body once, so the body always runs at least once, even if the
// condition was already false. Picking the wrong one is a real bug, not a
// style preference — e.g. a `do-while` version of this PIN loop would
// prompt once more even after attempts were already exhausted.
// `for` is the more natural fit when the number of iterations is known
// up front (here, a fixed `maxAttempts`) — its header bundles init,
// condition, and increment together, which both documents the fixed count
// and removes a place for an off-by-one bug to hide. `while`/`do-while`
// suit loops whose end condition is only known at run time (e.g. "retry
// until a network call succeeds").
// (Diagram: https://claude.ai/artifact/X11w581kTjzzpXTtUgUHdU#lesson-03)
//
// WHY THIS CODE'S CONTROL FLOW IS CORRECT
// `attempts` is read by the `switch` BEFORE being incremented, so the
// message always reflects the number of WRONG guesses made so far (0 wrong
// → "2 left", 1 wrong → "1 left", 2 wrong → "no attempts left"). The
// success `break` sits inside the `if` branch, before the `else` branch
// that increments `attempts` — so a correct guess exits immediately and
// never touches the attempt counter, regardless of which attempt it was.
// ============================================================================

const string pin= "1234";
int attempts = 0;
const int maxAttempts = 3;

for(; attempts < maxAttempts; ) //we used for loop because we know the maximum number of attempts
{
    Console.WriteLine("Enter your PIN:");
    string? input = Console.ReadLine(); //nullable string because the user might hit Ctrl+D/EOF without typing anything

    if(input == pin)
    {
        Console.WriteLine("Access granted.");
        break;
    }
    else
    {
       string message = attempts switch
        {
            0 => "Incorrect PIN. You have 2 attempts left.",
            1 => "Incorrect PIN. You have 1 attempt left.",
            _ => "Incorrect PIN. No attempts left."
        };
        Console.WriteLine(message);
        attempts++;
    }
}

if (attempts == maxAttempts)
{
    Console.WriteLine("Account locked. Too many incorrect attempts.");
}

