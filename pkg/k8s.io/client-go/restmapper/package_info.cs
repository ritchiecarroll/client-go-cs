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
using context = go.context_package;
using meta = go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.restmapper_package;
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
[assembly: GoImplement<DeferredDiscoveryRESTMapper, fmt_package.Stringer>(Pointer = true)]
[assembly: GoImplement<DeferredDiscoveryRESTMapper, go.k8s.io.apimachinery.pkg.api.meta_package.ResettableRESTMapper>(Pointer = true)]
[assembly: GoImplement<DeferredDiscoveryRESTMapper, go.k8s.io.apimachinery.pkg.api.meta_package.ResettableRESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<SimpleCategoryExpander, CategoryExpander>(Pointer = true)]
[assembly: GoImplement<SimpleCategoryExpander, CategoryExpander>]
[assembly: GoImplement<SimpleCategoryExpander, CategoryExpanderWithContext>(Pointer = true)]
[assembly: GoImplement<SimpleCategoryExpander, CategoryExpanderWithContext>]
[assembly: GoImplement<UnionCategoryExpander, CategoryExpander>(Pointer = true)]
[assembly: GoImplement<UnionCategoryExpander, CategoryExpander>]
[assembly: GoImplement<UnionCategoryExpanderWithContext, CategoryExpanderWithContext>(Pointer = true)]
[assembly: GoImplement<UnionCategoryExpanderWithContext, CategoryExpanderWithContext>]
[assembly: GoImplement<categoryExpanderWrapper, CategoryExpanderWithContext>(Pointer = true)]
[assembly: GoImplement<discoveryCategoryExpander, CategoryExpander>]
[assembly: GoImplement<discoveryCategoryExpander, CategoryExpanderWithContext>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.api.meta_package.MultiRESTMapper, go.k8s.io.apimachinery.pkg.api.meta_package.RESTMapper>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.api.meta_package.MultiRESTMapperWithContext, go.k8s.io.apimachinery.pkg.api.meta_package.RESTMapperWithContext>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.api.meta_package.restScope, go.k8s.io.apimachinery.pkg.api.meta_package.RESTScope>(Pointer = true)]
[assembly: GoImplement<shortcutExpander, go.k8s.io.apimachinery.pkg.api.meta_package.ResettableRESTMapper>]
[assembly: GoImplement<shortcutExpander, go.k8s.io.apimachinery.pkg.api.meta_package.ResettableRESTMapperWithContext>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(APIGroupResources))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroup))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/restmapper/category_expansion.go", "category_expansion.cs", "ACVYgoKUgpQACBKCAAYUgpiCgqiCAAYggqyCpoKClAACEIKohIKCpoKCgoKWgoKCuNyCAAQWloKSgoIABxSWgqaCgpaAgICClIKCgoKCpoKmgpCU", "170-176:1;195-211:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/restmapper/discovery.go", "discovery.cs", "ACtggoKCgpQABhKCgoKClO6ClISClIKWgoKC3AAHEIKCgqiC3O6ClIKCgqiCpoKEgqaChJaCuILK7gACEoKqgoKCloKCpoKCuIKCgpSUlAAIHIKCAAEUggAEEILKooKUgqaCgqaCqoKqopSClIKCAAEQgqrCgoKUgoKClAACEoKqwoKClIKCgpQAAhKCqsKCgpSCgoKUAAISgqrCgoKUgoKClAACEqKq0oKClIKCgpQAAhSirNKCgpSCgoKUAAISgqrCgoKUgoKClKaCgoKU", "", "", "204=ToCachedDiscoveryInterfaceWithContext/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/restmapper/shortcut.go", "shortcut.cs", "ACtSgp6CqIKmgqiCqAAAEIKClAACEIKoggACEIKoggACEIKoggACEIKoggACEKKoogACEKKoou6ChoKClIKCgrKUgoK4yq6EhIKCgpSClIKClILKgoKCgoKUgoKIlIKClJSUgoKmgqiClIKClIKCgsqsgqaC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.restmapper_package;
using context = global::go.context_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("restmapper", ImportPath = "k8s.io/client-go/restmapper")]
public static partial class restmapper_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct categoryExpanderWrapper {}
    internal partial struct discoveryCategoryExpander {}
    internal partial struct resourceShortcuts {}
    internal partial struct shortcutExpander {}
    public partial interface CategoryExpander {}
    public partial interface CategoryExpanderWithContext {}
    public partial struct APIGroupResources {}
    public partial struct DeferredDiscoveryRESTMapper {}
    public partial struct SimpleCategoryExpander {}
    public partial struct UnionCategoryExpander {}
    public partial struct UnionCategoryExpanderWithContext {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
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
[GoMethodHost(typeof(restmapper_package.DeferredDiscoveryRESTMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛDeferredDiscoveryRESTMapper;
[GoMethodHost(typeof(restmapper_package.SimpleCategoryExpander)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛSimpleCategoryExpander;
[GoMethodHost(typeof(restmapper_package.UnionCategoryExpander)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛUnionCategoryExpander;
[GoMethodHost(typeof(restmapper_package.UnionCategoryExpanderWithContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛUnionCategoryExpanderWithContext;
[GoMethodHost(typeof(restmapper_package.categoryExpanderWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛcategoryExpanderWrapper;
[GoMethodHost(typeof(restmapper_package.discoveryCategoryExpander)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛdiscoveryCategoryExpander;
[GoMethodHost(typeof(restmapper_package.shortcutExpander)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restmapperᴛshortcutExpander;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class restmapperᴛDeferredDiscoveryRESTMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (meta.RESTMapperWithContext, error) getDelegate(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx) => restmapper_package.getDelegate⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<DeferredDiscoveryRESTMapper> Ꮡd) => restmapper_package.Reset⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx) => restmapper_package.ResetWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (schema.GroupVersionKind gvk, error err) KindFor(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource resource) => restmapper_package.KindFor⁔(Ꮡd, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (schema.GroupVersionKind gvk, error err) KindForWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.KindForWithContext⁔(Ꮡd, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionKind> gvks, error err) KindsFor(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource resource) => restmapper_package.KindsFor⁔(Ꮡd, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionKind> gvks, error err) KindsForWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.KindsForWithContext⁔(Ꮡd, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (schema.GroupVersionResource gvr, error err) ResourceFor(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource input) => restmapper_package.ResourceFor⁔(Ꮡd, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (schema.GroupVersionResource gvr, error err) ResourceForWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource input) => restmapper_package.ResourceForWithContext⁔(Ꮡd, ctx, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionResource> gvrs, error err) ResourcesFor(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource input) => restmapper_package.ResourcesFor⁔(Ꮡd, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionResource> gvrs, error err) ResourcesForWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource input) => restmapper_package.ResourcesForWithContext⁔(Ꮡd, ctx, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<meta.RESTMapping> m, error err) RESTMapping(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMapping⁔(Ꮡd, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<meta.RESTMapping> m, error err) RESTMappingWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappingWithContext⁔(Ꮡd, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<ж<meta.RESTMapping>> ms, error err) RESTMappings(this ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappings⁔(Ꮡd, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<ж<meta.RESTMapping>> ms, error err) RESTMappingsWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappingsWithContext⁔(Ꮡd, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string singular, error err) ResourceSingularizer(this ж<DeferredDiscoveryRESTMapper> Ꮡd, @string resource) => restmapper_package.ResourceSingularizer⁔(Ꮡd, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string singular, error err) ResourceSingularizerWithContext(this ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, @string resource) => restmapper_package.ResourceSingularizerWithContext⁔(Ꮡd, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeferredDiscoveryRESTMapper> Ꮡd) => restmapper_package.String⁔(Ꮡd);
}
partial class restmapperᴛSimpleCategoryExpander {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupResource>, bool) Expand(this SimpleCategoryExpander e, @string category) => restmapper_package.Expand⁔(e, category);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupResource>, bool) ExpandWithContext(this SimpleCategoryExpander e, context.Context ctx, @string category) => restmapper_package.ExpandWithContext⁔(e, ctx, category);
}
partial class restmapperᴛUnionCategoryExpander {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupResource>, bool) Expand(this UnionCategoryExpander u, @string category) => restmapper_package.Expand⁔(u, category);
}
partial class restmapperᴛUnionCategoryExpanderWithContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupResource>, bool) ExpandWithContext(this UnionCategoryExpanderWithContext u, context.Context ctx, @string category) => restmapper_package.ExpandWithContext⁔(u, ctx, category);
}
partial class restmapperᴛcategoryExpanderWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupResource>, bool) ExpandWithContext(this ref categoryExpanderWrapper c, context.Context ctx, @string category) => restmapper_package.ExpandWithContext⁔(ref c, ctx, category);
}
partial class restmapperᴛdiscoveryCategoryExpander {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<schema.GroupResource>, bool) Expand(this discoveryCategoryExpander e, @string category) => restmapper_package.Expand⁔(e, category);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<schema.GroupResource>, bool) ExpandWithContext(this discoveryCategoryExpander e, context.Context ctx, @string category) => restmapper_package.ExpandWithContext⁔(e, ctx, category);
}
partial class restmapperᴛshortcutExpander {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionKind, error) KindFor(this shortcutExpander e, schema.GroupVersionResource resource) => restmapper_package.KindFor⁔(e, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionKind, error) KindForWithContext(this shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.KindForWithContext⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, error) KindsFor(this shortcutExpander e, schema.GroupVersionResource resource) => restmapper_package.KindsFor⁔(e, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, error) KindsForWithContext(this shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.KindsForWithContext⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionResource>, error) ResourcesFor(this shortcutExpander e, schema.GroupVersionResource resource) => restmapper_package.ResourcesFor⁔(e, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(this shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.ResourcesForWithContext⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionResource, error) ResourceFor(this shortcutExpander e, schema.GroupVersionResource resource) => restmapper_package.ResourceFor⁔(e, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionResource, error) ResourceForWithContext(this shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.ResourceForWithContext⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) ResourceSingularizer(this shortcutExpander e, @string resource) => restmapper_package.ResourceSingularizer⁔(e, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) ResourceSingularizerWithContext(this shortcutExpander e, context.Context ctx, @string resource) => restmapper_package.ResourceSingularizerWithContext⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<meta.RESTMapping>, error) RESTMapping(this shortcutExpander e, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMapping⁔(e, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<meta.RESTMapping>, error) RESTMappingWithContext(this shortcutExpander e, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappingWithContext⁔(e, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<meta.RESTMapping>>, error) RESTMappings(this shortcutExpander e, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappings⁔(e, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<meta.RESTMapping>>, error) RESTMappingsWithContext(this shortcutExpander e, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => restmapper_package.RESTMappingsWithContext⁔(e, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIResourceList>>, slice<resourceShortcuts>, error) getShortcutMappings(this shortcutExpander e, context.Context ctx) => restmapper_package.getShortcutMappings⁔(e, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.GroupVersionResource expandResourceShortcut(this shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) => restmapper_package.expandResourceShortcut⁔(e, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Reset(this shortcutExpander e) => restmapper_package.Reset⁔(e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void ResetWithContext(this shortcutExpander e, context.Context ctx) => restmapper_package.ResetWithContext⁔(e, ctx);
}
// </MethodForwarders>
