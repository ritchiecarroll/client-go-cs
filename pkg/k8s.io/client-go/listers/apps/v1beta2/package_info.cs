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
using apps = go.k8s.io.api.apps.v1beta2_package;
using v1 = go.k8s.io.api.core.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.listers.apps.v1beta2_package;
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
[assembly: GoTypeAlias("ControllerRevisionListerExpansion", "object")]
[assembly: GoTypeAlias("ControllerRevisionNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("DaemonSetNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("DeploymentListerExpansion", "object")]
[assembly: GoTypeAlias("DeploymentNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ReplicaSetNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("StatefulSetNamespaceListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<controllerRevisionLister, ControllerRevisionLister>(Pointer = true)]
[assembly: GoImplement<controllerRevisionLister, ControllerRevisionNamespaceLister>]
[assembly: GoImplement<controllerRevisionNamespaceLister, ControllerRevisionNamespaceLister>]
[assembly: GoImplement<daemonSetLister, DaemonSetLister>(Pointer = true)]
[assembly: GoImplement<daemonSetLister, DaemonSetNamespaceLister>]
[assembly: GoImplement<daemonSetNamespaceLister, DaemonSetNamespaceLister>]
[assembly: GoImplement<deploymentLister, DeploymentLister>(Pointer = true)]
[assembly: GoImplement<deploymentLister, DeploymentNamespaceLister>]
[assembly: GoImplement<deploymentNamespaceLister, DeploymentNamespaceLister>]
[assembly: GoImplement<replicaSetLister, ReplicaSetLister>(Pointer = true)]
[assembly: GoImplement<replicaSetLister, ReplicaSetNamespaceLister>]
[assembly: GoImplement<replicaSetNamespaceLister, ReplicaSetNamespaceLister>]
[assembly: GoImplement<statefulSetLister, StatefulSetLister>(Pointer = true)]
[assembly: GoImplement<statefulSetLister, StatefulSetNamespaceLister>]
[assembly: GoImplement<statefulSetNamespaceLister, StatefulSetNamespaceLister>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1beta2_package.DaemonSet))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1beta2_package.ReplicaSet))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1beta2_package.StatefulSet))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/controllerrevision.go", "controllerrevision.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/daemonset.go", "daemonset.cs", "ACZagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/daemonset_expansion.go", "daemonset_expansion.cs", "ACRUooKUgqaCgqaCgoKClIKEqIKUpoKmrqKCpoKCpoKCgoSWgpSmgqY=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/deployment.go", "deployment.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/replicaset.go", "replicaset.cs", "ACZagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/replicaset_expansion.go", "replicaset_expansion.cs", "ACNSooKmgoKmgoKClIKEqIKUpoKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/statefulset.go", "statefulset.cs", "ACZagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/apps/v1beta2/statefulset_expansion.go", "statefulset_expansion.cs", "ACNSooKUgqaCgqaCgoKClIKEqIKUpoKm")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.apps;

using static global::go.k8s.io.client_go.listers.apps.v1beta2_package;
using apps = global::go.k8s.io.api.apps.v1beta2_package;
using v1 = global::go.k8s.io.api.core.v1_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/listers/apps/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct controllerRevisionLister {}
    internal partial struct controllerRevisionNamespaceLister {}
    internal partial struct daemonSetLister {}
    internal partial struct daemonSetNamespaceLister {}
    internal partial struct deploymentLister {}
    internal partial struct deploymentNamespaceLister {}
    internal partial struct replicaSetLister {}
    internal partial struct replicaSetNamespaceLister {}
    internal partial struct statefulSetLister {}
    internal partial struct statefulSetNamespaceLister {}
    public partial interface ControllerRevisionLister {}
    [GoLocalName("ControllerRevisionListerExpansion", Stored = typeof(object))] public partial interface ControllerRevisionListerExpansionᴅ {}
    public partial interface ControllerRevisionNamespaceLister {}
    [GoLocalName("ControllerRevisionNamespaceListerExpansion", Stored = typeof(object))] public partial interface ControllerRevisionNamespaceListerExpansionᴅ {}
    public partial interface DaemonSetLister {}
    public partial interface DaemonSetListerExpansion {}
    public partial interface DaemonSetNamespaceLister {}
    [GoLocalName("DaemonSetNamespaceListerExpansion", Stored = typeof(object))] public partial interface DaemonSetNamespaceListerExpansionᴅ {}
    public partial interface DeploymentLister {}
    [GoLocalName("DeploymentListerExpansion", Stored = typeof(object))] public partial interface DeploymentListerExpansionᴅ {}
    public partial interface DeploymentNamespaceLister {}
    [GoLocalName("DeploymentNamespaceListerExpansion", Stored = typeof(object))] public partial interface DeploymentNamespaceListerExpansionᴅ {}
    public partial interface ReplicaSetLister {}
    public partial interface ReplicaSetListerExpansion {}
    public partial interface ReplicaSetNamespaceLister {}
    [GoLocalName("ReplicaSetNamespaceListerExpansion", Stored = typeof(object))] public partial interface ReplicaSetNamespaceListerExpansionᴅ {}
    public partial interface StatefulSetLister {}
    public partial interface StatefulSetListerExpansion {}
    public partial interface StatefulSetNamespaceLister {}
    [GoLocalName("StatefulSetNamespaceListerExpansion", Stored = typeof(object))] public partial interface StatefulSetNamespaceListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlisters() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta2_package.controllerRevisionLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛcontrollerRevisionLister;
[GoMethodHost(typeof(v1beta2_package.daemonSetLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdaemonSetLister;
[GoMethodHost(typeof(v1beta2_package.deploymentLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdeploymentLister;
[GoMethodHost(typeof(v1beta2_package.replicaSetLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛreplicaSetLister;
[GoMethodHost(typeof(v1beta2_package.statefulSetLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛstatefulSetLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛcontrollerRevisionLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ControllerRevisionNamespaceLister ControllerRevisions(this ref controllerRevisionLister s, @string @namespace) => v1beta2_package.ControllerRevisions⁔(ref s, @namespace);
}
partial class v1beta2ᴛdaemonSetLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DaemonSetNamespaceLister DaemonSets(this ref daemonSetLister s, @string @namespace) => v1beta2_package.DaemonSets⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<apps.DaemonSet>>, error) GetPodDaemonSets(this ref daemonSetLister s, ж<v1.Pod> Ꮡpod) => v1beta2_package.GetPodDaemonSets⁔(ref s, Ꮡpod);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<apps.DaemonSet>>, error) GetHistoryDaemonSets(this ref daemonSetLister s, ж<apps.ControllerRevision> Ꮡhistory) => v1beta2_package.GetHistoryDaemonSets⁔(ref s, Ꮡhistory);
}
partial class v1beta2ᴛdeploymentLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DeploymentNamespaceLister Deployments(this ref deploymentLister s, @string @namespace) => v1beta2_package.Deployments⁔(ref s, @namespace);
}
partial class v1beta2ᴛreplicaSetLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ReplicaSetNamespaceLister ReplicaSets(this ref replicaSetLister s, @string @namespace) => v1beta2_package.ReplicaSets⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<apps.ReplicaSet>>, error) GetPodReplicaSets(this ref replicaSetLister s, ж<v1.Pod> Ꮡpod) => v1beta2_package.GetPodReplicaSets⁔(ref s, Ꮡpod);
}
partial class v1beta2ᴛstatefulSetLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static StatefulSetNamespaceLister StatefulSets(this ref statefulSetLister s, @string @namespace) => v1beta2_package.StatefulSets⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<apps.StatefulSet>>, error) GetPodStatefulSets(this ref statefulSetLister s, ж<v1.Pod> Ꮡpod) => v1beta2_package.GetPodStatefulSets⁔(ref s, Ꮡpod);
}
// </MethodForwarders>
