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
using modes = go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using reflect = go.reflect_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package;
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
[assembly: GoImplement<defaultMetaFactory, metaFactory>(Pointer = true)]
[assembly: GoImplement<frameReader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<framer, go.k8s.io.apimachinery.pkg.runtime_package.Framer>]
[assembly: GoImplement<serializer, Serializer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package.UnstructuredList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.RawExtension))]
[assembly: GoFieldAccess(typeof(options))]
[assembly: GoFieldAccess(typeof(serializer))]
[assembly: GoFieldAccess(typeof(transcoder))]
[assembly: GoFieldAccess(typeof(transcoders))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/cbor.go", "cbor.cs", "ADRagoaClIIACh4ACRqCgr6CgrqCggAKFpiipqLKgoKClNaCAAIigqaCpoKAgraCgoKUgriCgqaogoKUgoKUgpSogoKGlJSuooCCgqIAASaCgoKCgoKmgoKCgoKUgoKCgqyCgoKCpoKClIKCppSCgsS2toKmhoKIlKa2goKCgqaCpqaCgpSCpqaCgqaCpoKCgpSmgpSCpoKCpoKCpoKCuAACEJSCqII=", "82-84:1;91-93:1;98-100:1;216-286:1", "", "351=NewSerializer/1/3/4,Strict/1/1/5,NewSerializer/2/3/5,NewFramer/1/1/7,Transcode/1/1/8,NewSerializer/3/3/8", "", "201:67,202:17")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/collections.go", "collections.cs", "ACtOgoKClIKUgpSCgpSogoKClIKCAAESgoKogoKUgpSCgoKWgoKUgpaClIKClAACGoKClIKUgoKUAAcQgpSC7saAgqSCgpSAgqSCgqam3IIABxqCgqaAgraCgoKmpoKCggABEIKSgpS4gIK2goCCpIKAgqSCgriCuKaCgIKkgIKkAAUWgqiCAAIsgpaCpoKmgqaCprg=", "146-148:1;153-170:2;174-176:3;181-183:4;222-227:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/framer.go", "framer.cs", "ABo6gqbIgtyEAAgUgoaCgoKUgq6CgqaGgqamgg==", "", "", "37=NewDecoder/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/raw.go", "raw.cs", "ACA8lIKUgoaUgoKUgqaClIKGlIKClIK4goKmgu4ACRaigoKCgqaCgoL2ooSqgoKUlIKCgriUgoKCgpSSgoKmyoKClIbGgoKCgoKClMKCgoKCgoCCpIKAgrbGgoKClJKClMaCgoKUkoKCpsaKgoKCgpSUgoKUkoKCpsa2", "134-141:1;145-153:2;163-178:3;185-190:4;197-204:5;223-230:6", "", "33=TypeFor/1/2/1,TypeFor/2/2/18")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using static global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package;
using io = global::go.io_package;
using modes = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using reflect = global::go.reflect_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("cbor", ImportPath = "k8s.io/apimachinery/pkg/runtime/serializer/cbor")]
public static partial class cbor_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface metaFactory {}
    internal partial struct cborMapEntry {}
    internal partial struct defaultMetaFactory {}
    internal partial struct frameReader {}
    internal partial struct framer {}
    [GoLocalName("fieldTranscoder")] internal partial struct getTranscoderLocked_fieldTranscoder {}
    [GoBoxViews] internal partial struct serializer {}
    internal partial struct transcoder {}
    [GoBoxViews] internal partial struct transcoders {}
    public partial interface Serializer {}
    public partial struct options {}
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
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸfxamackerꓸcborꓸv2() => builtin.initPackage(typeof(github.com.fxamacker.cbor.v2.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸinternalꓸmodes() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸrecognizer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸmaps() => builtin.initPackage(typeof(maps_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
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
[GoMethodHost(typeof(cbor_package.defaultMetaFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛdefaultMetaFactory;
[GoMethodHost(typeof(cbor_package.frameReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛframeReader;
[GoMethodHost(typeof(cbor_package.framer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛframer;
[GoMethodHost(typeof(cbor_package.serializer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛserializer;
[GoMethodHost(typeof(cbor_package.transcoders)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cborᴛtranscoders;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class cborᴛdefaultMetaFactory {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<schema.GroupVersionKind>, error) Interpret(this ref defaultMetaFactory mf, slice<byte> data) => cbor_package.Interpret⁔(ref mf, data);
}
partial class cborᴛframeReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this ref frameReader fr, slice<byte> dst) => cbor_package.Read⁔(ref fr, dst);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref frameReader fr) => cbor_package.Close⁔(ref fr);
}
partial class cborᴛframer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static io.ReadCloser NewFrameReader(this framer _, io.ReadCloser rc) => cbor_package.NewFrameReader⁔(_, rc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static io.Writer NewFrameWriter(this framer _, io.Writer w) => cbor_package.NewFrameWriter⁔(_, w);
}
partial class cborᴛserializer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void @private(this serializer _) => cbor_package.private⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Identifier Identifier(this ref serializer s) => cbor_package.Identifier⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Encode(this ref serializer s, runtime.Object obj, io.Writer w) => cbor_package.Encode⁔(ref s, obj, w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error EncodeNondeterministic(this ref serializer s, runtime.Object obj, io.Writer w) => cbor_package.EncodeNondeterministic⁔(ref s, obj, w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error encode(this ref serializer s, modes.EncMode mode, runtime.Object obj, io.Writer w) => cbor_package.encode⁔(ref s, mode, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (error strict, error lax) unmarshal(this ж<serializer> Ꮡs, slice<byte> data, any into) => cbor_package.unmarshal⁔(Ꮡs, data, into);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(this ж<serializer> Ꮡs, slice<byte> data, ж<schema.GroupVersionKind> Ꮡgvk, runtime.Object into) => cbor_package.Decode⁔(Ꮡs, data, Ꮡgvk, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool ok, bool unknown, error err) RecognizesData(this ref serializer s, slice<byte> data) => cbor_package.RecognizesData⁔(ref s, data);
}
partial class cborᴛtranscoders {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static transcoder getTranscoder(this ж<transcoders> Ꮡts, reflect.Type rt) => cbor_package.getTranscoder⁔(Ꮡts, rt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<transcoder> getTranscoderLocked(this ж<transcoders> Ꮡts, reflect.Type rt) => cbor_package.getTranscoderLocked⁔(Ꮡts, rt);
}
// </MethodForwarders>
