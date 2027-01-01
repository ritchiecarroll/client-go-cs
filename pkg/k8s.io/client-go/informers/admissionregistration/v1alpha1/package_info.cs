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
using admissionregistrationv1alpha1 = go.k8s.io.client_go.listers.admissionregistration.v1alpha1_package;
using cache = go.k8s.io.client_go.tools.cache_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.admissionregistration.v1alpha1_package;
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
[assembly: GoTypeAlias("DeletedMutatingAdmissionPolicy", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("DeletedMutatingAdmissionPolicyBinding", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("DeletedValidatingAdmissionPolicy", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("DeletedValidatingAdmissionPolicyBinding", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<mutatingAdmissionPolicyBindingInformer, TypedMutatingAdmissionPolicyBindingInformer>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyBindingTypedInformerAdapter, MutatingAdmissionPolicyBindingInformer>(Promoted = true)]
[assembly: GoImplement<mutatingAdmissionPolicyBindingTypedInformerAdapter, MutatingAdmissionPolicyBindingInformer>]
[assembly: GoImplement<mutatingAdmissionPolicyBindingTypedInformerAdapter, TypedMutatingAdmissionPolicyBindingInformer>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyInformer, TypedMutatingAdmissionPolicyInformer>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyTypedInformerAdapter, MutatingAdmissionPolicyInformer>(Promoted = true)]
[assembly: GoImplement<mutatingAdmissionPolicyTypedInformerAdapter, MutatingAdmissionPolicyInformer>]
[assembly: GoImplement<mutatingAdmissionPolicyTypedInformerAdapter, TypedMutatingAdmissionPolicyInformer>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindingInformer, TypedValidatingAdmissionPolicyBindingInformer>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindingTypedInformerAdapter, TypedValidatingAdmissionPolicyBindingInformer>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindingTypedInformerAdapter, ValidatingAdmissionPolicyBindingInformer>(Promoted = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindingTypedInformerAdapter, ValidatingAdmissionPolicyBindingInformer>]
[assembly: GoImplement<validatingAdmissionPolicyInformer, TypedValidatingAdmissionPolicyInformer>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyTypedInformerAdapter, TypedValidatingAdmissionPolicyInformer>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyTypedInformerAdapter, ValidatingAdmissionPolicyInformer>(Promoted = true)]
[assembly: GoImplement<validatingAdmissionPolicyTypedInformerAdapter, ValidatingAdmissionPolicyInformer>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/admissionregistration/v1alpha1/interface.go", "interface.cs", "ACNYgqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/admissionregistration/v1alpha1/mutatingadmissionpolicy.go", "mutatingadmissionpolicy.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/admissionregistration/v1alpha1/mutatingadmissionpolicybinding.go", "mutatingadmissionpolicybinding.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/admissionregistration/v1alpha1/validatingadmissionpolicy.go", "validatingadmissionpolicy.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/admissionregistration/v1alpha1/validatingadmissionpolicybinding.go", "validatingadmissionpolicybinding.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.admissionregistration;

using static global::go.k8s.io.client_go.informers.admissionregistration.v1alpha1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.listers.admissionregistration.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using time = global::go.time_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/informers/admissionregistration/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct mutatingAdmissionPolicyBindingInformer {}
    internal partial struct mutatingAdmissionPolicyBindingTypedInformerAdapter {}
    internal partial struct mutatingAdmissionPolicyInformer {}
    internal partial struct mutatingAdmissionPolicyTypedInformerAdapter {}
    internal partial struct validatingAdmissionPolicyBindingInformer {}
    internal partial struct validatingAdmissionPolicyBindingTypedInformerAdapter {}
    internal partial struct validatingAdmissionPolicyInformer {}
    internal partial struct validatingAdmissionPolicyTypedInformerAdapter {}
    internal partial struct version {}
    public partial interface Interface {}
    [GoLocalName("MutatingAdmissionPolicyBindingIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>))] public partial interface MutatingAdmissionPolicyBindingIndexInformerᴅ {}
    public partial interface MutatingAdmissionPolicyBindingInformer {}
    [GoLocalName("MutatingAdmissionPolicyIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>))] public partial interface MutatingAdmissionPolicyIndexInformerᴅ {}
    public partial interface MutatingAdmissionPolicyInformer {}
    public partial interface TypedMutatingAdmissionPolicyBindingInformer {}
    public partial interface TypedMutatingAdmissionPolicyInformer {}
    public partial interface TypedValidatingAdmissionPolicyBindingInformer {}
    public partial interface TypedValidatingAdmissionPolicyInformer {}
    [GoLocalName("ValidatingAdmissionPolicyBindingIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>))] public partial interface ValidatingAdmissionPolicyBindingIndexInformerᴅ {}
    public partial interface ValidatingAdmissionPolicyBindingInformer {}
    [GoLocalName("ValidatingAdmissionPolicyIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>))] public partial interface ValidatingAdmissionPolicyIndexInformerᴅ {}
    public partial interface ValidatingAdmissionPolicyInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.admissionregistration.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.mutatingAdmissionPolicyBindingInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛmutatingAdmissionPolicyBindingInformer;
[GoMethodHost(typeof(v1alpha1_package.mutatingAdmissionPolicyBindingTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛmutatingAdmissionPolicyBindingTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.mutatingAdmissionPolicyInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛmutatingAdmissionPolicyInformer;
[GoMethodHost(typeof(v1alpha1_package.mutatingAdmissionPolicyTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛmutatingAdmissionPolicyTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.validatingAdmissionPolicyBindingInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvalidatingAdmissionPolicyBindingInformer;
[GoMethodHost(typeof(v1alpha1_package.validatingAdmissionPolicyBindingTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvalidatingAdmissionPolicyBindingTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.validatingAdmissionPolicyInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvalidatingAdmissionPolicyInformer;
[GoMethodHost(typeof(v1alpha1_package.validatingAdmissionPolicyTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvalidatingAdmissionPolicyTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛmutatingAdmissionPolicyBindingInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref mutatingAdmissionPolicyBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static MutatingAdmissionPolicyBindingIndexInformer TypedInformer(this ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingLister Lister(this ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛmutatingAdmissionPolicyBindingTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static MutatingAdmissionPolicyBindingIndexInformer TypedInformer(this ref mutatingAdmissionPolicyBindingTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛmutatingAdmissionPolicyInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref mutatingAdmissionPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<mutatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static MutatingAdmissionPolicyIndexInformer TypedInformer(this ж<mutatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static admissionregistrationv1alpha1.MutatingAdmissionPolicyLister Lister(this ж<mutatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛmutatingAdmissionPolicyTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static MutatingAdmissionPolicyIndexInformer TypedInformer(this ref mutatingAdmissionPolicyTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛvalidatingAdmissionPolicyBindingInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref validatingAdmissionPolicyBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<validatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ValidatingAdmissionPolicyBindingIndexInformer TypedInformer(this ж<validatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingLister Lister(this ж<validatingAdmissionPolicyBindingInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛvalidatingAdmissionPolicyBindingTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidatingAdmissionPolicyBindingIndexInformer TypedInformer(this ref validatingAdmissionPolicyBindingTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛvalidatingAdmissionPolicyInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref validatingAdmissionPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<validatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ValidatingAdmissionPolicyIndexInformer TypedInformer(this ж<validatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static admissionregistrationv1alpha1.ValidatingAdmissionPolicyLister Lister(this ж<validatingAdmissionPolicyInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛvalidatingAdmissionPolicyTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidatingAdmissionPolicyIndexInformer TypedInformer(this ref validatingAdmissionPolicyTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedMutatingAdmissionPolicyInformer MutatingAdmissionPolicies(this ref version v) => v1alpha1_package.MutatingAdmissionPolicies⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedMutatingAdmissionPolicyBindingInformer MutatingAdmissionPolicyBindings(this ref version v) => v1alpha1_package.MutatingAdmissionPolicyBindings⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedValidatingAdmissionPolicyInformer ValidatingAdmissionPolicies(this ref version v) => v1alpha1_package.ValidatingAdmissionPolicies⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedValidatingAdmissionPolicyBindingInformer ValidatingAdmissionPolicyBindings(this ref version v) => v1alpha1_package.ValidatingAdmissionPolicyBindings⁔(ref v);
}
// </MethodForwarders>
