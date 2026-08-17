# Project rules for Claude

## What this is

RomanNumbers is a small class library that converts Arabic numbers into Roman numbers. It contains
**two** implementations of the very same conversion plus a BenchmarkDotNet project that measures
them against each other. Having both is the whole point of the repository, it is a comparison, not
a library with one algorithm and some dead code.

The repository is **not** published as a NuGet package: no `GeneratePackageOnBuild`, no `PackageId`,
no push script, no installer. Consumers copy the classes or reference the project.

One solution `src/RomanNumbers.sln` with exactly three projects:

- `src/RomanNumbers/RomanNumbers.csproj`, `OutputType` `Library`, the actual code.
- `src/RomanNumbers.Test/RomanNumbers.Test.csproj`, `OutputType` `Exe`, the benchmark. Despite the
  name it contains **no** unit tests, its `Main` does nothing but
  `BenchmarkRunner.Run<RomanBenchmark>()`.
- `src/RomanNumbers.Tests/RomanNumbers.Tests.csproj`, MSTest, the unit tests, added in version
  1.0.2.0. The singular `.Test` is the benchmark, the plural `.Tests` are the tests. Watch the
  final s.

Layout inside `src/RomanNumbers`:

- `RomanNumbersIntelligent.cs`: table lookup. Four `static readonly string[]` arrays (`Thousands`,
  `Hundreds`, `Tens`, `Ones`) hold the finished Roman digit groups, `GetRomanNumber` picks one entry
  per decimal place and concatenates them. Short and roughly three to four times faster.
- `RomanNumbersStupid.cs`: builds every digit group at runtime. The public `GetRomanNumber` splits
  the number into its four decimal places and calls a private overload per place, which maps the
  place to its three characters (`I V X`, `X L C`, `C D M`, `M`) and a second private overload that
  assembles the group from those characters.
- `DigitsType.cs`: the enumeration `Ones`, `Tens`, `Hundreds`, `Thousands` that connects the two
  private overloads of `RomanNumbersStupid`. It is `public`, so it is part of the API even though
  only the stupid implementation uses it.
- `GlobalUsings.cs`: all usings of the project.

Both public methods have the same signature, the same range `1` to `3999` and throw the same
`InvalidOperationException` outside of it. They must return the same string for every number in
range, that is what makes the benchmark a fair comparison.

`src/RomanNumbers.Test` holds `Program.cs`, `RomanBenchmark.cs` and its own `GlobalUsings.cs`.
`RomanBenchmark` runs both methods over the twelve numbers in its `[Params]` list.

Layout inside `src/RomanNumbers.Tests`:

- `RomanNumberTestsBase.cs`: the contract both implementations have to fulfil, written once. It is
  `abstract`, carries all `[TestMethod]`s and gets the implementation under test through the
  `protected abstract string GetRomanNumber(int number)`.
- `RomanNumbersIntelligentTests.cs` and `RomanNumbersStupidTests.cs`: the two `[TestClass]`es. They
  do nothing but override that one method, MSTest runs the inherited tests for both. A new test for
  the conversion belongs in the base class, not in one of them.
- `TestDataProvider.cs`: the numbers whose Roman spelling is written out by hand, the numbers
  outside the range, `GetArabicNumber` as an independent reader and `IsCanonical` as a check of the
  spelling. Neither helper calls the code under test.
- `ImplementationComparisonTests.cs`: both implementations return the same string for all 3999
  numbers and reject the same input.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation), `Changelog.md`, `Updating.md`,
`License.txt` (MIT), `.gitattributes`, `.gitignore` and the `BenchmarkResults` folder. There is no
`HowToUse.md` and no screenshots.

`BenchmarkResults` holds committed BenchmarkDotNet output, four exported files plus the generated
`BuildPlots.R`. It is checked in by hand, nothing in the build writes there, and the `README.md`
links to the folder.

## Build

```powershell
dotnet build src/RomanNumbers.sln
```

```powershell
dotnet test src/RomanNumbers.sln
```

```powershell
dotnet run --project src/RomanNumbers.Test/RomanNumbers.Test.csproj -c Release
```

`dotnet test` runs the unit tests, the benchmark project has no test adapter and is skipped. The
benchmark only produces meaningful numbers in `Release`, and it takes minutes. Do not start it just
to check that something compiles.

- Single target framework `net10.0` in all three projects, no multi-targeting, no
  `RuntimeIdentifiers`. Nothing in the code is Windows specific.
- `src/Directory.Build.props` exists but sets exactly one property, `GenerateDocumentationFile`.
  Everything else lives directly in the three `.csproj` files and is duplicated there. Because the
  documentation file is generated, a missing XML doc comment is warning `CS1591`, and warnings are
  errors here, in the test project too.
- `TreatWarningsAsErrors` is enabled in all projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.2-1` for the first
  commit after tag `1.0.1`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/RomanNumbers.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/RomanNumbers.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 82
  tests, they need no network and touch no file, so a test run leaves the working tree untouched.
  Never claim a test run happened without running it.
- Several tests walk the whole range `1` to `3999` in a loop. That is deliberate, the conversion is
  cheap enough that a full sweep costs milliseconds and it beats sampling. Do not narrow those
  loops to a handful of values.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members and private fields included, no
  exceptions. `GenerateDocumentationFile` turns a missing one into a build error.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). The static members of the library have
  no `this.` to qualify, the benchmark uses `this.Number`.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Two implementations on purpose.** `RomanNumbersIntelligent` and `RomanNumbersStupid` solve the
  same problem twice. Neither is dead code, deleting the slower one destroys the reason the
  repository exists. A change to the conversion has to be made in both or in neither, and
  `ImplementationComparisonTests` fails as soon as they drift apart. Up to version 1.0.1.0 they did
  drift: the `Tens` table of the intelligent one held `LC` instead of `XC`, which was wrong for the
  400 numbers with a nine in the tens place. That is why the comparison test exists.
- **`RomanNumbersStupid` passes spaces as characters for the thousands.**
  `GetRomanNumber(currentValue, 'M', ' ', ' ')` hands a blank as the "five" and "ten" character,
  because there is no Roman digit for 5000 or 10000. That is safe only because the thousands digit
  of a number below 4000 is `0` to `3`, so the branches that would use those two characters are
  never reached. The `.Trim()` on the result of the public method is the belt to that suspenders.
  Raising the upper limit above 3999 would need real characters here, not a bigger array.
- **The stupid switch has no default branch.** The `switch` on `currentValue` in the innermost
  overload uses the patterns `<= 3`, `4`, `5` and `> 5`, which the compiler recognizes as exhaustive
  over `int`. Adding a `default` is not possible without an unreachable code warning, and warnings
  are errors.
- **`InvalidOperationException`, not `ArgumentOutOfRangeException`.** Both implementations throw
  `InvalidOperationException` with the message `The number is not in the range of 1 to 3999` for
  anything below 1 or above 3999. The type is unusual for an argument check, but it is the public
  behaviour and it is identical in both implementations.
- **`DigitsType` is public although it is an implementation detail.** It only exists to route
  between the two private overloads of `RomanNumbersStupid`. Making it internal would be an API
  break for a library that is not versioned as a package, so it stays.
- **`RomanBenchmark.Number` is a public field.** BenchmarkDotNet requires a public field or property
  for `[Params]`, a private one is not filled. It is not a style slip.
- **The benchmark names its runtime a second time.** `RomanBenchmark` carries
  `[SimpleJob(RuntimeMoniker.Net10_0)]`, which BenchmarkDotNet uses to build and run its own copy of
  the project. That moniker has to be raised together with the `TargetFramework`, the compiler does
  not connect the two. It sat at `Net70` while the projects were already on `net9.0`, so the
  benchmark needed a .NET 7 runtime that no longer had to be installed.
- **The committed benchmark results are old.** `BenchmarkResults` was produced with BenchmarkDotNet
  0.13.9 on .NET 7 and a Ryzen 9 3950X. No build step refreshes it, `[RPlotExporter]` additionally
  needs a local R installation for the plots. Numbers from a different machine are not comparable,
  so only replace the folder deliberately and as a whole.
- **`Updating.md` describes a package that does not exist.** It says "update the release notes in
  the *.csproj file" and "how to update the package", but nothing here is packed and no `.csproj`
  holds release notes. It is boilerplate from the sibling repositories, kept because the file is
  linked from nowhere and harmless.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/RomanNumbers.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`Crypter`, `Haemmer`, `H_00E4mmer`). `Crypter` is a leftover from another repository.
  Leave it alone.
- **`.gitattributes` sets `* text=auto`** and every rule of the Visual Studio template below it is
  commented out. There is no binary file in the repository that would need its own rule. The
  exported benchmark files are text.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.3.0 (2026-08-17)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.2`, `1.0.1`, `1.0.0`). The
   existing tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.3.0`), the tag has three (`1.0.3`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.3-1+Branch.main.Sha...`. There is no installer to build and no package to push, so the release
ends with the push.

## Git

- The branch is `main`, not `master`. The remote is
  `https://github.com/SeppPenner/RomanNumbers.git` and `origin/main` is the only remote branch.
- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
