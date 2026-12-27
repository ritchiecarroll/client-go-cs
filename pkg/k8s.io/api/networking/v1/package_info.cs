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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.networking.v1_package;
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
[assembly: GoImplement<IPAddress, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<IPAddressList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Ingress, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<IngressClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<IngressClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<IngressList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<NetworkPolicy, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<NetworkPolicyList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ServiceCIDR, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ServiceCIDRList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(HTTPIngressPath))]
[assembly: GoFieldAccess(typeof(HTTPIngressRuleValue))]
[assembly: GoFieldAccess(typeof(IPAddress))]
[assembly: GoFieldAccess(typeof(IPAddressList))]
[assembly: GoFieldAccess(typeof(IPAddressSpec))]
[assembly: GoFieldAccess(typeof(IPBlock))]
[assembly: GoFieldAccess(typeof(Ingress))]
[assembly: GoFieldAccess(typeof(IngressBackend))]
[assembly: GoFieldAccess(typeof(IngressClass))]
[assembly: GoFieldAccess(typeof(IngressClassList))]
[assembly: GoFieldAccess(typeof(IngressClassParametersReference))]
[assembly: GoFieldAccess(typeof(IngressClassSpec))]
[assembly: GoFieldAccess(typeof(IngressList))]
[assembly: GoFieldAccess(typeof(IngressLoadBalancerIngress))]
[assembly: GoFieldAccess(typeof(IngressLoadBalancerStatus))]
[assembly: GoFieldAccess(typeof(IngressPortStatus))]
[assembly: GoFieldAccess(typeof(IngressRule))]
[assembly: GoFieldAccess(typeof(IngressRuleValue))]
[assembly: GoFieldAccess(typeof(IngressServiceBackend))]
[assembly: GoFieldAccess(typeof(IngressSpec))]
[assembly: GoFieldAccess(typeof(IngressStatus))]
[assembly: GoFieldAccess(typeof(IngressTLS))]
[assembly: GoFieldAccess(typeof(NetworkPolicy))]
[assembly: GoFieldAccess(typeof(NetworkPolicyEgressRule))]
[assembly: GoFieldAccess(typeof(NetworkPolicyIngressRule))]
[assembly: GoFieldAccess(typeof(NetworkPolicyList))]
[assembly: GoFieldAccess(typeof(NetworkPolicyPeer))]
[assembly: GoFieldAccess(typeof(NetworkPolicyPort))]
[assembly: GoFieldAccess(typeof(NetworkPolicySpec))]
[assembly: GoFieldAccess(typeof(ServiceCIDR))]
[assembly: GoFieldAccess(typeof(ServiceCIDRList))]
[assembly: GoFieldAccess(typeof(ServiceCIDRSpec))]
[assembly: GoFieldAccess(typeof(ServiceCIDRStatus))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/generated.pb.go", "generated.pb.cs", "ACFMlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJTCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKUgpSCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKCgoKCgoKCgoKCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKUgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgqamsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgpSCgoKClIKUgpSCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKCpoKCgoKClIKUgqaCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamgoKCgoKClIKUsoKUgoKCgoKCgoKUprKClIKCgrKCpqaigpSCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKCgpSmsoKUgoKCgoKCgqamooKUgoKCgoKCgoKmsoKUgoKCgpSCgpSmooKUgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKCgoKClIKClKaygpSCgoKCgoKUprKClIKCgoKCsoKmprKClIKCgoKCgoKygqamsoKUgoKCsoKmprKClIKCgoKCgoKUprKClIKCgoKCgqaygpSCgoKClKaygpSCgoKCgoKmsoKUgoKCgpSCsoKmgrKCpoKClKaigpSCgoKCprKClIKCgoKCpoKCpqKClIKCgoKCgqaygpSCgoKygqaCsoKmprKClIKCgrKCpoKygqamsoKUgoKCgoKygqamsoKUgoKCgpSCgpSCgpSmsoKUgoKCgpSCgpSClKaygpSCgoKCgrKCpoKygqaCgoKmprKClIKCgoKCgoKCgoKmsoKUgoKCgoKmooKUgoKCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKCgoKmprKClIKCgrKCpqaClIKUooKU3JSigpSCspSCuJSigpTKlKKClIKylILKlKKClLiUooKUypSigpTclKKClMqUooKUypSigpSCspSCypSigpQABxCUooKUypSigpSCspSCypSigpSCspSC3JSigpSCspSCuJSigpTclKKClMqUooKUuJSigpTKlKKClIKylIKCspSC7pSCgpS4lKKClMqUooKUypSigpSCspSCgrKUgsqUooKUgrKUgoKylILKlKKClIKylILKlKKClNyUooKU3JSigpSCspSCgrKUgu6UooKU7pSigpTKlKKClNyUooKUgrKUgsqUooKUuJSigpSCgpSCuJSCgoKUgpSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "2631=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,valueToStringGenerated/1/1/3;2665=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;2686=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2699=String/1/1/1,Replace/1/1/1;2711=Sprintf/1/2/1,Sprintf/2/2/2;2724=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2738=Sprintf/1/1/1,Replace/1/2/1,String/1/1/2,Replace/2/2/2;2751=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;2772=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2785=valueToStringGenerated/1/3/1,Sprintf/1/2/2,Sprintf/2/2/3,valueToStringGenerated/2/3/4,valueToStringGenerated/3/3/5;2801=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;2822=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2843=Sprintf/1/2/1,Sprintf/2/2/2;2877=Sprintf/1/2/1,Sprintf/2/2/2,valueToStringGenerated/1/1/3;2891=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2;2904=String/1/1/1,Replace/1/1/1;2916=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2;2945=String/1/1/1,Replace/1/1/1,valueToStringGenerated/1/1/4;2958=String/1/1/1,Replace/1/2/1,Replace/2/2/1;2970=Sprintf/1/2/1,Sprintf/2/2/2;2983=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;3062=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3075=Sprintf/1/2/1,Replace/1/3/1,Sprintf/2/2/2,Replace/2/3/2,String/1/1/3,Replace/3/3/3;3089=valueToStringGenerated/1/2/1,Sprintf/1/1/2,Replace/1/1/2,valueToStringGenerated/2/2/3;3119=Sprintf/1/2/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/2/4;3134=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4;3149=Sprintf/1/2/1,Sprintf/2/2/2;3162=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;3184=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3197=Sprintf/1/1/1")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/register.go", "register.cs", "ABw6poLMkqKYogALGoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ87oKmyoKm3IKm3IKmyoKm3IKm7oKm3IKm3IKm3IKmAAgSgqbcgqbcgqbugqbKgqbugqbKgqbKgqbcgqYABxCCpsqCptyCptyCptyCptyCptyCpu6Cpu6CpgAHEIKmAAcQgqbcgqbugqbcgqbKgqbKgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABtAsoKCgoKUgqiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKCqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClKiCgpSCgqiygoKCgpSogoKUgoKosoKCgoKCqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKCqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgqaogoKUgoKosoKCgoKCpqiCgpSCgqiygoKCgpSogoKUgoKosoKCqIKClIKCqLKCgoKClKiCgpSCgqiigoKoooKUgoKosoKCgoKUgoKClIKCgoKmgoKCgqaogoKUgoKosoKCqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgqiCgpSCgqiCgpSosoKCgoKCpoKCgoKmqIKClIKCqLKCgoKCgqaCgoKCpqiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgoKmgoKCgqaCgoKUqIKClIKCqKKCqKKClIKCqKKCqKKClIKCqLKCgoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSogoKUgoKosoKCgoKCpqiCgpSCgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/networking/v1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgqqCqoKqgqqCqoKqgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.networking;

using static global::go.k8s.io.api.networking.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1", ImportPath = "k8s.io/api/networking/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct HTTPIngressPath {}
    [GoBoxViews] public partial struct HTTPIngressRuleValue {}
    [GoBoxViews] public partial struct IPAddress {}
    [GoBoxViews] public partial struct IPAddressList {}
    [GoBoxViews] public partial struct IPAddressSpec {}
    [GoBoxViews] public partial struct IPBlock {}
    [GoBoxViews] public partial struct Ingress {}
    [GoBoxViews] public partial struct IngressBackend {}
    [GoBoxViews] public partial struct IngressClass {}
    [GoBoxViews] public partial struct IngressClassList {}
    [GoBoxViews] public partial struct IngressClassParametersReference {}
    [GoBoxViews] public partial struct IngressClassSpec {}
    [GoBoxViews] public partial struct IngressList {}
    [GoBoxViews] public partial struct IngressLoadBalancerIngress {}
    [GoBoxViews] public partial struct IngressLoadBalancerStatus {}
    [GoBoxViews] public partial struct IngressPortStatus {}
    [GoBoxViews] public partial struct IngressRule {}
    [GoBoxViews] public partial struct IngressRuleValue {}
    [GoBoxViews] public partial struct IngressServiceBackend {}
    [GoBoxViews] public partial struct IngressSpec {}
    [GoBoxViews] public partial struct IngressStatus {}
    [GoBoxViews] public partial struct IngressTLS {}
    [GoBoxViews] public partial struct NetworkPolicy {}
    [GoBoxViews] public partial struct NetworkPolicyEgressRule {}
    [GoBoxViews] public partial struct NetworkPolicyIngressRule {}
    [GoBoxViews] public partial struct NetworkPolicyList {}
    [GoBoxViews] public partial struct NetworkPolicyPeer {}
    [GoBoxViews] public partial struct NetworkPolicyPort {}
    [GoBoxViews] public partial struct NetworkPolicySpec {}
    public partial struct ParentReference {}
    public partial struct PathType {}
    public partial struct PolicyType {}
    public partial struct ServiceBackendPort {}
    [GoBoxViews] public partial struct ServiceCIDR {}
    [GoBoxViews] public partial struct ServiceCIDRList {}
    [GoBoxViews] public partial struct ServiceCIDRSpec {}
    [GoBoxViews] public partial struct ServiceCIDRStatus {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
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
[GoMethodHost(typeof(v1_package.HTTPIngressPath)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHTTPIngressPath;
[GoMethodHost(typeof(v1_package.HTTPIngressRuleValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHTTPIngressRuleValue;
[GoMethodHost(typeof(v1_package.IPAddress)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIPAddress;
[GoMethodHost(typeof(v1_package.IPAddressList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIPAddressList;
[GoMethodHost(typeof(v1_package.IPAddressSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIPAddressSpec;
[GoMethodHost(typeof(v1_package.IPBlock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIPBlock;
[GoMethodHost(typeof(v1_package.Ingress)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngress;
[GoMethodHost(typeof(v1_package.IngressBackend)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressBackend;
[GoMethodHost(typeof(v1_package.IngressClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressClass;
[GoMethodHost(typeof(v1_package.IngressClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressClassList;
[GoMethodHost(typeof(v1_package.IngressClassParametersReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressClassParametersReference;
[GoMethodHost(typeof(v1_package.IngressClassSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressClassSpec;
[GoMethodHost(typeof(v1_package.IngressList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressList;
[GoMethodHost(typeof(v1_package.IngressLoadBalancerIngress)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressLoadBalancerIngress;
[GoMethodHost(typeof(v1_package.IngressLoadBalancerStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressLoadBalancerStatus;
[GoMethodHost(typeof(v1_package.IngressPortStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressPortStatus;
[GoMethodHost(typeof(v1_package.IngressRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressRule;
[GoMethodHost(typeof(v1_package.IngressRuleValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressRuleValue;
[GoMethodHost(typeof(v1_package.IngressServiceBackend)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressServiceBackend;
[GoMethodHost(typeof(v1_package.IngressSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressSpec;
[GoMethodHost(typeof(v1_package.IngressStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressStatus;
[GoMethodHost(typeof(v1_package.IngressTLS)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛIngressTLS;
[GoMethodHost(typeof(v1_package.NetworkPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicy;
[GoMethodHost(typeof(v1_package.NetworkPolicyEgressRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicyEgressRule;
[GoMethodHost(typeof(v1_package.NetworkPolicyIngressRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicyIngressRule;
[GoMethodHost(typeof(v1_package.NetworkPolicyList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicyList;
[GoMethodHost(typeof(v1_package.NetworkPolicyPeer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicyPeer;
[GoMethodHost(typeof(v1_package.NetworkPolicyPort)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicyPort;
[GoMethodHost(typeof(v1_package.NetworkPolicySpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkPolicySpec;
[GoMethodHost(typeof(v1_package.ParentReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛParentReference;
[GoMethodHost(typeof(v1_package.ServiceBackendPort)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceBackendPort;
[GoMethodHost(typeof(v1_package.ServiceCIDR)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceCIDR;
[GoMethodHost(typeof(v1_package.ServiceCIDRList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceCIDRList;
[GoMethodHost(typeof(v1_package.ServiceCIDRSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceCIDRSpec;
[GoMethodHost(typeof(v1_package.ServiceCIDRStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceCIDRStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛHTTPIngressPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HTTPIngressPath m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HTTPIngressPath> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HTTPIngressPath> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HTTPIngressPath m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HTTPIngressPath> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HTTPIngressPath> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HTTPIngressPath m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HTTPIngressPath _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HTTPIngressPath> Ꮡin, ж<HTTPIngressPath> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPath> DeepCopy(this ж<HTTPIngressPath> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HTTPIngressPath @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛHTTPIngressRuleValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref HTTPIngressRuleValue m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<HTTPIngressRuleValue> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<HTTPIngressRuleValue> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref HTTPIngressRuleValue m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<HTTPIngressRuleValue> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<HTTPIngressRuleValue> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref HTTPIngressRuleValue m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this HTTPIngressRuleValue _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<HTTPIngressRuleValue> Ꮡin, ж<HTTPIngressRuleValue> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressRuleValue> DeepCopy(this ж<HTTPIngressRuleValue> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this HTTPIngressRuleValue @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIPAddress {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IPAddress m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IPAddress> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IPAddress> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<IPAddress> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IPAddress> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IPAddress> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IPAddress m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IPAddress _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IPAddress> Ꮡin, ж<IPAddress> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddress> DeepCopy(this ж<IPAddress> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<IPAddress> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IPAddress @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref IPAddress @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIPAddressList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IPAddressList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IPAddressList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IPAddressList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IPAddressList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IPAddressList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IPAddressList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IPAddressList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IPAddressList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IPAddressList> Ꮡin, ж<IPAddressList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressList> DeepCopy(this ж<IPAddressList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<IPAddressList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IPAddressList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref IPAddressList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIPAddressSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IPAddressSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IPAddressSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IPAddressSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IPAddressSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IPAddressSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IPAddressSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IPAddressSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IPAddressSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IPAddressSpec> Ꮡin, ж<IPAddressSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressSpec> DeepCopy(this ж<IPAddressSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IPAddressSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIPBlock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IPBlock m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IPBlock> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IPBlock> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IPBlock m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IPBlock> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IPBlock> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IPBlock m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IPBlock _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IPBlock> Ꮡin, ж<IPBlock> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPBlock> DeepCopy(this ж<IPBlock> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IPBlock @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngress {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Ingress m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Ingress> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Ingress> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Ingress> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Ingress> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Ingress> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Ingress m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Ingress _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Ingress> Ꮡin, ж<Ingress> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Ingress> DeepCopy(this ж<Ingress> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Ingress> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Ingress @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref Ingress @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIngressBackend {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressBackend m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressBackend> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressBackend> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressBackend m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressBackend> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressBackend> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressBackend m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressBackend _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressBackend> Ꮡin, ж<IngressBackend> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressBackend> DeepCopy(this ж<IngressBackend> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressBackend @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressClass m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressClass> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressClass> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<IngressClass> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressClass> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressClass> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressClass m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressClass _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressClass> Ꮡin, ж<IngressClass> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClass> DeepCopy(this ж<IngressClass> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<IngressClass> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressClass @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref IngressClass @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIngressClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressClassList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressClassList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressClassList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressClassList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressClassList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressClassList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressClassList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressClassList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressClassList> Ꮡin, ж<IngressClassList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassList> DeepCopy(this ж<IngressClassList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<IngressClassList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressClassList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref IngressClassList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIngressClassParametersReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressClassParametersReference m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressClassParametersReference> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressClassParametersReference> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressClassParametersReference m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressClassParametersReference> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressClassParametersReference> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressClassParametersReference m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressClassParametersReference _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressClassParametersReference> Ꮡin, ж<IngressClassParametersReference> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReference> DeepCopy(this ж<IngressClassParametersReference> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressClassParametersReference @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressClassSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressClassSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressClassSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressClassSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressClassSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressClassSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressClassSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressClassSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressClassSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressClassSpec> Ꮡin, ж<IngressClassSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassSpec> DeepCopy(this ж<IngressClassSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressClassSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressList> Ꮡin, ж<IngressList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressList> DeepCopy(this ж<IngressList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<IngressList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref IngressList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛIngressLoadBalancerIngress {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressLoadBalancerIngress m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressLoadBalancerIngress> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressLoadBalancerIngress> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressLoadBalancerIngress m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressLoadBalancerIngress> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressLoadBalancerIngress> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressLoadBalancerIngress m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressLoadBalancerIngress _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressLoadBalancerIngress> Ꮡin, ж<IngressLoadBalancerIngress> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerIngress> DeepCopy(this ж<IngressLoadBalancerIngress> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressLoadBalancerIngress @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressLoadBalancerStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressLoadBalancerStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressLoadBalancerStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressLoadBalancerStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressLoadBalancerStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressLoadBalancerStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressLoadBalancerStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressLoadBalancerStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressLoadBalancerStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressLoadBalancerStatus> Ꮡin, ж<IngressLoadBalancerStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerStatus> DeepCopy(this ж<IngressLoadBalancerStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressLoadBalancerStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressPortStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressPortStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressPortStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressPortStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressPortStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressPortStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressPortStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressPortStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressPortStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressPortStatus> Ꮡin, ж<IngressPortStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressPortStatus> DeepCopy(this ж<IngressPortStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressPortStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressRule m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressRule> Ꮡin, ж<IngressRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressRule> DeepCopy(this ж<IngressRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressRule @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressRuleValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressRuleValue m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressRuleValue> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressRuleValue> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressRuleValue m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressRuleValue> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressRuleValue> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressRuleValue m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressRuleValue _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressRuleValue> Ꮡin, ж<IngressRuleValue> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressRuleValue> DeepCopy(this ж<IngressRuleValue> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressRuleValue @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressServiceBackend {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressServiceBackend m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressServiceBackend> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressServiceBackend> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressServiceBackend m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressServiceBackend> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressServiceBackend> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressServiceBackend m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressServiceBackend _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref IngressServiceBackend @in, ж<IngressServiceBackend> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressServiceBackend> DeepCopy(this ж<IngressServiceBackend> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressServiceBackend @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressSpec> Ꮡin, ж<IngressSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressSpec> DeepCopy(this ж<IngressSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressStatus> Ꮡin, ж<IngressStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressStatus> DeepCopy(this ж<IngressStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛIngressTLS {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref IngressTLS m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<IngressTLS> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<IngressTLS> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref IngressTLS m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<IngressTLS> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<IngressTLS> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref IngressTLS m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this IngressTLS _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<IngressTLS> Ꮡin, ж<IngressTLS> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressTLS> DeepCopy(this ж<IngressTLS> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this IngressTLS @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicy m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicy> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicy> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<NetworkPolicy> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicy> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicy> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicy m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicy _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicy> Ꮡin, ж<NetworkPolicy> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicy> DeepCopy(this ж<NetworkPolicy> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<NetworkPolicy> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicy @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref NetworkPolicy @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛNetworkPolicyEgressRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicyEgressRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicyEgressRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicyEgressRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicyEgressRule m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicyEgressRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicyEgressRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicyEgressRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicyEgressRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicyEgressRule> Ꮡin, ж<NetworkPolicyEgressRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyEgressRule> DeepCopy(this ж<NetworkPolicyEgressRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicyEgressRule @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkPolicyIngressRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicyIngressRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicyIngressRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicyIngressRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicyIngressRule m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicyIngressRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicyIngressRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicyIngressRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicyIngressRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicyIngressRule> Ꮡin, ж<NetworkPolicyIngressRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyIngressRule> DeepCopy(this ж<NetworkPolicyIngressRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicyIngressRule @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkPolicyList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicyList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicyList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicyList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicyList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicyList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicyList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicyList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicyList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicyList> Ꮡin, ж<NetworkPolicyList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyList> DeepCopy(this ж<NetworkPolicyList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<NetworkPolicyList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicyList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref NetworkPolicyList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛNetworkPolicyPeer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicyPeer m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicyPeer> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicyPeer> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicyPeer m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicyPeer> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicyPeer> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicyPeer m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicyPeer _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicyPeer> Ꮡin, ж<NetworkPolicyPeer> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPeer> DeepCopy(this ж<NetworkPolicyPeer> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicyPeer @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkPolicyPort {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicyPort m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicyPort> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicyPort> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicyPort m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicyPort> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicyPort> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicyPort m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicyPort _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicyPort> Ꮡin, ж<NetworkPolicyPort> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPort> DeepCopy(this ж<NetworkPolicyPort> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicyPort @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkPolicySpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkPolicySpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkPolicySpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkPolicySpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkPolicySpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkPolicySpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkPolicySpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkPolicySpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkPolicySpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkPolicySpec> Ꮡin, ж<NetworkPolicySpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicySpec> DeepCopy(this ж<NetworkPolicySpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkPolicySpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛParentReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ParentReference m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ParentReference> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ParentReference> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ParentReference m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ParentReference> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ParentReference> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ParentReference m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ParentReference _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ParentReference @in, ж<ParentReference> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParentReference> DeepCopy(this ж<ParentReference> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ParentReference @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛServiceBackendPort {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceBackendPort m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceBackendPort> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceBackendPort> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceBackendPort m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceBackendPort> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceBackendPort> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceBackendPort m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceBackendPort _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ServiceBackendPort @in, ж<ServiceBackendPort> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceBackendPort> DeepCopy(this ж<ServiceBackendPort> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceBackendPort @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛServiceCIDR {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceCIDR m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceCIDR> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceCIDR> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ServiceCIDR> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceCIDR> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceCIDR> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceCIDR m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceCIDR _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ServiceCIDR> Ꮡin, ж<ServiceCIDR> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDR> DeepCopy(this ж<ServiceCIDR> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ServiceCIDR> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceCIDR @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ServiceCIDR @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛServiceCIDRList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceCIDRList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceCIDRList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceCIDRList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceCIDRList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceCIDRList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceCIDRList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceCIDRList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceCIDRList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ServiceCIDRList> Ꮡin, ж<ServiceCIDRList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRList> DeepCopy(this ж<ServiceCIDRList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ServiceCIDRList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceCIDRList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ServiceCIDRList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛServiceCIDRSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceCIDRSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceCIDRSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceCIDRSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceCIDRSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceCIDRSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceCIDRSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceCIDRSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceCIDRSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ServiceCIDRSpec> Ꮡin, ж<ServiceCIDRSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRSpec> DeepCopy(this ж<ServiceCIDRSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceCIDRSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛServiceCIDRStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceCIDRStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceCIDRStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceCIDRStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceCIDRStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceCIDRStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceCIDRStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceCIDRStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceCIDRStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ServiceCIDRStatus> Ꮡin, ж<ServiceCIDRStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRStatus> DeepCopy(this ж<ServiceCIDRStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceCIDRStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
