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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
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
[assembly: GoImplement<RawSerializer, go.k8s.io.apimachinery.pkg.runtime_package.Serializer>(Pointer = true)]
[assembly: GoImplement<Serializer, go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package.RecognizingDecoder>(Pointer = true)]
[assembly: GoImplement<Serializer, go.k8s.io.apimachinery.pkg.runtime_package.EncoderWithAllocator>(Pointer = true)]
[assembly: GoImplement<Serializer, go.k8s.io.apimachinery.pkg.runtime_package.Serializer>(Pointer = true)]
[assembly: GoImplement<errNotMarshalable, error>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.Unknown))]
[assembly: GoFieldAccess(typeof(streamingListData))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/protobuf/collections.go", "collections.cs", "ACRAgoKCgoKCAAESsoKClIKCloKClIKWgoKWgpSEgpSCgpSCggAOLNSChIKCgoKUgoKUpqKCgpaWgqbEhIKCgpaCgoKCpqiCqIKCgoKCgpSC", "130-132:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/protobuf/protobuf.go", "protobuf.cs", "ACdW3oLWggAHEoKCrIKsggASLoKCAAMUgoKWpKamgoKAgraClICCgoKUtoKClIKCloKClKSkiILqgpSCpqqCqIKmooCCpKaChIKUlIKUgoKCgpSCgrSC/oKChLiYgoKUgoKmlIKogoKUlIKUgoKmlIK4uoKogqiigpaClIKCABY+goaCAAIQggAKGgADFKKCpoSUlIKUgIKCgoKCtoKUgoKWgoKUpKSIgsiClIKmqKSCgqaCgpaCgpSClKiCqoKmooCCpKaCgqbEgoKCgoKCloKCgpSClKyihIKUmIKClJSCgpSqgoKUlIKClKiCgpS2uoKo3IKogg==", "195-195:1;464-464:1", "", "54=Error/1/1/4;210=GroupVersion/1/1/3,String/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using static global::go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
using io = global::go.io_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("protobuf", ImportPath = "k8s.io/apimachinery/pkg/runtime/serializer/protobuf")]
public static partial class protobuf_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface bufferedMarshaller {}
    internal partial interface bufferedReverseMarshaller {}
    internal partial interface sizer {}
    internal partial interface unbufferedMarshaller {}
    internal partial interface unmarshaler {}
    internal partial struct errNotMarshalable {}
    [GoBoxViews] internal partial struct streamingListData {}
    public partial struct RawSerializer {}
    public partial struct Serializer {}
    public partial struct SerializerOptions {}
    public partial struct lengthDelimitedFramer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸrecognizer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸframer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.framer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(protobuf_package.RawSerializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protobufᴛRawSerializer;
[GoMethodHost(typeof(protobuf_package.Serializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protobufᴛSerializer;
[GoMethodHost(typeof(protobuf_package.errNotMarshalable)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protobufᴛerrNotMarshalable;
[GoMethodHost(typeof(protobuf_package.lengthDelimitedFramer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protobufᴛlengthDelimitedFramer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protobufᴛRawSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(this ж<RawSerializer> Ꮡs, slice<byte> originalData, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) => protobuf_package.Decode⁔(Ꮡs, originalData, Ꮡgvk, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w) => protobuf_package.Encode⁔(Ꮡs, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EncodeWithAllocator(this ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.EncodeWithAllocator⁔(Ꮡs, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encode(this ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.encode⁔(Ꮡs, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error doEncode(this ref RawSerializer s, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.doEncode⁔(ref s, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Identifier Identifier(this ref RawSerializer s) => protobuf_package.Identifier⁔(ref s);
}
partial class protobufᴛSerializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(this ref Serializer s, slice<byte> originalData, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) => protobuf_package.Decode⁔(ref s, originalData, Ꮡgvk, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EncodeWithAllocator(this ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.EncodeWithAllocator⁔(Ꮡs, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w) => protobuf_package.Encode⁔(Ꮡs, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error encode(this ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.encode⁔(Ꮡs, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error doEncode(this ref Serializer s, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) => protobuf_package.doEncode⁔(ref s, obj, w, memAlloc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Identifier Identifier(this ref Serializer s) => protobuf_package.Identifier⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, bool, error) RecognizesData(this ref Serializer s, slice<byte> data) => protobuf_package.RecognizesData⁔(ref s, data);
}
partial class protobufᴛerrNotMarshalable {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this errNotMarshalable e) => protobuf_package.Error⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static metav1.Status Status(this errNotMarshalable e) => protobuf_package.Status⁔(e);
}
partial class protobufᴛlengthDelimitedFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Writer NewFrameWriter(this lengthDelimitedFramer _, io.Writer w) => protobuf_package.NewFrameWriter⁔(_, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.ReadCloser NewFrameReader(this lengthDelimitedFramer _, io.ReadCloser r) => protobuf_package.NewFrameReader⁔(_, r);
}
// </MethodForwarders>
