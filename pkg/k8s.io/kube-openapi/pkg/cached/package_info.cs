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
using static go.k8s.io.kube_openapi.pkg.cached_package;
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
[assembly: GoDynamicTypeLift("7374727563747b696e743b206b38732e696f2f6b7562652d6f70656e6170692f706b672f6361636865642e526573756c745b545d7d", "prepareResultsLocked_type")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement(typeof(Result<>), typeof(Value<>))]
[assembly: GoImplement(typeof(listMerger<,>), typeof(Value<>), Pointer = true, InterfaceArguments = new[] { 1 })]
[assembly: GoImplement(typeof(once<>), typeof(Value<>), Pointer = true)]
[assembly: GoImplement(typeof(valueFunc<>), typeof(Value<>))]
[assembly: GoImplement<Atomic<slice<byte>>, Replaceable<slice<byte>>>(Pointer = true)]
[assembly: GoImplement<LastSuccess<slice<byte>>, Replaceable<slice<byte>>>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Atomic<>))]
[assembly: GoFieldAccess(typeof(LastSuccess<>))]
[assembly: GoFieldAccess(typeof(Result<>))]
[assembly: GoFieldAccess(typeof(once<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/cached/cache.go", "cache.cs", "ACOQAYKogsqCqIIAAiSCloKCooKCppKClIKClAADJoIAEhyigoiCkoKsgoKUpoKClIKUgpSCgoKmpqKCgoKCgrQAAhKCgoKUuoIAChaigrQADCCUoKIABhKUgoKSgoKUpoKm", "119-128:1;168-174:1;220-225:1;242-244:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg;

using static go.k8s.io.kube_openapi.pkg.cached_package;

[GoPackage("cached", ImportPath = "k8s.io/kube-openapi/pkg/cached")]
public static partial class cached_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoValueClone("result")] internal partial struct listMerger<T, V> {}
    [GoBoxViews] [GoValueClone("result")] internal partial struct once<T> {}
    [GoValueClone("Result")] internal partial struct prepareResultsLocked_type<T> {}
    public partial interface Replaceable<T> {}
    public partial interface Value<T> {}
    [GoBoxViews] public partial struct Atomic<T> {}
    [GoBoxViews] public partial struct LastSuccess<T> {}
    [GoValueClone("Value")] public partial struct Result<T> {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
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
[GoMethodHost(typeof(cached_package.Atomic<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛAtomic;
[GoMethodHost(typeof(cached_package.LastSuccess<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛLastSuccess;
[GoMethodHost(typeof(cached_package.Result<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛResult;
[GoMethodHost(typeof(cached_package.listMerger<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛlistMerger;
[GoMethodHost(typeof(cached_package.once<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛonce;
[GoMethodHost(typeof(cached_package.valueFunc<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cachedᴛvalueFunc;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class cachedᴛAtomic {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Store<T>(this ж<Atomic<T>> Ꮡx, Value<T> valʗp) => cached_package.Store⁔<T>(Ꮡx, valʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, @string, error) Get<T>(this ж<Atomic<T>> Ꮡx) => cached_package.Get⁔<T>(Ꮡx);
}
partial class cachedᴛLastSuccess {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, @string, error) Get<T>(this ж<LastSuccess<T>> Ꮡc) => cached_package.Get⁔<T>(Ꮡc);
}
partial class cachedᴛResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, @string, error) Get<T>(this Result<T> r) => cached_package.Get⁔<T>(r);
}
partial class cachedᴛlistMerger {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slice<Result<T>> prepareResultsLocked<T, V>(this ж<listMerger<T, V>> Ꮡc) => cached_package.prepareResultsLocked⁔<T, V>(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool needsRunningLocked<T, V>(this ref listMerger<T, V> c, slice<Result<T>> results) => cached_package.needsRunningLocked⁔<T, V>(ref c, results);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (V, @string, error) Get<T, V>(this ж<listMerger<T, V>> Ꮡc) => cached_package.Get⁔<T, V>(Ꮡc);
}
partial class cachedᴛonce {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, @string, error) Get<T>(this ж<once<T>> Ꮡc) => cached_package.Get⁔<T>(Ꮡc);
}
partial class cachedᴛvalueFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (T, @string, error) Get<T>(this valueFunc<T> c) => cached_package.Get⁔<T>(c);
}
// </MethodForwarders>
