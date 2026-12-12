// ============================================================================
// LESSON 1 NOTES — .NET orientation: SDK, Runtime, CLR, and IL
// ============================================================================
//
// THE BIG PICTURE
// You write C# source code. The SDK's compiler (Roslyn) turns it into IL
// (Intermediate Language) — not machine code, a universal in-between format.
// At run time, the CLR (Common Language Runtime) JIT-compiles that IL into
// real machine code for whatever CPU/OS it's running on. That's how the same
// compiled app runs on Windows, Mac, and Linux without a rewrite: you ship
// IL once, and each machine's own CLR turns it into native instructions.
//   SDK = tools to build (compiler, CLI, project templates)
//   Runtime = what's needed to run an already-built app (CLR + base libraries)
//   The SDK includes a runtime, so you can build AND run with just the SDK.
//
// `dotnet build` → compiles source into IL (a .dll) using the SDK.
// `dotnet run`   → builds, then hands the IL to the CLR, which JITs and runs it.
//
// WHY THIS FILE WORKS THE WAY IT DOES
//
// Console.ReadLine() returns `string?` (nullable) — the compiler can't prove
// the user will type anything before hitting Ctrl+D/EOF, so it marks the
// return type as "might be null" to force you to handle that case.
// `?? "User"` is the null-coalescing operator: "use the left side, unless
// it's null, then use the right side instead." Without it, you'd get
// warning CS8600 for assigning a possibly-null value to a non-nullable
// `string` variable — the compiler flagging a real gap in your logic, not
// being pedantic.
//
// Environment.Version.Major is already an `int` (not a string), so no
// conversion is needed before using it in the string interpolation below.
// (Earlier attempt mistakenly added `.ToString()` then tried assigning that
// string into an `int` variable — that's error CS0029: a hard type mismatch,
// not a warning, so the build fails entirely until it's fixed.)
//
// $"..." is string interpolation — {name} and {version} are evaluated and
// inserted into the string at the position they appear, instead of manually
// concatenating with +.
//
// PHP COMPARISON
// PHP is dynamically typed — a variable's type is decided at run time and
// can change. C# is statically typed — a variable's type is fixed at compile
// time, and the compiler checks every assignment against it before the
// program ever runs. That's why C# catches the string→int mismatch above as
// a compile error, while the PHP equivalent would only fail (or silently
// misbehave) when that line actually executed.
// ============================================================================

Console.WriteLine("What's your name?");
string name = Console.ReadLine() ?? "User";
int version = Environment.Version.Major;
Console.WriteLine($"Hello, {name}! You're running a .NET {version} application.");
