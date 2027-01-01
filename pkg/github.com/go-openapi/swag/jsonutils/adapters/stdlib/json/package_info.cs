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
global using jsonꓸToken = object;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using iter = go.iter_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_openapi.swag.jsonutils.adapters.stdlib.json_package;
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
[assembly: GoImplement<Adapter, go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package.Adapter>(Pointer = true)]
[assembly: GoImplement<MapSlice, go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package.OrderedMap>(Pointer = true)]
[assembly: GoImplement<bytesReader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<jsonError, error>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Adapter))]
[assembly: GoFieldAccess(typeof(bytesReader))]
[assembly: GoFieldAccess(typeof(jlexer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/adapter.go", "adapter.cs", "ABQkgtzeopTKgqaCpoKCkpSUpoKCgqaElKaUpoKUrIKCpqaCqrKClKaClKaCgoCAgICCgpSmgpSUxLSQlA==", "114-130:1", "", "39=buildOptions/1/1/1")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/lexer.go", "lexer.cs", "ABYqgoKUgqamgpSkpKSkpKTIgoKCpgAMIKioABE2goKmgoKmgoKUgoKUpoKUppSCuqaUpoKCgoKChKaCpoKmgqiCgqaCgpSmqIKCpqaCpoKCpoKCpoKmpoKCppSmgoKmgoKUpoKUrJSCgsbYgoKmgoK4goKmlJSCgoKmpoKCpqaUyIKCpoKClKamgoKmgoKUpqiCgoKCpoKmpoKCgoKU")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/options.go", "options.cs", "AA8sgoKmqIKCpgACFIKClA==", "47-51:1")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/ordered_map.go", "ordered_map.cs", "AA4cuoKSgoLcgoKUpoKElIKmgICQgoKClJSCkJSUpoCAgIKCkJSogqaCgpKUlKyCpoKmooKkgqSCppSmooKUpoKUppSClKaUgoKmpqKClKaCgqaUgpSCppSCpgAHGKKCmIKUpraigpSCpoKmooKUpoKCppSCpoKCpgACEKKCpoKUlKamppSmlIKUgqimpILIpIKm", "20-26:1;45-53:1;60-62:2")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/pool.go", "pool.cs", "AAwYgoKCmIIAAhCCqIKmgoKC")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/register.go", "register.cs", "AA0aooKClNqClNyC", "22-27:1", "", "21=PkgPath/1/1/2,Name/1/1/2,Sprintf/1/1/2")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/adapters/stdlib/json/writer.go", "writer.cs", "ABEigoKUqIKClKaCgpSmgoKUgoKmpoKClLaUgoKWlIKCqIKCpqaCgqaC")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using static go.github.com.go_openapi.swag.jsonutils.adapters.stdlib.json_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using iter = go.iter_package;

[GoPackage("json", ImportPath = "github.com/go-openapi/swag/jsonutils/adapters/stdlib/json")]
public static partial class json_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct bytesReader {}
    internal partial struct jlexer {}
    internal partial struct jwriter {}
    [GoMemberRecord("Token", GoMemberFact.Descriptor, typeof(go.encoding.json_package.Tokenᴅ))] internal partial struct token {}
    internal partial struct tokenKind {}
    public partial struct Adapter {}
    public partial struct MapItem {}
    public partial struct MapSlice {}
    public partial struct jsonError {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸconv() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.conv_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸjsonutilsꓸadaptersꓸifaces() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸpools() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.pools_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸtypeutils() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.typeutils_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(json_package.Adapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛAdapter;
[GoMethodHost(typeof(json_package.MapItem)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛMapItem;
[GoMethodHost(typeof(json_package.MapSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛMapSlice;
[GoMethodHost(typeof(json_package.bytesReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛbytesReader;
[GoMethodHost(typeof(json_package.jlexer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛjlexer;
[GoMethodHost(typeof(json_package.jsonError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛjsonError;
[GoMethodHost(typeof(json_package.jwriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛjwriter;
[GoMethodHost(typeof(json_package.options)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛoptions;
[GoMethodHost(typeof(json_package.token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛtoken;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonᴛAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Marshal(this ref Adapter a, any value) => json_package.Marshal⁔(ref a, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Adapter a, slice<byte> data, any value) => json_package.Unmarshal⁔(ref a, data, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) OrderedMarshal(this ж<Adapter> Ꮡa, ifaces.Ordered value) => json_package.OrderedMarshal⁔(Ꮡa, value);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error OrderedUnmarshal(this ref Adapter a, slice<byte> data, ifaces.SetOrdered value) => json_package.OrderedUnmarshal⁔(ref a, data, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ifaces.OrderedMap NewOrderedMap(this ref Adapter a, nint capacity) => json_package.NewOrderedMap⁔(ref a, capacity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Redeem(this ж<Adapter> Ꮡa) => json_package.Redeem⁔(Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Adapter a) => json_package.Reset⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void orderedMarshal(this ж<Adapter> Ꮡa, ж<jwriter> Ꮡw, ifaces.Ordered value, nint depth) => json_package.orderedMarshal⁔(Ꮡa, Ꮡw, value, depth);
}
partial class jsonᴛMapItem {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void marshalJSON(this MapItem s, ж<jwriter> Ꮡw, nint depth) => json_package.marshalJSON⁔(s, Ꮡw, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unmarshalKeyValue(this ref MapItem s, ж<jlexer> Ꮡin) => json_package.unmarshalKeyValue⁔(ref s, Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<any> unmarshalArray(this ref MapItem s, ж<jlexer> Ꮡin) => json_package.unmarshalArray⁔(ref s, Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any asInterface(this ref MapItem s, ж<jlexer> Ꮡin) => json_package.asInterface⁔(ref s, Ꮡin);
}
partial class jsonᴛMapSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq2<@string, any> OrderedItems(this MapSlice s) => json_package.OrderedItems⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetOrderedItems(this ref MapSlice s, iter.Seq2<@string, any> items) => json_package.SetOrderedItems⁔(ref s, items);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this MapSlice s) => json_package.MarshalJSON⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) OrderedMarshalJSON(this MapSlice s) => json_package.OrderedMarshalJSON⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<MapSlice> Ꮡs, slice<byte> data) => json_package.UnmarshalJSON⁔(Ꮡs, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error OrderedUnmarshalJSON(this ж<MapSlice> Ꮡs, slice<byte> data) => json_package.OrderedUnmarshalJSON⁔(Ꮡs, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error orderedUnmarshalJSON(this ж<MapSlice> Ꮡs, slice<byte> data, nint maxDepth) => json_package.orderedUnmarshalJSON⁔(Ꮡs, data, maxDepth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void marshalObject(this MapSlice s, ж<jwriter> Ꮡw, nint depth) => json_package.marshalObject⁔(s, Ꮡw, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void unmarshalObject(this ref MapSlice s, ж<jlexer> Ꮡin) => json_package.unmarshalObject⁔(ref s, Ꮡin);
}
partial class jsonᴛbytesReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Reset(this ref bytesReader b) => json_package.Reset⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this ref bytesReader b, slice<byte> p) => json_package.Read⁔(ref b, p);
}
partial class jsonᴛjlexer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Reset(this ref jlexer l) => json_package.Reset⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Error(this ref jlexer l) => json_package.Error⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetErr(this ref jlexer l, error err) => json_package.SetErr⁔(ref l, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Ok(this ref jlexer l) => json_package.Ok⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static token NextToken(this ref jlexer l) => json_package.NextToken⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static token PeekToken(this ref jlexer l) => json_package.PeekToken⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Skip(this ref jlexer l) => json_package.Skip⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsDelim(this ref jlexer l, byte c) => json_package.IsDelim⁔(ref l, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNull(this ref jlexer l) => json_package.IsNull⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Delim(this ref jlexer l, byte c) => json_package.Delim⁔(ref l, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Null(this ref jlexer l) => json_package.Null⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Number(this ref jlexer l) => json_package.Number⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Bool(this ref jlexer l) => json_package.Bool⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref jlexer l) => json_package.String⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static token fetchToken(this ref jlexer l) => json_package.fetchToken⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Action setBuf(this ref jlexer l, slice<byte> data) => json_package.setBuf⁔(ref l, data);
}
partial class jsonᴛjsonError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this jsonError e) => json_package.Error⁔(e);
}
partial class jsonᴛjwriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Reset(this ref jwriter w) => json_package.Reset⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetErr(this ref jwriter w, error err) => json_package.SetErr⁔(ref w, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RawString(this ref jwriter w, @string s) => json_package.RawString⁔(ref w, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Raw(this ref jwriter w, slice<byte> b, error err) => json_package.Raw⁔(ref w, b, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RawByte(this ref jwriter w, byte c) => json_package.RawByte⁔(ref w, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void String(this ref jwriter w, @string s) => json_package.String⁔(ref w, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) BuildBytes(this ref jwriter w) => json_package.BuildBytes⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setBuf(this ref jwriter w) => json_package.setBuf⁔(ref w);
}
partial class jsonᴛoptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint maxDepth(this options o) => json_package.maxDepth⁔(o);
}
partial class jsonᴛtoken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this token t) => json_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static tokenKind Kind(this token t) => json_package.Kind⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte Delim(this token t) => json_package.Delim⁔(t);
}
// </MethodForwarders>
