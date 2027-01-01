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
using context = go.context_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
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
[assembly: GoImplement<LeaseLock, Interface>(Pointer = true)]
[assembly: GoImplement<MultiLock, Interface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(LeaderElectionRecord))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.coordination.v1_package.Lease))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.MicroTime))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/resourcelock/interface.go", "interface.cs", "AEfOAYIACBKUpKSkpKTKgqqCrqSCgoKUgoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/resourcelock/leaselock.go", "leaselock.cs", "AClUgoKClIKCgoKUqKKCAAkSgqiigpSkgoKWgriCgqaCqIKClIKEgoKqgqiCpqKCgpSClIKUgpSClIKUgpSoooKC7oKUgpQ=", "", "", "60=LeaderElectionRecordToLeaseSpec/1/1/6")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/resourcelock/multilock.go", "multilock.cs", "ACFUgoKCpoKEgpSmgoKCgqaogoKClKiCgoKUgoKUqIKCqoKogqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools.leaderelection;

using static global::go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
using context = global::go.context_package;

[GoPackage("resourcelock", ImportPath = "k8s.io/client-go/tools/leaderelection/resourcelock")]
public static partial class resourcelock_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface EventRecorder {}
    public partial interface Interface {}
    [GoBoxViews] public partial struct LeaderElectionRecord {}
    public partial struct LeaseLock {}
    public partial struct MultiLock {}
    public partial struct ResourceLockConfig {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(resourcelock_package.LeaseLock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourcelockᴛLeaseLock;
[GoMethodHost(typeof(resourcelock_package.MultiLock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class resourcelockᴛMultiLock;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class resourcelockᴛLeaseLock {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<LeaderElectionRecord>, slice<byte>, error) Get(this ref LeaseLock ll, context.Context ctx) => resourcelock_package.Get⁔(ref ll, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Create(this ref LeaseLock ll, context.Context ctx, LeaderElectionRecord lerʗp) => resourcelock_package.Create⁔(ref ll, ctx, lerʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ref LeaseLock ll, context.Context ctx, LeaderElectionRecord lerʗp) => resourcelock_package.Update⁔(ref ll, ctx, lerʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void RecordEvent(this ref LeaseLock ll, @string s) => resourcelock_package.RecordEvent⁔(ref ll, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Describe(this ref LeaseLock ll) => resourcelock_package.Describe⁔(ref ll);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Identity(this ref LeaseLock ll) => resourcelock_package.Identity⁔(ref ll);
}
partial class resourcelockᴛMultiLock {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<LeaderElectionRecord>, slice<byte>, error) Get(this ref MultiLock ml, context.Context ctx) => resourcelock_package.Get⁔(ref ml, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Create(this ref MultiLock ml, context.Context ctx, LeaderElectionRecord ler) => resourcelock_package.Create⁔(ref ml, ctx, ler);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Update(this ref MultiLock ml, context.Context ctx, LeaderElectionRecord ler) => resourcelock_package.Update⁔(ref ml, ctx, ler);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void RecordEvent(this ref MultiLock ml, @string s) => resourcelock_package.RecordEvent⁔(ref ml, s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Describe(this ref MultiLock ml) => resourcelock_package.Describe⁔(ref ml);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Identity(this ref MultiLock ml) => resourcelock_package.Identity⁔(ref ml);
}
// </MethodForwarders>
