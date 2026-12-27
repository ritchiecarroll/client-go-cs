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
using dynamic = go.k8s.io.client_go.dynamic_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = go.k8s.io.client_go.testing_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using unstructured = go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.dynamic.fake_package;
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
[assembly: GoImplement<FakeDynamicClient, go.k8s.io.client_go.dynamic_package.Interface>(Pointer = true)]
[assembly: GoImplement<FakeDynamicClient, go.k8s.io.client_go.testing_package.FakeClient>(Pointer = true)]
[assembly: GoImplement<dynamicResourceClient, go.k8s.io.client_go.dynamic_package.NamespaceableResourceInterface>(Pointer = true)]
[assembly: GoImplement<dynamicResourceClient, go.k8s.io.client_go.dynamic_package.ResourceInterface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime_package.Scheme, go.k8s.io.client_go.testing_package.ObjectScheme>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.CreateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteCollectionActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.ListActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.WatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(FakeDynamicClient))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package.UnstructuredList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ApplyOptions))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/dynamic/fake/simple.go", "simple.cs", "AC5KsoKCgpSCgpSmgoKmgoKClIKCuKoAAxKCgoKUgoKmgoKUloKCpoKmgoKCgriCgqKCgpSCgoKClKYAECqCloKmoqaCpoKCgqaigoKUyIKCgpSC2MiCgoKUgtqClIKmgoKUpqKCgpTI2MjagpSCpoKClKaCgoKUyMqClIKmgoKUpqKClMjYyNimgoKUgraCuKaigoKUyNjI2IKUgqaCgpSmgoKUgpSCgpTIyoKmgoKmgoKUgoKmgoKCgoKCgoKClIKmpoKClLi4qKKCgpTIyMjKgpSCpoKClKiygoKUyoKUyMjIyoKUgqaCgpSmgqaClIKCgqaUpqKqgoKmgoKCgpSCgpQ=", "116-128:1", "", "184=NewRootCreateActionWithOptions/1/1/1,Invokes/1/1/1;195=Join/1/1/1,NewRootCreateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;201=NewCreateActionWithOptions/1/1/1,Invokes/1/1/1;212=Join/1/1/1,NewCreateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;239=NewRootUpdateActionWithOptions/1/1/1,Invokes/1/1/1;244=Join/1/1/1,NewRootUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;250=NewUpdateActionWithOptions/1/1/1,Invokes/1/1/1;255=Join/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;280=NewRootUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;285=NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;310=NewRootDeleteActionWithOptions/1/1/1,Invokes/1/1/1;315=Join/1/1/1,NewRootDeleteSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;321=NewDeleteActionWithOptions/1/1/1,Invokes/1/1/1;326=Join/1/1/1,NewDeleteSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;359=NewRootGetActionWithOptions/1/1/1,Invokes/1/1/1;364=Join/1/1/1,NewRootGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;370=NewGetActionWithOptions/1/1/1,Invokes/1/1/1;375=Join/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;406=NewRootListActionWithOptions/1/1/1,Invokes/1/1/1;411=NewListActionWithOptions/1/1/1,Invokes/1/1/1;456=NewRootWatchActionWithOptions/1/1/1,InvokesWatch/1/1/1;460=NewWatchActionWithOptions/1/1/1,InvokesWatch/1/1/1;474=NewRootPatchActionWithOptions/1/1/1,Invokes/1/1/1;479=NewRootPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;484=NewPatchActionWithOptions/1/1/1,Invokes/1/1/1;489=NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;524=NewRootPatchActionWithOptions/1/1/1,Invokes/1/1/1;529=NewRootPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;534=NewPatchActionWithOptions/1/1/1,Invokes/1/1/1;539=NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.dynamic;

using static global::go.k8s.io.client_go.dynamic.fake_package;
using context = global::go.context_package;
using dynamic = global::go.k8s.io.client_go.dynamic_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("fake", ImportPath = "k8s.io/client-go/dynamic/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct dynamicResourceClient {}
    [GoBoxViews] public partial struct FakeDynamicClient {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamic() => builtin.initPackage(typeof(global::go.k8s.io.client_go.dynamic_package));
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
[GoMethodHost(typeof(fake_package.FakeDynamicClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeDynamicClient;
[GoMethodHost(typeof(fake_package.dynamicResourceClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛdynamicResourceClient;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeDynamicClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static testing.ObjectTracker Tracker(this ref FakeDynamicClient c) => fake_package.Tracker⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static dynamic.NamespaceableResourceInterface Resource(this ж<FakeDynamicClient> Ꮡc, schema.GroupVersionResource resource) => fake_package.Resource⁔(Ꮡc, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsWatchListSemanticsUnSupported(this ref FakeDynamicClient c) => fake_package.IsWatchListSemanticsUnSupported⁔(ref c);
}
partial class fakeᴛdynamicResourceClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static dynamic.ResourceInterface Namespace(this ref dynamicResourceClient c, @string ns) => fake_package.Namespace⁔(ref c, ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) Create(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.CreateOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Create⁔(ref c, ctx, Ꮡobj, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) Update(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.UpdateOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Update⁔(ref c, ctx, Ꮡobj, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) UpdateStatus(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.UpdateOptions opts) => fake_package.UpdateStatus⁔(ref c, ctx, Ꮡobj, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Delete(this ref dynamicResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Delete⁔(ref c, ctx, name, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error DeleteCollection(this ref dynamicResourceClient c, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOptions) => fake_package.DeleteCollection⁔(ref c, ctx, opts, listOptions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) Get(this ref dynamicResourceClient c, context.Context ctx, @string name, metav1.GetOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Get⁔(ref c, ctx, name, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.UnstructuredList>, error) List(this ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions opts) => fake_package.List⁔(ref c, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) Watch(this ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions opts) => fake_package.Watch⁔(ref c, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) Patch(this ref dynamicResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Patch⁔(ref c, ctx, name, pt, data, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) Apply(this ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> Ꮡobj, metav1.ApplyOptions optionsʗp, params ꓸꓸꓸstring subresourcesʗp) => fake_package.Apply⁔(ref c, ctx, name, Ꮡobj, optionsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<unstructured.Unstructured>, error) ApplyStatus(this ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> Ꮡobj, metav1.ApplyOptions options) => fake_package.ApplyStatus⁔(ref c, ctx, name, Ꮡobj, options);
}
// </MethodForwarders>
