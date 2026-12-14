# Learning Progress Tracker

## Current status
- Programme start date: 2026-12-10
- Current programme month: Month 0 (Phase 0 — environment and baseline)
- Current phase: Phase 0: Environment and baseline
- Current module: Month 1, Module 3 — Control flow and methods
- Current lesson: Completed
- Last completed lesson: Month 1, Module 3, Lesson 1 — Conditionals and loops (`if`/`switch`, `while`/`do-while`/`for`)
- Next lesson: Month 1, Module 3, Lesson 2 — Methods (parameters, return values, overloading)
- Current blockers: None
- Study plan: ~2 hours/day, every day (agreed 2026-12-12)

## Environment (recorded 2026-12-10)
- OS: macOS (Darwin 26.4, arm64)
- .NET SDK: 10.0.401
- .NET runtimes installed: Microsoft.NETCore.App 10.0.12, Microsoft.AspNetCore.App 10.0.12
- .NET 10 is the current LTS release (even-numbered .NET versions are LTS)
- Git: 2.50.1 (Apple Git)
- Workspace: /Applications/XAMPP/xamppfiles/htdocs/dotnet (git repo initialised 2026-12-10)

## Skills
- C#: Not yet assessed
- .NET: Not yet assessed
- ASP.NET Core: Not yet assessed
- SQL and EF Core: Not yet assessed
- Security: Not yet assessed
- Testing: Not yet assessed
- Architecture: Not yet assessed
- System design: Not yet assessed
- Distributed systems: Not yet assessed
- DevOps and cloud: Not yet assessed

## Projects
| Project | Status | Repository | Next task |
|---|---|---|---|
| Lesson 1: .NET orientation console app (`csharp/fundamentals/lesson-01-orientation`) | Completed | This repo | None |
| Lesson 2: shopping cart line item, decimal/int/bool/var (`csharp/fundamentals/lesson-02-types`) | Completed | This repo | None |
| Lesson 3: PIN verification simulator, if/switch/loops (`csharp/fundamentals/lesson-03-control-flow`) | Completed | This repo | None — move to Lesson 4 (methods) |

## Assessments
| Date | Topic | Score | Gaps | Follow-up |
|---|---|---|---|---|
| 2026-12-12 | Lesson 1 knowledge check: SDK/runtime/CLR, csproj/sln | 4/5 independent, 5/5 with ELI5 assist on IL trade-off | Needed help connecting "why IL over native code" (cost/benefit framing) | Revisit if compilation trade-offs resurface in Month 7 (performance) |
| 2026-12-12 | Lesson 2 knowledge check: variable vs constant, var inference, decimal vs double, static vs dynamic typing | 3/5 independent, 5/5 with assists | Conflated "variable vs constant" with "var vs explicit type"; didn't initially know the static-typing trade-off; picked `string` instead of `char` for a single-letter grade | Revisit variable/constant distinction and char's purpose briefly at start of Lesson 3 if it resurfaces |
| 2026-12-15 | Lesson 3 knowledge check: while vs do-while, strict bool in `if`, switch fall-through, for vs while, loop-exit trade-offs | 5/5 independent | None — also independently revised exercise from `while` to `for` after a loop-choice question, correctly applying their own Q4 answer | None |

## Public content
| Date | Topic | Platform | URL | Accuracy checked |
|---|---|---|---|---|
| 2026-12-12 | How compiled code runs on any machine (SDK → universal format → runtime) | X, LinkedIn | Posted — see `content/2026-12-12-lesson-01-write-once-run-anywhere/` | Yes — based on Lesson 1 concepts the user demonstrated understanding of |
| 2026-12-12 | Why $0.10 + $0.20 isn't always $0.30 (decimal vs double for money) | X, LinkedIn | Drafted, not yet posted — see `content/2026-12-12-lesson-02-decimal-vs-double/` | Yes — based on Lesson 2 exercise, where the user correctly used `decimal` throughout |
| 2026-12-15 | A PIN lockout bug hiding in one word: while vs do-while | X, LinkedIn | Drafted, not yet posted — see `content/2026-12-15-lesson-03-while-vs-do-while/` | Yes — based on Lesson 3 exercise and the loop-choice discussion the user reasoned through correctly |

## Next session
- Lesson: Month 1, Module 3, Lesson 2 — Methods (parameters, return values, overloading)
- Prerequisite: Lesson 3 completed
- Exercise: TBD when Lesson 4 is taught
