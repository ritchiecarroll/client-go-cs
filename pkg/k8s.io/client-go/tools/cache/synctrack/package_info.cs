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
using static go.k8s.io.client_go.tools.cache.synctrack_package;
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
[assembly: GoFieldAccess(typeof(AsyncTracker<>))]
[assembly: GoFieldAccess(typeof(SingleFileTracker))]
[assembly: GoFieldAccess(typeof(cacheEntry<>))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.cache.synctrack_package.Lazy<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/synctrack/lazy.go", "lazy.cs", "ACNMooCCgoKUtoKCgpSSgpSmgqqgAAMQooKIgpQ=", "39-43:1", "", "40=Invoke/1/1/4")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/synctrack/synctrack.go", "synctrack.cs", "ACRmgqaSqrKCgoKUlJ6ygoKCqISUnqSCgoKElJyCroKmggAKNoKmkqqCAAIQooKCqIQAAxKkgoQAAxCCroKmgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools.cache;

using static go.k8s.io.client_go.tools.cache.synctrack_package;

[GoPackage("synctrack", ImportPath = "k8s.io/client-go/tools/cache/synctrack")]
public static partial class synctrack_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct cacheEntry<T> {}
    public partial struct AsyncTracker<T> {}
    [GoBoxViews] public partial struct Lazy<T> {}
    [GoBoxViews] public partial struct SingleFileTracker {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.sets_package));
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
[GoMethodHost(typeof(synctrack_package.AsyncTracker<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class synctrackᴛAsyncTracker;
[GoMethodHost(typeof(synctrack_package.Lazy<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class synctrackᴛLazy;
[GoMethodHost(typeof(synctrack_package.SingleFileTracker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class synctrackᴛSingleFileTracker;
[GoMethodHost(typeof(synctrack_package.cacheEntry<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class synctrackᴛcacheEntry;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class synctrackᴛAsyncTracker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Start<T>(this ж<AsyncTracker<T>> Ꮡt, T key) => synctrack_package.Start⁔<T>(Ꮡt, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Finished<T>(this ж<AsyncTracker<T>> Ꮡt, T key) => synctrack_package.Finished⁔<T>(Ꮡt, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpstreamHasSynced<T>(this ж<AsyncTracker<T>> Ꮡt) => synctrack_package.UpstreamHasSynced⁔<T>(Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool HasSynced<T>(this ref AsyncTracker<T> t) => synctrack_package.HasSynced⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<EmptyStruct> Done<T>(this ref AsyncTracker<T> t) => synctrack_package.Done⁔<T>(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name<T>(this ref AsyncTracker<T> t) => synctrack_package.Name⁔<T>(ref t);
}
partial class synctrackᴛLazy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<cacheEntry<T>> newCacheEntry<T>(this ref Lazy<T> z) => synctrack_package.newCacheEntry⁔<T>(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Notify<T>(this ж<Lazy<T>> Ꮡz) => synctrack_package.Notify⁔<T>(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T, error) Get<T>(this ж<Lazy<T>> Ꮡz) => synctrack_package.Get⁔<T>(Ꮡz);
}
partial class synctrackᴛSingleFileTracker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Start(this ж<SingleFileTracker> Ꮡt) => synctrack_package.Start⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Finished(this ж<SingleFileTracker> Ꮡt) => synctrack_package.Finished⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void UpstreamHasSynced(this ж<SingleFileTracker> Ꮡt) => synctrack_package.UpstreamHasSynced⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool HasSynced(this ref SingleFileTracker t) => synctrack_package.HasSynced⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<EmptyStruct> Done(this ref SingleFileTracker t) => synctrack_package.Done⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref SingleFileTracker t) => synctrack_package.Name⁔(ref t);
}
partial class synctrackᴛcacheEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, error) get<T>(this ж<cacheEntry<T>> Ꮡe) => synctrack_package.get⁔<T>(Ꮡe);
}
// </MethodForwarders>
