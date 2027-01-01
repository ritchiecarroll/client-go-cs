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
global using managedfieldsꓸTypeConverter = go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.TypeConverter;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using restclient = go.k8s.io.client_go.rest_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.testing_package;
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
[assembly: GoImplement<ActionImpl, go.k8s.io.client_go.testing_package.Action>(Pointer = true)]
[assembly: GoImplement<ActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<CreateActionImpl, CreateAction>]
[assembly: GoImplement<CreateActionImpl, UpdateAction>]
[assembly: GoImplement<DeleteActionImpl, DeleteAction>]
[assembly: GoImplement<DeleteActionImpl, GetAction>]
[assembly: GoImplement<DeleteCollectionActionImpl, DeleteCollectionAction>]
[assembly: GoImplement<DeleteCollectionActionImpl, ListAction>]
[assembly: GoImplement<GenericActionImpl, GenericAction>]
[assembly: GoImplement<GetActionImpl, GetAction>]
[assembly: GoImplement<ListActionImpl, DeleteCollectionAction>]
[assembly: GoImplement<ListActionImpl, ListAction>]
[assembly: GoImplement<PatchActionImpl, GetAction>]
[assembly: GoImplement<PatchActionImpl, PatchAction>]
[assembly: GoImplement<ProxyGetActionImpl, GetAction>]
[assembly: GoImplement<ProxyGetActionImpl, ProxyGetAction>]
[assembly: GoImplement<SimpleProxyReactor, ProxyReactor>(Pointer = true)]
[assembly: GoImplement<SimpleReactor, Reactor>(Pointer = true)]
[assembly: GoImplement<SimpleWatchReactor, WatchReactor>(Pointer = true)]
[assembly: GoImplement<UpdateActionImpl, CreateAction>]
[assembly: GoImplement<UpdateActionImpl, UpdateAction>]
[assembly: GoImplement<WatchActionImpl, WatchAction>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime_package.Scheme, ObjectScheme>(Pointer = true)]
[assembly: GoImplement<managedFieldObjectTracker, ObjectTracker>(Pointer = true)]
[assembly: GoImplement<objectDefaulter, go.k8s.io.apimachinery.pkg.runtime_package.ObjectDefaulter>(Pointer = true)]
[assembly: GoImplement<tracker, ObjectTracker>(Pointer = true)]
[assembly: GoImplement<versionedObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Promoted = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CreateActionImpl))]
[assembly: GoFieldAccess(typeof(DeleteActionImpl))]
[assembly: GoFieldAccess(typeof(DeleteCollectionActionImpl))]
[assembly: GoFieldAccess(typeof(GetActionImpl))]
[assembly: GoFieldAccess(typeof(ListActionImpl))]
[assembly: GoFieldAccess(typeof(PatchActionImpl))]
[assembly: GoFieldAccess(typeof(UpdateActionImpl))]
[assembly: GoFieldAccess(typeof(WatchActionImpl))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package.Unstructured))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.PartialObjectMetadata))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Status))]
[assembly: GoFieldAccess(typeof(tracker))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/testing/actions.go", "actions.cs", "ACRIgqaCgoKCgpSmgqaCgoKCgoKUpoKmgoKCgoKCgpSmgqaCgoKCgoKUpoKCgoKCgoKUpoKCgoKClIKClKaCgoKCgoKCgpSmgoKCgoKClIKUpoKmgoKCgoKUpoKmgoKCgoKClKaCpoKCgoKCgoKUpoKmgoKCgoKCgoKUpoKmgoKCgoKUpoKmgoKCgoKClKaCpoKCgoKCgoKUpoKmgoKCgoKCgoKUpqKmooKCgoKCgoKUpqKmooKCgoKCgoKClKaCpoKCgoKCgpSmgqaCgoKCgoKClKaCpoKCgoKClKaCpoKCgoKCgpSmgqaCgoKCgoKUpoKmgoKCgoKCgpSmgoKmgoKCgoKUgpSmgoKmgoKCgoKClIKUpoKCpoKCgoKUgpSmwoKUgoKUgoKUxKSClIKUpoKCpoKCgoKClIKUpoKCgoKCgoKCgoIAX7IBgpSClIKUgpSEgqiCpJiCggAHEIKmggALGoKmgqaiABEegqaCpoKmogAXJoKmgqaiABEcgqaCpqIADh6CpoKmgqaCpqKCggARHoKmgqaiABAcgqaCpoKmogAWIoKmgqaiABgogqaCpoKmgqaCpoKCgpQ=", "", "", "633=EqualFold/2/2/1;640=EqualFold/2/3/1,EqualFold/3/3/2;657=DeepCopy/1/1/1;680=DeepCopy/1/2/1,DeepCopy/2/2/3;713=DeepCopy/1/2/1,DeepCopySelector/1/2/5,DeepCopySelector/2/2/6,DeepCopy/2/2/8;748=DeepCopy/1/2/1,DeepCopyObject/1/1/3,DeepCopy/2/2/4;777=DeepCopy/1/2/1,DeepCopyObject/1/1/2,DeepCopy/2/2/3;813=DeepCopy/1/2/1,DeepCopy/2/2/5;842=DeepCopy/1/2/1,DeepCopy/2/2/3;874=DeepCopy/1/3/1,DeepCopySelector/1/2/3,DeepCopySelector/2/2/4,DeepCopy/2/3/6,DeepCopy/3/3/7;908=DeepCopy/1/2/1,DeepCopySelector/1/2/3,DeepCopySelector/2/2/4,DeepCopy/2/2/7;958=DeepCopy/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/testing/fake.go", "fake.cs", "ADzEAYKogqiigoKClqKCgoKWgqiCrKKClIKSgoKmgoKmpqqigpSCkoKCpoKCpqaqooKUgpKCgqaCgqamqKKClIKYooKCgoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/testing/fixture.go", "fixture.cs", "AFHKAYKCmpSCpIKkgqSCpIKkgoKUgrQACBKCpoKmgoKCgoKUgoKCpoKClojepoKUgqaCgoKCgqaCgqaCpoKCpoKClIKClIKCgpSCpoKClIKCpoKCqoKUpIKClIKCpoLGgoKmgsaCgpSCxqaCpgAQYpiCAAgSsoKCmoKGgqaCgqaCpoKUgoKClKaCgqaCgpSCgpSClKaygoKqgoKOgoKCgpS4gpSUgpSYgoKCgpSCgsqmsoKClJSClIKCpoKCrIKCgrimooKUgoKUgoKmgqaClIyEgqaCgqamooKClKaigoKUpqKCgpSmooKClIKCpoKCpoKCqoKagoKUgoKUgqYAAhSCpoKCgoCCpIKCuKaigpSalIKCqIKmgoKmgoKogoKUlIKCgoKUhJSUpoSmgpSEpqaigoKUgoKUgoKmprKCgpSClIKCpoKCgqaCgpQAHhaYggAIFqKCgpSCgpSCgqaCgpaCgpSCgpSSgoKClIKClIKClKaigoKUgoKUgoKmgoKUkoKUgoKmpqKCgpSCgpSCgqaCgpSSgpSCgpSmooKClIKClIKCpoKSgoKCgpSCgpSCgpSCgpSCgqaC3AAHEIIADx6agpSCgoKUgpSokoKCgpSUpoIACByCgoKmpoIABxaCpoIABxaCpoKmgoKmgqaGpqqCgpSkpA==", "103-134:1;753-755:1;953-960:1;965-967:1", "", "702=NewObjectTracker/1/1/1;880=GroupVersion/1/1/6")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.testing_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸv1ꓸCreateOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.CreateOptions>;
using ꓸꓸꓸv1ꓸDeleteOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.DeleteOptions>;
using ꓸꓸꓸv1ꓸGetOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.GetOptions>;
using ꓸꓸꓸv1ꓸListOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListOptions>;
using ꓸꓸꓸv1ꓸPatchOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.PatchOptions>;
using ꓸꓸꓸv1ꓸUpdateOptions = variadic<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.UpdateOptions>;

[GoPackage("testing", ImportPath = "k8s.io/client-go/testing")]
public static partial class testing_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct managedFieldObjectTracker {}
    internal partial struct objectDefaulter {}
    internal partial struct objectTrackerReact {}
    [GoBoxViews] internal partial struct tracker {}
    internal partial struct versionedObject {}
    public partial interface Action {}
    public partial interface CreateAction {}
    public partial interface DeleteAction {}
    public partial interface DeleteCollectionAction {}
    public partial interface FakeClient {}
    public partial interface GenericAction {}
    public partial interface GetAction {}
    public partial interface ListAction {}
    public partial interface ObjectScheme {}
    public partial interface ObjectTracker {}
    public partial interface PatchAction {}
    public partial interface ProxyGetAction {}
    public partial interface ProxyReactor {}
    public partial interface Reactor {}
    public partial interface UpdateAction {}
    public partial interface WatchAction {}
    public partial interface WatchReactor {}
    public partial struct ActionImpl {}
    [GoBoxViews] public partial struct CreateActionImpl {}
    [GoBoxViews] public partial struct DeleteActionImpl {}
    [GoBoxViews] public partial struct DeleteCollectionActionImpl {}
    [GoBoxViews] public partial struct Fake {}
    public partial struct GenericActionImpl {}
    [GoBoxViews] public partial struct GetActionImpl {}
    [GoBoxViews] public partial struct ListActionImpl {}
    public partial struct ListRestrictions {}
    [GoBoxViews] public partial struct PatchActionImpl {}
    public partial struct ProxyGetActionImpl {}
    public partial struct SimpleProxyReactor {}
    public partial struct SimpleReactor {}
    public partial struct SimpleWatchReactor {}
    [GoBoxViews] public partial struct UpdateActionImpl {}
    [GoBoxViews] public partial struct WatchActionImpl {}
    public partial struct WatchRestrictions {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgopkg_inꓸevanphxꓸjson_patch_v4() => builtin.initPackage(typeof(gopkg.@in.evanphx.json_patch.v4.jsonpatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmetaꓸtestrestmapper() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta.testrestmapper_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸstrategicpatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸyaml() => builtin.initPackage(typeof(sigs.k8s.io.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(testing_package.ActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛActionImpl;
[GoMethodHost(typeof(testing_package.CreateActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛCreateActionImpl;
[GoMethodHost(typeof(testing_package.DeleteActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛDeleteActionImpl;
[GoMethodHost(typeof(testing_package.DeleteCollectionActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛDeleteCollectionActionImpl;
[GoMethodHost(typeof(testing_package.Fake)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛFake;
[GoMethodHost(typeof(testing_package.GenericActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛGenericActionImpl;
[GoMethodHost(typeof(testing_package.GetActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛGetActionImpl;
[GoMethodHost(typeof(testing_package.ListActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛListActionImpl;
[GoMethodHost(typeof(testing_package.PatchActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛPatchActionImpl;
[GoMethodHost(typeof(testing_package.ProxyGetActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛProxyGetActionImpl;
[GoMethodHost(typeof(testing_package.SimpleProxyReactor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛSimpleProxyReactor;
[GoMethodHost(typeof(testing_package.SimpleReactor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛSimpleReactor;
[GoMethodHost(typeof(testing_package.SimpleWatchReactor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛSimpleWatchReactor;
[GoMethodHost(typeof(testing_package.UpdateActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛUpdateActionImpl;
[GoMethodHost(typeof(testing_package.WatchActionImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛWatchActionImpl;
[GoMethodHost(typeof(testing_package.managedFieldObjectTracker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛmanagedFieldObjectTracker;
[GoMethodHost(typeof(testing_package.objectDefaulter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛobjectDefaulter;
[GoMethodHost(typeof(testing_package.objectTrackerReact)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛobjectTrackerReact;
[GoMethodHost(typeof(testing_package.tracker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛtracker;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class testingᴛActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamespace(this ActionImpl a) => testing_package.GetNamespace⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetVerb(this ActionImpl a) => testing_package.GetVerb⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionResource GetResource(this ActionImpl a) => testing_package.GetResource⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSubresource(this ActionImpl a) => testing_package.GetSubresource⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Matches(this ActionImpl a, @string verb, @string resource) => testing_package.Matches⁔(a, verb, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this ActionImpl a) => testing_package.DeepCopy⁔(a);
}
partial class testingᴛCreateActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object GetObject(this CreateActionImpl a) => testing_package.GetObject⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.CreateOptions GetCreateOptions(this CreateActionImpl a) => testing_package.GetCreateOptions⁔(a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Action DeepCopy(this CreateActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛDeleteActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this DeleteActionImpl a) => testing_package.GetName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.DeleteOptions GetDeleteOptions(this DeleteActionImpl a) => testing_package.GetDeleteOptions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this DeleteActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛDeleteCollectionActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ListRestrictions GetListRestrictions(this DeleteCollectionActionImpl a) => testing_package.GetListRestrictions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.DeleteOptions GetDeleteOptions(this DeleteCollectionActionImpl a) => testing_package.GetDeleteOptions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.ListOptions GetListOptions(this DeleteCollectionActionImpl a) => testing_package.GetListOptions⁔(a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Action DeepCopy(this DeleteCollectionActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛFake {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddReactor(this ref Fake c, @string verb, @string resource, ReactionFunc reaction) => testing_package.AddReactor⁔(ref c, verb, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PrependReactor(this ref Fake c, @string verb, @string resource, ReactionFunc reaction) => testing_package.PrependReactor⁔(ref c, verb, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddWatchReactor(this ж<Fake> Ꮡc, @string resource, WatchReactionFunc reaction) => testing_package.AddWatchReactor⁔(Ꮡc, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PrependWatchReactor(this ж<Fake> Ꮡc, @string resource, WatchReactionFunc reaction) => testing_package.PrependWatchReactor⁔(Ꮡc, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddProxyReactor(this ref Fake c, @string resource, ProxyReactionFunc reaction) => testing_package.AddProxyReactor⁔(ref c, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PrependProxyReactor(this ref Fake c, @string resource, ProxyReactionFunc reaction) => testing_package.PrependProxyReactor⁔(ref c, resource, reaction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) Invokes(this ж<Fake> Ꮡc, Action action, runtime.Object defaultReturnObj) => testing_package.Invokes⁔(Ꮡc, action, defaultReturnObj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (watch.Interface, error) InvokesWatch(this ж<Fake> Ꮡc, Action action) => testing_package.InvokesWatch⁔(Ꮡc, action);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static restclient.ResponseWrapper InvokesProxy(this ж<Fake> Ꮡc, Action action) => testing_package.InvokesProxy⁔(Ꮡc, action);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ClearActions(this ж<Fake> Ꮡc) => testing_package.ClearActions⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<Action> Actions(this ж<Fake> Ꮡc) => testing_package.Actions⁔(Ꮡc);
}
partial class testingᴛGenericActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any GetValue(this GenericActionImpl a) => testing_package.GetValue⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this GenericActionImpl a) => testing_package.DeepCopy⁔(a);
}
partial class testingᴛGetActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this GetActionImpl a) => testing_package.GetName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.GetOptions GetGetOptions(this GetActionImpl a) => testing_package.GetGetOptions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this GetActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛListActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GetKind(this ListActionImpl a) => testing_package.GetKind⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ListRestrictions GetListRestrictions(this ListActionImpl a) => testing_package.GetListRestrictions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.ListOptions GetListOptions(this ListActionImpl a) => testing_package.GetListOptions⁔(a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Action DeepCopy(this ListActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛPatchActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this PatchActionImpl a) => testing_package.GetName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> GetPatch(this PatchActionImpl a) => testing_package.GetPatch⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static types.PatchType GetPatchType(this PatchActionImpl a) => testing_package.GetPatchType⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.PatchOptions GetPatchOptions(this PatchActionImpl a) => testing_package.GetPatchOptions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this PatchActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛProxyGetActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetScheme(this ProxyGetActionImpl a) => testing_package.GetScheme⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ProxyGetActionImpl a) => testing_package.GetName⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPort(this ProxyGetActionImpl a) => testing_package.GetPort⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPath(this ProxyGetActionImpl a) => testing_package.GetPath⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> GetParams(this ProxyGetActionImpl a) => testing_package.GetParams⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Action DeepCopy(this ProxyGetActionImpl a) => testing_package.DeepCopy⁔(a);
}
partial class testingᴛSimpleProxyReactor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Handles(this ref SimpleProxyReactor r, Action action) => testing_package.Handles⁔(ref r, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (bool, restclient.ResponseWrapper, error) React(this ref SimpleProxyReactor r, Action action) => testing_package.React⁔(ref r, action);
}
partial class testingᴛSimpleReactor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Handles(this ref SimpleReactor r, Action action) => testing_package.Handles⁔(ref r, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (bool, runtime.Object, error) React(this ref SimpleReactor r, Action action) => testing_package.React⁔(ref r, action);
}
partial class testingᴛSimpleWatchReactor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Handles(this ref SimpleWatchReactor r, Action action) => testing_package.Handles⁔(ref r, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (bool, watch.Interface, error) React(this ref SimpleWatchReactor r, Action action) => testing_package.React⁔(ref r, action);
}
partial class testingᴛUpdateActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object GetObject(this UpdateActionImpl a) => testing_package.GetObject⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.UpdateOptions GetUpdateOptions(this UpdateActionImpl a) => testing_package.GetUpdateOptions⁔(a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Action DeepCopy(this UpdateActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛWatchActionImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static WatchRestrictions GetWatchRestrictions(this WatchActionImpl a) => testing_package.GetWatchRestrictions⁔(a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.ListOptions GetListOptions(this WatchActionImpl a) => testing_package.GetListOptions⁔(a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Action DeepCopy(this WatchActionImpl aʗp) => testing_package.DeepCopy⁔(aʗp);
}
partial class testingᴛmanagedFieldObjectTracker {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Add(this managedFieldObjectTracker recvᴛ, runtime.Object obj) => testing_package.Add⁔(recvᴛ, obj);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Delete(this managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸDeleteOptions optsʗp) => testing_package.Delete⁔(recvᴛ, gvr, ns, name, optsʗp);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) Get(this managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸGetOptions optsʗp) => testing_package.Get⁔(recvᴛ, gvr, ns, name, optsʗp);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) List(this managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, schema.GroupVersionKind gvk, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => testing_package.List⁔(recvᴛ, gvr, gvk, ns, optsʗp);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) Watch(this managedFieldObjectTracker recvᴛ, schema.GroupVersionResource gvr, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => testing_package.Watch⁔(recvᴛ, gvr, ns, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Create(this ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸCreateOptions voptsʗp) => testing_package.Create⁔(ref t, gvr, obj, ns, voptsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Update(this ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸUpdateOptions voptsʗp) => testing_package.Update⁔(ref t, gvr, obj, ns, voptsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Patch(this ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object patchedObject, @string ns, params ꓸꓸꓸv1ꓸPatchOptions voptsʗp) => testing_package.Patch⁔(ref t, gvr, patchedObject, ns, voptsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Apply(this ref managedFieldObjectTracker t, schema.GroupVersionResource gvr, runtime.Object applyConfiguration, @string ns, params ꓸꓸꓸv1ꓸPatchOptions voptsʗp) => testing_package.Apply⁔(ref t, gvr, applyConfiguration, ns, voptsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.FieldManager>, error) fieldManagerFor(this ref managedFieldObjectTracker t, schema.GroupVersionKind gvk) => testing_package.fieldManagerFor⁔(ref t, gvk);
}
partial class testingᴛobjectDefaulter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Default(this ref objectDefaulter d, runtime.Object _) => testing_package.Default⁔(ref d, _);
}
partial class testingᴛobjectTrackerReact {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) List(this objectTrackerReact o, ListActionImpl action) => testing_package.List⁔(o, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) Get(this objectTrackerReact o, GetActionImpl action) => testing_package.Get⁔(o, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) Create(this objectTrackerReact o, CreateActionImpl action) => testing_package.Create⁔(o, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) Update(this objectTrackerReact o, UpdateActionImpl action) => testing_package.Update⁔(o, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) Delete(this objectTrackerReact o, DeleteActionImpl action) => testing_package.Delete⁔(o, action);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) Apply(this objectTrackerReact o, PatchActionImpl action) => testing_package.Apply⁔(o, action);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) Patch(this objectTrackerReact o, PatchActionImpl action) => testing_package.Patch⁔(o, action);
}
partial class testingᴛtracker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) List(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, schema.GroupVersionKind gvk, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => testing_package.List⁔(Ꮡt, gvr, gvk, ns, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) Watch(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, params ꓸꓸꓸv1ꓸListOptions optsʗp) => testing_package.Watch⁔(Ꮡt, gvr, ns, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) Get(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸGetOptions optsʗp) => testing_package.Get⁔(Ꮡt, gvr, ns, name, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Add(this ж<tracker> Ꮡt, runtime.Object obj) => testing_package.Add⁔(Ꮡt, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Create(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸCreateOptions optsʗp) => testing_package.Create⁔(Ꮡt, gvr, obj, ns, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Update(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, params ꓸꓸꓸv1ꓸUpdateOptions optsʗp) => testing_package.Update⁔(Ꮡt, gvr, obj, ns, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Patch(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object patchedObject, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp) => testing_package.Patch⁔(Ꮡt, gvr, patchedObject, ns, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Apply(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object applyConfiguration, @string ns, params ꓸꓸꓸv1ꓸPatchOptions optsʗp) => testing_package.Apply⁔(Ꮡt, gvr, applyConfiguration, ns, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsWatchListSemanticsUnSupported(this ref tracker t) => testing_package.IsWatchListSemanticsUnSupported⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<ж<watch.RaceFreeFakeWatcher>> getWatches(this ref tracker t, schema.GroupVersionResource gvr, @string ns) => testing_package.getWatches⁔(ref t, gvr, ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error add(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, runtime.Object obj, @string ns, bool replaceExisting) => testing_package.add⁔(Ꮡt, gvr, obj, ns, replaceExisting);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error addList(this ж<tracker> Ꮡt, runtime.Object obj, bool replaceExisting) => testing_package.addList⁔(Ꮡt, obj, replaceExisting);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Delete(this ж<tracker> Ꮡt, schema.GroupVersionResource gvr, @string ns, @string name, params ꓸꓸꓸv1ꓸDeleteOptions optsʗp) => testing_package.Delete⁔(Ꮡt, gvr, ns, name, optsʗp);
}
// </MethodForwarders>
