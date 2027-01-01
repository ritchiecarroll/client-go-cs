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
using applyconfigurationsappsv1beta2 = go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using appsv1beta2 = go.k8s.io.api.apps.v1beta2_package;
using context = go.context_package;
using rest = go.k8s.io.client_go.rest_package;
using v1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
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
[assembly: GoTypeAlias("ControllerRevisionExpansion", "object")]
[assembly: GoTypeAlias("DaemonSetExpansion", "object")]
[assembly: GoTypeAlias("DeploymentExpansion", "object")]
[assembly: GoTypeAlias("ReplicaSetExpansion", "object")]
[assembly: GoTypeAlias("StatefulSetExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<AppsV1beta2Client, AppsV1beta2Interface>(Pointer = true)]
[assembly: GoImplement<AppsV1beta2Client, ControllerRevisionsGetter>(Pointer = true)]
[assembly: GoImplement<AppsV1beta2Client, DaemonSetsGetter>(Pointer = true)]
[assembly: GoImplement<AppsV1beta2Client, DeploymentsGetter>(Pointer = true)]
[assembly: GoImplement<AppsV1beta2Client, ReplicaSetsGetter>(Pointer = true)]
[assembly: GoImplement<AppsV1beta2Client, StatefulSetsGetter>(Pointer = true)]
[assembly: GoImplement<controllerRevisions, ControllerRevisionInterface>(Pointer = true)]
[assembly: GoImplement<daemonSets, DaemonSetInterface>(Pointer = true)]
[assembly: GoImplement<deployments, DeploymentInterface>(Pointer = true)]
[assembly: GoImplement<replicaSets, ReplicaSetInterface>(Pointer = true)]
[assembly: GoImplement<statefulSets, StatefulSetInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/apps_client.go", "apps_client.cs", "ACtWgqaCpoKmgqaCrKKCgoKClKqigoKCgpSqgoKClKiCpoKCgoKUgryigpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/controllerrevision.go", "controllerrevision.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/daemonset.go", "daemonset.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/deployment.go", "deployment.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/replicaset.go", "replicaset.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1beta2/statefulset.go", "statefulset.cs", "AD2KAYIADRzCggAAEqjCggAAFKqygpSCgoKmggAAEg==", "76-76:1;77-77:2", "", "63=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;83=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8;93=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;111=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.apps;

using static global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using applyconfigurationsappsv1beta2 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using appsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using context = global::go.context_package;
using rest = global::go.k8s.io.client_go.rest_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/kubernetes/typed/apps/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct controllerRevisions {}
    internal partial struct daemonSets {}
    internal partial struct deployments {}
    internal partial struct replicaSets {}
    internal partial struct statefulSets {}
    public partial interface AppsV1beta2Interface {}
    [GoLocalName("ControllerRevisionExpansion", Stored = typeof(object))] public partial interface ControllerRevisionExpansionᴅ {}
    public partial interface ControllerRevisionInterface {}
    public partial interface ControllerRevisionsGetter {}
    [GoLocalName("DaemonSetExpansion", Stored = typeof(object))] public partial interface DaemonSetExpansionᴅ {}
    public partial interface DaemonSetInterface {}
    public partial interface DaemonSetsGetter {}
    [GoLocalName("DeploymentExpansion", Stored = typeof(object))] public partial interface DeploymentExpansionᴅ {}
    public partial interface DeploymentInterface {}
    public partial interface DeploymentsGetter {}
    [GoLocalName("ReplicaSetExpansion", Stored = typeof(object))] public partial interface ReplicaSetExpansionᴅ {}
    public partial interface ReplicaSetInterface {}
    public partial interface ReplicaSetsGetter {}
    [GoLocalName("StatefulSetExpansion", Stored = typeof(object))] public partial interface StatefulSetExpansionᴅ {}
    public partial interface StatefulSetInterface {}
    public partial interface StatefulSetsGetter {}
    public partial struct AppsV1beta2Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸapply() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.apply_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta2_package.AppsV1beta2Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛAppsV1beta2Client;
[GoMethodHost(typeof(v1beta2_package.statefulSets)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛstatefulSets;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛAppsV1beta2Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ControllerRevisionInterface ControllerRevisions(this ж<AppsV1beta2Client> Ꮡc, @string @namespace) => v1beta2_package.ControllerRevisions⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DaemonSetInterface DaemonSets(this ж<AppsV1beta2Client> Ꮡc, @string @namespace) => v1beta2_package.DaemonSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DeploymentInterface Deployments(this ж<AppsV1beta2Client> Ꮡc, @string @namespace) => v1beta2_package.Deployments⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ReplicaSetInterface ReplicaSets(this ж<AppsV1beta2Client> Ꮡc, @string @namespace) => v1beta2_package.ReplicaSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static StatefulSetInterface StatefulSets(this ж<AppsV1beta2Client> Ꮡc, @string @namespace) => v1beta2_package.StatefulSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<AppsV1beta2Client> Ꮡc) => v1beta2_package.RESTClient⁔(Ꮡc);
}
partial class v1beta2ᴛstatefulSets {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<appsv1beta2.Scale> result, error err) GetScale(this ref statefulSets c, context.Context ctx, @string statefulSetName, v1.GetOptions optionsʗp) => v1beta2_package.GetScale⁔(ref c, ctx, statefulSetName, optionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<appsv1beta2.Scale> result, error err) UpdateScale(this ref statefulSets c, context.Context ctx, @string statefulSetName, ж<appsv1beta2.Scale> Ꮡscale, v1.UpdateOptions optsʗp) => v1beta2_package.UpdateScale⁔(ref c, ctx, statefulSetName, Ꮡscale, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<appsv1beta2.Scale> result, error err) ApplyScale(this ref statefulSets c, context.Context ctx, @string statefulSetName, ж<applyconfigurationsappsv1beta2.ScaleApplyConfiguration> Ꮡscale, v1.ApplyOptions opts) => v1beta2_package.ApplyScale⁔(ref c, ctx, statefulSetName, Ꮡscale, opts);
}
// </MethodForwarders>
