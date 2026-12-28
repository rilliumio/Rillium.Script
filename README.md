
![Rillium Script 128](https://raw.githubusercontent.com/rilliumio/Rillium.Script/main/Rillium.Script.png) 
# Rillium.Script
[![Rillium.Script](https://img.shields.io/nuget/v/Rillium.Script.svg?color=blue)](https://www.nuget.org/packages/Rillium.Script)
[![Documentation](https://img.shields.io/badge/wiki-documentation-forestgreen)](https://github.com/rilliumio/Rillium.Script/wiki)
![Code Coverage](https://img.shields.io/badge/Code%20Coverage-96%25-forestgreen?style=flat)

Rillium.Script runs scripts that can be modified at runtime without the need to recompile or re-deploy your application.

Scripts can only call `System.Math` methods and the functions you register. There is no limit on execution time, so do not run untrusted scripts without your own safeguards.

Rillium.Script is designed to resemble a simplified version of C#, making it familiar to users already comfortable with C-style languages.

```ts
using Rillium.Script;

// Simple math parser
int a = Evaluator.Evaluate<int>("4 + 3 * 2");              // 10
int b = Evaluator.Evaluate<int>("var b = 4 + 3 * 2; b;");  // 10

// Supports System.Math methods
double c = Evaluator.Evaluate<double>("Log(1.5)");         // 0.4054651081081644
```

Try it out: https://dotnetfiddle.net/KfzpMV

## Supported Versions

Rillium.Script 2.0 requires .NET 10 or later and is tested on .NET 10 and .NET 11. For older .NET versions, use Rillium.Script 1.0.4.

## Custom Functions

Register your own functions.

```ts
// Sync function
var options = new ScriptOptions()
    .AddFunction("tax", (double price) => price * 0.08);

double total = Evaluator.Evaluate<double>("tax(120) + 120;", options);  // 129.6
```

```ts
// Async function - use EvaluateAsync / RunAsync
var options = new ScriptOptions()
    .AddFunctionAsync("getInventory", async (int productId) =>
    {
        int count = await warehouse.GetStockCountAsync(productId);
        return count;
    });

// Script uses the async result just like any other value
int count = await Evaluator.EvaluateAsync<int>(
    "var c = getInventory(42); c > 0 ? c : 0;", options);
```

> Calling an async-registered function via the sync `Evaluate` / `Run` path throws `AsyncFunctionCalledSynchronouslyException`.

## Documentation
Refer to the documentation to get started with variables, loops, if-else statements, conditionals, and other essential features.

https://github.com/rilliumio/Rillium.Script/wiki

## Feedback Welcome!
If you discover bugs or deficiencies, please create a new [issue](https://github.com/rilliumio/Rillium.Script/issues) with an example script.

For new feature proposals, please raise them for [discussion](https://github.com/rilliumio/Rillium.Script/discussions).

---
https://rillium.com
