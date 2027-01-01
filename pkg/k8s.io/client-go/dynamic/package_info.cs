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
using unstructured = go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.dynamic_package;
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
[assembly: GoImplement<DynamicClient, Interface>(Pointer = true)]
[assembly: GoImplement<basicNegotiatedSerializer, go.k8s.io.apimachinery.pkg.runtime_package.NegotiatedSerializer>]
[assembly: GoImplement<dynamicResourceClient, NamespaceableResourceInterface>(Pointer = true)]
[assembly: GoImplement<dynamicResourceClient, ResourceInterface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.serializer.json_package.jsonFramer, go.k8s.io.apimachinery.pkg.runtime_package.Framer>]
[assembly: GoImplement<permissiveTyper, go.k8s.io.apimachinery.pkg.runtime_package.ObjectTyper>]
[assembly: GoImplement<unstructuredCreater, go.k8s.io.apimachinery.pkg.runtime_package.ObjectCreater>]
[assembly: GoImplement<unstructuredTyper, go.k8s.io.apimachinery.pkg.runtime_package.ObjectTyper>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(DynamicClient))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.rest_package.Config))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/dynamic/interface.go", "interface.cs", "ADp0goKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/dynamic/scheme.go", "scheme.cs", "ACE6goKUlIKCpoIADh6CAA4W7oKmgu6C7oKCgpSCgu6CgoKUgpSmggAGFIKCgpSClKaC", "", "", "46=NewSerializerWithOptions/1/3/6,NewSerializerWithOptions/2/3/7,NewSerializerWithOptions/3/3/10;62=NewSerializer/1/2/4,Transcode/1/1/6,NewSerializer/2/2/6,NewFramer/1/1/7")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/dynamic/simple.go", "simple.cs", "ADBOmIKUgoKCgoK4goKUqIKqgoKClKyClIKClKqCgoKUgoKUAAgSgqaCgoKmsoKCgoKUgoKmgIK2goCMtqaygoKUgoKUgqaCjKamooKClIKClIKmgoymprKClIKmiqaygqaMprKClICCpIKAiqSmooCCpIKAiqSmooKClKqygpSAgqSCgIykprKClIKUgoKUgoLGlIKCpoKIlKaCpqKAgqSCgoKCpqaCgoKUlJSClJSCpg==", "", "", "143=Post/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SpecificallyVersionedParams/1/1/4,Do/1/1/5,Into/1/1/5;168=Put/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SpecificallyVersionedParams/1/1/4,Do/1/1/5,Into/1/1/5;191=Put/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SpecificallyVersionedParams/1/1/4,Do/1/1/5,Into/1/1/5;209=Delete/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,Do/1/1/4;221=Delete/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SpecificallyVersionedParams/1/1/4,Do/1/1/5;239=Get/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,SpecificallyVersionedParams/1/1/3,Do/1/1/4,Into/1/1/4;256=Get/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,SpecificallyVersionedParams/1/1/3,Do/1/1/4,Into/1/1/4;270=SpecificallyVersionedParams/1/1/1,Watch/1/1/2;287=Patch/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SpecificallyVersionedParams/1/1/4,Do/1/1/5,Into/1/1/5;323=makeURLSegments/1/1/1,AbsPath/1/1/1,SpecificallyVersionedParams/1/1/2,Do/1/1/3,Into/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.dynamic_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("dynamic", ImportPath = "k8s.io/client-go/dynamic")]
public static partial class dynamic_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct basicNegotiatedSerializer {}
    internal partial struct dynamicResourceClient {}
    internal partial struct permissiveTyper {}
    internal partial struct unstructuredCreater {}
    internal partial struct unstructuredTyper {}
    public partial interface Interface {}
    public partial interface NamespaceableResourceInterface {}
    public partial interface ResourceInterface {}
    public partial struct DynamicClient {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcbor() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeatures() => builtin.initPackage(typeof(global::go.k8s.io.client_go.features_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸapply() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.apply_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(dynamic_package.DynamicClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛDynamicClient;
[GoMethodHost(typeof(dynamic_package.basicNegotiatedSerializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛbasicNegotiatedSerializer;
[GoMethodHost(typeof(dynamic_package.dynamicResourceClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛdynamicResourceClient;
[GoMethodHost(typeof(dynamic_package.permissiveTyper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛpermissiveTyper;
[GoMethodHost(typeof(dynamic_package.unstructuredCreater)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛunstructuredCreater;
[GoMethodHost(typeof(dynamic_package.unstructuredTyper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class dynamicᴛunstructuredTyper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class dynamicᴛDynamicClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NamespaceableResourceInterface Resource(this ж<DynamicClient> Ꮡc, schema.GroupVersionResource resource) => dynamic_package.Resource⁔(Ꮡc, resource);
}
partial class dynamicᴛbasicNegotiatedSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<runtime.SerializerInfo> SupportedMediaTypes(this basicNegotiatedSerializer s) => dynamic_package.SupportedMediaTypes⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Encoder EncoderForVersion(this basicNegotiatedSerializer s, runtime.Encoder encoder, runtime.GroupVersioner gv) => dynamic_package.EncoderForVersion⁔(s, encoder, gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Decoder DecoderToVersion(this basicNegotiatedSerializer s, runtime.Decoder decoder, runtime.GroupVersioner gv) => dynamic_package.DecoderToVersion⁔(s, decoder, gv);
}
partial class dynamicᴛdynamicResourceClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceInterface Namespace(this ref dynamicResourceClient c, @string ns) => dynamic_package.Namespace⁔(ref c, ns);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Create(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.CreateOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Create⁔(ref c, ctx, Ꮡobj, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Update(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.UpdateOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Update⁔(ref c, ctx, Ꮡobj, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) UpdateStatus(this ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> Ꮡobj, metav1.UpdateOptions optsʗp) => dynamic_package.UpdateStatus⁔(ref c, ctx, Ꮡobj, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Delete(this ref dynamicResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Delete⁔(ref c, ctx, name, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error DeleteCollection(this ref dynamicResourceClient c, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptionsʗp) => dynamic_package.DeleteCollection⁔(ref c, ctx, optsʗp, listOptionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Get(this ref dynamicResourceClient c, context.Context ctx, @string name, metav1.GetOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Get⁔(ref c, ctx, name, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.UnstructuredList>, error) List(this ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions optsʗp) => dynamic_package.List⁔(ref c, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (watch.Interface, error) Watch(this ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions optsʗp) => dynamic_package.Watch⁔(ref c, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Patch(this ref dynamicResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Patch⁔(ref c, ctx, name, pt, data, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Apply(this ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> Ꮡobj, metav1.ApplyOptions opts, params ꓸꓸꓸstring subresourcesʗp) => dynamic_package.Apply⁔(ref c, ctx, name, Ꮡobj, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) ApplyStatus(this ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> Ꮡobj, metav1.ApplyOptions opts) => dynamic_package.ApplyStatus⁔(ref c, ctx, name, Ꮡobj, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> makeURLSegments(this ref dynamicResourceClient c, @string name) => dynamic_package.makeURLSegments⁔(ref c, name);
}
partial class dynamicᴛpermissiveTyper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, bool, error) ObjectKinds(this permissiveTyper t, runtime.Object obj) => dynamic_package.ObjectKinds⁔(t, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Recognizes(this permissiveTyper t, schema.GroupVersionKind gvk) => dynamic_package.Recognizes⁔(t, gvk);
}
partial class dynamicᴛunstructuredCreater {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) New(this unstructuredCreater c, schema.GroupVersionKind kind) => dynamic_package.New⁔(c, kind);
}
partial class dynamicᴛunstructuredTyper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<schema.GroupVersionKind>, bool, error) ObjectKinds(this unstructuredTyper t, runtime.Object obj) => dynamic_package.ObjectKinds⁔(t, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Recognizes(this unstructuredTyper t, schema.GroupVersionKind gvk) => dynamic_package.Recognizes⁔(t, gvk);
}
// </MethodForwarders>
