I built a small PIN-verification exercise this week: enter your PIN, get 3 tries, get locked out after the third wrong attempt.

Simple enough — until you pick the wrong kind of loop.

Most languages give you two close cousins: `while` and `do-while`. The difference sounds tiny: one checks its condition before running the loop body, the other checks after.

That tiny difference has real consequences. A `while` loop can run its body zero times — if the condition is already false, it skips straight past. A `do-while` loop always runs its body at least once, no matter what the condition already says.

Apply that to a PIN-retry system: build it with `do-while` by mistake, and the app will prompt for a PIN one more time even after all 3 attempts are already used up — because `do-while` doesn't check "are we still allowed to try again?" until after it's already asked.

It's a one-word difference in the code. It's the difference between an account actually being locked, and looking locked while quietly still accepting guesses.

Neither loop is "wrong" on its own — `do-while` is exactly right when you genuinely need something to happen at least once before you can even check the condition (reading the first item before knowing if there's a next one, for example). But for a hard attempt limit, the loop you pick isn't a style choice. It's part of the security logic.
