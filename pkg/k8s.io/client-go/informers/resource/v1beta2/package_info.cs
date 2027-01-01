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
using resourcev1beta2 = go.k8s.io.client_go.listers.resource.v1beta2_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.resource.v1beta2_package;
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
[assembly: GoTypeAlias("DeletedDeviceClass", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>")]
[assembly: GoTypeAlias("DeletedDeviceTaintRule", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeletedResourceClaim", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>")]
[assembly: GoTypeAlias("DeletedResourceClaimTemplate", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>")]
[assembly: GoTypeAlias("DeletedResourceSlice", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>")]
[assembly: GoTypeAlias("DeviceClassDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>")]
[assembly: GoTypeAlias("DeviceClassFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>")]
[assembly: GoTypeAlias("DeviceClassHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>")]
[assembly: GoTypeAlias("DeviceClassIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>")]
[assembly: GoTypeAlias("DeviceClassIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>")]
[assembly: GoTypeAlias("DeviceTaintRuleDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>")]
[assembly: GoTypeAlias("ResourceClaimDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>")]
[assembly: GoTypeAlias("ResourceClaimFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>")]
[assembly: GoTypeAlias("ResourceClaimHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>")]
[assembly: GoTypeAlias("ResourceClaimIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>")]
[assembly: GoTypeAlias("ResourceClaimIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>")]
[assembly: GoTypeAlias("ResourceClaimTemplateDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>")]
[assembly: GoTypeAlias("ResourceClaimTemplateFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>")]
[assembly: GoTypeAlias("ResourceClaimTemplateHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>")]
[assembly: GoTypeAlias("ResourceClaimTemplateIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>")]
[assembly: GoTypeAlias("ResourceClaimTemplateIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>")]
[assembly: GoTypeAlias("ResourceSliceDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>")]
[assembly: GoTypeAlias("ResourceSliceFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>")]
[assembly: GoTypeAlias("ResourceSliceHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>")]
[assembly: GoTypeAlias("ResourceSliceIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>")]
[assembly: GoTypeAlias("ResourceSliceIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<deviceClassInformer, TypedDeviceClassInformer>(Pointer = true)]
[assembly: GoImplement<deviceClassTypedInformerAdapter, DeviceClassInformer>(Promoted = true)]
[assembly: GoImplement<deviceClassTypedInformerAdapter, DeviceClassInformer>]
[assembly: GoImplement<deviceClassTypedInformerAdapter, TypedDeviceClassInformer>(Pointer = true)]
[assembly: GoImplement<deviceTaintRuleInformer, TypedDeviceTaintRuleInformer>(Pointer = true)]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, DeviceTaintRuleInformer>(Promoted = true)]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, DeviceTaintRuleInformer>]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, TypedDeviceTaintRuleInformer>(Pointer = true)]
[assembly: GoImplement<resourceClaimInformer, TypedResourceClaimInformer>(Pointer = true)]
[assembly: GoImplement<resourceClaimTemplateInformer, TypedResourceClaimTemplateInformer>(Pointer = true)]
[assembly: GoImplement<resourceClaimTemplateTypedInformerAdapter, ResourceClaimTemplateInformer>(Promoted = true)]
[assembly: GoImplement<resourceClaimTemplateTypedInformerAdapter, ResourceClaimTemplateInformer>]
[assembly: GoImplement<resourceClaimTemplateTypedInformerAdapter, TypedResourceClaimTemplateInformer>(Pointer = true)]
[assembly: GoImplement<resourceClaimTypedInformerAdapter, ResourceClaimInformer>(Promoted = true)]
[assembly: GoImplement<resourceClaimTypedInformerAdapter, ResourceClaimInformer>]
[assembly: GoImplement<resourceClaimTypedInformerAdapter, TypedResourceClaimInformer>(Pointer = true)]
[assembly: GoImplement<resourceSliceInformer, TypedResourceSliceInformer>(Pointer = true)]
[assembly: GoImplement<resourceSliceTypedInformerAdapter, ResourceSliceInformer>(Promoted = true)]
[assembly: GoImplement<resourceSliceTypedInformerAdapter, ResourceSliceInformer>]
[assembly: GoImplement<resourceSliceTypedInformerAdapter, TypedResourceSliceInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/deviceclass.go", "deviceclass.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/devicetaintrule.go", "devicetaintrule.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/interface.go", "interface.cs", "ACRcgqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/resourceclaim.go", "resourceclaim.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/resourceclaimtemplate.go", "resourceclaimtemplate.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1beta2/resourceslice.go", "resourceslice.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.resource;

using static global::go.k8s.io.client_go.informers.resource.v1beta2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1beta2 = global::go.k8s.io.client_go.listers.resource.v1beta2_package;
using time = global::go.time_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/informers/resource/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct deviceClassInformer {}
    internal partial struct deviceClassTypedInformerAdapter {}
    internal partial struct deviceTaintRuleInformer {}
    internal partial struct deviceTaintRuleTypedInformerAdapter {}
    internal partial struct resourceClaimInformer {}
    internal partial struct resourceClaimTemplateInformer {}
    internal partial struct resourceClaimTemplateTypedInformerAdapter {}
    internal partial struct resourceClaimTypedInformerAdapter {}
    internal partial struct resourceSliceInformer {}
    internal partial struct resourceSliceTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("DeviceClassIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.DeviceClass>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>))] public partial interface DeviceClassIndexInformerᴅ {}
    public partial interface DeviceClassInformer {}
    [GoLocalName("DeviceTaintRuleIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.DeviceTaintRule>>>))] public partial interface DeviceTaintRuleIndexInformerᴅ {}
    public partial interface DeviceTaintRuleInformer {}
    public partial interface Interface {}
    [GoLocalName("ResourceClaimIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>))] public partial interface ResourceClaimIndexInformerᴅ {}
    public partial interface ResourceClaimInformer {}
    [GoLocalName("ResourceClaimTemplateIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>))] public partial interface ResourceClaimTemplateIndexInformerᴅ {}
    public partial interface ResourceClaimTemplateInformer {}
    [GoLocalName("ResourceSliceIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>))] public partial interface ResourceSliceIndexInformerᴅ {}
    public partial interface ResourceSliceInformer {}
    public partial interface TypedDeviceClassInformer {}
    public partial interface TypedDeviceTaintRuleInformer {}
    public partial interface TypedResourceClaimInformer {}
    public partial interface TypedResourceClaimTemplateInformer {}
    public partial interface TypedResourceSliceInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.resource.v1beta2_package));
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
[GoMethodHost(typeof(v1beta2_package.deviceClassInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdeviceClassInformer;
[GoMethodHost(typeof(v1beta2_package.deviceClassTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdeviceClassTypedInformerAdapter;
[GoMethodHost(typeof(v1beta2_package.deviceTaintRuleInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdeviceTaintRuleInformer;
[GoMethodHost(typeof(v1beta2_package.deviceTaintRuleTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛdeviceTaintRuleTypedInformerAdapter;
[GoMethodHost(typeof(v1beta2_package.resourceClaimInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimInformer;
[GoMethodHost(typeof(v1beta2_package.resourceClaimTemplateInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimTemplateInformer;
[GoMethodHost(typeof(v1beta2_package.resourceClaimTemplateTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimTemplateTypedInformerAdapter;
[GoMethodHost(typeof(v1beta2_package.resourceClaimTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceClaimTypedInformerAdapter;
[GoMethodHost(typeof(v1beta2_package.resourceSliceInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceSliceInformer;
[GoMethodHost(typeof(v1beta2_package.resourceSliceTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛresourceSliceTypedInformerAdapter;
[GoMethodHost(typeof(v1beta2_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛdeviceClassInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref deviceClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta2_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<deviceClassInformer> Ꮡf) => v1beta2_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DeviceClassIndexInformer TypedInformer(this ж<deviceClassInformer> Ꮡf) => v1beta2_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1beta2.DeviceClassLister Lister(this ж<deviceClassInformer> Ꮡf) => v1beta2_package.Lister⁔(Ꮡf);
}
partial class v1beta2ᴛdeviceClassTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DeviceClassIndexInformer TypedInformer(this ref deviceClassTypedInformerAdapter a) => v1beta2_package.TypedInformer⁔(ref a);
}
partial class v1beta2ᴛdeviceTaintRuleInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref deviceTaintRuleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta2_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<deviceTaintRuleInformer> Ꮡf) => v1beta2_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DeviceTaintRuleIndexInformer TypedInformer(this ж<deviceTaintRuleInformer> Ꮡf) => v1beta2_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1beta2.DeviceTaintRuleLister Lister(this ж<deviceTaintRuleInformer> Ꮡf) => v1beta2_package.Lister⁔(Ꮡf);
}
partial class v1beta2ᴛdeviceTaintRuleTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DeviceTaintRuleIndexInformer TypedInformer(this ref deviceTaintRuleTypedInformerAdapter a) => v1beta2_package.TypedInformer⁔(ref a);
}
partial class v1beta2ᴛresourceClaimInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref resourceClaimInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta2_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<resourceClaimInformer> Ꮡf) => v1beta2_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ResourceClaimIndexInformer TypedInformer(this ж<resourceClaimInformer> Ꮡf) => v1beta2_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1beta2.ResourceClaimLister Lister(this ж<resourceClaimInformer> Ꮡf) => v1beta2_package.Lister⁔(Ꮡf);
}
partial class v1beta2ᴛresourceClaimTemplateInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref resourceClaimTemplateInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta2_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<resourceClaimTemplateInformer> Ꮡf) => v1beta2_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ResourceClaimTemplateIndexInformer TypedInformer(this ж<resourceClaimTemplateInformer> Ꮡf) => v1beta2_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1beta2.ResourceClaimTemplateLister Lister(this ж<resourceClaimTemplateInformer> Ꮡf) => v1beta2_package.Lister⁔(Ꮡf);
}
partial class v1beta2ᴛresourceClaimTemplateTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceClaimTemplateIndexInformer TypedInformer(this ref resourceClaimTemplateTypedInformerAdapter a) => v1beta2_package.TypedInformer⁔(ref a);
}
partial class v1beta2ᴛresourceClaimTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceClaimIndexInformer TypedInformer(this ref resourceClaimTypedInformerAdapter a) => v1beta2_package.TypedInformer⁔(ref a);
}
partial class v1beta2ᴛresourceSliceInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref resourceSliceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta2_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<resourceSliceInformer> Ꮡf) => v1beta2_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ResourceSliceIndexInformer TypedInformer(this ж<resourceSliceInformer> Ꮡf) => v1beta2_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1beta2.ResourceSliceLister Lister(this ж<resourceSliceInformer> Ꮡf) => v1beta2_package.Lister⁔(Ꮡf);
}
partial class v1beta2ᴛresourceSliceTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceSliceIndexInformer TypedInformer(this ref resourceSliceTypedInformerAdapter a) => v1beta2_package.TypedInformer⁔(ref a);
}
partial class v1beta2ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedDeviceClassInformer DeviceClasses(this ref version v) => v1beta2_package.DeviceClasses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedDeviceTaintRuleInformer DeviceTaintRules(this ref version v) => v1beta2_package.DeviceTaintRules⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedResourceClaimInformer ResourceClaims(this ref version v) => v1beta2_package.ResourceClaims⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedResourceClaimTemplateInformer ResourceClaimTemplates(this ref version v) => v1beta2_package.ResourceClaimTemplates⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedResourceSliceInformer ResourceSlices(this ref version v) => v1beta2_package.ResourceSlices⁔(ref v);
}
// </MethodForwarders>
