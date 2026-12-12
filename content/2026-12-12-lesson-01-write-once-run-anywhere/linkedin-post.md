Why can the exact same application run on Windows, macOS, and Linux without being rewritten for each one?

It's easy to assume the answer is "the language just works everywhere." The real mechanism is more specific, and it's worth understanding if you build or ship backend software.

When you write code in a compiled language like C#, it isn't translated straight into instructions for one specific processor. Instead, it's compiled once into an intermediate, universal format. Think of it as a set of universal instructions rather than instructions in any single computer's native language.

That universal format is what actually ships to a server, a laptop, or a container. Wherever it lands, a small runtime component reads those universal instructions and turns them into real, native execution on that specific machine, right before running them.

This has a very practical consequence for backend engineering: a production server only needs that smaller execution component installed, not the full development toolchain used to write and compile the code. Less installed, a smaller footprint, and a clearer separation between "build" and "run" environments.

The cost is a small, one-time translation step before execution starts on each machine, compared to code compiled directly for one specific processor. The benefit is a single build that can run anywhere a compatible runtime exists, with nothing rewritten.

This is one of the first concepts I worked through while studying the .NET platform properly. Simple on the surface, but it explains a lot of decisions in how backend applications actually get built and deployed.
