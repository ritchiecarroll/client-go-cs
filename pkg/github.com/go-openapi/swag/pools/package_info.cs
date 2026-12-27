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
using iter = go.iter_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_openapi.swag.pools_package;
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

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Pool<>))]
[assembly: GoFieldAccess(typeof(PoolRedeemable<>))]
[assembly: GoFieldAccess(typeof(poolSliceOptions))]
[assembly: GoFieldAccess(typeof(redeemable<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag/pools@v0.27.1/debug_off.go", "debug_off.cs", "AA4+lJSUAAESmg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag/pools@v0.27.1/pools.go", "pools.cs", "ABI+goIAGGiCgqqUqoKCpIKigpSCpqaUrqKCgpQAAiSigpSCggACHqKCggABEAAIQoIAAhKClKaCpoIAAhCilAACEIKUqIKCgoIABRqCgoKUqIIAAhCCAA40goIAAyKCggADEIKCuqKCgqaCpO6igpSClJSmppQAAhKCqoKClA==", "88-90:1;102-113:1;104-110:1.1;260-266:1;322-324:1;341-343:1;351-353:1;365-386:1;373-383:1.1")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi.swag;

using static go.github.com.go_openapi.swag.pools_package;
using iter = go.iter_package;

[GoPackage("pools", ImportPath = "github.com/go-openapi/swag/pools")]
public static partial class pools_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct redeemable<T> {}
    internal partial struct tracker<T> {}
    public partial interface Resettable {}
    public partial interface TB {}
    [GoBoxViews] public partial struct Pool<T> {}
    [GoBoxViews] public partial struct PoolRedeemable<T> {}
    public partial struct PoolSlice<T> {}
    public partial struct Slice<T> {}
    public partial struct poolSliceOptions {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(pools_package.Pool<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class poolsᴛPool;
[GoMethodHost(typeof(pools_package.PoolRedeemable<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class poolsᴛPoolRedeemable;
[GoMethodHost(typeof(pools_package.PoolSlice<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class poolsᴛPoolSlice;
[GoMethodHost(typeof(pools_package.Slice<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class poolsᴛSlice;
[GoMethodHost(typeof(pools_package.tracker<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class poolsᴛtracker;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class poolsᴛPool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<T> Borrow<T>(this ж<Pool<T>> Ꮡp) => pools_package.Borrow⁔<T>(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Redeem<T>(this ж<Pool<T>> Ꮡp, ж<T> Ꮡptr) => pools_package.Redeem⁔<T>(Ꮡp, Ꮡptr);
}
partial class poolsᴛPoolRedeemable {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<T>, Action) BorrowWithRedeem<T>(this ж<PoolRedeemable<T>> Ꮡp) => pools_package.BorrowWithRedeem⁔<T>(Ꮡp);
}
partial class poolsᴛPoolSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Slice<T>>, Action) BorrowWithRedeem<T>(this ref PoolSlice<T> p) => pools_package.BorrowWithRedeem⁔<T>(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Slice<T>>, Action) BorrowWithSizeAndRedeem<T>(this ref PoolSlice<T> p, nint size) => pools_package.BorrowWithSizeAndRedeem⁔<T>(ref p, size);
}
partial class poolsᴛSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Slice<T>(this ref Slice<T> s) => pools_package.Slice⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Grow<T>(this ref Slice<T> s, nint size) => pools_package.Grow⁔<T>(ref s, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref Slice<T> s) => pools_package.Len⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cap<T>(this ref Slice<T> s) => pools_package.Cap⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Append<T>(this ref Slice<T> s, params variadic<T> elemsʗp) => pools_package.Append⁔<T>(ref s, elemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Concat<T>(this ref Slice<T> s, slice<T> Δslice) => pools_package.Concat⁔<T>(ref s, Δslice);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq2<nint, T> IndexedElems<T>(this ж<Slice<T>> Ꮡs) => pools_package.IndexedElems⁔<T>(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset<T>(this ref Slice<T> s) => pools_package.Reset⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Clip<T>(this ref Slice<T> s) => pools_package.Clip⁔<T>(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resetWithCapacity<T>(this ref Slice<T> s, nint capacity) => pools_package.resetWithCapacity⁔<T>(ref s, capacity);
}
partial class poolsᴛtracker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void register<T>(this tracker<T> _) => pools_package.register⁔<T>(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onBorrow<T>(this tracker<T> _Δp0, ж<T> _Δp1) => pools_package.onBorrow⁔<T>(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void onRedeem<T>(this tracker<T> _Δp0, ж<T> _Δp1) => pools_package.onRedeem⁔<T>(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Action borrowRedeemer<T>(this tracker<T> _Δp0, ж<T> _Δp1, Action cached) => pools_package.borrowRedeemer⁔<T>(_Δp0, _Δp1, cached);
}
// </MethodForwarders>
