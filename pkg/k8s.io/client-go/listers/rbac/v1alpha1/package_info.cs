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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.listers.rbac.v1alpha1_package;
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
[assembly: GoTypeAlias("ClusterRoleBindingListerExpansion", "object")]
[assembly: GoTypeAlias("ClusterRoleListerExpansion", "object")]
[assembly: GoTypeAlias("RoleBindingListerExpansion", "object")]
[assembly: GoTypeAlias("RoleBindingNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("RoleListerExpansion", "object")]
[assembly: GoTypeAlias("RoleNamespaceListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<clusterRoleBindingLister, ClusterRoleBindingLister>(Pointer = true)]
[assembly: GoImplement<clusterRoleBindingLister, ClusterRoleBindingLister>]
[assembly: GoImplement<clusterRoleLister, ClusterRoleLister>(Pointer = true)]
[assembly: GoImplement<clusterRoleLister, ClusterRoleLister>]
[assembly: GoImplement<roleBindingLister, RoleBindingLister>(Pointer = true)]
[assembly: GoImplement<roleBindingLister, RoleBindingNamespaceLister>]
[assembly: GoImplement<roleBindingNamespaceLister, RoleBindingNamespaceLister>]
[assembly: GoImplement<roleLister, RoleLister>(Pointer = true)]
[assembly: GoImplement<roleLister, RoleNamespaceLister>]
[assembly: GoImplement<roleNamespaceLister, RoleNamespaceLister>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/rbac/v1alpha1/clusterrole.go", "clusterrole.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/rbac/v1alpha1/clusterrolebinding.go", "clusterrolebinding.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/rbac/v1alpha1/role.go", "role.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/rbac/v1alpha1/rolebinding.go", "rolebinding.cs", "ACRagqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.rbac;

using static global::go.k8s.io.client_go.listers.rbac.v1alpha1_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/listers/rbac/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct clusterRoleBindingLister {}
    internal partial struct clusterRoleLister {}
    internal partial struct roleBindingLister {}
    internal partial struct roleBindingNamespaceLister {}
    internal partial struct roleLister {}
    internal partial struct roleNamespaceLister {}
    public partial interface ClusterRoleBindingLister {}
    [GoLocalName("ClusterRoleBindingListerExpansion", Stored = typeof(object))] public partial interface ClusterRoleBindingListerExpansionᴅ {}
    public partial interface ClusterRoleLister {}
    [GoLocalName("ClusterRoleListerExpansion", Stored = typeof(object))] public partial interface ClusterRoleListerExpansionᴅ {}
    public partial interface RoleBindingLister {}
    [GoLocalName("RoleBindingListerExpansion", Stored = typeof(object))] public partial interface RoleBindingListerExpansionᴅ {}
    public partial interface RoleBindingNamespaceLister {}
    [GoLocalName("RoleBindingNamespaceListerExpansion", Stored = typeof(object))] public partial interface RoleBindingNamespaceListerExpansionᴅ {}
    public partial interface RoleLister {}
    [GoLocalName("RoleListerExpansion", Stored = typeof(object))] public partial interface RoleListerExpansionᴅ {}
    public partial interface RoleNamespaceLister {}
    [GoLocalName("RoleNamespaceListerExpansion", Stored = typeof(object))] public partial interface RoleNamespaceListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.roleBindingLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleBindingLister;
[GoMethodHost(typeof(v1alpha1_package.roleLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛroleBindingLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static RoleBindingNamespaceLister RoleBindings(this ref roleBindingLister s, @string @namespace) => v1alpha1_package.RoleBindings⁔(ref s, @namespace);
}
partial class v1alpha1ᴛroleLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static RoleNamespaceLister Roles(this ref roleLister s, @string @namespace) => v1alpha1_package.Roles⁔(ref s, @namespace);
}
// </MethodForwarders>
