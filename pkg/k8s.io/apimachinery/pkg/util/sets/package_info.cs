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
using static go.k8s.io.apimachinery.pkg.util.sets_package;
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
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/byte.go", "byte.cs", "ABg4oqqCqKKooqiCqKKooqiCAAISggACEoIAAhKCAAIQgqiCrIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/int.go", "int.cs", "ABg4oqqCqKKooqiCqKKooqiCAAISggACEoIAAhKCAAIQgqiCrIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/int32.go", "int32.cs", "ABg4oqqCqKKooqiCqKKooqiCAAISggACEoIAAhKCAAIQgqiCrIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/int64.go", "int64.cs", "ABg4oqqCqKKooqiCqKKooqiCAAISggACEoIAAhKCAAIQgqiCrIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/set.go", "set.cs", "ABk4mKKCgqqCgoKUqKKilKaiqKKilKyCgqiCgqiigoKmqKKCgqaogoKClAACEoKCooKmAAISggACEoKCgpQAAhCCgoKCgpSClKKCpqiCgoKmrIKuooKCqIKCgpSogqKClIKogg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/sets/string.go", "string.cs", "ABg4oqqCqKKooqiCqKKooqiCAAISggACEoIAAhKCAAIQgqiCrIKogqiCqIKogg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static go.k8s.io.apimachinery.pkg.util.sets_package;
using ꓸꓸꓸbyte = variadic<byte>;
using ꓸꓸꓸint32 = variadic<int32>;
using ꓸꓸꓸint64 = variadic<int64>;
using ꓸꓸꓸnint = variadic<nint>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("sets", ImportPath = "k8s.io/apimachinery/pkg/util/sets")]
public static partial class sets_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct Byte {}
    public partial struct Empty {}
    public partial struct Int {}
    public partial struct Int32 {}
    public partial struct Int64 {}
    public partial struct Set<T> {}
    public partial struct String {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(sets_package.Byte)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛByte;
[GoMethodHost(typeof(sets_package.Int)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛInt;
[GoMethodHost(typeof(sets_package.Int32)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛInt32;
[GoMethodHost(typeof(sets_package.Int64)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛInt64;
[GoMethodHost(typeof(sets_package.Set<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛSet;
[GoMethodHost(typeof(sets_package.String)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class setsᴛString;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class setsᴛByte {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Insert(this Byte s, params ꓸꓸꓸbyte itemsʗp) => sets_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Delete(this Byte s, params ꓸꓸꓸbyte itemsʗp) => sets_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Byte s, byte item) => sets_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this Byte s, params ꓸꓸꓸbyte itemsʗp) => sets_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny(this Byte s, params ꓸꓸꓸbyte itemsʗp) => sets_package.HasAny⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Clone(this Byte s) => sets_package.Clone⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Difference(this Byte s1, Byte s2) => sets_package.Difference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte SymmetricDifference(this Byte s1, Byte s2) => sets_package.SymmetricDifference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Union(this Byte s1, Byte s2) => sets_package.Union⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Byte Intersection(this Byte s1, Byte s2) => sets_package.Intersection⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this Byte s1, Byte s2) => sets_package.IsSuperset⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Byte s1, Byte s2) => sets_package.Equal⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> List(this Byte s) => sets_package.List⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> UnsortedList(this Byte s) => sets_package.UnsortedList⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (byte, bool) PopAny(this Byte s) => sets_package.PopAny⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this Byte s) => sets_package.Len⁔(s);
}
partial class setsᴛInt {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Insert(this Int s, params ꓸꓸꓸnint itemsʗp) => sets_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Delete(this Int s, params ꓸꓸꓸnint itemsʗp) => sets_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Int s, nint item) => sets_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this Int s, params ꓸꓸꓸnint itemsʗp) => sets_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny(this Int s, params ꓸꓸꓸnint itemsʗp) => sets_package.HasAny⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Clone(this Int s) => sets_package.Clone⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Difference(this Int s1, Int s2) => sets_package.Difference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int SymmetricDifference(this Int s1, Int s2) => sets_package.SymmetricDifference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Union(this Int s1, Int s2) => sets_package.Union⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int Intersection(this Int s1, Int s2) => sets_package.Intersection⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this Int s1, Int s2) => sets_package.IsSuperset⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Int s1, Int s2) => sets_package.Equal⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<nint> List(this Int s) => sets_package.List⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<nint> UnsortedList(this Int s) => sets_package.UnsortedList⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, bool) PopAny(this Int s) => sets_package.PopAny⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this Int s) => sets_package.Len⁔(s);
}
partial class setsᴛInt32 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Insert(this Int32 s, params ꓸꓸꓸint32 itemsʗp) => sets_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Delete(this Int32 s, params ꓸꓸꓸint32 itemsʗp) => sets_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Int32 s, int32 item) => sets_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this Int32 s, params ꓸꓸꓸint32 itemsʗp) => sets_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny(this Int32 s, params ꓸꓸꓸint32 itemsʗp) => sets_package.HasAny⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Clone(this Int32 s) => sets_package.Clone⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Difference(this Int32 s1, Int32 s2) => sets_package.Difference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 SymmetricDifference(this Int32 s1, Int32 s2) => sets_package.SymmetricDifference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Union(this Int32 s1, Int32 s2) => sets_package.Union⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int32 Intersection(this Int32 s1, Int32 s2) => sets_package.Intersection⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this Int32 s1, Int32 s2) => sets_package.IsSuperset⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Int32 s1, Int32 s2) => sets_package.Equal⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> List(this Int32 s) => sets_package.List⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int32> UnsortedList(this Int32 s) => sets_package.UnsortedList⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int32, bool) PopAny(this Int32 s) => sets_package.PopAny⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this Int32 s) => sets_package.Len⁔(s);
}
partial class setsᴛInt64 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Insert(this Int64 s, params ꓸꓸꓸint64 itemsʗp) => sets_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Delete(this Int64 s, params ꓸꓸꓸint64 itemsʗp) => sets_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this Int64 s, int64 item) => sets_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this Int64 s, params ꓸꓸꓸint64 itemsʗp) => sets_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny(this Int64 s, params ꓸꓸꓸint64 itemsʗp) => sets_package.HasAny⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Clone(this Int64 s) => sets_package.Clone⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Difference(this Int64 s1, Int64 s2) => sets_package.Difference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 SymmetricDifference(this Int64 s1, Int64 s2) => sets_package.SymmetricDifference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Union(this Int64 s1, Int64 s2) => sets_package.Union⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int64 Intersection(this Int64 s1, Int64 s2) => sets_package.Intersection⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this Int64 s1, Int64 s2) => sets_package.IsSuperset⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this Int64 s1, Int64 s2) => sets_package.Equal⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int64> List(this Int64 s) => sets_package.List⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<int64> UnsortedList(this Int64 s) => sets_package.UnsortedList⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, bool) PopAny(this Int64 s) => sets_package.PopAny⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this Int64 s) => sets_package.Len⁔(s);
}
partial class setsᴛSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Insert<T>(this Set<T> s, params variadic<T> itemsʗp) => sets_package.Insert⁔<T>(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Delete<T>(this Set<T> s, params variadic<T> itemsʗp) => sets_package.Delete⁔<T>(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Clear<T>(this Set<T> s) => sets_package.Clear⁔<T>(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has<T>(this Set<T> s, T item) => sets_package.Has⁔<T>(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll<T>(this Set<T> s, params variadic<T> itemsʗp) => sets_package.HasAll⁔<T>(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny<T>(this Set<T> s, params variadic<T> itemsʗp) => sets_package.HasAny⁔<T>(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Clone<T>(this Set<T> s) => sets_package.Clone⁔<T>(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Difference<T>(this Set<T> s1, Set<T> s2) => sets_package.Difference⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> SymmetricDifference<T>(this Set<T> s1, Set<T> s2) => sets_package.SymmetricDifference⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Union<T>(this Set<T> s1, Set<T> s2) => sets_package.Union⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Set<T> Intersection<T>(this Set<T> s1, Set<T> s2) => sets_package.Intersection⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset<T>(this Set<T> s1, Set<T> s2) => sets_package.IsSuperset⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal<T>(this Set<T> s1, Set<T> s2) => sets_package.Equal⁔<T>(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> UnsortedList<T>(this Set<T> s) => sets_package.UnsortedList⁔<T>(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, bool) PopAny<T>(this Set<T> s) => sets_package.PopAny⁔<T>(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this Set<T> s) => sets_package.Len⁔<T>(s);
}
partial class setsᴛString {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Insert(this String s, params ꓸꓸꓸstring itemsʗp) => sets_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Delete(this String s, params ꓸꓸꓸstring itemsʗp) => sets_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this String s, @string item) => sets_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this String s, params ꓸꓸꓸstring itemsʗp) => sets_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAny(this String s, params ꓸꓸꓸstring itemsʗp) => sets_package.HasAny⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Clone(this String s) => sets_package.Clone⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Difference(this String s1, String s2) => sets_package.Difference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String SymmetricDifference(this String s1, String s2) => sets_package.SymmetricDifference⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Union(this String s1, String s2) => sets_package.Union⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static String Intersection(this String s1, String s2) => sets_package.Intersection⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this String s1, String s2) => sets_package.IsSuperset⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this String s1, String s2) => sets_package.Equal⁔(s1, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> List(this String s) => sets_package.List⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> UnsortedList(this String s) => sets_package.UnsortedList⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) PopAny(this String s) => sets_package.PopAny⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this String s) => sets_package.Len⁔(s);
}
// </MethodForwarders>
