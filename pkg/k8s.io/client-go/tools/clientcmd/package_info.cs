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
using clientauth = go.k8s.io.client_go.tools.auth_package;
using clientcmdapi = go.k8s.io.client_go.tools.clientcmd.api_package;
using io = go.io_package;
using pflag = go.github.com.spf13.pflag_package;
using restclient = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.clientcmd_package;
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
[assembly: GoImplement<ClientConfigGetter, ClientConfigLoader>(Pointer = true)]
[assembly: GoImplement<ClientConfigGetter, ConfigAccess>(Pointer = true)]
[assembly: GoImplement<ClientConfigLoadingRules, ClientConfigLoader>(Pointer = true)]
[assembly: GoImplement<ClientConfigLoadingRules, ConfigAccess>(Pointer = true)]
[assembly: GoImplement<DeferredLoadingClientConfig, ClientConfig>(Pointer = true)]
[assembly: GoImplement<DirectClientConfig, ClientConfig>(Pointer = true)]
[assembly: GoImplement<DirectClientConfig, OverridingClientConfig>(Pointer = true)]
[assembly: GoImplement<MissingConfigError, error>]
[assembly: GoImplement<PathOptions, ConfigAccess>(Pointer = true)]
[assembly: GoImplement<PromptingAuthLoader, AuthLoader>(Pointer = true)]
[assembly: GoImplement<defaultAuthLoader, AuthLoader>(Pointer = true)]
[assembly: GoImplement<errConfigurationInvalid, go.k8s.io.apimachinery.pkg.util.errors_package.Aggregate>]
[assembly: GoImplement<errContextNotFound, error>(Pointer = true)]
[assembly: GoImplement<errEmptyConfig, error>(Pointer = true)]
[assembly: GoImplement<inClusterClientConfig, ClientConfig>(Pointer = true)]
[assembly: GoImplement<inClusterClientConfig, InClusterConfig>(Pointer = true)]
[assembly: GoImplement<persister, go.k8s.io.client_go.rest_package.AuthProviderConfigPersister>(Pointer = true)]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<transformingStringValue, go.github.com.spf13.pflag_package.Value>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ClientConfigLoadingRules))]
[assembly: GoFieldAccess(typeof(ConfigOverrides))]
[assembly: GoFieldAccess(typeof(DirectClientConfig))]
[assembly: GoFieldAccess(typeof(PathOptions))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.rest_package.Config))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.auth_package.Info))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.AuthInfo))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.AuthProviderConfig))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Cluster))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Config))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.Context))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.ExecConfig))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/auth_loaders.go", "auth_loaders.cs", "ACZQggAGEISCgoKUgoKClIKUgoKUqIKCgoKClIKClKaygoKUgoKClKaogqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/client_config.go", "client_config.cs", "ACtUtr6CgpQAH1aCqIKogqiCgoKmqoKCgpSmgqiigpSWkoKUgpaSgpSCgpaSgpSCgqiKgoKmgoKmgoKmgqaCgoKCgpSmlIKCgpSmgIKCgqSCAAcSgoKCgoKUgoKUgqaCgrgAAhCCgoKCgpSsgpaCgoKCgoKUgpSC7oKCgoKUgoKUgoKUgoKSqIKCgoKUgoKClIKCgoKUgpSCpqiCgoKCgoKCpoIAAhSIAAUQAAgSgoKClKaogoqmgqaCgqaCpqiCqoKUgoKUpoKCgriCgoKCgoaClKqCgpSCpqyCgpSCrIKClIKogoKUgoKClIKUgoK4qIKClIKCgpSClIKCrIKCmoKCuKiCgpSCgoKmgoKUgpSCgr6CgoKCgoKugrgABxSUgqaCgoKmgoKqgoKUgoKUgrimhoCCuIKCuKaCqIKCAAIUgoSCgoKWlM6Epg==", "", "", "48=NewDefaultClientConfigLoadingRules/1/1/2;589=Getenv/2/2/1,IsDir/1/1/2;601=ClientConfig/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/config.go", "config.cs", "ADWKAYKCpoKCpoSmgoKmgpSmhIKUgpKClIKmpoKCpoKCqIKCuqamgqaCpoIAChKUAAISgoKGgoKClLiCgqqEpoKCuIKCuoKCgoKCpoKClJSCgoKCuILMlIKCgoKCroKCgoKClKa6goK4goKCgoKmgoKUgoKCgoK4gsqCgoKCpoKClJSCyoKCgoKmgoKUlILKgoKCgqaCgpSUgsqmggAHEIKCgpSCgoKUroKAgoKCtoKCgoKUgoKmpoKCgoKUlIKmqIKCgoKmgoKCpsqmgoCCgoK2goKCgpSCgqamgoKCpoKCgqa4qIKCgpSClKiCgoSm", "", "", "127=Join/1/1/5,NewDefaultClientConfigLoadingRules/1/1/7")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/flag.go", "flag.cs", "ABk0ooLcgoKClIKmgqaC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/helpers.go", "helpers.cs", "ABo4goCCpICCpKaCgoKm1qQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/loader.go", "loader.cs", "ADVeoqKcgoKClJQAEyiUgqaClIKUgpSClIKUggAORIKElAAHEIKomIKClIKChIKWpgAGLKKAgraClJaCgpSWpoSChKaUhoKmgoKmpoKolIKCvIKCgoK8goCCpICCtoKCpqqCgqaChIKEgoSmgoKEqIKCpoKCloKCuKiCgqiCgqiCgpKClIKmqISCloKCqIKUqIKogqiCgpSCgpTYgoKClIKClpaCgpSCgpSCgqaClIKUgqaqgoSClIKClKqCgoKUgoKCuIKUpoqCgoKmgoKUgqaCpoKqoqaCrKKCgpSCgqaCpoKClIKCpoK4qqKClIKCpoKUgqaqooKUgoKmgpSCpqaCpoKmopSClIKmpoKmooSClKiChISCuKqChIKCgqiCgqampqaCgoKClJSogoKCgoKUgpQ=", "", "", "69=Getenv/1/1/1,Join/1/1/1;157=currentMigrationRules/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/merge.go", "merge.cs", "ABg8goKUgpSmgoSCloKmlISCgqaGyISCloLahMiEhJaC2oTIqoKCgoKClIKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/merged_client_builder.go", "merged_client_builder.cs", "ACxqgqiCpqKClIKUgoKmgoKUgpSUpoKCgqaoooKCqoKUhMqCyoSCqKiigoKmhoSmhIKohIKClILMlqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/overrides.go", "overrides.cs", "AE6+AYKCqISClKiEgpSohIKCgpSUqISEgoKmlAAXNoIACRaCAAsaggAJFoIABhCCgoKCgqiCgoKCgoKCgqiCgoKCgoKogoKCqIKCgoKm", "", "", "143=RecommendedAuthOverrideFlags/1/1/1,RecommendedClusterOverrideFlags/1/1/2,RecommendedContextOverrideFlags/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/clientcmd/validation.go", "validation.cs", "ACFCkoSYgu6C7oKqgoKUgpSqgpSClIKUgs6ClIKUpMqCqIKogqqCgpSAgtaCguiAguqogqSkqKKUgqaCgriCpoKmgqaqopSCpoKClKaCpoKCpoKWgoKUlIKClKaogpSCgqaCgpSmgoKogpSCgoKUyKiClIKCgpSCpoSCloKWgqaCgoKUtoKCgpTagoKUgpSClIKCpqTotoK6gqiClKiClIKmgoKCpoKCgqaCgrg=", "115-117:1", "", "", "256:25,292:29,301:29")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.clientcmd_package;
using clientauth = global::go.k8s.io.client_go.tools.auth_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using io = global::go.io_package;
using pflag = global::go.github.com.spf13.pflag_package;
using restclient = global::go.k8s.io.client_go.rest_package;

[GoPackage("clientcmd", ImportPath = "k8s.io/client-go/tools/clientcmd")]
public static partial class clientcmd_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct defaultAuthLoader {}
    internal partial struct errConfigurationInvalid {}
    internal partial struct errContextNotFound {}
    internal partial struct errEmptyConfig {}
    internal partial struct inClusterClientConfig {}
    internal partial struct persister {}
    internal partial struct promptedCredentials {}
    internal partial struct transformingStringValue {}
    public partial interface AuthLoader {}
    public partial interface ClientConfig {}
    public partial interface ClientConfigLoader {}
    public partial interface ConfigAccess {}
    public partial interface InClusterConfig {}
    public partial interface OverridingClientConfig {}
    public partial struct AuthOverrideFlags {}
    public partial struct ClientConfigGetter {}
    public partial struct ClientConfigLoadingRules {}
    public partial struct ClusterOverrideFlags {}
    public partial struct ConfigOverrideFlags {}
    [GoBoxViews] public partial struct ConfigOverrides {}
    public partial struct ContextOverrideFlags {}
    public partial struct DeferredLoadingClientConfig {}
    [GoBoxViews] public partial struct DirectClientConfig {}
    public partial struct FlagInfo {}
    public partial struct MissingConfigError {}
    public partial struct PathOptions {}
    public partial struct PromptingAuthLoader {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸspf13ꓸpflag() => builtin.initPackage(typeof(github.com.spf13.pflag_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸterm() => builtin.initPackage(typeof(golang.org.x.term_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸexec() => builtin.initPackage(typeof(global::go.k8s.io.client_go.plugin.pkg.client.auth.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸauth() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.auth_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.clientcmd.api_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapiꓸlatest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.clientcmd.api.latest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸhomedir() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.homedir_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(clientcmd_package.ClientConfigGetter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛClientConfigGetter;
[GoMethodHost(typeof(clientcmd_package.ClientConfigLoadingRules)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛClientConfigLoadingRules;
[GoMethodHost(typeof(clientcmd_package.DeferredLoadingClientConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛDeferredLoadingClientConfig;
[GoMethodHost(typeof(clientcmd_package.DirectClientConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛDirectClientConfig;
[GoMethodHost(typeof(clientcmd_package.FlagInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛFlagInfo;
[GoMethodHost(typeof(clientcmd_package.MissingConfigError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛMissingConfigError;
[GoMethodHost(typeof(clientcmd_package.PathOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛPathOptions;
[GoMethodHost(typeof(clientcmd_package.PromptingAuthLoader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛPromptingAuthLoader;
[GoMethodHost(typeof(clientcmd_package.WarningHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛWarningHandler;
[GoMethodHost(typeof(clientcmd_package.defaultAuthLoader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛdefaultAuthLoader;
[GoMethodHost(typeof(clientcmd_package.errConfigurationInvalid)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛerrConfigurationInvalid;
[GoMethodHost(typeof(clientcmd_package.errContextNotFound)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛerrContextNotFound;
[GoMethodHost(typeof(clientcmd_package.errEmptyConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛerrEmptyConfig;
[GoMethodHost(typeof(clientcmd_package.inClusterClientConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛinClusterClientConfig;
[GoMethodHost(typeof(clientcmd_package.persister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛpersister;
[GoMethodHost(typeof(clientcmd_package.transformingStringValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clientcmdᴛtransformingStringValue;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class clientcmdᴛClientConfigGetter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<clientcmdapi.Config>, error) Load(this ref ClientConfigGetter g) => clientcmd_package.Load⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetLoadingPrecedence(this ref ClientConfigGetter g) => clientcmd_package.GetLoadingPrecedence⁔(ref g);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<clientcmdapi.Config>, error) GetStartingConfig(this ref ClientConfigGetter g) => clientcmd_package.GetStartingConfig⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDefaultFilename(this ref ClientConfigGetter g) => clientcmd_package.GetDefaultFilename⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsExplicitFile(this ref ClientConfigGetter g) => clientcmd_package.IsExplicitFile⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetExplicitFile(this ref ClientConfigGetter g) => clientcmd_package.GetExplicitFile⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsDefaultConfig(this ref ClientConfigGetter g, ж<restclient.Config> Ꮡconfig) => clientcmd_package.IsDefaultConfig⁔(ref g, Ꮡconfig);
}
partial class clientcmdᴛClientConfigLoadingRules {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<clientcmdapi.Config>, error) Load(this ж<ClientConfigLoadingRules> Ꮡrules) => clientcmd_package.Load⁔(Ꮡrules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Migrate(this ref ClientConfigLoadingRules rules) => clientcmd_package.Migrate⁔(ref rules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetLoadingPrecedence(this ref ClientConfigLoadingRules rules) => clientcmd_package.GetLoadingPrecedence⁔(ref rules);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<clientcmdapi.Config>, error) GetStartingConfig(this ж<ClientConfigLoadingRules> Ꮡrules) => clientcmd_package.GetStartingConfig⁔(Ꮡrules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDefaultFilename(this ref ClientConfigLoadingRules rules) => clientcmd_package.GetDefaultFilename⁔(ref rules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsExplicitFile(this ref ClientConfigLoadingRules rules) => clientcmd_package.IsExplicitFile⁔(ref rules);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetExplicitFile(this ref ClientConfigLoadingRules rules) => clientcmd_package.GetExplicitFile⁔(ref rules);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsDefaultConfig(this ref ClientConfigLoadingRules rules, ж<restclient.Config> Ꮡconfig) => clientcmd_package.IsDefaultConfig⁔(ref rules, Ꮡconfig);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ResolvePaths(this ClientConfigLoadingRules rules) => clientcmd_package.ResolvePaths⁔(rules);
}
partial class clientcmdᴛDeferredLoadingClientConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ClientConfig, error) createClientConfig(this ж<DeferredLoadingClientConfig> Ꮡconfig) => clientcmd_package.createClientConfig⁔(Ꮡconfig);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (clientcmdapi.Config, error) RawConfig(this ж<DeferredLoadingClientConfig> Ꮡconfig) => clientcmd_package.RawConfig⁔(Ꮡconfig);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<restclient.Config>, error) ClientConfig(this ж<DeferredLoadingClientConfig> Ꮡconfig) => clientcmd_package.ClientConfig⁔(Ꮡconfig);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string, bool, error) Namespace(this ж<DeferredLoadingClientConfig> Ꮡconfig) => clientcmd_package.Namespace⁔(Ꮡconfig);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ConfigAccess ConfigAccess(this ref DeferredLoadingClientConfig config) => clientcmd_package.ConfigAccess⁔(ref config);
}
partial class clientcmdᴛDirectClientConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (clientcmdapi.Config, error) RawConfig(this ref DirectClientConfig config) => clientcmd_package.RawConfig⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (clientcmdapi.Config, error) MergedRawConfig(this ж<DirectClientConfig> Ꮡconfig) => clientcmd_package.MergedRawConfig⁔(Ꮡconfig);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<restclient.Config>, error) ClientConfig(this ref DirectClientConfig config) => clientcmd_package.ClientConfig⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<restclient.Config>, error) getUserIdentificationPartialConfig(this ref DirectClientConfig config, clientcmdapi.AuthInfo configAuthInfo, io.Reader fallbackReader, restclient.AuthProviderConfigPersister persistAuthConfig, clientcmdapi.Cluster configClusterInfo) => clientcmd_package.getUserIdentificationPartialConfig⁔(ref config, configAuthInfo, fallbackReader, persistAuthConfig, configClusterInfo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool, error) Namespace(this ref DirectClientConfig config) => clientcmd_package.Namespace⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ConfigAccess ConfigAccess(this ref DirectClientConfig config) => clientcmd_package.ConfigAccess⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ConfirmUsable(this ref DirectClientConfig config) => clientcmd_package.ConfirmUsable⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getContextName(this ref DirectClientConfig config) => clientcmd_package.getContextName⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getAuthInfoName(this ref DirectClientConfig config) => clientcmd_package.getAuthInfoName⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) getClusterName(this ref DirectClientConfig config) => clientcmd_package.getClusterName⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (clientcmdapi.Context, error) getContext(this ref DirectClientConfig config) => clientcmd_package.getContext⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (clientcmdapi.AuthInfo, error) getAuthInfo(this ref DirectClientConfig config) => clientcmd_package.getAuthInfo⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (clientcmdapi.Cluster, error) getCluster(this ref DirectClientConfig config) => clientcmd_package.getCluster⁔(ref config);
}
partial class clientcmdᴛFlagInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FlagInfo AddSecretAnnotation(this FlagInfo f, ж<pflag.FlagSet> Ꮡflags) => clientcmd_package.AddSecretAnnotation⁔(f, Ꮡflags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FlagInfo BindStringFlag(this FlagInfo f, ж<pflag.FlagSet> Ꮡflags, ж<@string> Ꮡtarget) => clientcmd_package.BindStringFlag⁔(f, Ꮡflags, Ꮡtarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FlagInfo BindTransformingStringFlag(this FlagInfo f, ж<pflag.FlagSet> Ꮡflags, ж<@string> Ꮡtarget, Func<@string, (@string, error)> transformer) => clientcmd_package.BindTransformingStringFlag⁔(f, Ꮡflags, Ꮡtarget, transformer);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FlagInfo BindStringArrayFlag(this FlagInfo f, ж<pflag.FlagSet> Ꮡflags, ж<slice<@string>> Ꮡtarget) => clientcmd_package.BindStringArrayFlag⁔(f, Ꮡflags, Ꮡtarget);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FlagInfo BindBoolFlag(this FlagInfo f, ж<pflag.FlagSet> Ꮡflags, ж<bool> Ꮡtarget) => clientcmd_package.BindBoolFlag⁔(f, Ꮡflags, Ꮡtarget);
}
partial class clientcmdᴛMissingConfigError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this MissingConfigError c) => clientcmd_package.Error⁔(c);
}
partial class clientcmdᴛPathOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetEnvVarFiles(this ref PathOptions o) => clientcmd_package.GetEnvVarFiles⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetLoadingPrecedence(this ref PathOptions o) => clientcmd_package.GetLoadingPrecedence⁔(ref o);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<clientcmdapi.Config>, error) GetStartingConfig(this ref PathOptions o) => clientcmd_package.GetStartingConfig⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetDefaultFilename(this ref PathOptions o) => clientcmd_package.GetDefaultFilename⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsExplicitFile(this ref PathOptions o) => clientcmd_package.IsExplicitFile⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetExplicitFile(this ref PathOptions o) => clientcmd_package.GetExplicitFile⁔(ref o);
}
partial class clientcmdᴛPromptingAuthLoader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<clientauth.Info>, error) LoadAuth(this ref PromptingAuthLoader a, @string path) => clientcmd_package.LoadAuth⁔(ref a, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<clientauth.Info>, error) Prompt(this ref PromptingAuthLoader a) => clientcmd_package.Prompt⁔(ref a);
}
partial class clientcmdᴛWarningHandler {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Warn(this WarningHandler handler, error err) => clientcmd_package.Warn⁔(handler, err);
}
partial class clientcmdᴛdefaultAuthLoader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<clientauth.Info>, error) LoadAuth(this ref defaultAuthLoader _, @string path) => clientcmd_package.LoadAuth⁔(ref _, path);
}
partial class clientcmdᴛerrConfigurationInvalid {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Error(this errConfigurationInvalid e) => clientcmd_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<error> Errors(this errConfigurationInvalid e) => clientcmd_package.Errors⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Is(this errConfigurationInvalid e, error target) => clientcmd_package.Is⁔(e, target);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool visit(this errConfigurationInvalid e, Func<error, bool> f) => clientcmd_package.visit⁔(e, f);
}
partial class clientcmdᴛerrContextNotFound {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref errContextNotFound e) => clientcmd_package.Error⁔(ref e);
}
partial class clientcmdᴛerrEmptyConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref errEmptyConfig e) => clientcmd_package.Error⁔(ref e);
}
partial class clientcmdᴛinClusterClientConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (clientcmdapi.Config, error) RawConfig(this ref inClusterClientConfig config) => clientcmd_package.RawConfig⁔(ref config);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<restclient.Config>, error) ClientConfig(this ref inClusterClientConfig config) => clientcmd_package.ClientConfig⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool, error) Namespace(this ref inClusterClientConfig config) => clientcmd_package.Namespace⁔(ref config);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ConfigAccess ConfigAccess(this ref inClusterClientConfig config) => clientcmd_package.ConfigAccess⁔(ref config);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Possible(this ref inClusterClientConfig config) => clientcmd_package.Possible⁔(ref config);
}
partial class clientcmdᴛpersister {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Persist(this ref persister p, map<@string, @string> config) => clientcmd_package.Persist⁔(ref p, config);
}
partial class clientcmdᴛtransformingStringValue {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Set(this ref transformingStringValue t, @string val) => clientcmd_package.Set⁔(ref t, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Type(this ref transformingStringValue t) => clientcmd_package.Type⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref transformingStringValue t) => clientcmd_package.String⁔(ref t);
}
// </MethodForwarders>
