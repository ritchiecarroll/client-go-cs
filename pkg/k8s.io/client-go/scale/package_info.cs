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
using autoscaling = go.k8s.io.api.autoscaling.v1_package;
using context = go.context_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.scale_package;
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
[assembly: GoImplement<cachedScaleKindResolver, ScaleKindResolver>(Pointer = true)]
[assembly: GoImplement<discoveryScaleResolver, ScaleKindResolver>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.api.meta_package.RESTMapper, PreferredResourceMapper>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion, go.k8s.io.apimachinery.pkg.runtime_package.GroupVersioner>]
[assembly: GoImplement<namespacedScaleClient, ScaleInterface>(Pointer = true)]
[assembly: GoImplement<scaleClient, ScalesGetter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ScaleConverter))]
[assembly: GoFieldAccess(typeof(cachedScaleKindResolver))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]
[assembly: GoFieldAccess(typeof(scaleClient))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/scale/client.go", "client.cs", "ACNCgoKClJSCAAkmpJSCgqaCgqaqggAIFIiCgqaqgpKCppQABxaCgoKUkoKCqIKCpqaC3KyCgqYAABCCpqaygoIAAhCCgqiSgpSSgoKmAAASiKamooIAABKCpg==", "", "", "143=AbsPath/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,SpecificallyVersionedParams/1/1/6,Do/1/1/7;177=AbsPath/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,SpecificallyVersionedParams/1/1/6,Body/1/1/7,Do/1/1/8;189=apiPathFor/1/1/1,AbsPath/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,SpecificallyVersionedParams/1/1/6,Body/1/1/7,Do/1/1/8")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/scale/util.go", "util.cs", "AC5cAAkioqKCpoKChKaCgtymAAgYooKCgoKugoKmgoKUqoK4AAsegoKCgoKCgoKUAAscgqaCpoIAChiCgoKm", "", "", "142=NewCodecFactory/1/1/2,NewMultiGroupVersioner/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.scale_package;
using autoscaling = global::go.k8s.io.api.autoscaling.v1_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;

[GoPackage("scale", ImportPath = "k8s.io/client-go/scale")]
public static partial class scale_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct cachedScaleKindResolver {}
    internal partial struct discoveryScaleResolver {}
    internal partial struct namespacedScaleClient {}
    internal partial struct scaleClient {}
    public partial interface PreferredResourceMapper {}
    public partial interface ScaleInterface {}
    public partial interface ScaleKindResolver {}
    public partial interface ScalesGetter {}
    public partial struct ScaleConverter {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamic() => builtin.initPackage(typeof(global::go.k8s.io.client_go.dynamic_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsint() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.appsint_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.appsv1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.appsv1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸautoscalingv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.autoscalingv1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸextensionsint() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.extensionsint_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸextensionsv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.scale.scheme.extensionsv1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(scale_package.ScaleConverter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scaleᴛScaleConverter;
[GoMethodHost(typeof(scale_package.cachedScaleKindResolver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scaleᴛcachedScaleKindResolver;
[GoMethodHost(typeof(scale_package.discoveryScaleResolver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scaleᴛdiscoveryScaleResolver;
[GoMethodHost(typeof(scale_package.namespacedScaleClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scaleᴛnamespacedScaleClient;
[GoMethodHost(typeof(scale_package.scaleClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class scaleᴛscaleClient;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class scaleᴛScaleConverter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<runtime.Scheme> Scheme(this ref ScaleConverter c) => scale_package.Scheme⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static serializer.CodecFactory Codecs(this ref ScaleConverter c) => scale_package.Codecs⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<schema.GroupVersion> ScaleVersions(this ref ScaleConverter c) => scale_package.ScaleVersions⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) ConvertToVersion(this ref ScaleConverter c, runtime.Object @in, schema.GroupVersion outVersion) => scale_package.ConvertToVersion⁔(ref c, @in, outVersion);
}
partial class scaleᴛcachedScaleKindResolver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (schema.GroupVersionKind, error) ScaleForResource(this ж<cachedScaleKindResolver> Ꮡr, schema.GroupVersionResource resource) => scale_package.ScaleForResource⁔(Ꮡr, resource);
}
partial class scaleᴛdiscoveryScaleResolver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (schema.GroupVersionKind scaleVersion, error err) ScaleForResource(this ref discoveryScaleResolver r, schema.GroupVersionResource inputRes) => scale_package.ScaleForResource⁔(ref r, inputRes);
}
partial class scaleᴛnamespacedScaleClient {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<autoscaling.Scale>, error) Get(this ref namespacedScaleClient c, context.Context ctx, schema.GroupResource resource, @string name, metav1.GetOptions optsʗp) => scale_package.Get⁔(ref c, ctx, resource, name, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<autoscaling.Scale>, error) Update(this ref namespacedScaleClient c, context.Context ctx, schema.GroupResource resource, ж<autoscaling.Scale> Ꮡscale, metav1.UpdateOptions optsʗp) => scale_package.Update⁔(ref c, ctx, resource, Ꮡscale, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<autoscaling.Scale>, error) Patch(this ref namespacedScaleClient c, context.Context ctx, schema.GroupVersionResource gvr, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp) => scale_package.Patch⁔(ref c, ctx, gvr, name, pt, data, optsʗp);
}
partial class scaleᴛscaleClient {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string apiPathFor(this ref scaleClient c, schema.GroupVersion groupVer) => scale_package.apiPathFor⁔(ref c, groupVer);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, schema.GroupVersionResource, error) pathAndVersionFor(this ref scaleClient c, schema.GroupResource resource) => scale_package.pathAndVersionFor⁔(ref c, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ScaleInterface Scales(this ж<scaleClient> Ꮡc, @string @namespace) => scale_package.Scales⁔(Ꮡc, @namespace);
}
// </MethodForwarders>
