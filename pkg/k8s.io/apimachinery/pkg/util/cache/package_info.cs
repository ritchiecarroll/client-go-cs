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
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.cache_package;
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
[assembly: GoImplement<expiringHeap, go.container.heap_package.Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<realClock, Clock>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Expiring))]
[assembly: GoFieldAccess(typeof(LRUExpireCache))]
[assembly: GoFieldAccess(typeof(cacheEntry))]
[assembly: GoFieldAccess(typeof(expiringHeapEntry))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/cache/expiring.go", "expiring.cs", "ABs4gqqCABRSooKCgoKUgpQAAhKigpSClJTelMqWooKCggABEoKCgpSClKiigoKmogAAEIKUggALHpSCpoKmgqaCpqKSkg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/cache/lruexpirecache.go", "lruexpirecache.cs", "ACBCAAkggqiCgqYADByigpaCgoKCoqiCgoKoyoKCmKKClIKCpoKCgqaUqKKClIKCpoKClqKClIKCgqYAARCigpSUgoSCuA==", "", "", "87=Now/1/1/3,Add/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static go.k8s.io.apimachinery.pkg.util.cache_package;
using time = go.time_package;

[GoPackage("cache", ImportPath = "k8s.io/apimachinery/pkg/util/cache")]
public static partial class cache_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cacheEntry {}
    internal partial struct entry {}
    internal partial struct expiringHeap {}
    internal partial struct expiringHeapEntry {}
    internal partial struct realClock {}
    public partial interface Clock {}
    [GoBoxViews] public partial struct Expiring {}
    [GoBoxViews] public partial struct LRUExpireCache {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontainerꓸheap() => builtin.initPackage(typeof(container.heap_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(go.k8s.io.utils.clock_package));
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
[GoMethodHost(typeof(cache_package.Expiring)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛExpiring;
[GoMethodHost(typeof(cache_package.LRUExpireCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛLRUExpireCache;
[GoMethodHost(typeof(cache_package.expiringHeap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛexpiringHeap;
[GoMethodHost(typeof(cache_package.realClock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛrealClock;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class cacheᴛExpiring {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any val, bool ok) Get(this ж<Expiring> Ꮡc, any key) => cache_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ж<Expiring> Ꮡc, any key, any val, time.Duration ttl) => cache_package.Set⁔(Ꮡc, key, val, ttl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<Expiring> Ꮡc, any key) => cache_package.Delete⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void del(this ref Expiring c, any key, uint64 generation) => cache_package.del⁔(ref c, key, generation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this ж<Expiring> Ꮡc) => cache_package.Len⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void gc(this ж<Expiring> Ꮡc, time.Time now) => cache_package.gc⁔(Ꮡc, now);
}
partial class cacheᴛLRUExpireCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ж<LRUExpireCache> Ꮡc, any key, any value, time.Duration ttl) => cache_package.Add⁔(Ꮡc, key, value, ttl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool) Get(this ж<LRUExpireCache> Ꮡc, any key) => cache_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Remove(this ж<LRUExpireCache> Ꮡc, any key) => cache_package.Remove⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RemoveAll(this ж<LRUExpireCache> Ꮡc, Func<any, bool> predicate) => cache_package.RemoveAll⁔(Ꮡc, predicate);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<any> Keys(this ж<LRUExpireCache> Ꮡc) => cache_package.Keys⁔(Ꮡc);
}
partial class cacheᴛexpiringHeap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this expiringHeap cq) => cache_package.Len⁔(cq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this expiringHeap cq, nint i, nint j) => cache_package.Less⁔(cq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this expiringHeap cq, nint i, nint j) => cache_package.Swap⁔(cq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref expiringHeap cq, any c) => cache_package.Push⁔(ref cq, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Pop(this ж<expiringHeap> Ꮡcq) => cache_package.Pop⁔(Ꮡcq);
}
partial class cacheᴛrealClock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time Now(this realClock _) => cache_package.Now⁔(_);
}
// </MethodForwarders>
