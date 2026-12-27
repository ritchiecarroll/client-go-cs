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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.clientcmd.api.v1_package;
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
[assembly: GoImplement<Config, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<Config, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(AuthInfo))]
[assembly: GoFieldAccess(typeof(AuthProviderConfig))]
[assembly: GoFieldAccess(typeof(Cluster))]
[assembly: GoFieldAccess(typeof(Config))]
[assembly: GoFieldAccess(typeof(Context))]
[assembly: GoFieldAccess(typeof(ExecConfig))]
[assembly: GoFieldAccess(typeof(NamedAuthInfo))]
[assembly: GoFieldAccess(typeof(NamedCluster))]
[assembly: GoFieldAccess(typeof(NamedContext))]
[assembly: GoFieldAccess(typeof(NamedExtension))]
[assembly: GoFieldAccess(typeof(Preferences))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.AuthInfo))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Cluster))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Config))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Context))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.ExecConfig))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Preferences))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/conversion.go", "conversion.cs", "ABw4srKCgpSClIKUpqaygoKUlIKCgoKUgpSmsrKCgpSClIKUpqaygoKUlIKCgoKUgpSmsrKCgpSClIKUpqaygoKUlIKCgoKUgpSmsrKCgpSClIKUpqaygoKUlIKCgoKUgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/defaults.go", "defaults.cs", "ABcugqaigqY=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/register.go", "register.cs", "ABk0zIKmiKailqaCgpSC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/zz_generated.conversion.go", "zz_generated.conversion.cs", "ABpAgqqigIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakprKCgoKCgoKCgoKCgoKCgoKCgqaUgIKkqIKmtIKCgoKCgoKCgoKCgoKCgoKCppSAgqSogqaCgqiCpoKCqIKmsoKCgoKCgoKClKiCprSCgoKCgoKCgpSogqa2gIKkgIKkgIKkgIKkgoCCpKiCpraAgqSAgqSAgqSAgqSCgIKkqIKmsoKCgoKUqIKmtIKCgoKUqIKmooKCgoKCgoKogqaigoKCgoKEiKiCpoKCqIKmgoKogqaygoKUqIKmsoKClKiC", "39-41:1;44-46:2;49-51:3;54-56:4;59-61:5;64-66:6;69-71:7;74-76:8;79-81:9;84-86:10;89-91:11;94-96:12;99-101:13;104-106:14;109-111:15;114-116:16;119-121:17;124-126:18;129-131:19;134-136:20;139-141:21;144-146:22;149-151:23;154-156:24")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABc6soKCgoKUgoKClIKCgpSCgoKygoKUgoKUpoKCgpSCgoKUgoKCgqaogoKUgoKosoKCgoKCpqiCgpSCgqiygoKCgpSCgoKCpqiCgpSCgqiygoKCgoKCpoKCgoKmgoKCgqaCgoKCpqiCgpSCgqiCgpSosoKCgoKCpqiCgpSCgqiygoKCgpSCgoKUqIKClIKCqKKCqKKClIKCqLKCgqiCgpSCgqiygoKogoKUgoKosoKCqIKClIKCqLKCgqiCgpSCgqiygoKCgoKmqIKClIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/v1/zz_generated.defaults.go", "zz_generated.defaults.cs", "ABc+ooCSpqKCgoI=", "32-32:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools.clientcmd.api;

using static global::go.k8s.io.client_go.tools.clientcmd.api.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/tools/clientcmd/api/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct AuthInfo {}
    [GoBoxViews] public partial struct AuthProviderConfig {}
    [GoBoxViews] public partial struct Cluster {}
    [GoBoxViews] public partial struct Config {}
    [GoBoxViews] public partial struct Context {}
    [GoBoxViews] public partial struct ExecConfig {}
    public partial struct ExecEnvVar {}
    public partial struct ExecInteractiveMode {}
    [GoBoxViews] public partial struct NamedAuthInfo {}
    [GoBoxViews] public partial struct NamedCluster {}
    [GoBoxViews] public partial struct NamedContext {}
    [GoBoxViews] public partial struct NamedExtension {}
    [GoBoxViews] public partial struct Preferences {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.clientcmd.api_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.AuthInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAuthInfo;
[GoMethodHost(typeof(v1_package.AuthProviderConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAuthProviderConfig;
[GoMethodHost(typeof(v1_package.Cluster)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCluster;
[GoMethodHost(typeof(v1_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfig;
[GoMethodHost(typeof(v1_package.Context)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContext;
[GoMethodHost(typeof(v1_package.ExecConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExecConfig;
[GoMethodHost(typeof(v1_package.ExecEnvVar)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExecEnvVar;
[GoMethodHost(typeof(v1_package.NamedAuthInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamedAuthInfo;
[GoMethodHost(typeof(v1_package.NamedCluster)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamedCluster;
[GoMethodHost(typeof(v1_package.NamedContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamedContext;
[GoMethodHost(typeof(v1_package.NamedExtension)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamedExtension;
[GoMethodHost(typeof(v1_package.Preferences)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPreferences;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛAuthInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AuthInfo> Ꮡin, ж<AuthInfo> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuthInfo> DeepCopy(this ж<AuthInfo> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛAuthProviderConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AuthProviderConfig> Ꮡin, ж<AuthProviderConfig> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuthProviderConfig> DeepCopy(this ж<AuthProviderConfig> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛCluster {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Cluster> Ꮡin, ж<Cluster> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Cluster> DeepCopy(this ж<Cluster> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<Config> Ꮡobj) => v1_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref Config obj, schema.GroupVersionKind gvk) => v1_package.SetGroupVersionKind⁔(ref obj, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref Config obj) => v1_package.GroupVersionKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Config> Ꮡin, ж<Config> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Config> DeepCopy(this ж<Config> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Config> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
}
partial class v1ᴛContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Context> Ꮡin, ж<Context> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Context> DeepCopy(this ж<Context> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛExecConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExecConfig> Ꮡin, ж<ExecConfig> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecConfig> DeepCopy(this ж<ExecConfig> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛExecEnvVar {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExecEnvVar @in, ж<ExecEnvVar> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecEnvVar> DeepCopy(this ж<ExecEnvVar> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛNamedAuthInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NamedAuthInfo> Ꮡin, ж<NamedAuthInfo> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedAuthInfo> DeepCopy(this ж<NamedAuthInfo> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛNamedCluster {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NamedCluster> Ꮡin, ж<NamedCluster> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedCluster> DeepCopy(this ж<NamedCluster> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛNamedContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NamedContext> Ꮡin, ж<NamedContext> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedContext> DeepCopy(this ж<NamedContext> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛNamedExtension {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NamedExtension> Ꮡin, ж<NamedExtension> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedExtension> DeepCopy(this ж<NamedExtension> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
partial class v1ᴛPreferences {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Preferences> Ꮡin, ж<Preferences> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Preferences> DeepCopy(this ж<Preferences> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
}
// </MethodForwarders>
