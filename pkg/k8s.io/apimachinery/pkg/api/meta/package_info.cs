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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.api.meta_package;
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
[assembly: GoDynamicTypeLift("7374727563747b6c6f636b2073796e632e52574d757465783b20627954797065206d61705b7265666c6563742e547970655d626f6f6c7d", "isListCacheᴛ1")]
[assembly: GoTypeAlias("List", "go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface")]
[assembly: GoTypeAlias("Type", "go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<AmbiguousKindError, error>(Pointer = true)]
[assembly: GoImplement<AmbiguousResourceError, error>(Pointer = true)]
[assembly: GoImplement<DefaultRESTMapper, RESTMapper>(Pointer = true)]
[assembly: GoImplement<DefaultRESTMapper, RESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<DefaultRESTMapper, fmt_package.Stringer>(Pointer = true)]
[assembly: GoImplement<FirstHitRESTMapper, ResettableRESTMapper>(Pointer = true)]
[assembly: GoImplement<FirstHitRESTMapper, ResettableRESTMapper>]
[assembly: GoImplement<List, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Common>]
[assembly: GoImplement<MultiRESTMapper, RESTMapper>(Pointer = true)]
[assembly: GoImplement<MultiRESTMapper, ResettableRESTMapper>(Pointer = true)]
[assembly: GoImplement<MultiRESTMapper, ResettableRESTMapper>]
[assembly: GoImplement<MultiRESTMapper, fmt_package.Stringer>]
[assembly: GoImplement<MultiRESTMapperWithContext, RESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<MultiRESTMapperWithContext, ResettableRESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<MultiRESTMapperWithContext, ResettableRESTMapperWithContext>]
[assembly: GoImplement<MultiRESTMapperWithContext, fmt_package.Stringer>]
[assembly: GoImplement<NoKindMatchError, error>(Pointer = true)]
[assembly: GoImplement<NoResourceMatchError, error>(Pointer = true)]
[assembly: GoImplement<PriorityRESTMapper, RESTMapper>(Pointer = true)]
[assembly: GoImplement<PriorityRESTMapper, ResettableRESTMapper>(Pointer = true)]
[assembly: GoImplement<PriorityRESTMapper, ResettableRESTMapper>]
[assembly: GoImplement<PriorityRESTMapperWithContext, RESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<PriorityRESTMapperWithContext, ResettableRESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<PriorityRESTMapperWithContext, ResettableRESTMapperWithContext>]
[assembly: GoImplement<PriorityRESTMapperWithContext, fmt_package.Stringer>]
[assembly: GoImplement<genericAccessor, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type>(Pointer = true)]
[assembly: GoImplement<genericAccessor, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Common>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Object, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Common>]
[assembly: GoImplement<kindByPreferredGroupVersion, sort_package.Interface>]
[assembly: GoImplement<lazyObject, RESTMapper>(Pointer = true)]
[assembly: GoImplement<lazyObject, ResettableRESTMapper>(Pointer = true)]
[assembly: GoImplement<objectAccessor, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type>]
[assembly: GoImplement<objectAccessor, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Promoted = true)]
[assembly: GoImplement<resettableRESTMapperWrapper, RESTMapperWithContext>(Promoted = true)]
[assembly: GoImplement<resettableRESTMapperWrapper, RESTMapperWithContext>]
[assembly: GoImplement<resettableRESTMapperWrapper, ResettableRESTMapperWithContext>(Pointer = true)]
[assembly: GoImplement<resourceAccessor, MetadataAccessor>]
[assembly: GoImplement<resourceByPreferredGroupVersion, sort_package.Interface>]
[assembly: GoImplement<restMapperWrapper, RESTMapperWithContext>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(RESTMapping))]
[assembly: GoFieldAccess(typeof(genericAccessor))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Condition))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.RawExtension))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/conditions.go", "conditions.cs", "ABk+woKUgoKClIKmgoKClJSmgoKUgoKUgoKmrLKClIKCgriClKiCgoK4qIKogqiCgoKm")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/errors.go", "errors.cs", "ACFGgpSkpKSmgoIACBaClKSkpKaCgqaCgpQABhCCpoKCAAcWgoKCppSktNiCgqaCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/firsthit_restmapper.go", "firsthit_restmapper.cs", "ABs2AAUSgqaCgoKCgpSmpoKCgoKClKasooKCgoKUpqaCqoKClIKmgoKUgqY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/help.go", "help.cs", "ACFCAAQWgpSUlIKClIKCloKClKaoggABEIKCgpSogoKCpoKClJSCgpSkpAAEEoKugqiCgoKUloKClIKClIKClIKCgpSmgoKChISElKqkgsaC1oKClILIAAIQgq6CqIKCgpSCgpSClIKClIKCgoKClIKUtrTmtoSChILGgoLYqoKCmIKCgpSCgpSugoKClIKClIKClIKCgoKogoKmgoKUgoKClKaC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/interfaces.go", "interfaces.cs", "AF/UAoKClIKUAAgSgpSClIKUgpSilKKUggAOMoKClIKUAAoWgg==", "", "", "157=ToRESTMapperWithContext/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/lazy.go", "lazy.cs", "ACFMgoKoooKCgpSCgqaUooKUpqKClKaigpSmooKUprKClKaygpSmooKUpqKCgoKU")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/meta.go", "meta.cs", "ACJClJiClKSAgqSkgIKkpKSAgqS0AAMQgpSkgIKkpICCpLS8nIKUpIKUtLyClLQAFTaCgpSCgpSCgqaCgpSCgpTugqaCgoKmgqaCgoKClIKsgtyCpoKCpoKmgoKmgoKClKaCgoKUgqaCgoKUpoKCgpSCpoKCgpSmgoKClIKmgoKClKaCgoKUgqaCgoKUpoKCgpSCpoKCgpSmgoKClIKmgoKClKaCgoKUgqaCgoKUpoKCgpSCpoKCgpSmgoKClIKoooCCpICCpICCpICCpIKAgqSCgpSCgIKkgoKUqIKAgqSAgqSAgqSAgqSCgoKmgoKCpgATLIKClKaCgpSmgoKUpoKClKaCgpSmgoKUpoKClKaCgpSmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgoKUpoKmgoKUpoKCgpSmgoKUpoKmgoKChIKUhIKChIKmpoKChJSCgoKEgqaogoCCpICCpA==", "", "", "130=GetName/1/1/2,GetGenerateName/1/1/3,GetNamespace/1/1/4,GetSelfLink/1/1/5,GetUID/1/1/6,GetResourceVersion/1/1/7,GetGeneration/1/1/8,GetCreationTimestamp/1/1/9,GetDeletionTimestamp/1/1/10,GetDeletionGracePeriodSeconds/1/1/11,GetLabels/1/1/12,GetAnnotations/1/1/13,GetOwnerReferences/1/1/14,GetFinalizers/1/1/15,GetManagedFields/1/1/16")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/multirestmapper.go", "multirestmapper.cs", "AB06goKCAAUagqaCpoKCooKCpqaCgpSCgpQAAhKCrIKsgqyCrIIAAhSiAAISoqyCgryygoKCpqaCgoKEgpSCqIKCgoKCuILKgqamgoKChIKUgqiCgoKCgriCyoKmpoKCgpSCpqaCgoKUgqasooKUgoSClIKCpqiClIKCgpSUgpSqooKUgoSClIKClJSClIKUpoKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/priority.go", "priority.cs", "AB9EgoIABzSCAAgsgqaCAAYYggACEIKsoqyirIKsgqyCrIKogoKClIKmgoKCgoK4lrao2KiCgoKUgqaCgoKCgriWtqjYpoKClIKUgqamgoKUgpSCpqaigoKogoKCgriUpoKCgoKCuJa2qMaCpoKClKaipoKmgqaCpoI=", "", "", "57=ToRESTMapperWithContext/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/meta/restmapper.go", "restmapper.cs", "ACJGgrbIAAwyooKUpoKCnoKCgoKClgAJFIKCpoKClIKUgq6+goKClIKUgoK4pKSmqoKCgoKmgoKCgpSCgqaCuIKmpoKogoKCpqaClIKClIKmgpaCgoKUgoLcgoKCgoKUgoK8goKClIKUgu6CgpSC2oKClILagqaCpoKmgoKClIKmpoKmgpSCgpSCpoKWgoLIgoKCgoK8goKClILugoLagoLagqaCpoKmgoKClIKmpoIABxCCgoKCgoKmgqiClIKSlJK4gqYABxCCgoKCgoKmgqiClIKSlJK4gqauooKClIKapqKqooKCloKClIKCgoKogoKClLiCprSSgqiCgqbugpSmogACEoKqgqaCgIKCpICCgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.api;

using static global::go.k8s.io.apimachinery.pkg.api.meta_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("meta", ImportPath = "k8s.io/apimachinery/pkg/api/meta")]
public static partial class meta_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct genericAccessor {}
    [GoBoxViews] internal partial struct isListCacheᴛ1 {}
    internal partial struct kindByPreferredGroupVersion {}
    internal partial struct lazyObject {}
    internal partial struct objectAccessor {}
    internal partial struct resettableRESTMapperWrapper {}
    internal partial struct resourceAccessor {}
    internal partial struct resourceByPreferredGroupVersion {}
    internal partial struct restMapperWrapper {}
    public partial interface ListMetaAccessor {}
    [GoLocalName("List", Stored = typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface))] public partial interface Listᴅ {}
    public partial interface MetadataAccessor {}
    public partial interface RESTMapper {}
    public partial interface RESTMapperWithContext {}
    public partial interface RESTScope {}
    public partial interface ResettableRESTMapper {}
    public partial interface ResettableRESTMapperWithContext {}
    [GoLocalName("Type", Stored = typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Type))] public partial interface Typeᴅ {}
    public partial struct AmbiguousKindError {}
    public partial struct AmbiguousResourceError {}
    public partial struct DefaultRESTMapper {}
    public partial struct FirstHitRESTMapper {}
    public partial struct MultiRESTMapper {}
    public partial struct MultiRESTMapperWithContext {}
    public partial struct NoKindMatchError {}
    public partial struct NoResourceMatchError {}
    public partial struct PriorityRESTMapper {}
    public partial struct PriorityRESTMapperWithContext {}
    public partial struct RESTMapping {}
    public partial struct RESTScopeName {}
    public partial struct restScope {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(meta_package.AmbiguousKindError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛAmbiguousKindError;
[GoMethodHost(typeof(meta_package.AmbiguousResourceError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛAmbiguousResourceError;
[GoMethodHost(typeof(meta_package.DefaultRESTMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛDefaultRESTMapper;
[GoMethodHost(typeof(meta_package.FirstHitRESTMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛFirstHitRESTMapper;
[GoMethodHost(typeof(meta_package.MultiRESTMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛMultiRESTMapper;
[GoMethodHost(typeof(meta_package.MultiRESTMapperWithContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛMultiRESTMapperWithContext;
[GoMethodHost(typeof(meta_package.NoKindMatchError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛNoKindMatchError;
[GoMethodHost(typeof(meta_package.NoResourceMatchError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛNoResourceMatchError;
[GoMethodHost(typeof(meta_package.PriorityRESTMapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛPriorityRESTMapper;
[GoMethodHost(typeof(meta_package.PriorityRESTMapperWithContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛPriorityRESTMapperWithContext;
[GoMethodHost(typeof(meta_package.genericAccessor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛgenericAccessor;
[GoMethodHost(typeof(meta_package.kindByPreferredGroupVersion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛkindByPreferredGroupVersion;
[GoMethodHost(typeof(meta_package.lazyObject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛlazyObject;
[GoMethodHost(typeof(meta_package.objectAccessor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛobjectAccessor;
[GoMethodHost(typeof(meta_package.resettableRESTMapperWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛresettableRESTMapperWrapper;
[GoMethodHost(typeof(meta_package.resourceAccessor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛresourceAccessor;
[GoMethodHost(typeof(meta_package.resourceByPreferredGroupVersion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛresourceByPreferredGroupVersion;
[GoMethodHost(typeof(meta_package.restMapperWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛrestMapperWrapper;
[GoMethodHost(typeof(meta_package.restScope)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metaᴛrestScope;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class metaᴛAmbiguousKindError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref AmbiguousKindError e) => meta_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Is(this ref AmbiguousKindError _Δp0, error target) => meta_package.Is⁔(ref _Δp0, target);
}
partial class metaᴛAmbiguousResourceError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref AmbiguousResourceError e) => meta_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Is(this ref AmbiguousResourceError _Δp0, error target) => meta_package.Is⁔(ref _Δp0, target);
}
partial class metaᴛDefaultRESTMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DefaultRESTMapper> Ꮡm) => meta_package.String⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ref DefaultRESTMapper m, schema.GroupVersionKind kind, RESTScope scope) => meta_package.Add⁔(ref m, kind, scope);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddSpecific(this ref DefaultRESTMapper m, schema.GroupVersionKind kind, schema.GroupVersionResource plural, schema.GroupVersionResource singular, RESTScope scope) => meta_package.AddSpecific⁔(ref m, kind, plural, singular, scope);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) ResourceSingularizer(this ref DefaultRESTMapper m, @string resourceType) => meta_package.ResourceSingularizer⁔(ref m, resourceType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) ResourceSingularizerWithContext(this ref DefaultRESTMapper m, context.Context _, @string resourceType) => meta_package.ResourceSingularizerWithContext⁔(ref m, _, resourceType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionResource>, error) ResourcesFor(this ref DefaultRESTMapper m, schema.GroupVersionResource input) => meta_package.ResourcesFor⁔(ref m, input);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource input) => meta_package.ResourcesForWithContext⁔(ref m, _, input);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceFor(this ref DefaultRESTMapper m, schema.GroupVersionResource resource) => meta_package.ResourceFor⁔(ref m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceForWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource resource) => meta_package.ResourceForWithContext⁔(ref m, _, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionKind>, error) KindsFor(this ref DefaultRESTMapper m, schema.GroupVersionResource input) => meta_package.KindsFor⁔(ref m, input);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionKind>, error) KindsForWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource input) => meta_package.KindsForWithContext⁔(ref m, _, input);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindFor(this ref DefaultRESTMapper m, schema.GroupVersionResource resource) => meta_package.KindFor⁔(ref m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindForWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource resource) => meta_package.KindForWithContext⁔(ref m, _, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping>, error) RESTMapping(this ref DefaultRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMapping⁔(ref m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping>, error) RESTMappingWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingWithContext⁔(ref m, _, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<RESTMapping>>, error) RESTMappings(this ref DefaultRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappings⁔(ref m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext(this ref DefaultRESTMapper m, context.Context _, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingsWithContext⁔(ref m, _, gk, versionsʗp);
}
partial class metaᴛFirstHitRESTMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FirstHitRESTMapper m) => meta_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceFor(this FirstHitRESTMapper m, schema.GroupVersionResource resource) => meta_package.ResourceFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindFor(this FirstHitRESTMapper m, schema.GroupVersionResource resource) => meta_package.KindFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping>, error) RESTMapping(this FirstHitRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMapping⁔(m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this FirstHitRESTMapper m) => meta_package.Reset⁔(m);
}
partial class metaᴛMultiRESTMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this MultiRESTMapper m) => meta_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string singular, error err) ResourceSingularizer(this MultiRESTMapper m, @string resource) => meta_package.ResourceSingularizer⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionResource>, error) ResourcesFor(this MultiRESTMapper m, schema.GroupVersionResource resource) => meta_package.ResourcesFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionKind> gvk, error err) KindsFor(this MultiRESTMapper m, schema.GroupVersionResource resource) => meta_package.KindsFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceFor(this MultiRESTMapper m, schema.GroupVersionResource resource) => meta_package.ResourceFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindFor(this MultiRESTMapper m, schema.GroupVersionResource resource) => meta_package.KindFor⁔(m, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping>, error) RESTMapping(this MultiRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMapping⁔(m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<RESTMapping>>, error) RESTMappings(this MultiRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappings⁔(m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this MultiRESTMapper m) => meta_package.Reset⁔(m);
}
partial class metaᴛMultiRESTMapperWithContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this MultiRESTMapperWithContext m) => meta_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string singular, error err) ResourceSingularizerWithContext(this MultiRESTMapperWithContext m, context.Context ctx, @string resource) => meta_package.ResourceSingularizerWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.ResourcesForWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<schema.GroupVersionKind> gvk, error err) KindsForWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.KindsForWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceForWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.ResourceForWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindForWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.KindForWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping>, error) RESTMappingWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingWithContext⁔(m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext(this MultiRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingsWithContext⁔(m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetWithContext(this MultiRESTMapperWithContext m, context.Context ctx) => meta_package.ResetWithContext⁔(m, ctx);
}
partial class metaᴛNoKindMatchError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref NoKindMatchError e) => meta_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Is(this ref NoKindMatchError _Δp0, error target) => meta_package.Is⁔(ref _Δp0, target);
}
partial class metaᴛNoResourceMatchError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref NoResourceMatchError e) => meta_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Is(this ref NoResourceMatchError _Δp0, error target) => meta_package.Is⁔(ref _Δp0, target);
}
partial class metaᴛPriorityRESTMapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this PriorityRESTMapper m) => meta_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceFor(this PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.ResourceFor⁔(m, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindFor(this PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.KindFor⁔(m, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping> mapping, error err) RESTMapping(this PriorityRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMapping⁔(m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<ж<RESTMapping>>, error) RESTMappings(this PriorityRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappings⁔(m, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string singular, error err) ResourceSingularizer(this PriorityRESTMapper m, @string resource) => meta_package.ResourceSingularizer⁔(m, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionResource>, error) ResourcesFor(this PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.ResourcesFor⁔(m, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionKind> gvk, error err) KindsFor(this PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.KindsFor⁔(m, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Reset(this PriorityRESTMapper m) => meta_package.Reset⁔(m);
}
partial class metaᴛPriorityRESTMapperWithContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this PriorityRESTMapperWithContext m) => meta_package.String⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionResource, error) ResourceForWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.ResourceForWithContext⁔(m, ctx, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (schema.GroupVersionKind, error) KindForWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.KindForWithContext⁔(m, ctx, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<RESTMapping> mapping, error err) RESTMappingWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingWithContext⁔(m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingsWithContext⁔(m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string singular, error err) ResourceSingularizerWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, @string resource) => meta_package.ResourceSingularizerWithContext⁔(m, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.ResourcesForWithContext⁔(m, ctx, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<schema.GroupVersionKind> gvk, error err) KindsForWithContext(this PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) => meta_package.KindsForWithContext⁔(m, ctx, partiallySpecifiedResource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void ResetWithContext(this PriorityRESTMapperWithContext m, context.Context ctx) => meta_package.ResetWithContext⁔(m, ctx);
}
partial class metaᴛgenericAccessor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetNamespace(this genericAccessor a) => meta_package.GetNamespace⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetNamespace(this genericAccessor a, @string @namespace) => meta_package.SetNamespace⁔(a, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetName(this genericAccessor a) => meta_package.GetName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetName(this genericAccessor a, @string name) => meta_package.SetName⁔(a, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetGenerateName(this genericAccessor a) => meta_package.GetGenerateName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetGenerateName(this genericAccessor a, @string generateName) => meta_package.SetGenerateName⁔(a, generateName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static types.UID GetUID(this genericAccessor a) => meta_package.GetUID⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetUID(this genericAccessor a, types.UID uid) => meta_package.SetUID⁔(a, uid);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetAPIVersion(this genericAccessor a) => meta_package.GetAPIVersion⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetAPIVersion(this genericAccessor a, @string version) => meta_package.SetAPIVersion⁔(a, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetKind(this genericAccessor a) => meta_package.GetKind⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetKind(this genericAccessor a, @string kind) => meta_package.SetKind⁔(a, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetResourceVersion(this genericAccessor a) => meta_package.GetResourceVersion⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetResourceVersion(this genericAccessor a, @string version) => meta_package.SetResourceVersion⁔(a, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetSelfLink(this genericAccessor a) => meta_package.GetSelfLink⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetSelfLink(this genericAccessor a, @string selfLink) => meta_package.SetSelfLink⁔(a, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static metav1.Time GetCreationTimestamp(this genericAccessor a) => meta_package.GetCreationTimestamp⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetCreationTimestamp(this genericAccessor a, metav1.Time timestamp) => meta_package.SetCreationTimestamp⁔(a, timestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<metav1.Time> GetDeletionTimestamp(this genericAccessor a) => meta_package.GetDeletionTimestamp⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetDeletionTimestamp(this genericAccessor a, ж<metav1.Time> Ꮡtimestamp) => meta_package.SetDeletionTimestamp⁔(a, Ꮡtimestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, @string> GetLabels(this genericAccessor a) => meta_package.GetLabels⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetLabels(this genericAccessor a, map<@string, @string> labels) => meta_package.SetLabels⁔(a, labels);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, @string> GetAnnotations(this genericAccessor a) => meta_package.GetAnnotations⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetAnnotations(this genericAccessor a, map<@string, @string> annotations) => meta_package.SetAnnotations⁔(a, annotations);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> GetFinalizers(this genericAccessor a) => meta_package.GetFinalizers⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetFinalizers(this genericAccessor a, slice<@string> finalizers) => meta_package.SetFinalizers⁔(a, finalizers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<metav1.OwnerReference> GetOwnerReferences(this genericAccessor a) => meta_package.GetOwnerReferences⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetOwnerReferences(this genericAccessor a, slice<metav1.OwnerReference> references) => meta_package.SetOwnerReferences⁔(a, references);
}
partial class metaᴛkindByPreferredGroupVersion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this kindByPreferredGroupVersion o) => meta_package.Len⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this kindByPreferredGroupVersion o, nint i, nint j) => meta_package.Swap⁔(o, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this kindByPreferredGroupVersion o, nint i, nint j) => meta_package.Less⁔(o, i, j);
}
partial class metaᴛlazyObject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error init(this ж<lazyObject> Ꮡo) => meta_package.init⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionKind, error) KindFor(this ж<lazyObject> Ꮡo, schema.GroupVersionResource resource) => meta_package.KindFor⁔(Ꮡo, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, error) KindsFor(this ж<lazyObject> Ꮡo, schema.GroupVersionResource resource) => meta_package.KindsFor⁔(Ꮡo, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionResource, error) ResourceFor(this ж<lazyObject> Ꮡo, schema.GroupVersionResource input) => meta_package.ResourceFor⁔(Ꮡo, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionResource>, error) ResourcesFor(this ж<lazyObject> Ꮡo, schema.GroupVersionResource input) => meta_package.ResourcesFor⁔(Ꮡo, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<RESTMapping>, error) RESTMapping(this ж<lazyObject> Ꮡo, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMapping⁔(Ꮡo, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<RESTMapping>>, error) RESTMappings(this ж<lazyObject> Ꮡo, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappings⁔(Ꮡo, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string singular, error err) ResourceSingularizer(this ж<lazyObject> Ꮡo, @string resource) => meta_package.ResourceSingularizer⁔(Ꮡo, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Reset(this ж<lazyObject> Ꮡo) => meta_package.Reset⁔(Ꮡo);
}
partial class metaᴛobjectAccessor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetKind(this objectAccessor obj) => meta_package.GetKind⁔(obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetKind(this objectAccessor obj, @string kind) => meta_package.SetKind⁔(obj, kind);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string GetAPIVersion(this objectAccessor obj) => meta_package.GetAPIVersion⁔(obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetAPIVersion(this objectAccessor obj, @string version) => meta_package.SetAPIVersion⁔(obj, version);
}
partial class metaᴛresettableRESTMapperWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void ResetWithContext(this ref resettableRESTMapperWrapper m, context.Context ctx) => meta_package.ResetWithContext⁔(ref m, ctx);
}
partial class metaᴛresourceAccessor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) Kind(this resourceAccessor _, runtime.Object obj) => meta_package.Kind⁔(_, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetKind(this resourceAccessor _, runtime.Object obj, @string kind) => meta_package.SetKind⁔(_, obj, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) APIVersion(this resourceAccessor _, runtime.Object obj) => meta_package.APIVersion⁔(_, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetAPIVersion(this resourceAccessor _, runtime.Object obj, @string version) => meta_package.SetAPIVersion⁔(_, obj, version);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) Namespace(this resourceAccessor _, runtime.Object obj) => meta_package.Namespace⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetNamespace(this resourceAccessor _, runtime.Object obj, @string @namespace) => meta_package.SetNamespace⁔(_, obj, @namespace);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) Name(this resourceAccessor _, runtime.Object obj) => meta_package.Name⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetName(this resourceAccessor _, runtime.Object obj, @string name) => meta_package.SetName⁔(_, obj, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) GenerateName(this resourceAccessor _, runtime.Object obj) => meta_package.GenerateName⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetGenerateName(this resourceAccessor _, runtime.Object obj, @string name) => meta_package.SetGenerateName⁔(_, obj, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (types.UID, error) UID(this resourceAccessor _, runtime.Object obj) => meta_package.UID⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetUID(this resourceAccessor _, runtime.Object obj, types.UID uid) => meta_package.SetUID⁔(_, obj, uid);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) SelfLink(this resourceAccessor _, runtime.Object obj) => meta_package.SelfLink⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetSelfLink(this resourceAccessor _, runtime.Object obj, @string selfLink) => meta_package.SetSelfLink⁔(_, obj, selfLink);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (map<@string, @string>, error) Labels(this resourceAccessor _, runtime.Object obj) => meta_package.Labels⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetLabels(this resourceAccessor _, runtime.Object obj, map<@string, @string> labels) => meta_package.SetLabels⁔(_, obj, labels);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (map<@string, @string>, error) Annotations(this resourceAccessor _, runtime.Object obj) => meta_package.Annotations⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetAnnotations(this resourceAccessor _, runtime.Object obj, map<@string, @string> annotations) => meta_package.SetAnnotations⁔(_, obj, annotations);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) ResourceVersion(this resourceAccessor _, runtime.Object obj) => meta_package.ResourceVersion⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetResourceVersion(this resourceAccessor _, runtime.Object obj, @string version) => meta_package.SetResourceVersion⁔(_, obj, version);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) Continue(this resourceAccessor _, runtime.Object obj) => meta_package.Continue⁔(_, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error SetContinue(this resourceAccessor _, runtime.Object obj, @string version) => meta_package.SetContinue⁔(_, obj, version);
}
partial class metaᴛresourceByPreferredGroupVersion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this resourceByPreferredGroupVersion o) => meta_package.Len⁔(o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this resourceByPreferredGroupVersion o, nint i, nint j) => meta_package.Swap⁔(o, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this resourceByPreferredGroupVersion o, nint i, nint j) => meta_package.Less⁔(o, i, j);
}
partial class metaᴛrestMapperWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionKind, error) KindForWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.KindForWithContext⁔(ref m, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, error) KindsForWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource resource) => meta_package.KindsForWithContext⁔(ref m, ctx, resource);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (schema.GroupVersionResource, error) ResourceForWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource input) => meta_package.ResourceForWithContext⁔(ref m, ctx, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupVersionResource input) => meta_package.ResourcesForWithContext⁔(ref m, ctx, input);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<RESTMapping>, error) RESTMappingWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingWithContext⁔(ref m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext(this ref restMapperWrapper m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) => meta_package.RESTMappingsWithContext⁔(ref m, ctx, gk, versionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string singular, error err) ResourceSingularizerWithContext(this ref restMapperWrapper m, context.Context ctx, @string resource) => meta_package.ResourceSingularizerWithContext⁔(ref m, ctx, resource);
}
partial class metaᴛrestScope {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static RESTScopeName Name(this ref restScope r) => meta_package.Name⁔(ref r);
}
// </MethodForwarders>
