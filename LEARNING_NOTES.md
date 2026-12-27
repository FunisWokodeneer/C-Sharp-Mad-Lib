# C# Learning Notes

A recap of the issues we fixed in `madlib2.cs`, plus ideas for what to learn next. These notes assume you already know some C# fundamentals from Codecademy's second C# course and are currently exploring dictionaries. Use the sections that are useful to you now; you do not need to start at the beginning or learn everything at once.

## What the build errors were teaching you

### 1. Initializers belong inside the object being initialized

A dictionary initializer places its entries right after the dictionary is created:

```csharp
var prompts = new Dictionary<string, string>
{
	{ "animal", "animal" },
};
```

The braces here are part of the dictionary initializer. A separate block of braces after the dictionary declaration does not add entries to it. The comma after the final entry is allowed in C#.

A `Dictionary<TKey, TValue>` stores pairs: each key identifies a value. In this example both the key and value happen to be `"animal"`. The current program uses `prompt.Key` and does not use `prompt.Value`, so the value is not doing useful work yet. Later, you could use a dictionary when you need to associate each prompt with something, such as the user's answer.

### 2. Names must be clear and not conflict in the same scope

The original code used `input` as both the dictionary name and the `foreach` variable. The fixed version uses `prompts` for the collection and `prompt` for one item:

```csharp
foreach (KeyValuePair<string, string> prompt in prompts)
{
	Console.WriteLine($"Please enter a {prompt.Key}.");
}
```

A `foreach` loop takes one item at a time from a collection. C# is case-sensitive, so `prompt` and `Prompt` are different names, too.

### 3. Variables must be declared before you use them

The original code assigned to `NextInput`, but no variable with that name had been declared. The fixed version avoids needing that variable by using `prompt.Key` directly. If you do need a separate variable, declare it with a type, for example: `string nextInput = prompt.Key;`.

### 4. `Console` comes from the `System` namespace

`using System;` lets this file refer to `Console` without writing its fully qualified name. `using System.Collections.Generic;` provides collection types such as `Dictionary` and `KeyValuePair`.

### 5. `ReadLine()` returns a value

`Console.ReadLine()` waits for the user to type a line and press Enter. The current code calls it but throws away the result. To keep the response, assign it to a variable:

```csharp
string answer = Console.ReadLine() ?? "";
```

The `?? ""` part provides an empty string if input ends before a line is read. You can then use `answer` later in the program.

### 6. A project can contain more than one `.cs` file

The project compiles its C# source files together. Both `madlib1.cs` and `madlib2.cs` had a `Main` method, which gave the project more than one possible starting point. We named the second class `MadLib2Program` and configured the project to start from it. This lets the two exercises stay in the project without having identically named `Program` classes or an ambiguous startup method.

## Ideas for expanding the Mad Lib

A useful next exercise is to collect several answers and insert them into a story:

1. Make a prompt for each word you need, such as an animal, adjective, or place.
2. Store each response in a clearly named variable.
3. Build a sentence using string interpolation, like `$"The {adjective} {animal} ..."`.
4. Print the finished story with `Console.WriteLine`.
5. Try a loop when you have a collection of prompts, and consider storing answers so you can use them after the loop.

For a single ordered list of prompt names, a `List<string>` may be simpler than a dictionary. A dictionary is handy when you want to look up a value by a key, such as looking up an answer by the prompt name.

### Dictionary ideas to practice next

- A dictionary stores **key-value pairs**. In `Dictionary<string, string>`, both the key and value are strings.
- Keys must be unique. For example, each prompt name can be a key, and the user's response can be its value.
- Use `prompts["animal"]` to access the value for a known key. This is called using the indexer.
- Try adding a response with `answers["animal"] = Console.ReadLine() ?? "";`, then print it later with `answers["animal"]`.
- A `foreach` loop lets you visit every pair. With a `KeyValuePair<string, string>`, use `.Key` for the key and `.Value` for its associated value.
- Later, learn `TryGetValue` for checking whether a key exists before using its value.

A good practice exercise is to collect answers for two or three Mad Lib prompts in a dictionary, then use those answers to build the story. Start with one prompt and add another only after the first works.

## A gentle C# learning path

Since you have started Codecademy's second C# course, treat the early topics as refreshers when needed and focus on connecting them to small programs you write yourself.

1. **Expressions and strings:** arithmetic, comparisons, string interpolation, and converting text input to numbers with `int.TryParse`.
2. **Decisions and repetition:** `if` / `else`, `switch`, `foreach`, and `while` / `for` loops.
3. **Collections:** arrays, `List<T>`, and `Dictionary<TKey, TValue>`; practice choosing which fits a task.
4. **Methods:** parameters, return values, and splitting a larger program into small named tasks.
5. **Classes and objects:** fields, properties, constructors, and how multiple classes work together.
6. **Errors and debugging:** read the first compiler error, use Visual Studio breakpoints and step-through debugging, and validate user input.
7. **Projects and tools:** understand `.csproj` settings, startup selection, build versus run, and basic Git commits so you can track experiments.

## A helpful way to learn from web examples

It is normal to learn from examples and then adapt them. Try changing one part at a time, predict what it will do, run it, and compare the result. When something fails, read the first compiler error and its file and line number; later errors can sometimes be consequences of the first one. Keep notes about what you changed and what you learned.
