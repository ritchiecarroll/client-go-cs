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
using rbacv1alpha1 = go.k8s.io.client_go.listers.rbac.v1alpha1_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.rbac.v1alpha1_package;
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
[assembly: GoTypeAlias("ClusterRoleBindingDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>")]
[assembly: GoTypeAlias("ClusterRoleBindingFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>")]
[assembly: GoTypeAlias("ClusterRoleBindingHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>")]
[assembly: GoTypeAlias("ClusterRoleBindingIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>")]
[assembly: GoTypeAlias("ClusterRoleBindingIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>")]
[assembly: GoTypeAlias("ClusterRoleDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>")]
[assembly: GoTypeAlias("ClusterRoleFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>")]
[assembly: GoTypeAlias("ClusterRoleHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>")]
[assembly: GoTypeAlias("ClusterRoleIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>")]
[assembly: GoTypeAlias("ClusterRoleIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>")]
[assembly: GoTypeAlias("DeletedClusterRole", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>")]
[assembly: GoTypeAlias("DeletedClusterRoleBinding", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>")]
[assembly: GoTypeAlias("DeletedRole", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>")]
[assembly: GoTypeAlias("DeletedRoleBinding", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>")]
[assembly: GoTypeAlias("RoleBindingDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>")]
[assembly: GoTypeAlias("RoleBindingFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>")]
[assembly: GoTypeAlias("RoleBindingHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>")]
[assembly: GoTypeAlias("RoleBindingIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>")]
[assembly: GoTypeAlias("RoleBindingIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>")]
[assembly: GoTypeAlias("RoleDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>")]
[assembly: GoTypeAlias("RoleFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>")]
[assembly: GoTypeAlias("RoleHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>")]
[assembly: GoTypeAlias("RoleIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>")]
[assembly: GoTypeAlias("RoleIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<clusterRoleBindingInformer, TypedClusterRoleBindingInformer>(Pointer = true)]
[assembly: GoImplement<clusterRoleBindingTypedInformerAdapter, ClusterRoleBindingInformer>(Promoted = true)]
[assembly: GoImplement<clusterRoleBindingTypedInformerAdapter, ClusterRoleBindingInformer>]
[assembly: GoImplement<clusterRoleBindingTypedInformerAdapter, TypedClusterRoleBindingInformer>(Pointer = true)]
[assembly: GoImplement<clusterRoleInformer, TypedClusterRoleInformer>(Pointer = true)]
[assembly: GoImplement<clusterRoleTypedInformerAdapter, ClusterRoleInformer>(Promoted = true)]
[assembly: GoImplement<clusterRoleTypedInformerAdapter, ClusterRoleInformer>]
[assembly: GoImplement<clusterRoleTypedInformerAdapter, TypedClusterRoleInformer>(Pointer = true)]
[assembly: GoImplement<roleBindingInformer, TypedRoleBindingInformer>(Pointer = true)]
[assembly: GoImplement<roleBindingTypedInformerAdapter, RoleBindingInformer>(Promoted = true)]
[assembly: GoImplement<roleBindingTypedInformerAdapter, RoleBindingInformer>]
[assembly: GoImplement<roleBindingTypedInformerAdapter, TypedRoleBindingInformer>(Pointer = true)]
[assembly: GoImplement<roleInformer, TypedRoleInformer>(Pointer = true)]
[assembly: GoImplement<roleTypedInformerAdapter, RoleInformer>(Promoted = true)]
[assembly: GoImplement<roleTypedInformerAdapter, RoleInformer>]
[assembly: GoImplement<roleTypedInformerAdapter, TypedRoleInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/rbac/v1alpha1/clusterrole.go", "clusterrole.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/rbac/v1alpha1/clusterrolebinding.go", "clusterrolebinding.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/rbac/v1alpha1/interface.go", "interface.cs", "ACNYgqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/rbac/v1alpha1/role.go", "role.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/rbac/v1alpha1/rolebinding.go", "rolebinding.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.rbac;

using static global::go.k8s.io.client_go.informers.rbac.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.listers.rbac.v1alpha1_package;
using time = global::go.time_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/informers/rbac/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct clusterRoleBindingInformer {}
    internal partial struct clusterRoleBindingTypedInformerAdapter {}
    internal partial struct clusterRoleInformer {}
    internal partial struct clusterRoleTypedInformerAdapter {}
    internal partial struct roleBindingInformer {}
    internal partial struct roleBindingTypedInformerAdapter {}
    internal partial struct roleInformer {}
    internal partial struct roleTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("ClusterRoleBindingIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>))] public partial interface ClusterRoleBindingIndexInformerᴅ {}
    public partial interface ClusterRoleBindingInformer {}
    [GoLocalName("ClusterRoleIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>))] public partial interface ClusterRoleIndexInformerᴅ {}
    public partial interface ClusterRoleInformer {}
    public partial interface Interface {}
    [GoLocalName("RoleBindingIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>))] public partial interface RoleBindingIndexInformerᴅ {}
    public partial interface RoleBindingInformer {}
    [GoLocalName("RoleIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.Role>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.rbac.v1alpha1_package.Role>>>))] public partial interface RoleIndexInformerᴅ {}
    public partial interface RoleInformer {}
    public partial interface TypedClusterRoleBindingInformer {}
    public partial interface TypedClusterRoleInformer {}
    public partial interface TypedRoleBindingInformer {}
    public partial interface TypedRoleInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.rbac.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.clusterRoleBindingInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛclusterRoleBindingInformer;
[GoMethodHost(typeof(v1alpha1_package.clusterRoleBindingTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛclusterRoleBindingTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.clusterRoleInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛclusterRoleInformer;
[GoMethodHost(typeof(v1alpha1_package.clusterRoleTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛclusterRoleTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.roleBindingInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleBindingInformer;
[GoMethodHost(typeof(v1alpha1_package.roleBindingTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleBindingTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.roleInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleInformer;
[GoMethodHost(typeof(v1alpha1_package.roleTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛroleTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛclusterRoleBindingInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref clusterRoleBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<clusterRoleBindingInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ClusterRoleBindingIndexInformer TypedInformer(this ж<clusterRoleBindingInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static rbacv1alpha1.ClusterRoleBindingLister Lister(this ж<clusterRoleBindingInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛclusterRoleBindingTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ClusterRoleBindingIndexInformer TypedInformer(this ref clusterRoleBindingTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛclusterRoleInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref clusterRoleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<clusterRoleInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ClusterRoleIndexInformer TypedInformer(this ж<clusterRoleInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static rbacv1alpha1.ClusterRoleLister Lister(this ж<clusterRoleInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛclusterRoleTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ClusterRoleIndexInformer TypedInformer(this ref clusterRoleTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛroleBindingInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref roleBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<roleBindingInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static RoleBindingIndexInformer TypedInformer(this ж<roleBindingInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static rbacv1alpha1.RoleBindingLister Lister(this ж<roleBindingInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛroleBindingTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static RoleBindingIndexInformer TypedInformer(this ref roleBindingTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛroleInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref roleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<roleInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static RoleIndexInformer TypedInformer(this ж<roleInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static rbacv1alpha1.RoleLister Lister(this ж<roleInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛroleTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static RoleIndexInformer TypedInformer(this ref roleTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedClusterRoleInformer ClusterRoles(this ref version v) => v1alpha1_package.ClusterRoles⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedClusterRoleBindingInformer ClusterRoleBindings(this ref version v) => v1alpha1_package.ClusterRoleBindings⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedRoleInformer Roles(this ref version v) => v1alpha1_package.Roles⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedRoleBindingInformer RoleBindings(this ref version v) => v1alpha1_package.RoleBindings⁔(ref v);
}
// </MethodForwarders>
