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
using applyconfigurationsautoscalingv1 = go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using autoscalingv1 = go.k8s.io.api.autoscaling.v1_package;
using context = go.context_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.apps.v1.fake_package;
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
[assembly: GoImplement<fakeControllerRevisions, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.ControllerRevisionInterface>(Pointer = true)]
[assembly: GoImplement<fakeDaemonSets, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.DaemonSetInterface>(Pointer = true)]
[assembly: GoImplement<fakeDeployments, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.DeploymentInterface>(Pointer = true)]
[assembly: GoImplement<fakeReplicaSets, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.ReplicaSetInterface>(Pointer = true)]
[assembly: GoImplement<fakeStatefulSets, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.StatefulSetInterface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1_package.ControllerRevisionList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1_package.DaemonSetList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1_package.DeploymentList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1_package.ReplicaSetList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.apps.v1_package.StatefulSetList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_apps_client.go", "fake_apps_client.cs", "ABw+gqaCpoKmgqaCqoKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_controllerrevision.go", "fake_controllerrevision.cs", "ACFEogAKELo=", "41-41:1;42-42:2;43-43:3;44-46:4;47-49:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_daemonset.go", "fake_daemonset.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_deployment.go", "fake_deployment.cs", "ACtWogAKELTeooLGgpSoooLGgpSqooKUgoKUgtaClA==", "50-50:1;51-51:2;52-52:3;53-53:4;54-54:5", "", "47=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;72=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;87=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;109=Resource/1/1/1,Namespace/1/1/1,ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_replicaset.go", "fake_replicaset.cs", "ACtWogAKELTeooLGgpSoooLGgpSqooKUgoKUgtaClA==", "50-50:1;51-51:2;52-52:3;53-53:4;54-54:5", "", "47=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;72=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;87=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;109=Resource/1/1/1,Namespace/1/1/1,ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/apps/v1/fake/fake_statefulset.go", "fake_statefulset.cs", "ACtWogAKELTeooLGgpSoooLGgpSqooKUgoKUgtaClA==", "50-50:1;51-51:2;52-52:3;53-53:4;54-54:5", "", "47=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;72=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;87=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;109=Resource/1/1/1,Namespace/1/1/1,ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1;

using static global::go.k8s.io.client_go.kubernetes.typed.apps.v1.fake_package;
using applyconfigurationsautoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/kubernetes/typed/apps/v1/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fakeControllerRevisions {}
    internal partial struct fakeDaemonSets {}
    internal partial struct fakeDeployments {}
    internal partial struct fakeReplicaSets {}
    internal partial struct fakeStatefulSets {}
    public partial struct FakeAppsV1 {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fake_package.FakeAppsV1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeAppsV1;
[GoMethodHost(typeof(fake_package.fakeDeployments)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeDeployments;
[GoMethodHost(typeof(fake_package.fakeReplicaSets)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeReplicaSets;
[GoMethodHost(typeof(fake_package.fakeStatefulSets)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeStatefulSets;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeAppsV1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.ControllerRevisionInterface ControllerRevisions(this ж<FakeAppsV1> Ꮡc, @string @namespace) => fake_package.ControllerRevisions⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.DaemonSetInterface DaemonSets(this ж<FakeAppsV1> Ꮡc, @string @namespace) => fake_package.DaemonSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.DeploymentInterface Deployments(this ж<FakeAppsV1> Ꮡc, @string @namespace) => fake_package.Deployments⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.ReplicaSetInterface ReplicaSets(this ж<FakeAppsV1> Ꮡc, @string @namespace) => fake_package.ReplicaSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.StatefulSetInterface StatefulSets(this ж<FakeAppsV1> Ꮡc, @string @namespace) => fake_package.StatefulSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ref FakeAppsV1 c) => fake_package.RESTClient⁔(ref c);
}
partial class fakeᴛfakeDeployments {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) GetScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, metav1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, deploymentName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<autoscalingv1.Scale> Ꮡscale, metav1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, deploymentName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> Ꮡscale, metav1.ApplyOptions opts) => fake_package.ApplyScale⁔(ref c, ctx, deploymentName, Ꮡscale, opts);
}
partial class fakeᴛfakeReplicaSets {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) GetScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, metav1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, replicaSetName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<autoscalingv1.Scale> Ꮡscale, metav1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, replicaSetName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> Ꮡscale, metav1.ApplyOptions opts) => fake_package.ApplyScale⁔(ref c, ctx, replicaSetName, Ꮡscale, opts);
}
partial class fakeᴛfakeStatefulSets {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) GetScale(this ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, metav1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, statefulSetName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale(this ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, ж<autoscalingv1.Scale> Ꮡscale, metav1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, statefulSetName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) ApplyScale(this ref fakeStatefulSets c, context.Context ctx, @string statefulSetName, ж<applyconfigurationsautoscalingv1.ScaleApplyConfiguration> Ꮡscale, metav1.ApplyOptions opts) => fake_package.ApplyScale⁔(ref c, ctx, statefulSetName, Ꮡscale, opts);
}
// </MethodForwarders>
