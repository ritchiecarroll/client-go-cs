// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using rand = go.math.rand_package;
using reflect = go.reflect_package;
using regexp = go.regexp_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.randfill_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<go.math.rand_package.Rand, int63nPicker>(Pointer = true)]
[assembly: GoImplement<go.sigs.k8s.io.randfill.bytesource_package.ByteSource, go.math.rand_package.Source>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Filler))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/randfill@v1.0.0/randfill.go", "randfill.cs", "ADJ0gqaCAAwaAAI4ggACLrKCgoKUgoKUgsa0gpSUqqKCqqKClIKqooKUgpSCgqaCgpS2gqyigqiigqyiggAKUKKClIKClIKCAAEcooKUgoKUgoK+goIABxSigpSCgKSCgpSmhIKUgriSgqakgoKCgoKCgoKUlKSCgoKUpIKCgoKUlKSCgoKUlKSCgoKCgoKmgsikpKSkmKSShIKCgIKCpICCgriSgriUgoKUxoKClMam7gAHIIKCgpSClIKsgoKClIKUggAEEIKqgqiCpoKmgqaihoaCppQADRympqamprqiAAwogoKsgoKSvIKCvKKClIKCgoKUqgAFFoSCloKUkr6igpSCgoKClKqCqqI=", "311-311:1;601-603:1;651-653:1", "", "56=TypeOf/1/1/2,ValueOf/1/1/2,NewSource/1/1/6,New/1/1/6;379=ValueOf/1/1/2", "", "226:59,227:9")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io;

using static go.sigs.k8s.io.randfill_package;
using rand = go.math.rand_package;
using reflect = go.reflect_package;
using regexp = go.regexp_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("randfill", ImportPath = "sigs.k8s.io/randfill")]
public static partial class randfill_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface int63nPicker {}
    internal partial struct fillerContext {}
    internal partial struct funcMap {}
    public partial interface NativeSelfFiller {}
    public partial interface SimpleSelfFiller {}
    public partial struct Continue {}
    public partial struct Filler {}
    public partial struct UnicodeRange {}
    public partial struct UnicodeRanges {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfillꓸbytesource() => builtin.initPackage(typeof(go.sigs.k8s.io.randfill.bytesource_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(randfill_package.Continue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class randfillᴛContinue;
[GoMethodHost(typeof(randfill_package.Filler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class randfillᴛFiller;
[GoMethodHost(typeof(randfill_package.UnicodeRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class randfillᴛUnicodeRange;
[GoMethodHost(typeof(randfill_package.UnicodeRanges)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class randfillᴛUnicodeRanges;
[GoMethodHost(typeof(randfill_package.fillerContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class randfillᴛfillerContext;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class randfillᴛContinue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Fill(this Continue c, any obj) => randfill_package.Fill⁔(c, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void FillNoCustom(this Continue c, any obj) => randfill_package.FillNoCustom⁔(c, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Continue c, nint n) => randfill_package.String⁔(c, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint64 Uint64(this Continue c) => randfill_package.Uint64⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Bool(this Continue c) => randfill_package.Bool⁔(c);
}
partial class randfillᴛFiller {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> Funcs(this ж<Filler> Ꮡf, params ꓸꓸꓸany customFuncsʗp) => randfill_package.Funcs⁔(Ꮡf, customFuncsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> RandSource(this ж<Filler> Ꮡf, rand.Source s) => randfill_package.RandSource⁔(Ꮡf, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> NilChance(this ж<Filler> Ꮡf, float64 p) => randfill_package.NilChance⁔(Ꮡf, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> NumElements(this ж<Filler> Ꮡf, nint min, nint max) => randfill_package.NumElements⁔(Ꮡf, min, max);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint genElementCount(this ref Filler f) => randfill_package.genElementCount⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool genShouldFill(this ref Filler f) => randfill_package.genShouldFill⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> MaxDepth(this ж<Filler> Ꮡf, nint d) => randfill_package.MaxDepth⁔(Ꮡf, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> AllowUnexportedFields(this ж<Filler> Ꮡf, bool flag) => randfill_package.AllowUnexportedFields⁔(Ꮡf, flag);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Filler> SkipFieldsWithPattern(this ж<Filler> Ꮡf, ж<regexp.Regexp> Ꮡpattern) => randfill_package.SkipFieldsWithPattern⁔(Ꮡf, Ꮡpattern);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Fill(this ж<Filler> Ꮡf, any obj) => randfill_package.Fill⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void FillNoCustom(this ж<Filler> Ꮡf, any obj) => randfill_package.FillNoCustom⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void fillWithContext(this ж<Filler> Ꮡf, reflect.Value v, uint64 flags) => randfill_package.fillWithContext⁔(Ꮡf, v, flags);
}
partial class randfillᴛUnicodeRange {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static rune choose(this UnicodeRange ur, int63nPicker r) => randfill_package.choose⁔(ur, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action<ж<@string>, Continue> CustomStringFillFunc(this UnicodeRange ur, nint n) => randfill_package.CustomStringFillFunc⁔(ur, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void check(this UnicodeRange ur) => randfill_package.check⁔(ur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string randString(this UnicodeRange ur, ж<rand.Rand> Ꮡr, nint max) => randfill_package.randString⁔(ur, Ꮡr, max);
}
partial class randfillᴛUnicodeRanges {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action<ж<@string>, Continue> CustomStringFillFunc(this UnicodeRanges ur, nint n) => randfill_package.CustomStringFillFunc⁔(ur, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string randString(this UnicodeRanges ur, ж<rand.Rand> Ꮡr, nint max) => randfill_package.randString⁔(ur, Ꮡr, max);
}
partial class randfillᴛfillerContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void doFill(this ж<fillerContext> Ꮡfc, reflect.Value v, uint64 flags) => randfill_package.doFill⁔(Ꮡfc, v, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryCustom(this ж<fillerContext> Ꮡfc, reflect.Value v) => randfill_package.tryCustom⁔(Ꮡfc, v);
}
// </MethodForwarders>
