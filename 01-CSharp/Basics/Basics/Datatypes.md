# C# Data Types - Overview

> **Module:** C# Fundamentals
>
> **Chapter:** Data Types
>
> **File:** overview.md
>
> **Prerequisites**
>
> - CLR Architecture
> - Compilation & Execution
> - Variables
>
> **Difficulty:** ⭐⭐☆☆☆
>
> **Estimated Reading Time:** 15 Minutes

---

# What are Data Types?

A **Data Type** defines the kind of value a variable can store.

It tells the compiler and the CLR:

- What type of data is being stored.
- How much memory should be allocated.
- What range of values is allowed.
- What operations can be performed.
- How the value should be represented internally.

Example:

```csharp
int age = 22;
```

Here,

- `int` → Datatype
- `age` → Variable
- `22` → Value

The datatype `int` tells the CLR to allocate memory for a **32-bit signed integer**.

---

# Why Do We Need Data Types?

Imagine writing:

```csharp
x = 10;
```

Later,

```csharp
x = "Hello";
```

Later,

```csharp
x = true;
```

Without data types, the compiler would never know:

- How much memory to allocate.
- Which operations are valid.
- How to interpret the stored bits.

Data types solve this problem.

---

# C# is a Strongly Typed Language

C# is a **strongly typed language**.

This means every variable has a well-defined type.

Example:

```csharp
int age = 22;
```

Invalid:

```csharp
age = "Twenty Two";
```

Compilation Error.

The compiler catches these mistakes before the program runs.

---

# C# is Statically Typed

C# is also a **statically typed language**.

The datatype is determined at **compile time**.

Example:

```csharp
double salary = 45000.75;
```

The compiler already knows that `salary` is a `double`.

---

# Common Type System (CTS)

Unlike many programming languages, C# follows the **Common Type System (CTS)**.

CTS defines every datatype available inside .NET.

At the highest level:

```text
                 object
                    │
        ┌───────────┴────────────┐
        │                        │
   Value Types             Reference Types
```

Every datatype belongs to one of these two categories.

---

# Classification of Data Types

```text
Data Types
│
├── Value Types
│
└── Reference Types
```

This is the official CLR classification.

Many tutorials instead use

```text
Primitive

and

Non-Primitive
```

but internally the CLR only recognizes **Value Types** and **Reference Types**.

---

# Value Types

A Value Type stores the **actual value**.

Examples:

- int
- long
- bool
- float
- double
- decimal
- char
- enum
- struct

Example:

```csharp
int age = 22;
```

The variable directly stores

```text
22
```

---

# Reference Types

Reference Types store a **reference (memory address)** to an object.

Examples:

- string
- class
- interface
- array
- delegate
- object
- record

Example:

```csharp
string name = "Balreet";
```

Memory representation:

```text
name
 │
 ▼
Reference
 │
 ▼
Heap Object
 │
 ▼
"Balreet"
```

---

# Primitive Types

Primitive Types are the built-in fundamental datatypes.

Examples:

```text
bool
char
byte
sbyte
short
ushort
int
uint
long
ulong
float
double
decimal
```

We'll study each datatype individually.

---

# Non-Primitive Types

Everything else is generally called Non-Primitive.

Examples:

```text
string
array
class
interface
delegate
object
record
struct
enum
```

Notice that **Struct** and **Enum** are still Value Types.

---

# Keywords vs CLR Types

The C# keywords are simply aliases.

| C# Keyword | CLR Type |
|------------|----------|
| bool | System.Boolean |
| byte | System.Byte |
| int | System.Int32 |
| long | System.Int64 |
| float | System.Single |
| double | System.Double |
| decimal | System.Decimal |
| char | System.Char |
| string | System.String |
| object | System.Object |

Example:

```csharp
int number = 10;
```

is actually

```csharp
System.Int32 number = 10;
```

---

# Everything Ultimately Inherits from Object

Every datatype eventually derives from

```text
System.Object
```

Example:

```text
int

↓

System.Int32

↓

System.ValueType

↓

System.Object
```

Similarly,

```text
string

↓

System.String

↓

System.Object
```

This is one of the biggest strengths of the .NET type system.

---

# Memory Characteristics

Every datatype has:

- Size
- Range
- Default Value
- CLR Type
- Memory Representation

Example:

| Property | int |
|----------|------|
| Size | 4 Bytes |
| Range | -2,147,483,648 to 2,147,483,647 |
| Default Value | 0 |
| CLR Type | System.Int32 |

We'll study these properties for every datatype separately.

---

# Upcoming Chapters

In this module we'll study:

- Primitive Types
- Integral Types
- Floating Point Types
- Character Type
- String
- Object
- Structs
- Enums
- Nullable Types
- Boxing & Unboxing
- Wrapper Types
- Type Conversion
- Stack vs Heap
- Memory Management
- Performance Considerations

Each topic will be covered from both the **language perspective** and the **CLR internals perspective**.

---

# Summary

- Data Types define the kind of value a variable can store.
- C# is both **Strongly Typed** and **Statically Typed**.
- The CLR classifies all datatypes into **Value Types** and **Reference Types**.
- Primitive types are a subset of Value Types.
- Every datatype eventually derives from `System.Object`.
- Every datatype has a fixed size, range, default value and CLR representation.
- Understanding datatypes is essential before learning memory management, boxing, nullable types, generics and object-oriented programming.

---

# What's Next?

➡️ **primitive-types.md**

In the next chapter we'll study every primitive datatype individually, including:

- Memory Size
- Range
- CLR Type
- Wrapper Type
- Default Value
- Literal Suffixes
- Overflow Behaviour
- Performance
- Practical Usage
- Interview Questions