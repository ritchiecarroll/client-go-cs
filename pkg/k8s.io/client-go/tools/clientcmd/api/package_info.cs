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
using static go.k8s.io.client_go.tools.clientcmd.api_package;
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
[assembly: GoImplement<AuthProviderConfig, fmt_package.GoStringer>(Pointer = true)]
[assembly: GoImplement<AuthProviderConfig, fmt_package.Stringer>(Pointer = true)]
[assembly: GoImplement<Config, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<Config, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExecConfig, fmt_package.GoStringer>(Pointer = true)]
[assembly: GoImplement<ExecConfig, fmt_package.Stringer>(Pointer = true)]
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
[assembly: GoFieldAccess(typeof(PluginPolicy))]
[assembly: GoFieldAccess(typeof(Preferences))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/helpers.go", "helpers.cs", "AB86goKCgqiiAAIQooKmgoKmgpSCgoKmpoKCgqamgoKUAAUSqIKClIKUgpSUgoKUuqKCgoKmgpSCppSCgoKmgqamprKCgqaCgoKCpqaohISCuKaCgpSCgoKUlKiCpoKCgqaCgqaUgoKCpqaCgqamgoKUlIKCgqamgoKCgoKCgoKmgoK4pg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/register.go", "register.cs", "ABk0xqKWopamgoKUgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/types.go", "types.cs", "AFTyAoKYgqqCgoKUAB+QAoKYgqqCgoKUgoKUgoKUAA0+ggAHFIKqgqqCAAUSgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/api/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABc6ooKoooKUgoKosoKCgoKUgoKClIKCgpSCgoKygoKUgoKUpoKCgpSCgoKUgoKCgoKUyKiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKClIKCgoKClMiogoKUgoKosoKCgoKCsoKClIKClKaCgoKygoKUgoKUpoKCgrKCgpSCgpSmgoKCgoKUyKiCgpSCgqiCgpSosoKCgoKCgpTIqIKClIKCqLKCgoKClIKCgpSClIKogoKUgoKoooKoooKUgoKosoKCgoKUqIKClIKCqLKCgoKCgoKUyKiCgpSCgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools.clientcmd;

using static global::go.k8s.io.client_go.tools.clientcmd.api_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("api", ImportPath = "k8s.io/client-go/tools/clientcmd/api")]
public static partial class api_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct AllowlistEntry {}
    [GoBoxViews] public partial struct AuthInfo {}
    [GoBoxViews] public partial struct AuthProviderConfig {}
    [GoBoxViews] public partial struct Cluster {}
    [GoBoxViews] public partial struct Config {}
    [GoBoxViews] public partial struct Context {}
    [GoBoxViews] public partial struct ExecConfig {}
    public partial struct ExecEnvVar {}
    public partial struct ExecInteractiveMode {}
    [GoBoxViews] public partial struct PluginPolicy {}
    public partial struct PolicyType {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(api_package.AllowlistEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛAllowlistEntry;
[GoMethodHost(typeof(api_package.AuthInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛAuthInfo;
[GoMethodHost(typeof(api_package.AuthProviderConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛAuthProviderConfig;
[GoMethodHost(typeof(api_package.Cluster)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛCluster;
[GoMethodHost(typeof(api_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛConfig;
[GoMethodHost(typeof(api_package.Context)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛContext;
[GoMethodHost(typeof(api_package.ExecConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛExecConfig;
[GoMethodHost(typeof(api_package.ExecEnvVar)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛExecEnvVar;
[GoMethodHost(typeof(api_package.PluginPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛPluginPolicy;
[GoMethodHost(typeof(api_package.Preferences)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class apiᴛPreferences;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class apiᴛAllowlistEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref AllowlistEntry @in, ж<AllowlistEntry> Ꮡout) => api_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllowlistEntry> DeepCopy(this ж<AllowlistEntry> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛAuthInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AuthInfo> Ꮡin, ж<AuthInfo> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuthInfo> DeepCopy(this ж<AuthInfo> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛAuthProviderConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this AuthProviderConfig c) => api_package.GoString⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this AuthProviderConfig c) => api_package.String⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AuthProviderConfig> Ꮡin, ж<AuthProviderConfig> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuthProviderConfig> DeepCopy(this ж<AuthProviderConfig> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛCluster {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Cluster> Ꮡin, ж<Cluster> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Cluster> DeepCopy(this ж<Cluster> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<Config> Ꮡobj) => api_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref Config obj, schema.GroupVersionKind gvk) => api_package.SetGroupVersionKind⁔(ref obj, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref Config obj) => api_package.GroupVersionKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Config> Ꮡin, ж<Config> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Config> DeepCopy(this ж<Config> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Config> Ꮡin) => api_package.DeepCopyObject⁔(Ꮡin);
}
partial class apiᴛContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Context> Ꮡin, ж<Context> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Context> DeepCopy(this ж<Context> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛExecConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this ExecConfig c) => api_package.GoString⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ExecConfig c) => api_package.String⁔(c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ж<ExecConfig> Ꮡin, ж<ExecConfig> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecConfig> DeepCopy(this ж<ExecConfig> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛExecEnvVar {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExecEnvVar @in, ж<ExecEnvVar> Ꮡout) => api_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecEnvVar> DeepCopy(this ж<ExecEnvVar> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛPluginPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PluginPolicy> Ꮡin, ж<PluginPolicy> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PluginPolicy> DeepCopy(this ж<PluginPolicy> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
partial class apiᴛPreferences {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Preferences> Ꮡin, ж<Preferences> Ꮡout) => api_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Preferences> DeepCopy(this ж<Preferences> Ꮡin) => api_package.DeepCopy⁔(Ꮡin);
}
// </MethodForwarders>
