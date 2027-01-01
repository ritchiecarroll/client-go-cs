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
using static go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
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
[assembly: GoTypeAlias("IPAddressExpansion", "object")]
[assembly: GoTypeAlias("IngressClassExpansion", "object")]
[assembly: GoTypeAlias("IngressExpansion", "object")]
[assembly: GoTypeAlias("NetworkPolicyExpansion", "object")]
[assembly: GoTypeAlias("ServiceCIDRExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<NetworkingV1Client, IPAddressesGetter>(Pointer = true)]
[assembly: GoImplement<NetworkingV1Client, IngressClassesGetter>(Pointer = true)]
[assembly: GoImplement<NetworkingV1Client, IngressesGetter>(Pointer = true)]
[assembly: GoImplement<NetworkingV1Client, NetworkPoliciesGetter>(Pointer = true)]
[assembly: GoImplement<NetworkingV1Client, NetworkingV1Interface>(Pointer = true)]
[assembly: GoImplement<NetworkingV1Client, ServiceCIDRsGetter>(Pointer = true)]
[assembly: GoImplement<iPAddresses, IPAddressInterface>(Pointer = true)]
[assembly: GoImplement<ingressClasses, IngressClassInterface>(Pointer = true)]
[assembly: GoImplement<ingresses, IngressInterface>(Pointer = true)]
[assembly: GoImplement<networkPolicies, NetworkPolicyInterface>(Pointer = true)]
[assembly: GoImplement<serviceCIDRs, ServiceCIDRInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/ingress.go", "ingress.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/ingressclass.go", "ingressclass.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/ipaddress.go", "ipaddress.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/networking_client.go", "networking_client.cs", "ACtWgqaCpoKmgqaCrKKCgoKClKqigoKCgpSqgoKClKiCpoKCgoKUgryigpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/networkpolicy.go", "networkpolicy.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/networking/v1/servicecidr.go", "servicecidr.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.networking;

using static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/kubernetes/typed/networking/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct iPAddresses {}
    internal partial struct ingressClasses {}
    internal partial struct ingresses {}
    internal partial struct networkPolicies {}
    internal partial struct serviceCIDRs {}
    [GoLocalName("IPAddressExpansion", Stored = typeof(object))] public partial interface IPAddressExpansionᴅ {}
    public partial interface IPAddressInterface {}
    public partial interface IPAddressesGetter {}
    [GoLocalName("IngressClassExpansion", Stored = typeof(object))] public partial interface IngressClassExpansionᴅ {}
    public partial interface IngressClassInterface {}
    public partial interface IngressClassesGetter {}
    [GoLocalName("IngressExpansion", Stored = typeof(object))] public partial interface IngressExpansionᴅ {}
    public partial interface IngressInterface {}
    public partial interface IngressesGetter {}
    public partial interface NetworkPoliciesGetter {}
    [GoLocalName("NetworkPolicyExpansion", Stored = typeof(object))] public partial interface NetworkPolicyExpansionᴅ {}
    public partial interface NetworkPolicyInterface {}
    public partial interface NetworkingV1Interface {}
    [GoLocalName("ServiceCIDRExpansion", Stored = typeof(object))] public partial interface ServiceCIDRExpansionᴅ {}
    public partial interface ServiceCIDRInterface {}
    public partial interface ServiceCIDRsGetter {}
    public partial struct NetworkingV1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.NetworkingV1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkingV1Client;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛNetworkingV1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IPAddressInterface IPAddresses(this ж<NetworkingV1Client> Ꮡc) => v1_package.IPAddresses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IngressInterface Ingresses(this ж<NetworkingV1Client> Ꮡc, @string @namespace) => v1_package.Ingresses⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IngressClassInterface IngressClasses(this ж<NetworkingV1Client> Ꮡc) => v1_package.IngressClasses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NetworkPolicyInterface NetworkPolicies(this ж<NetworkingV1Client> Ꮡc, @string @namespace) => v1_package.NetworkPolicies⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ServiceCIDRInterface ServiceCIDRs(this ж<NetworkingV1Client> Ꮡc) => v1_package.ServiceCIDRs⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<NetworkingV1Client> Ꮡc) => v1_package.RESTClient⁔(Ꮡc);
}
// </MethodForwarders>
