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
using static go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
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
[assembly: GoTypeAlias("ClusterRoleBindingExpansion", "object")]
[assembly: GoTypeAlias("ClusterRoleExpansion", "object")]
[assembly: GoTypeAlias("RoleBindingExpansion", "object")]
[assembly: GoTypeAlias("RoleExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<RbacV1alpha1Client, ClusterRoleBindingsGetter>(Pointer = true)]
[assembly: GoImplement<RbacV1alpha1Client, ClusterRolesGetter>(Pointer = true)]
[assembly: GoImplement<RbacV1alpha1Client, RbacV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<RbacV1alpha1Client, RoleBindingsGetter>(Pointer = true)]
[assembly: GoImplement<RbacV1alpha1Client, RolesGetter>(Pointer = true)]
[assembly: GoImplement<clusterRoleBindings, ClusterRoleBindingInterface>(Pointer = true)]
[assembly: GoImplement<clusterRoles, ClusterRoleInterface>(Pointer = true)]
[assembly: GoImplement<roleBindings, RoleBindingInterface>(Pointer = true)]
[assembly: GoImplement<roles, RoleInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/rbac/v1alpha1/clusterrole.go", "clusterrole.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/rbac/v1alpha1/clusterrolebinding.go", "clusterrolebinding.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/rbac/v1alpha1/rbac_client.go", "rbac_client.cs", "ACpUgqaCpoKmgqyigoKCgpSqooKCgoKUqoKCgpSogqaCgoKClIK8ooKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/rbac/v1alpha1/role.go", "role.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/rbac/v1alpha1/rolebinding.go", "rolebinding.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.rbac;

using static global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/kubernetes/typed/rbac/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct clusterRoleBindings {}
    internal partial struct clusterRoles {}
    internal partial struct roleBindings {}
    internal partial struct roles {}
    [GoLocalName("ClusterRoleBindingExpansion", Stored = typeof(object))] public partial interface ClusterRoleBindingExpansionᴅ {}
    public partial interface ClusterRoleBindingInterface {}
    public partial interface ClusterRoleBindingsGetter {}
    [GoLocalName("ClusterRoleExpansion", Stored = typeof(object))] public partial interface ClusterRoleExpansionᴅ {}
    public partial interface ClusterRoleInterface {}
    public partial interface ClusterRolesGetter {}
    public partial interface RbacV1alpha1Interface {}
    [GoLocalName("RoleBindingExpansion", Stored = typeof(object))] public partial interface RoleBindingExpansionᴅ {}
    public partial interface RoleBindingInterface {}
    public partial interface RoleBindingsGetter {}
    [GoLocalName("RoleExpansion", Stored = typeof(object))] public partial interface RoleExpansionᴅ {}
    public partial interface RoleInterface {}
    public partial interface RolesGetter {}
    public partial struct RbacV1alpha1Client {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.RbacV1alpha1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRbacV1alpha1Client;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛRbacV1alpha1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ClusterRoleInterface ClusterRoles(this ж<RbacV1alpha1Client> Ꮡc) => v1alpha1_package.ClusterRoles⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ClusterRoleBindingInterface ClusterRoleBindings(this ж<RbacV1alpha1Client> Ꮡc) => v1alpha1_package.ClusterRoleBindings⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static RoleInterface Roles(this ж<RbacV1alpha1Client> Ꮡc, @string @namespace) => v1alpha1_package.Roles⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static RoleBindingInterface RoleBindings(this ж<RbacV1alpha1Client> Ꮡc, @string @namespace) => v1alpha1_package.RoleBindings⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<RbacV1alpha1Client> Ꮡc) => v1alpha1_package.RESTClient⁔(Ꮡc);
}
// </MethodForwarders>
