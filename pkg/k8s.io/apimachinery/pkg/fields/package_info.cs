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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.fields_package;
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
[assembly: GoImplement<InvalidEscapeSequence, error>]
[assembly: GoImplement<Set, Fields>(Pointer = true)]
[assembly: GoImplement<Set, Fields>]
[assembly: GoImplement<UnescapedRune, error>]
[assembly: GoImplement<andTerm, Selector>]
[assembly: GoImplement<hasTerm, Selector>(Pointer = true)]
[assembly: GoImplement<notHasTerm, Selector>(Pointer = true)]
[assembly: GoImplement<nothingSelector, Selector>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/fields/fields.go", "fields.cs", "AB5MgoKCloKogoKogqiC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/fields/selector.go", "selector.cs", "ACp4goKCgoKClJaCqILugqaCpoKClKaCooKUgpSmgv6CtqKClIKC7oKmgqaCpoKigpSClKaC/oK2ooKUgoLKgoKCpqaCgpSClIKCpqaCgpSCgqamgoKCgoKUgqamgoKCgpSmgoKClKaCgpSCgpSqgoKUgtKUgpSoAAQSggAGEIIABhCCqoSCpoKCgoKWtqSCppS2pNqCpqqCgoKUqoKUuoIABBCCgqaCgoKClLS0gtiUAAYYmoKCgoKCuKaCgoKCgoKUkoKUkoKUlLS0tLaClKqCqoKoog==", "364-366:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg;

using static go.k8s.io.apimachinery.pkg.fields_package;

[GoPackage("fields", ImportPath = "k8s.io/apimachinery/pkg/fields")]
public static partial class fields_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct andTerm {}
    internal partial struct hasTerm {}
    internal partial struct notHasTerm {}
    internal partial struct nothingSelector {}
    public partial interface Fields {}
    public partial interface Selector {}
    public partial struct InvalidEscapeSequence {}
    public partial struct Requirement {}
    public partial struct Requirements {}
    public partial struct Set {}
    public partial struct UnescapedRune {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fields_package.InvalidEscapeSequence)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛInvalidEscapeSequence;
[GoMethodHost(typeof(fields_package.Set)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛSet;
[GoMethodHost(typeof(fields_package.UnescapedRune)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛUnescapedRune;
[GoMethodHost(typeof(fields_package.andTerm)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛandTerm;
[GoMethodHost(typeof(fields_package.hasTerm)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛhasTerm;
[GoMethodHost(typeof(fields_package.notHasTerm)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛnotHasTerm;
[GoMethodHost(typeof(fields_package.nothingSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fieldsᴛnothingSelector;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fieldsᴛInvalidEscapeSequence {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this InvalidEscapeSequence i) => fields_package.Error⁔(i);
}
partial class fieldsᴛSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Set ls) => fields_package.String⁔(ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Set ls, @string field) => fields_package.Has⁔(ls, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Get(this Set ls, @string field) => fields_package.Get⁔(ls, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Selector AsSelector(this Set ls) => fields_package.AsSelector⁔(ls);
}
partial class fieldsᴛUnescapedRune {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this UnescapedRune i) => fields_package.Error⁔(i);
}
partial class fieldsᴛandTerm {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Matches(this andTerm t, Fields ls) => fields_package.Matches⁔(t, ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this andTerm t) => fields_package.Empty⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) RequiresExactMatch(this andTerm t, @string field) => fields_package.RequiresExactMatch⁔(t, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Selector, error) Transform(this andTerm t, TransformFunc fn) => fields_package.Transform⁔(t, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Requirements Requirements(this andTerm t) => fields_package.Requirements⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this andTerm t) => fields_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this andTerm t) => fields_package.DeepCopySelector⁔(t);
}
partial class fieldsᴛhasTerm {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Matches(this ref hasTerm t, Fields ls) => fields_package.Matches⁔(ref t, ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this ref hasTerm t) => fields_package.Empty⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string value, bool found) RequiresExactMatch(this ref hasTerm t, @string field) => fields_package.RequiresExactMatch⁔(ref t, field);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Selector, error) Transform(this ref hasTerm t, TransformFunc fn) => fields_package.Transform⁔(ref t, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Requirements Requirements(this ref hasTerm t) => fields_package.Requirements⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref hasTerm t) => fields_package.String⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this ж<hasTerm> Ꮡt) => fields_package.DeepCopySelector⁔(Ꮡt);
}
partial class fieldsᴛnotHasTerm {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Matches(this ref notHasTerm t, Fields ls) => fields_package.Matches⁔(ref t, ls);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this ref notHasTerm t) => fields_package.Empty⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string value, bool found) RequiresExactMatch(this ref notHasTerm t, @string field) => fields_package.RequiresExactMatch⁔(ref t, field);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Selector, error) Transform(this ref notHasTerm t, TransformFunc fn) => fields_package.Transform⁔(ref t, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Requirements Requirements(this ref notHasTerm t) => fields_package.Requirements⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref notHasTerm t) => fields_package.String⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this ж<notHasTerm> Ꮡt) => fields_package.DeepCopySelector⁔(Ꮡt);
}
partial class fieldsᴛnothingSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Matches(this nothingSelector n, Fields _) => fields_package.Matches⁔(n, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this nothingSelector n) => fields_package.Empty⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this nothingSelector n) => fields_package.String⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Requirements Requirements(this nothingSelector n) => fields_package.Requirements⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Selector DeepCopySelector(this nothingSelector n) => fields_package.DeepCopySelector⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string value, bool found) RequiresExactMatch(this nothingSelector n, @string field) => fields_package.RequiresExactMatch⁔(n, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Selector, error) Transform(this nothingSelector n, TransformFunc fn) => fields_package.Transform⁔(n, fn);
}
// </MethodForwarders>
