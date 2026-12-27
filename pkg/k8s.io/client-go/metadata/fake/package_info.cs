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
using metadata = go.k8s.io.client_go.metadata_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = go.k8s.io.client_go.testing_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.metadata.fake_package;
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
[assembly: GoImplement<FakeMetadataClient, go.k8s.io.client_go.metadata_package.Interface>(Pointer = true)]
[assembly: GoImplement<FakeMetadataClient, go.k8s.io.client_go.testing_package.FakeClient>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime_package.Scheme, go.k8s.io.client_go.testing_package.ObjectScheme>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.CreateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteCollectionActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.ListActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.WatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<metadataResourceClient, go.k8s.io.client_go.metadata_package.Getter>(Pointer = true)]
[assembly: GoImplement<metadataResourceClient, go.k8s.io.client_go.metadata_package.ResourceInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(FakeMetadataClient))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.List))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.PartialObjectMetadataList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/metadata/fake/simple.go", "simple.cs", "ADJagqyygoamgoKCgriCgqKCgpSCgoKClKYADiaCloKogqaCqoKCgqiigoKUyIKCgpSC2MiCgoKUgtqClIKUgoKUqKKCgpTI2MjagpSClIKClKiCgoKUyMqClIKUgoKUqKKClMjYyNiogoKUgraCuKiigoKUyNjI2IKUgpSCgpSogoKClMjKgqaCgqaCgqamgoKClIKClIKmpoKClLi4qKKCgpTIyMjKgpSClIKClA==", "70-82:1", "", "133=NewRootCreateAction/1/1/1,Invokes/1/1/1;144=Join/1/1/1,NewRootCreateSubresourceAction/1/1/1,Invokes/1/1/1;150=NewCreateAction/1/1/1,Invokes/1/1/1;161=Join/1/1/1,NewCreateSubresourceAction/1/1/1,Invokes/1/1/1;187=NewRootUpdateAction/1/1/1,Invokes/1/1/1;192=Join/1/1/1,NewRootUpdateSubresourceAction/1/1/1,Invokes/1/1/1;198=NewUpdateAction/1/1/1,Invokes/1/1/1;203=Join/1/1/1,NewUpdateSubresourceAction/1/1/1,Invokes/1/1/1;227=NewRootUpdateSubresourceAction/1/1/1,Invokes/1/1/1;232=NewUpdateSubresourceAction/1/1/1,Invokes/1/1/1;256=NewRootDeleteActionWithOptions/1/1/1,Invokes/1/1/1;261=Join/1/1/1,NewRootDeleteSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;267=NewDeleteActionWithOptions/1/1/1,Invokes/1/1/1;272=Join/1/1/1,NewDeleteSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;305=NewRootGetAction/1/1/1,Invokes/1/1/1;310=Join/1/1/1,NewRootGetSubresourceAction/1/1/1,Invokes/1/1/1;316=NewGetAction/1/1/1,Invokes/1/1/1;321=Join/1/1/1,NewGetSubresourceAction/1/1/1,Invokes/1/1/1;345=NewRootListAction/1/1/1,Invokes/1/1/1;350=NewListAction/1/1/1,Invokes/1/1/1;392=NewRootWatchAction/1/1/1,InvokesWatch/1/1/1;396=NewWatchAction/1/1/1,InvokesWatch/1/1/1;410=NewRootPatchAction/1/1/1,Invokes/1/1/1;415=NewRootPatchSubresourceAction/1/1/1,Invokes/1/1/1;420=NewPatchAction/1/1/1,Invokes/1/1/1;425=NewPatchSubresourceAction/1/1/1,Invokes/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.metadata;

using static global::go.k8s.io.client_go.metadata.fake_package;
using context = global::go.context_package;
using metadata = global::go.k8s.io.client_go.metadata_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("fake", ImportPath = "k8s.io/client-go/metadata/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct metadataResourceClient {}
    public partial interface MetadataClient {}
    [GoBoxViews] public partial struct FakeMetadataClient {}
    // </TypeAccessibility>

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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadata() => builtin.initPackage(typeof(global::go.k8s.io.client_go.metadata_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fake_package.FakeMetadataClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeMetadataClient;
[GoMethodHost(typeof(fake_package.metadataResourceClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛmetadataResourceClient;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeMetadataClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static testing.ObjectTracker Tracker(this ref FakeMetadataClient c) => fake_package.Tracker⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metadata.Getter Resource(this ж<FakeMetadataClient> Ꮡc, schema.GroupVersionResource resource) => fake_package.Resource⁔(Ꮡc, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsWatchListSemanticsUnSupported(this ref FakeMetadataClient c) => fake_package.IsWatchListSemanticsUnSupported⁔(ref c);
}
partial class fakeᴛmetadataResourceClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static metadata.ResourceInterface Namespace(this ref metadataResourceClient c, @string ns) => fake_package.Namespace⁔(ref c, ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) CreateFake(this ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> Ꮡobj, metav1.CreateOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.CreateFake⁔(ref c, Ꮡobj, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) UpdateFake(this ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> Ꮡobj, metav1.UpdateOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.UpdateFake⁔(ref c, Ꮡobj, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) UpdateStatus(this ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> Ꮡobj, metav1.UpdateOptions opts) => fake_package.UpdateStatus⁔(ref c, Ꮡobj, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Delete(this ref metadataResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Delete⁔(ref c, ctx, name, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error DeleteCollection(this ref metadataResourceClient c, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOptions) => fake_package.DeleteCollection⁔(ref c, ctx, opts, listOptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) Get(this ref metadataResourceClient c, context.Context ctx, @string name, metav1.GetOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Get⁔(ref c, ctx, name, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadataList>, error) List(this ref metadataResourceClient c, context.Context ctx, metav1.ListOptions opts) => fake_package.List⁔(ref c, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) Watch(this ref metadataResourceClient c, context.Context ctx, metav1.ListOptions opts) => fake_package.Watch⁔(ref c, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) Patch(this ref metadataResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Patch⁔(ref c, ctx, name, pt, data, opts, subresourcesʗp);
}
// </MethodForwarders>
