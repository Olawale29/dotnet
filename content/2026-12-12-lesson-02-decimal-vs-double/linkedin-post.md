Why does $0.10 + $0.20 sometimes come out to $0.30000000000000004 instead of $0.30?

It's not a typo, and it's not a bug in your code specifically. Most programming languages represent numbers like 0.1 and 0.2 using a format that can't store them exactly, the same way 1/3 can't be written exactly in decimal. For most calculations, that tiny rounding error doesn't matter. For money, it does.

A one cent discrepancy on a single transaction looks harmless. Multiply it across millions of transactions in a financial system, and it becomes a real accounting problem, and in some industries, a compliance one.

This is why backend languages built for business software typically offer a dedicated type for exact decimal math, separate from the fast, approximate one used for science and graphics. In C#, that's decimal versus double. The rule I'm applying as I build with it: anything representing money uses decimal, never double. Anything else, where tiny rounding differences genuinely don't matter, double is fine and faster.

Small decision, but it's exactly the kind of detail that separates code that happens to work in testing from code that's actually safe to run with real transactions.
