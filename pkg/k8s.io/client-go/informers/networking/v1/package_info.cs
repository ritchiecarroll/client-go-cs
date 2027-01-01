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
using cache = go.k8s.io.client_go.tools.cache_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using networkingv1 = go.k8s.io.client_go.listers.networking.v1_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.networking.v1_package;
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
[assembly: GoTypeAlias("DeletedIPAddress", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>>")]
[assembly: GoTypeAlias("DeletedIngress", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>>")]
[assembly: GoTypeAlias("DeletedIngressClass", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>>")]
[assembly: GoTypeAlias("DeletedNetworkPolicy", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("DeletedServiceCIDR", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>>")]
[assembly: GoTypeAlias("IPAddressDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>>")]
[assembly: GoTypeAlias("IPAddressFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>>")]
[assembly: GoTypeAlias("IPAddressHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>>")]
[assembly: GoTypeAlias("IPAddressIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>>")]
[assembly: GoTypeAlias("IPAddressIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1_package.IPAddress>>")]
[assembly: GoTypeAlias("IngressClassDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>>")]
[assembly: GoTypeAlias("IngressClassFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>>")]
[assembly: GoTypeAlias("IngressClassHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>>")]
[assembly: GoTypeAlias("IngressClassIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>>")]
[assembly: GoTypeAlias("IngressClassIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1_package.IngressClass>>")]
[assembly: GoTypeAlias("IngressDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1_package.Ingress>>")]
[assembly: GoTypeAlias("NetworkPolicyDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1_package.NetworkPolicy>>")]
[assembly: GoTypeAlias("ServiceCIDRDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>>")]
[assembly: GoTypeAlias("ServiceCIDRFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>>")]
[assembly: GoTypeAlias("ServiceCIDRHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>>")]
[assembly: GoTypeAlias("ServiceCIDRIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>>")]
[assembly: GoTypeAlias("ServiceCIDRIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1_package.ServiceCIDR>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<iPAddressInformer, TypedIPAddressInformer>(Pointer = true)]
[assembly: GoImplement<iPAddressTypedInformerAdapter, IPAddressInformer>(Promoted = true)]
[assembly: GoImplement<iPAddressTypedInformerAdapter, IPAddressInformer>]
[assembly: GoImplement<iPAddressTypedInformerAdapter, TypedIPAddressInformer>(Pointer = true)]
[assembly: GoImplement<ingressClassInformer, TypedIngressClassInformer>(Pointer = true)]
[assembly: GoImplement<ingressClassTypedInformerAdapter, IngressClassInformer>(Promoted = true)]
[assembly: GoImplement<ingressClassTypedInformerAdapter, IngressClassInformer>]
[assembly: GoImplement<ingressClassTypedInformerAdapter, TypedIngressClassInformer>(Pointer = true)]
[assembly: GoImplement<ingressInformer, TypedIngressInformer>(Pointer = true)]
[assembly: GoImplement<ingressTypedInformerAdapter, IngressInformer>(Promoted = true)]
[assembly: GoImplement<ingressTypedInformerAdapter, IngressInformer>]
[assembly: GoImplement<ingressTypedInformerAdapter, TypedIngressInformer>(Pointer = true)]
[assembly: GoImplement<networkPolicyInformer, TypedNetworkPolicyInformer>(Pointer = true)]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, NetworkPolicyInformer>(Promoted = true)]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, NetworkPolicyInformer>]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, TypedNetworkPolicyInformer>(Pointer = true)]
[assembly: GoImplement<serviceCIDRInformer, TypedServiceCIDRInformer>(Pointer = true)]
[assembly: GoImplement<serviceCIDRTypedInformerAdapter, ServiceCIDRInformer>(Promoted = true)]
[assembly: GoImplement<serviceCIDRTypedInformerAdapter, ServiceCIDRInformer>]
[assembly: GoImplement<serviceCIDRTypedInformerAdapter, TypedServiceCIDRInformer>(Pointer = true)]
[assembly: GoImplement<version, Interface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/ingress.go", "ingress.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/ingressclass.go", "ingressclass.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/interface.go", "interface.cs", "ACRcgqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/ipaddress.go", "ipaddress.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/networkpolicy.go", "networkpolicy.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/networking/v1/servicecidr.go", "servicecidr.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.networking;

using static global::go.k8s.io.client_go.informers.networking.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using networkingv1 = global::go.k8s.io.client_go.listers.networking.v1_package;
using time = global::go.time_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/informers/networking/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct iPAddressInformer {}
    internal partial struct iPAddressTypedInformerAdapter {}
    internal partial struct ingressClassInformer {}
    internal partial struct ingressClassTypedInformerAdapter {}
    internal partial struct ingressInformer {}
    internal partial struct ingressTypedInformerAdapter {}
    internal partial struct networkPolicyInformer {}
    internal partial struct networkPolicyTypedInformerAdapter {}
    internal partial struct serviceCIDRInformer {}
    internal partial struct serviceCIDRTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("IPAddressIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.networking.v1_package.IPAddress>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.networking.v1_package.IPAddress>>>))] public partial interface IPAddressIndexInformerᴅ {}
    public partial interface IPAddressInformer {}
    [GoLocalName("IngressClassIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.networking.v1_package.IngressClass>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.networking.v1_package.IngressClass>>>))] public partial interface IngressClassIndexInformerᴅ {}
    public partial interface IngressClassInformer {}
    [GoLocalName("IngressIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.networking.v1_package.Ingress>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.networking.v1_package.Ingress>>>))] public partial interface IngressIndexInformerᴅ {}
    public partial interface IngressInformer {}
    public partial interface Interface {}
    [GoLocalName("NetworkPolicyIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.networking.v1_package.NetworkPolicy>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.networking.v1_package.NetworkPolicy>>>))] public partial interface NetworkPolicyIndexInformerᴅ {}
    public partial interface NetworkPolicyInformer {}
    [GoLocalName("ServiceCIDRIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.networking.v1_package.ServiceCIDR>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.networking.v1_package.ServiceCIDR>>>))] public partial interface ServiceCIDRIndexInformerᴅ {}
    public partial interface ServiceCIDRInformer {}
    public partial interface TypedIPAddressInformer {}
    public partial interface TypedIngressClassInformer {}
    public partial interface TypedIngressInformer {}
    public partial interface TypedNetworkPolicyInformer {}
    public partial interface TypedServiceCIDRInformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.iPAddressInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛiPAddressInformer;
[GoMethodHost(typeof(v1_package.iPAddressTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛiPAddressTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.ingressClassInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛingressClassInformer;
[GoMethodHost(typeof(v1_package.ingressClassTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛingressClassTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.ingressInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛingressInformer;
[GoMethodHost(typeof(v1_package.ingressTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛingressTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.networkPolicyInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnetworkPolicyInformer;
[GoMethodHost(typeof(v1_package.networkPolicyTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnetworkPolicyTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.serviceCIDRInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceCIDRInformer;
[GoMethodHost(typeof(v1_package.serviceCIDRTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceCIDRTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛiPAddressInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref iPAddressInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<iPAddressInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static IPAddressIndexInformer TypedInformer(this ж<iPAddressInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static networkingv1.IPAddressLister Lister(this ж<iPAddressInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛiPAddressTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static IPAddressIndexInformer TypedInformer(this ref iPAddressTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛingressClassInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref ingressClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<ingressClassInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static IngressClassIndexInformer TypedInformer(this ж<ingressClassInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static networkingv1.IngressClassLister Lister(this ж<ingressClassInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛingressClassTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static IngressClassIndexInformer TypedInformer(this ref ingressClassTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛingressInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref ingressInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<ingressInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static IngressIndexInformer TypedInformer(this ж<ingressInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static networkingv1.IngressLister Lister(this ж<ingressInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛingressTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static IngressIndexInformer TypedInformer(this ref ingressTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛnetworkPolicyInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref networkPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<networkPolicyInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static NetworkPolicyIndexInformer TypedInformer(this ж<networkPolicyInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static networkingv1.NetworkPolicyLister Lister(this ж<networkPolicyInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛnetworkPolicyTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static NetworkPolicyIndexInformer TypedInformer(this ref networkPolicyTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛserviceCIDRInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref serviceCIDRInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<serviceCIDRInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ServiceCIDRIndexInformer TypedInformer(this ж<serviceCIDRInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static networkingv1.ServiceCIDRLister Lister(this ж<serviceCIDRInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛserviceCIDRTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ServiceCIDRIndexInformer TypedInformer(this ref serviceCIDRTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedIPAddressInformer IPAddresses(this ref version v) => v1_package.IPAddresses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedIngressInformer Ingresses(this ref version v) => v1_package.Ingresses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedIngressClassInformer IngressClasses(this ref version v) => v1_package.IngressClasses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedNetworkPolicyInformer NetworkPolicies(this ref version v) => v1_package.NetworkPolicies⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedServiceCIDRInformer ServiceCIDRs(this ref version v) => v1_package.ServiceCIDRs⁔(ref v);
}
// </MethodForwarders>
