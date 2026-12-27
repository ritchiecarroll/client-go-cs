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
using rest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.networking.v1.fake_package;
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
[assembly: GoImplement<fakeIPAddresses, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IPAddressInterface>(Pointer = true)]
[assembly: GoImplement<fakeIngressClasses, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IngressClassInterface>(Pointer = true)]
[assembly: GoImplement<fakeIngresses, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IngressInterface>(Pointer = true)]
[assembly: GoImplement<fakeNetworkPolicies, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.NetworkPolicyInterface>(Pointer = true)]
[assembly: GoImplement<fakeServiceCIDRs, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.ServiceCIDRInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.networking.v1_package.IPAddressList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.networking.v1_package.IngressClassList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.networking.v1_package.IngressList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.networking.v1_package.NetworkPolicyList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.networking.v1_package.ServiceCIDRList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_ingress.go", "fake_ingress.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_ingressclass.go", "fake_ingressclass.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_ipaddress.go", "fake_ipaddress.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_networking_client.go", "fake_networking_client.cs", "ABw+gqaCpoKmgqaCqoKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_networkpolicy.go", "fake_networkpolicy.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/fake/fake_servicecidr.go", "fake_servicecidr.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.networking.v1;

using static global::go.k8s.io.client_go.kubernetes.typed.networking.v1.fake_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/kubernetes/typed/networking/v1/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fakeIPAddresses {}
    internal partial struct fakeIngressClasses {}
    internal partial struct fakeIngresses {}
    internal partial struct fakeNetworkPolicies {}
    internal partial struct fakeServiceCIDRs {}
    public partial struct FakeNetworkingV1 {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package));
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
[GoMethodHost(typeof(fake_package.FakeNetworkingV1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeNetworkingV1;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeNetworkingV1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IPAddressInterface IPAddresses(this ж<FakeNetworkingV1> Ꮡc) => fake_package.IPAddresses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IngressInterface Ingresses(this ж<FakeNetworkingV1> Ꮡc, @string @namespace) => fake_package.Ingresses⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.IngressClassInterface IngressClasses(this ж<FakeNetworkingV1> Ꮡc) => fake_package.IngressClasses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.NetworkPolicyInterface NetworkPolicies(this ж<FakeNetworkingV1> Ꮡc, @string @namespace) => fake_package.NetworkPolicies⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.ServiceCIDRInterface ServiceCIDRs(this ж<FakeNetworkingV1> Ꮡc) => fake_package.ServiceCIDRs⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ref FakeNetworkingV1 c) => fake_package.RESTClient⁔(ref c);
}
// </MethodForwarders>
