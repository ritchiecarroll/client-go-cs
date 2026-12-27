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
using extensionsv1beta1 = go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = go.k8s.io.client_go.rest_package;
using v1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package;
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
[assembly: GoImplement<fakeDaemonSets, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.DaemonSetInterface>(Pointer = true)]
[assembly: GoImplement<fakeDeployments, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.DeploymentInterface>(Pointer = true)]
[assembly: GoImplement<fakeIngresses, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.IngressInterface>(Pointer = true)]
[assembly: GoImplement<fakeNetworkPolicies, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.NetworkPolicyInterface>(Pointer = true)]
[assembly: GoImplement<fakeReplicaSets, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.ReplicaSetInterface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.CreateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.extensions.v1beta1_package.DaemonSetList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.extensions.v1beta1_package.DeploymentList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.extensions.v1beta1_package.IngressList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.extensions.v1beta1_package.NetworkPolicyList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.extensions.v1beta1_package.ReplicaSetList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_daemonset.go", "fake_daemonset.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_deployment.go", "fake_deployment.cs", "AClSogAKELYABRCigsaClKiigsaClKqigpSCgpSC1oKU", "48-48:1;49-49:2;50-50:3;51-51:4;52-54:5", "", "45=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;70=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;85=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;107=Resource/1/1/1,Namespace/1/1/1,ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_deployment_expansion.go", "fake_deployment_expansion.cs", "AB82goKCgoKUgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_extensions_client.go", "fake_extensions_client.cs", "ABw+gqaCpoKmgqaCqoKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_ingress.go", "fake_ingress.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_networkpolicy.go", "fake_networkpolicy.cs", "ACFEogAKELo=", "41-41:1;42-42:2;43-43:3;44-46:4;47-49:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/fake/fake_replicaset.go", "fake_replicaset.cs", "AClSogAKELYABRCigsaClKiigsaClKqigpSCgpSC1oKU", "48-48:1;49-49:2;50-50:3;51-51:4;52-54:5", "", "45=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;70=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;85=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;107=Resource/1/1/1,Namespace/1/1/1,ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1;

using static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package;
using context = global::go.context_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/kubernetes/typed/extensions/v1beta1/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fakeDaemonSets {}
    internal partial struct fakeDeployments {}
    internal partial struct fakeIngresses {}
    internal partial struct fakeNetworkPolicies {}
    internal partial struct fakeReplicaSets {}
    public partial struct FakeExtensionsV1beta1 {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package));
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
[GoMethodHost(typeof(fake_package.FakeExtensionsV1beta1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeExtensionsV1beta1;
[GoMethodHost(typeof(fake_package.fakeDeployments)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeDeployments;
[GoMethodHost(typeof(fake_package.fakeReplicaSets)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeReplicaSets;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeExtensionsV1beta1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.DaemonSetInterface DaemonSets(this ж<FakeExtensionsV1beta1> Ꮡc, @string @namespace) => fake_package.DaemonSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.DeploymentInterface Deployments(this ж<FakeExtensionsV1beta1> Ꮡc, @string @namespace) => fake_package.Deployments⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.IngressInterface Ingresses(this ж<FakeExtensionsV1beta1> Ꮡc, @string @namespace) => fake_package.Ingresses⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.NetworkPolicyInterface NetworkPolicies(this ж<FakeExtensionsV1beta1> Ꮡc, @string @namespace) => fake_package.NetworkPolicies⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.ReplicaSetInterface ReplicaSets(this ж<FakeExtensionsV1beta1> Ꮡc, @string @namespace) => fake_package.ReplicaSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ref FakeExtensionsV1beta1 c) => fake_package.RESTClient⁔(ref c);
}
partial class fakeᴛfakeDeployments {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) GetScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, v1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, deploymentName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) UpdateScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> Ꮡscale, v1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, deploymentName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) ApplyScale(this ref fakeDeployments c, context.Context ctx, @string deploymentName, ж<extensionsv1beta1.ScaleApplyConfiguration> Ꮡscale, v1.ApplyOptions opts) => fake_package.ApplyScale⁔(ref c, ctx, deploymentName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Rollback(this ref fakeDeployments c, context.Context ctx, ж<global::go.k8s.io.api.extensions.v1beta1_package.DeploymentRollback> ᏑdeploymentRollback, metav1.CreateOptions opts) => fake_package.Rollback⁔(ref c, ctx, ᏑdeploymentRollback, opts);
}
partial class fakeᴛfakeReplicaSets {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) GetScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, v1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, replicaSetName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) UpdateScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> Ꮡscale, v1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, replicaSetName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.extensions.v1beta1_package.Scale> result, error err) ApplyScale(this ref fakeReplicaSets c, context.Context ctx, @string replicaSetName, ж<extensionsv1beta1.ScaleApplyConfiguration> Ꮡscale, v1.ApplyOptions opts) => fake_package.ApplyScale⁔(ref c, ctx, replicaSetName, Ꮡscale, opts);
}
// </MethodForwarders>
