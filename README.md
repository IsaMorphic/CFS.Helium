# Helium

Welcome to the home of the Helium project, a compiler for the G*b* language (pronunced G-flat, like the musical note). G*b* is a toy programming language originally designed by Isabelle Santin in 2024 for a college class project, and has since grown to become a fully functional language that transpiles directly to C# using .NET/Roslyn source generation. Inspired by functional languages such as F# and Haskell, G*b* is designed with a few key limitations in mind:

1. Only three data types allowed, integers, sequences, and functions.
2. Only basic integer arithmetic operations are exposed as operators.
3. Grammar is LL1 parsable.

These limitations are not arbitrary; in fact they are similar in prospect to Ken Thompson's *B* programming language, a procedural language with support for only one type, the machine word. Of course, G*b* is less limited than this, but the core ideal is to make the language as simple as possible while still providing Turing completeness. 

