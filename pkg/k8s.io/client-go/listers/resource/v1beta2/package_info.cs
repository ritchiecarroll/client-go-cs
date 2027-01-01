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
using static go.k8s.io.client_go.listers.resource.v1beta2_package;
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
[assembly: GoTypeAlias("DeviceClassListerExpansion", "object")]
[assembly: GoTypeAlias("DeviceTaintRuleListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceClaimListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceClaimNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceClaimTemplateListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceClaimTemplateNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceSliceListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<deviceClassLister, DeviceClassLister>(Pointer = true)]
[assembly: GoImplement<deviceClassLister, DeviceClassLister>]
[assembly: GoImplement<deviceTaintRuleLister, DeviceTaintRuleLister>(Pointer = true)]
[assembly: GoImplement<deviceTaintRuleLister, DeviceTaintRuleLister>]
[assembly: GoImplement<resourceClaimLister, ResourceClaimLister>(Pointer = true)]
[assembly: GoImplement<resourceClaimLister, ResourceClaimNamespaceLister>]
[assembly: GoImplement<resourceClaimNamespaceLister, ResourceClaimNamespaceLister>]
[assembly: GoImplement<resourceClaimTemplateLister, ResourceClaimTemplateLister>(Pointer = true)]
[assembly: GoImplement<resourceClaimTemplateLister, ResourceClaimTemplateNamespaceLister>]
[assembly: GoImplement<resourceClaimTemplateNamespaceLister, ResourceClaimTemplateNamespaceLister>]
[assembly: GoImplement<resourceSliceLister, ResourceSliceLister>(Pointer = true)]
[assembly: GoImplement<resourceSliceLister, ResourceSliceLister>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/resource/v1beta2/deviceclass.go", "deviceclass.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/resource/v1beta2/devicetaintrule.go", "devicetaintrule.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/resource/v1beta2/resourceclaim.go", "resourceclaim.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/resource/v1beta2/resourceclaimtemplate.go", "resourceclaimtemplate.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/resource/v1beta2/resourceslice.go", "resourceslice.cs", "ACRcgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.resource;

using static global::go.k8s.io.client_go.listers.resource.v1beta2_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/listers/resource/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct deviceClassLister {}
    internal partial struct deviceTaintRuleLister {}
    internal partial struct resourceClaimLister {}
    internal partial struct resourceClaimNamespaceLister {}
    internal partial struct resourceClaimTemplateLister {}
    internal partial struct resourceClaimTemplateNamespaceLister {}
    internal partial struct resourceSliceLister {}
    public partial interface DeviceClassLister {}
    [GoLocalName("DeviceClassListerExpansion", Stored = typeof(object))] public partial interface DeviceClassListerExpansionᴅ {}
    public partial interface DeviceTaintRuleLister {}
    [GoLocalName("DeviceTaintRuleListerExpansion", Stored = typeof(object))] public partial interface DeviceTaintRuleListerExpansionᴅ {}
    public partial interface ResourceClaimLister {}
    [GoLocalName("ResourceClaimListerExpansion", Stored = typeof(object))] public partial interface ResourceClaimListerExpansionᴅ {}
    public partial interface ResourceClaimNamespaceLister {}
    [GoLocalName("ResourceClaimNamespaceListerExpansion", Stored = typeof(object))] public partial interface ResourceClaimNamespaceListerExpansionᴅ {}
    public partial interface ResourceClaimTemplateLister {}
    [GoLocalName("ResourceClaimTemplateListerExpansion", Stored = typeof(object))] public partial interface ResourceClaimTemplateListerExpansionᴅ {}
    public partial interface ResourceClaimTemplateNamespaceLister {}
    [GoLocalName("ResourceClaimTemplateNamespaceListerExpansion", Stored = typeof(object))] public partial interface ResourceClaimTemplateNamespaceListerExpansionᴅ {}
    public partial interface ResourceSliceLister {}
    [GoLocalName("ResourceSliceListerExpansion", Stored = typeof(object))] public partial interface ResourceSliceListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1beta2_package));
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
[GoMethodHost(typeof(v1beta2_package.resourceClaimLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimLister;
[GoMethodHost(typeof(v1beta2_package.resourceClaimTemplateLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimTemplateLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛresourceClaimLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceClaimNamespaceLister ResourceClaims(this ref resourceClaimLister s, @string @namespace) => v1beta2_package.ResourceClaims⁔(ref s, @namespace);
}
partial class v1beta2ᴛresourceClaimTemplateLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceClaimTemplateNamespaceLister ResourceClaimTemplates(this ref resourceClaimTemplateLister s, @string @namespace) => v1beta2_package.ResourceClaimTemplates⁔(ref s, @namespace);
}
// </MethodForwarders>
