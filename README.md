# Helium

Welcome to the home of the Helium project, a compiler for the G*b* language (pronounced G-flat, like the musical note). G*b* is a toy programming language originally designed by Isabelle Santin in 2024 for a college class project, and has since grown to become a fully functional language that transpiles directly to C# using .NET/Roslyn source generation. Inspired by functional languages such as F# and Haskell, G*b* is designed with a few key limitations in mind:

1. Only three data types allowed, integers, sequences, and functions.
2. Only basic integer arithmetic operations are exposed as operators.
3. Grammar is LL(1).

These limitations are not arbitrary; in fact they are similar in prospect to Ken Thompson's *B* programming language, a procedural language with support for only one type, the machine word. Of course, G*b* is less limited than this, but the core ideal is to make the language as simple as possible while still providing Turing completeness. 

# Grammar

The following section consists of the full BNF grammar for G*b*.

## Terminals

```
<kw> ::= "module" | "import"
<op> ::= "+" | "-" | "*" | "/" | "%" | "^" | "<" | ">" | "=" | "^=" | "<=" | ">=" | ".." | "|" | "?"
<const> ::= -?[0-9]+
<id> ::= [A-Za-z_][A-Za-z0-9_]*
```

## Non-terminals

```
<list> ::= <id> <list>
<value> ::= <id> | <const> | <op> | "(" <expr> ")"
<expr> ::= <value> <expr>
<statement> ::= <list> ":=" <expr> ";" | <kw> <id> ";"
```

## LL(1) Parsing Table

Next is the full parsing table for G*b* which indicates how production proceeds for each non-terminal, given the current non-terminal and its initial terminal. 

|               | `<kw>`                               | `<op>`                         | `<const>`                      | `<id>`                                          |
| ------------- | ------------------------------------ | ------------------------------ | ------------------------------ | ----------------------------------------------- |
| `<list>`      |                                      |                                |                                | `<list>` -> `<id>` `<list>`                     |
| `<value>`     |                                      | `<value>` -> `<op>`            | `<value>` -> `<const>`         | `<value>` -> `<id>`                             |
| `<expr>`      |                                      | `<expr>` -> `<value>` `<expr>` | `<expr>` -> `<value>` `<expr>` | `<expr>` -> `<value>` `<expr>`                  |
| `<statement>` | `<statement>` -> `<kw>` `<id>` `";"` |                                |                                | `<statement>` -> `<list>` `":="` `<expr>` `";"` |

| *(cont.)*     | `";"`         | `"("`                             | `")"`         | `":="`        |
| ------------- | ------------- | --------------------------------- | ------------- | ------------- |
| `<list>`      |               |                                   |               | `<list>` -> ε |
| `<value>`     |               | `<value>` -> `"("` `<expr>` `")"` |               |               |
| `<expr>`      | `<expr>` -> ε |                                   | `<expr>` -> ε |               |
| `<statement>` |               |                                   |               |               |

# Semantics

The G*b* programming language has a very simple set of semantic rules that govern the meaning of expressions, values, and statements. Importantly, these semantics are determined internally by the compiler via an Attributed Abstract Syntax Tree (AAST). Of course, the AAST itself is generated based on the AST, which is the output of the parser. Each node of the AAST stores a context field which tracks state such as names of values, and their types. 

## Types

The G*b* language only defines three kinds of elementary types:

1. Integers
2. Sequences of integers
3. Functions

## Functions

A function type can vary in two ways, primarily by its return type, and secondarily by the number of parameters it has. Functions can return values of any type, including other functions. Function parameters, on the other hand, are always integers. However, the final argument to any function value can be passed as a *sequence*, which the compiler interprets as iterating that function over each value in the sequence, and passing the result as a new sequence. Furthermore, function values can be *partially applied*, meaning their parameters can be curried to form new, more specialized versions of existing functions. 

## Expressions

Values in the AAST are annotated with their own elementary type. For example, literal constants are always integers, and operators are always treated as function values. Identifiers, on the other hand, index into the context field to figure out their type, which is immutable and therefore known at compile time. These elementary types are then analyzed from left to right to determine the type of every other subexpression 

Values are always concatenated directly to form expressions, and the compiler cascades their type data from left to right, recursively. The following example illustrates this process in code and tabular form:

```
" a + b
+ a b
```

| Value | Type                            |
| ----- | ------------------------------- |
| `+`   | Integer function (2 parameters) |
| `a`   | Integer value                   |
| `b`   | Integer value                   |

Then, using the cascading behavior described above, we can analyze the types of each subexpression in the tree as follows:

| Expression                         | Type                            |
| ---------------------------------- | ------------------------------- |
| `+`                                | Integer function (2 parameters) |
| `+ a` (partial application of `+`) | Integer function (1 parameter)  |
| `+ a b` (invocation of `+`)        | Integer value                   |

## Evaluation

Expressions in G*b* are evaluated similarly to how they are attributed during type analysis. Most important to this process is *function composition*, which refers to combining the results of different functions together in a single, concise expression. There are a few key rules to function composition, including restrictions on return types and number of parameters. 

### Function composition

Function composition in the language is illustrated by the following comparative example:

```
" Example A: sum of three integers (w/o composition)
+ c (+ a b)

" Example B: sum of three integers (w/ composition)
+ c + a b
```

Example A uses classical associativity to evaluate the binary expression `+ a b` *first*, then sum that result against `c`. Example B, on the other hand, does the exact same, however with one key semantic difference. Here it can be thought of as the binary operator `+` being passed directly as the second argument of the partial function `+ c`. The G*b* compiler treats this as passing the result of `+ a b` to the last argument of `+ c`, much like in example A. Importantly, though, the moment the compiler encounters the second `+`, it treats the rest of the expression as though the left value is now a function with 2 parameters, allowing one to abstract partial functions and apply them in right to left order automatically upon a single invocation. 

### Conditional operators

Since only integer values are allowed in the G*b* language, conditional operators have a unique implementation that is counter-intuitive when combined with its prefix operator notation. To understand this from a conceptual standpoint, we introduce the unit expression `()`. The unit expression is considered as a unique sentinel value that can be passed anywhere an integer is expected. The unit expression is not treated as an integer itself; any operator that accepts `()` as an input returns `()` as its output. Indeed, this also means that any Boolean expression written as ANDs and ORs can be evaluated in G*b* code, even using shortcut evaluation by natural extension; AND being represented by coercion and OR by composition as described above. 

Using the unit expression, one can define any conditional, binary operator *X* as the following procedure:

1. Evaluate *X* of *Left* and *Right*
2. If true, yield *Right*, or `()` otherwise

This procedure defines all conditional integer operators in the language, those being `<`, `>`, `<=`, `>=`, `=`, and `^=`. Furthermore, this implies that all values *except* the unit expression are considered "true". This is key to consider when using arbitrary input values as the condition for a branch. 

### Branching operators

Unlike most languages, branching in G*b* is implemented as a set of unique operators. At the moment, these are the selection (`|`) and coercive (`?`) operators. The selection operator is directly equivalent to the ternary operator in most C-like languages. It accepts three parameters, the true, false, and condition expressions. The selection operator always evaluates exactly two expressions; firstly the condition, then if true, the true expression, or the false expression otherwise. The result of the second expression to be evaluated is the result of the operation as a whole. 

The coercive operator is similar to the selection operator, though it accepts only *two* parameters, rather than three. This operator is similar to the null-coalescing operator in languages like C#, which evaluates the left operand first, then substitutes it with the right operand if it is `null`. The coercive operator behaves the exact same way, using `()` as the `null` stand-in. 

### Arithmetic operators

All basic arithmetic operations for integers are supported by G*b*, including addition (`+`), subtraction (`-`), multiplication (`*`), division (`/`), modulo (`%`), and exponentiation (`^`). They are all implemented as binary expressions with equal precedence using the rules of composition & evaluation order described previously. Whenever an arithmetic operation is evaluated over `()`, the result is also `()`. Furthermore, the language uses .NET's `BigInteger` type for all integer values, allowing for arbitrarily large integers to be calculated and used. This is useful for generating long (or indeed infinite) sequences of integers using iteration and/or recursion. 

### Sequence operators

Finally, this section describes the range operator (`..`), a binary operation that yields a sequence of integers as its result. Because its return type is a sequence, it must be explicitly evaluated before its result is passed to another function or operation. Given the expression `.. a b`, the return value is the sequence of all integers between and including `a` and `b`. If `a` is less than `b`, the returned sequence is given in ascending order. If `a` is greater than `b`, it is given in descending order. Otherwise, if `a` and `b` are equal, a sequence containing only that value is returned. Finally, if either `a` or `b` are `()`, the result is the empty sequence. Sequences in G*b* are equivalent to using a definite loop in a procedural language, allowing for explicit iteration without recursive function calls. An example use case is given next. 

```
" define a function
inc := (+) 1;

" run it in a loop (evaluate .. first)
plus_one := inc (.. 0 9);

" plus_one contains all integers 1 thru 10
_ := println plus_one;
```

## Names, Binding & Scope

The G*b* language uses a hierarchical naming scheme to determine how identifiers are bound to functions and values. The hierarchy is described as follows:

- Modules
  - Function value definitions
    - Function parameter definitions
  - Simple value definitions

### Module definitions

Modules are the largest unit of translation within the compiler. They consist of any number of definitions which can be accessed by other modules that import them. To define a module, first create a source file with the `.Gb` extension. Then place any `import` statements at the top of the file, followed by the `module` declaration. Typically, the name of the file is the same as the name given in the `module` statement. However, this is not an explicit requirement of the compiler. `import` also binds to the names given *in source*, not by the file system. `import` binds all definitions in the referenced module to the current translation context. This can sometimes cause conflicts when two modules define the same function or value. However, `import`  statements are not transitive; if A imports B and B imports C, the contents of C are not bound in the context of A, even though they are bound in B. 

### Function definitions

Within the context of a function definition, all other definitions contained within the same module are bound, regardless of their order. Furthermore, the types of value definitions are not always statically known right where they are defined. This occurs when, for example, a function is defined recursively, or uses A/B recursion. In these cases, the compiler will attribute the given subexpressions as having an `UndefinedValueType`, meaning it could be any of the types exposed by the language. One might guess that this leads to ambiguity for certain kinds of definitions; however, this is not the case as such functions always accept only integers as parameters. Therefore, the compiler can assume that those subexpressions are integer valued when used as such. 

Additionally, function parameters are not always explicitly bound. For example, when a name is bound to a function value without explicitly named parameters, those that remain are implicitly bound by the compiler at compile time. Definitions can also be evaluated anonymously by using the discard (`_`) identifier. Values bound to `_` are automatically executed by the compiler with their value discarded. This is useful, for example, when a function is only used to be executed, without regard to the input provided. 

# Runtime Library

To provide implementations for faculties such as standard I/O and mutable state in the G*b* language, the compiler provides a standard runtime library which couples with the compiler to execute arbitrary .NET code within the G*b* context. In other words, the runtime library provides a baseline set of functions that G*b* code can consume to create a Turing complete language. 

## Stacks

Stacks in the G*b* runtime can be thought of as a generalized, mutable collection of integers which can be manipulated by reference using the following set of functions.

```
" Create new stack instance (returns stack identifier as integer)
stk := create ();

" Release stack instance to the garbage collector
_ := delete stk;

" Add element N to end of stack instance
_ := push stk N;

" Remove element N from start of stack instance
N := pop stk;

" Get value N of first element in stack instance
N := peek stk;

" Insert element N at index i of stack instance
_ := ins stk i N;

" Remove element N at index i of stack instance
N := rm stk i;

" Read value N of i-th element of stack instance
N := get stk i;

" Set value of i-th element of stack instance to N
_ := set stk i N;

" Clear all contents of stack instance
_ := clear stk; 

" Get number of elements N in stack instance
N := count stk;

" Read elements of stack instance as sequence value
_ := iterate stk;
```

## Standard I/O

At the moment, Helium only provides application-level integration for .NET console applications. This integration includes support for `stdin` / `stdout` and command-line argument parsing. 

```
" Read single decimal integer from stdin
_ := read ();

" Read N decimal integers from stdin, or until input is invalid
_ := readn N;

" Read decimal integers from stdin until input is invalid
_ := readall ();

" Write decimal integer N to stdout (w/ trailing newline)
_ := println N;

" Write decimal integer N to stdout (w/o trailing newline)
_ := print N;

" Parse command-line arguments as a sequence of integers
_ := args ();
```

# Source Generation

The final section of this document will describe how to invoke Helium as an incremental source generator using C# .NET. The source generator in question is the `EntryPointSourceGenerator` exposed via `EntryPointAttribute`. The compiler executes in three main phases:

1. Parsing
2. Attribution
3. Code generation

If the compilation fails at any step, the subsequent steps will not execute and no additional code will be generated. Each module added to the project as an `AdditionalText` item with the `.Gb` extension will be processed into its functional equivalent as a C# source file and automatically added to the full compilation. For an example of how to use `EntryPointSourceGenerator` to write executable G*b* programs, see the demo project contained within this repository. 
