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
using io = go.io_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using unstructured = go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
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
[assembly: GoImplement<Serializer, go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package.RecognizingDecoder>(Pointer = true)]
[assembly: GoImplement<Serializer, go.k8s.io.apimachinery.pkg.runtime_package.Serializer>(Pointer = true)]
[assembly: GoImplement<SimpleMetaFactory, MetaFactory>(Pointer = true)]
[assembly: GoImplement<SimpleMetaFactory, MetaFactory>]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<yamlFrameWriter, io_package.Writer>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.Unknown))]
[assembly: GoFieldAccess(typeof(streamEncoder))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/json/collections.go", "collections.cs", "ACVEgoKClIKUgoKUAAISgoKClIKCloKClIKUgoKCloKClIKWgoKUgpQACBaCgoKmhIKogoKmgoK6gqiCqIKmooKClIKClIKCgpSCgqaCgpSmooKClIKClIKUlIKCgpSClJSCpoKmooKClIKCgpSCgqaCgpSClKaigoKUgoKUpoKCgpiCgpI=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/json/json.go", "json.cs", "ACdMgq6CrIIACBSC3IKElAARSoKWgoKUgoKUgpQAAhaigoKCgpSmgoKmgqaCgoKCpoKCgpSCgqyCgoK6gpSkpNiClIKogoKmgoKCgpSoooCCpKaCgoKClIKClIKmgoKClIKUgoKClIKmgqqCprSCgpSmiIKCuIKIgoKUlISUgqiCqIKElKjahKiEqNqCqIQABhKCgpQ=", "", "", "49=identifier/1/1/5;59=FormatBool/1/3/2,FormatBool/2/3/3,FormatBool/3/3/4")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/json/meta.go", "meta.cs", "AB5KAAoWgoyClIKClA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using static global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using io = global::go.io_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;

[GoPackage("json", ImportPath = "k8s.io/apimachinery/pkg/runtime/serializer/json")]
public static partial class json_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct Interpret_findKind {}
    [GoBoxViews] internal partial struct streamEncoder {}
    internal partial struct yamlFrameWriter {}
    public partial interface MetaFactory {}
    public partial struct Serializer {}
    public partial struct SerializerOptions {}
    public partial struct SimpleMetaFactory {}
    public partial struct jsonFramer {}
    public partial struct yamlFramer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸrecognizer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸframer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.framer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸyaml() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸjson() => builtin.initPackage(typeof(sigs.k8s.io.json_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸyaml() => builtin.initPackage(typeof(sigs.k8s.io.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(json_package.Serializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛSerializer;
[GoMethodHost(typeof(json_package.SimpleMetaFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛSimpleMetaFactory;
[GoMethodHost(typeof(json_package.jsonFramer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛjsonFramer;
[GoMethodHost(typeof(json_package.streamEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstreamEncoder;
[GoMethodHost(typeof(json_package.yamlFrameWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛyamlFrameWriter;
[GoMethodHost(typeof(json_package.yamlFramer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛyamlFramer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonᴛSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(this ref Serializer s, slice<byte> originalData, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) => json_package.Decode⁔(ref s, originalData, Ꮡgvk, into);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Encode(this ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w) => json_package.Encode⁔(Ꮡs, obj, w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error doEncode(this ref Serializer s, runtime.Object obj, io.Writer w) => json_package.doEncode⁔(ref s, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsStrict(this ref Serializer s) => json_package.IsStrict⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<error> strictErrs, error err) unmarshal(this ref Serializer s, runtime.Object into, slice<byte> data, slice<byte> originalData) => json_package.unmarshal⁔(ref s, into, data, originalData);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Identifier Identifier(this ref Serializer s) => json_package.Identifier⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool ok, bool unknown, error err) RecognizesData(this ref Serializer s, slice<byte> data) => json_package.RecognizesData⁔(ref s, data);
}
partial class jsonᴛSimpleMetaFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<schema.GroupVersionKind>, error) Interpret(this SimpleMetaFactory _, slice<byte> data) => json_package.Interpret⁔(_, data);
}
partial class jsonᴛjsonFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Writer NewFrameWriter(this jsonFramer _, io.Writer w) => json_package.NewFrameWriter⁔(_, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.ReadCloser NewFrameReader(this jsonFramer _, io.ReadCloser r) => json_package.NewFrameReader⁔(_, r);
}
partial class jsonᴛstreamEncoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encodeList(this ref streamEncoder e, metav1.TypeMeta typeMeta, metav1.ListMeta listMeta, slice<runtime.Object> items) => json_package.encodeList⁔(ref e, typeMeta, listMeta, items);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ encodeItemsObjectSlice(this ref streamEncoder e, slice<runtime.Object> items) => json_package.encodeItemsObjectSlice⁔(ref e, items);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encodeUnstructuredList(this ref streamEncoder e, ж<unstructured.UnstructuredList> Ꮡlist) => json_package.encodeUnstructuredList⁔(ref e, Ꮡlist);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ encodeItemsUnstructuredSlice(this ref streamEncoder e, slice<unstructured.Unstructured> items, slice<byte> suffix) => json_package.encodeItemsUnstructuredSlice⁔(ref e, items, suffix);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ encodeKeyValuePair(this ref streamEncoder e, @string key, any value, slice<byte> suffix) => json_package.encodeKeyValuePair⁔(ref e, key, value, suffix);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encodeValue(this ref streamEncoder e, any value, slice<byte> suffix) => json_package.encodeValue⁔(ref e, value, suffix);
}
partial class jsonᴛyamlFrameWriter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint n, error err) Write(this yamlFrameWriter w, slice<byte> data) => json_package.Write⁔(w, data);
}
partial class jsonᴛyamlFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Writer NewFrameWriter(this yamlFramer _, io.Writer w) => json_package.NewFrameWriter⁔(_, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.ReadCloser NewFrameReader(this yamlFramer _, io.ReadCloser r) => json_package.NewFrameReader⁔(_, r);
}
// </MethodForwarders>
