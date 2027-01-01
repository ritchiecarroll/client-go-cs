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
using policy = go.k8s.io.api.policy.v1beta1_package;
using v1 = go.k8s.io.api.core.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.listers.policy.v1beta1_package;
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
[assembly: GoTypeAlias("EvictionListerExpansion", "object")]
[assembly: GoTypeAlias("EvictionNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("PodDisruptionBudgetNamespaceListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<evictionLister, EvictionLister>(Pointer = true)]
[assembly: GoImplement<evictionLister, EvictionNamespaceLister>]
[assembly: GoImplement<evictionNamespaceLister, EvictionNamespaceLister>]
[assembly: GoImplement<podDisruptionBudgetLister, PodDisruptionBudgetLister>(Pointer = true)]
[assembly: GoImplement<podDisruptionBudgetLister, PodDisruptionBudgetNamespaceLister>]
[assembly: GoImplement<podDisruptionBudgetNamespaceLister, PodDisruptionBudgetNamespaceLister>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/policy/v1beta1/eviction.go", "eviction.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/policy/v1beta1/poddisruptionbudget.go", "poddisruptionbudget.cs", "ACZagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/policy/v1beta1/poddisruptionbudget_expansion.go", "poddisruptionbudget_expansion.cs", "ACNOopSCgqaCgoKChKiClKaCpg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.policy;

using static global::go.k8s.io.client_go.listers.policy.v1beta1_package;
using policy = global::go.k8s.io.api.policy.v1beta1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/listers/policy/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct evictionLister {}
    internal partial struct evictionNamespaceLister {}
    internal partial struct podDisruptionBudgetLister {}
    internal partial struct podDisruptionBudgetNamespaceLister {}
    public partial interface EvictionLister {}
    [GoLocalName("EvictionListerExpansion", Stored = typeof(object))] public partial interface EvictionListerExpansionᴅ {}
    public partial interface EvictionNamespaceLister {}
    [GoLocalName("EvictionNamespaceListerExpansion", Stored = typeof(object))] public partial interface EvictionNamespaceListerExpansionᴅ {}
    public partial interface PodDisruptionBudgetLister {}
    public partial interface PodDisruptionBudgetListerExpansion {}
    public partial interface PodDisruptionBudgetNamespaceLister {}
    [GoLocalName("PodDisruptionBudgetNamespaceListerExpansion", Stored = typeof(object))] public partial interface PodDisruptionBudgetNamespaceListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1beta1_package));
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
[GoMethodHost(typeof(v1beta1_package.evictionLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛevictionLister;
[GoMethodHost(typeof(v1beta1_package.podDisruptionBudgetLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛpodDisruptionBudgetLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛevictionLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EvictionNamespaceLister Evictions(this ref evictionLister s, @string @namespace) => v1beta1_package.Evictions⁔(ref s, @namespace);
}
partial class v1beta1ᴛpodDisruptionBudgetLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodDisruptionBudgetNamespaceLister PodDisruptionBudgets(this ref podDisruptionBudgetLister s, @string @namespace) => v1beta1_package.PodDisruptionBudgets⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<policy.PodDisruptionBudget>>, error) GetPodPodDisruptionBudgets(this ref podDisruptionBudgetLister s, ж<v1.Pod> Ꮡpod) => v1beta1_package.GetPodPodDisruptionBudgets⁔(ref s, Ꮡpod);
}
// </MethodForwarders>
