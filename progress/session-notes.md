# Session Notes

## 2026-12-10 — Session 1: Programme start, environment check

- Loaded the learning programme and the additional public-content requirement document.
- Recorded programme start date as 2026-12-10 (rolling 12-month plan from this date, regardless of the "2027" filename).
- Inspected environment:
  - .NET SDK 10.0.401 installed, Host 10.0.12, RID osx-arm64.
  - Runtimes installed: Microsoft.NETCore.App 10.0.12, Microsoft.AspNetCore.App 10.0.12.
  - .NET 10 is the current LTS — no SDK changes needed.
  - Git 2.50.1 installed.
- No prior git repository existed in the workspace; initialised one and created `progress/` tracking files.
- Baseline assessment: strong on HTTP/client-server fundamentals (DNS, routing, Accept vs Content-Type) and class definition; interface terminology needs reinforcement later. Study availability agreed: ~2 hrs/day, every day.
- Requested that lesson explanations be illustrated with diagrams, not just prose — now maintaining a "Backend Engineering Programme — Diagrams" Claude artifact, one section per lesson.

## 2026-12-12 — Session 2: Lesson 1 complete

- Taught Module 1 Lesson 1 (.NET and C# orientation: SDK vs runtime vs CLR, compilation to IL, dotnet CLI, csproj/sln).
- Published a diagram to the shared artifact showing the SDK compiling to IL and the runtime's CLR executing it: https://claude.ai/artifact/X11w581kTjzzpXTtUgUHdU
- Exercise: console app prompting for name and printing the running .NET version via `Environment.Version.Major`.
  - First attempt: scaffolded in repo root instead of the assigned folder; left a nullable-reference warning (`Console.ReadLine()` assigned to non-nullable `string`) unaddressed.
  - Second attempt: introduced a new compile error by calling `.ToString()` on an already-`int` value and assigning the string result to an `int`.
  - Third attempt: correctly fixed both — used `?? "User"` for the null case and removed the stray `.ToString()`. Clean build, 0 warnings, 0 errors, correct output.
  - Moved the project into `csharp/fundamentals/lesson-01-orientation/`, renamed the csproj to match, added `.gitignore` for `bin/`/`obj/`. Committed.
- Knowledge check: 4/5 answered independently and correctly (SDK vs runtime, CLR's role, why prod servers skip the SDK, csproj vs sln). Needed an ELI5 walkthrough for why .NET compiles to IL instead of straight to machine code (the JIT trade-off) — now understood.
- Lesson 1 marked Completed. Public content (Output B / Part J) not yet produced for this lesson — pending.

## 2026-12-12 — Session 3: Lesson 2 complete

- Taught Module 1 Lesson 2 (variables, built-in types, `var` vs explicit typing, `decimal` vs `double`).
- Published two diagrams to the shared artifact: `var`/`int` compiling to identical IL, and `double` vs `decimal` on `0.10 + 0.20`.
- Exercise: shopping-cart line item (`csharp/fundamentals/lesson-02-types`) computing subtotal/tax/total.
  - First attempt: `TaxRate` named as a tax-inclusive multiplier (1.075) instead of the actual rate, no separate tax-amount step, and `productName`/`isGift` declared but unused — two CS0219 warnings.
  - Second attempt: all three issues fixed. Clean build, 0 warnings, correct output (`$161.22`).
- Knowledge check: answered independently with assists on variable-vs-constant and `char` vs `string` for a single value.
- Lesson 2 marked Completed. Public content produced: "Why $0.10 + $0.20 isn't always $0.30" (X + LinkedIn + illustration), pushed to GitHub under `content/2026-12-12-lesson-02-decimal-vs-double/`.
- A LinkedIn commenter (Slawomir D., C++/embedded engineer) pushed back on the Lesson 1 "write once, run anywhere" post citing endianness/embedded constraints; drafted a reply conceding the valid scope limitation rather than over-defending the original claim.
- Added a full explanatory comment block to both Lesson 1 and Lesson 2's `Program.cs` files at the user's request, so each exercise file doubles as standalone study notes.

## 2026-12-15 — Session 4: Lesson 3 complete

- Taught Module 1 Lesson 3 (conditionals, `switch` expressions, `while`/`do-while`/`for`).
- Published a diagram to the shared artifact contrasting `while` (condition checked first, body may run zero times) with `do-while` (body always runs at least once): https://claude.ai/artifact/X11w581kTjzzpXTtUgUHdU#lesson-03
- Exercise: PIN verification simulator (`csharp/fundamentals/lesson-03-control-flow`) — const PIN, max 3 attempts, escalating `switch` messages, immediate success exit, lockout after 3 failures.
  - First submission used a `while` loop with a comment justifying it as "we don't know how many attempts" — despite `maxAttempts` being a fixed constant. Verified both success and full-lockout runs behaved correctly; flagged the loop-choice reasoning as worth revisiting rather than as a blocking error.
  - User independently revised to a `for` loop after the question was raised, correctly connecting it to their own knowledge-check answer on `for` vs `while` for a known fixed count.
- Knowledge check: all 5 answered correctly and independently, including a concrete bug scenario for misplaced loop-exit logic.
- Lesson 3 marked Completed. Added a full explanatory comment block to the exercise file. Public content (Output B) and a LinkedIn reply to a deeper technical comment (on IEEE-754/math-library portability, extending the decimal-vs-double post) handled this session but not yet finalized/posted.
