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
using apismetav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using appsv1 = go.k8s.io.api.apps.v1_package;
using intstr = go.k8s.io.apimachinery.pkg.util.intstr_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.apps.v1_package;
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
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/controllerrevision.go", "controllerrevision.cs", "ACdwgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygqyygqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/daemonset.go", "daemonset.cs", "ACdogoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/daemonsetcondition.go", "daemonsetcondition.cs", "ACBegqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/daemonsetspec.go", "daemonsetspec.cs", "AB90gqyigqyigqyigqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/daemonsetstatus.go", "daemonsetstatus.cs", "ACN+gqyygqyygqyygqyygqyygqyygqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/daemonsetupdatestrategy.go", "daemonsetupdatestrategy.cs", "ABxUgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/deployment.go", "deployment.cs", "ACdegoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/deploymentcondition.go", "deploymentcondition.cs", "ACFggqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/deploymentspec.go", "deploymentspec.cs", "ACJ+gqyygqyigqyigqyigqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/deploymentstatus.go", "deploymentstatus.cs", "ACJugqyygqyygqyygqyygqyygqyygqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/deploymentstrategy.go", "deploymentstrategy.cs", "ABxUgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/replicaset.go", "replicaset.cs", "ACdsgoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/replicasetcondition.go", "replicasetcondition.cs", "ACBcgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/replicasetspec.go", "replicasetspec.cs", "AB5qgqyygqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/replicasetstatus.go", "replicasetstatus.cs", "ACBggqyygqyygqyygqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/rollingupdatedaemonset.go", "rollingupdatedaemonset.cs", "ABuIAYKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/rollingupdatedeployment.go", "rollingupdatedeployment.cs", "ABtygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/rollingupdatestatefulsetstrategy.go", "rollingupdatestatefulsetstrategy.cs", "ABtegqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulset.go", "statefulset.cs", "ACdsgoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetcondition.go", "statefulsetcondition.cs", "ACBcgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetordinals.go", "statefulsetordinals.cs", "ABhQgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetpersistentvolumeclaimretentionpolicy.go", "statefulsetpersistentvolumeclaimretentionpolicy.cs", "ABxcgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetspec.go", "statefulsetspec.cs", "ACfKAYKssoKsooKsooKssoKClJSssoKssoKsooKssoKssoKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetstatus.go", "statefulsetstatus.cs", "ACNygqyygqyygqyygqyygqyygqyygqyygqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apps/v1/statefulsetupdatestrategy.go", "statefulsetupdatestrategy.cs", "ABxSgqyygqyigg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.apps;

using static global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжDaemonSetConditionApplyConfiguration = variadic<ж<v1_package.DaemonSetConditionApplyConfiguration>>;
using ꓸꓸꓸжDeploymentConditionApplyConfiguration = variadic<ж<v1_package.DeploymentConditionApplyConfiguration>>;
using ꓸꓸꓸжReplicaSetConditionApplyConfiguration = variadic<ж<v1_package.ReplicaSetConditionApplyConfiguration>>;
using ꓸꓸꓸжStatefulSetConditionApplyConfiguration = variadic<ж<v1_package.StatefulSetConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸPersistentVolumeClaimApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeClaimApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/apps/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ControllerRevisionApplyConfiguration {}
    public partial struct DaemonSetApplyConfiguration {}
    public partial struct DaemonSetConditionApplyConfiguration {}
    public partial struct DaemonSetSpecApplyConfiguration {}
    public partial struct DaemonSetStatusApplyConfiguration {}
    public partial struct DaemonSetUpdateStrategyApplyConfiguration {}
    public partial struct DeploymentApplyConfiguration {}
    public partial struct DeploymentConditionApplyConfiguration {}
    public partial struct DeploymentSpecApplyConfiguration {}
    public partial struct DeploymentStatusApplyConfiguration {}
    public partial struct DeploymentStrategyApplyConfiguration {}
    public partial struct ReplicaSetApplyConfiguration {}
    public partial struct ReplicaSetConditionApplyConfiguration {}
    public partial struct ReplicaSetSpecApplyConfiguration {}
    public partial struct ReplicaSetStatusApplyConfiguration {}
    public partial struct RollingUpdateDaemonSetApplyConfiguration {}
    public partial struct RollingUpdateDeploymentApplyConfiguration {}
    public partial struct RollingUpdateStatefulSetStrategyApplyConfiguration {}
    public partial struct StatefulSetApplyConfiguration {}
    public partial struct StatefulSetConditionApplyConfiguration {}
    public partial struct StatefulSetOrdinalsApplyConfiguration {}
    public partial struct StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration {}
    public partial struct StatefulSetSpecApplyConfiguration {}
    public partial struct StatefulSetStatusApplyConfiguration {}
    public partial struct StatefulSetUpdateStrategyApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.meta.v1_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.ControllerRevisionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛControllerRevisionApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonSetApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonSetConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonSetConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonSetSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonSetSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonSetStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonSetStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonSetUpdateStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonSetUpdateStrategyApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeploymentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeploymentApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeploymentConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeploymentConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeploymentSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeploymentSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeploymentStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeploymentStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeploymentStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeploymentStrategyApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicaSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicaSetApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicaSetConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicaSetConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicaSetSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicaSetSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicaSetStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicaSetStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.RollingUpdateDaemonSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRollingUpdateDaemonSetApplyConfiguration;
[GoMethodHost(typeof(v1_package.RollingUpdateDeploymentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRollingUpdateDeploymentApplyConfiguration;
[GoMethodHost(typeof(v1_package.RollingUpdateStatefulSetStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRollingUpdateStatefulSetStrategyApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetOrdinalsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetOrdinalsApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.StatefulSetUpdateStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatefulSetUpdateStrategyApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛControllerRevisionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ControllerRevisionApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithKind(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithAPIVersion(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithName(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithGenerateName(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithNamespace(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithUID(this ж<ControllerRevisionApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithResourceVersion(this ж<ControllerRevisionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithGeneration(this ж<ControllerRevisionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithCreationTimestamp(this ж<ControllerRevisionApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithDeletionTimestamp(this ж<ControllerRevisionApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ControllerRevisionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithLabels(this ж<ControllerRevisionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithAnnotations(this ж<ControllerRevisionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithOwnerReferences(this ж<ControllerRevisionApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithFinalizers(this ж<ControllerRevisionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ControllerRevisionApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithData(this ж<ControllerRevisionApplyConfiguration> Ꮡb, runtime.RawExtension valueʗp) => v1_package.WithData⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionApplyConfiguration> WithRevision(this ж<ControllerRevisionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithRevision⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ControllerRevisionApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ControllerRevisionApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ControllerRevisionApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ControllerRevisionApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛDaemonSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DaemonSetApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithKind(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithAPIVersion(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithName(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithGenerateName(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithNamespace(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithUID(this ж<DaemonSetApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithResourceVersion(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithGeneration(this ж<DaemonSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithCreationTimestamp(this ж<DaemonSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithDeletionTimestamp(this ж<DaemonSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DaemonSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithLabels(this ж<DaemonSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithAnnotations(this ж<DaemonSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithOwnerReferences(this ж<DaemonSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithFinalizers(this ж<DaemonSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DaemonSetApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithSpec(this ж<DaemonSetApplyConfiguration> Ꮡb, ж<DaemonSetSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithStatus(this ж<DaemonSetApplyConfiguration> Ꮡb, ж<DaemonSetStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DaemonSetApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DaemonSetApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DaemonSetApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DaemonSetApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛDaemonSetConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithType(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, appsv1.DaemonSetConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithStatus(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithLastTransitionTime(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithReason(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithMessage(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDaemonSetSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithSelector(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithTemplate(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithUpdateStrategy(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡvalue) => v1_package.WithUpdateStrategy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithMinReadySeconds(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithRevisionHistoryLimit(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithRevisionHistoryLimit⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDaemonSetStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithCurrentNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCurrentNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberMisscheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithNumberMisscheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithDesiredNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDesiredNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberReady(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithNumberReady⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithObservedGeneration(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithUpdatedNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithUpdatedNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberAvailable(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithNumberAvailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberUnavailable(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithNumberUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithCollisionCount(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCollisionCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithConditions(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDaemonSetConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛDaemonSetUpdateStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetUpdateStrategyApplyConfiguration> WithType(this ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, appsv1.DaemonSetUpdateStrategyType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetUpdateStrategyApplyConfiguration> WithRollingUpdate(this ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡvalue) => v1_package.WithRollingUpdate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛDeploymentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeploymentApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithKind(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithAPIVersion(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithName(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithGenerateName(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithNamespace(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithUID(this ж<DeploymentApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithResourceVersion(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithGeneration(this ж<DeploymentApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithCreationTimestamp(this ж<DeploymentApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithDeletionTimestamp(this ж<DeploymentApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DeploymentApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithLabels(this ж<DeploymentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithAnnotations(this ж<DeploymentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithOwnerReferences(this ж<DeploymentApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithFinalizers(this ж<DeploymentApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DeploymentApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithSpec(this ж<DeploymentApplyConfiguration> Ꮡb, ж<DeploymentSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithStatus(this ж<DeploymentApplyConfiguration> Ꮡb, ж<DeploymentStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeploymentApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeploymentApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DeploymentApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DeploymentApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛDeploymentConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithType(this ж<DeploymentConditionApplyConfiguration> Ꮡb, appsv1.DeploymentConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithStatus(this ж<DeploymentConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithLastUpdateTime(this ж<DeploymentConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastUpdateTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithLastTransitionTime(this ж<DeploymentConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithReason(this ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithMessage(this ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDeploymentSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithReplicas(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithSelector(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithTemplate(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithStrategy(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<DeploymentStrategyApplyConfiguration> Ꮡvalue) => v1_package.WithStrategy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithMinReadySeconds(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithRevisionHistoryLimit(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithRevisionHistoryLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithPaused(this ж<DeploymentSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithPaused⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithProgressDeadlineSeconds(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithProgressDeadlineSeconds⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDeploymentStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithObservedGeneration(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithUpdatedReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithUpdatedReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithReadyReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithAvailableReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithUnavailableReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithUnavailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithTerminatingReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTerminatingReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithConditions(this ж<DeploymentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeploymentConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithCollisionCount(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCollisionCount⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDeploymentStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStrategyApplyConfiguration> WithType(this ж<DeploymentStrategyApplyConfiguration> Ꮡb, appsv1.DeploymentStrategyType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStrategyApplyConfiguration> WithRollingUpdate(this ж<DeploymentStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateDeploymentApplyConfiguration> Ꮡvalue) => v1_package.WithRollingUpdate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛReplicaSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ReplicaSetApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithKind(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithAPIVersion(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithName(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithGenerateName(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithNamespace(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithUID(this ж<ReplicaSetApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithResourceVersion(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithGeneration(this ж<ReplicaSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithCreationTimestamp(this ж<ReplicaSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithDeletionTimestamp(this ж<ReplicaSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ReplicaSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithLabels(this ж<ReplicaSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithAnnotations(this ж<ReplicaSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithOwnerReferences(this ж<ReplicaSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithFinalizers(this ж<ReplicaSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ReplicaSetApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithSpec(this ж<ReplicaSetApplyConfiguration> Ꮡb, ж<ReplicaSetSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithStatus(this ж<ReplicaSetApplyConfiguration> Ꮡb, ж<ReplicaSetStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ReplicaSetApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ReplicaSetApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ReplicaSetApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ReplicaSetApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛReplicaSetConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithType(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, appsv1.ReplicaSetConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithStatus(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithLastTransitionTime(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithReason(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithMessage(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛReplicaSetSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithReplicas(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithMinReadySeconds(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithSelector(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithTemplate(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛReplicaSetStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithFullyLabeledReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithFullyLabeledReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithReadyReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithAvailableReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithTerminatingReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTerminatingReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithObservedGeneration(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithConditions(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжReplicaSetConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛRollingUpdateDaemonSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDaemonSetApplyConfiguration> WithMaxUnavailable(this ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithMaxUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDaemonSetApplyConfiguration> WithMaxSurge(this ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithMaxSurge⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRollingUpdateDeploymentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDeploymentApplyConfiguration> WithMaxUnavailable(this ж<RollingUpdateDeploymentApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithMaxUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDeploymentApplyConfiguration> WithMaxSurge(this ж<RollingUpdateDeploymentApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithMaxSurge⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRollingUpdateStatefulSetStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateStatefulSetStrategyApplyConfiguration> WithPartition(this ж<RollingUpdateStatefulSetStrategyApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPartition⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateStatefulSetStrategyApplyConfiguration> WithMaxUnavailable(this ж<RollingUpdateStatefulSetStrategyApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithMaxUnavailable⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStatefulSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this StatefulSetApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithKind(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithAPIVersion(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithName(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithGenerateName(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithNamespace(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithUID(this ж<StatefulSetApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithResourceVersion(this ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithGeneration(this ж<StatefulSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithCreationTimestamp(this ж<StatefulSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithDeletionTimestamp(this ж<StatefulSetApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<StatefulSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithLabels(this ж<StatefulSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithAnnotations(this ж<StatefulSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithOwnerReferences(this ж<StatefulSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithFinalizers(this ж<StatefulSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref StatefulSetApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithSpec(this ж<StatefulSetApplyConfiguration> Ꮡb, ж<StatefulSetSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetApplyConfiguration> WithStatus(this ж<StatefulSetApplyConfiguration> Ꮡb, ж<StatefulSetStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref StatefulSetApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref StatefulSetApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref StatefulSetApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref StatefulSetApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛStatefulSetConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetConditionApplyConfiguration> WithType(this ж<StatefulSetConditionApplyConfiguration> Ꮡb, appsv1.StatefulSetConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetConditionApplyConfiguration> WithStatus(this ж<StatefulSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetConditionApplyConfiguration> WithLastTransitionTime(this ж<StatefulSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetConditionApplyConfiguration> WithReason(this ж<StatefulSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetConditionApplyConfiguration> WithMessage(this ж<StatefulSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStatefulSetOrdinalsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetOrdinalsApplyConfiguration> WithStart(this ж<StatefulSetOrdinalsApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithStart⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> WithWhenDeleted(this ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> Ꮡb, appsv1.PersistentVolumeClaimRetentionPolicyType valueʗp) => v1_package.WithWhenDeleted⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> WithWhenScaled(this ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> Ꮡb, appsv1.PersistentVolumeClaimRetentionPolicyType valueʗp) => v1_package.WithWhenScaled⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStatefulSetSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithReplicas(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithSelector(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithTemplate(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithVolumeClaimTemplates(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸPersistentVolumeClaimApplyConfiguration valuesʗp) => v1_package.WithVolumeClaimTemplates⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithServiceName(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithServiceName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithPodManagementPolicy(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, appsv1.PodManagementPolicyType valueʗp) => v1_package.WithPodManagementPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithUpdateStrategy(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetUpdateStrategyApplyConfiguration> Ꮡvalue) => v1_package.WithUpdateStrategy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithRevisionHistoryLimit(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithRevisionHistoryLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithMinReadySeconds(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithPersistentVolumeClaimRetentionPolicy(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> Ꮡvalue) => v1_package.WithPersistentVolumeClaimRetentionPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpecApplyConfiguration> WithOrdinals(this ж<StatefulSetSpecApplyConfiguration> Ꮡb, ж<StatefulSetOrdinalsApplyConfiguration> Ꮡvalue) => v1_package.WithOrdinals⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛStatefulSetStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithObservedGeneration(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithReplicas(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithReadyReplicas(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithCurrentReplicas(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCurrentReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithUpdatedReplicas(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithUpdatedReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithCurrentRevision(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCurrentRevision⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithUpdateRevision(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUpdateRevision⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithCollisionCount(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCollisionCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithConditions(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжStatefulSetConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatusApplyConfiguration> WithAvailableReplicas(this ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStatefulSetUpdateStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetUpdateStrategyApplyConfiguration> WithType(this ж<StatefulSetUpdateStrategyApplyConfiguration> Ꮡb, appsv1.StatefulSetUpdateStrategyType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetUpdateStrategyApplyConfiguration> WithRollingUpdate(this ж<StatefulSetUpdateStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateStatefulSetStrategyApplyConfiguration> Ꮡvalue) => v1_package.WithRollingUpdate⁔(Ꮡb, Ꮡvalue);
}
// </MethodForwarders>
