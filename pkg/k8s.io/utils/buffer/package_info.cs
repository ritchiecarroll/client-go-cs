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
using static go.k8s.io.utils.buffer_package;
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
[assembly: GoTypeAlias("RingGrowing", "go.k8s.io.utils.buffer_package.TypedRingGrowing<object>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<TypedRingFixed<byte>, io_package.Writer>(Pointer = true, Closed = true)]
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
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/buffer/ring_fixed.go", "ring_fixed.cs", "ABcylgAIGoKClN6CgpaCqIKCgpSCpoKogoKogqqCpoKCgqiCqIKClKiCqIKC")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/buffer/ring_growing.go", "ring_growing.cs", "ABxOggAJHILesoKUgoKCgoSUlKiihIKClIKCgpSClIKClIKogqiCAAwuggAFEqKUhoKCpqiCqIKogg==", "", "", "109=NewTypedRingGrowing/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.utils;

using static go.k8s.io.utils.buffer_package;

[GoPackage("buffer", ImportPath = "k8s.io/utils/buffer")]
public static partial class buffer_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct Ring<T> {}
    public partial struct RingGrowingOptions {}
    public partial struct RingOptions {}
    public partial struct TypedRingFixed<T> {}
    public partial struct TypedRingGrowing<T> {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(buffer_package.Ring<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bufferᴛRing;
[GoMethodHost(typeof(buffer_package.TypedRingFixed<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bufferᴛTypedRingFixed;
[GoMethodHost(typeof(buffer_package.TypedRingGrowing<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bufferᴛTypedRingGrowing;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class bufferᴛRing {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T data, bool ok) ReadOne<T>(this ref Ring<T> r) => buffer_package.ReadOne⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteOne<T>(this ref Ring<T> r, T data) => buffer_package.WriteOne⁔<T>(ref r, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref Ring<T> r) => buffer_package.Len⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cap<T>(this ref Ring<T> r) => buffer_package.Cap⁔<T>(ref r);
}
partial class bufferᴛTypedRingFixed {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) Write<T>(this ref TypedRingFixed<T> r, slice<T> p) => buffer_package.Write⁔<T>(ref r, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<T> Slice<T>(this ref TypedRingFixed<T> r) => buffer_package.Slice⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Size<T>(this ref TypedRingFixed<T> r) => buffer_package.Size⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref TypedRingFixed<T> r) => buffer_package.Len⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 TotalWritten<T>(this ref TypedRingFixed<T> r) => buffer_package.TotalWritten⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset<T>(this ref TypedRingFixed<T> r) => buffer_package.Reset⁔<T>(ref r);
}
partial class bufferᴛTypedRingGrowing {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T data, bool ok) ReadOne<T>(this ref TypedRingGrowing<T> r) => buffer_package.ReadOne⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteOne<T>(this ref TypedRingGrowing<T> r, T data) => buffer_package.WriteOne⁔<T>(ref r, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ref TypedRingGrowing<T> r) => buffer_package.Len⁔<T>(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cap<T>(this ref TypedRingGrowing<T> r) => buffer_package.Cap⁔<T>(ref r);
}
// </MethodForwarders>
