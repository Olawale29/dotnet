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
