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
using io = go.io_package;
using json = go.encoding.json_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.json.@internal.golang.encoding.json_package;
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
[assembly: GoTypeAlias("Delim", "go.encoding.json_package.Delim")]
[assembly: GoTypeAlias("InvalidUnmarshalError", "go.encoding.json_package.InvalidUnmarshalError")]
[assembly: GoTypeAlias("Number", "go.encoding.json_package.Number")]
[assembly: GoTypeAlias("RawMessage", "go.encoding.json_package.RawMessage")]
[assembly: GoTypeAlias("Token", "object")]
[assembly: GoTypeAlias("UnmarshalFieldError", "go.encoding.json_package.UnmarshalFieldError")]
[assembly: GoTypeAlias("UnmarshalTypeError", "go.encoding.json_package.UnmarshalTypeError")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<MarshalerError, error>(Pointer = true)]
[assembly: GoImplement<SyntaxError, error>(Pointer = true)]
[assembly: GoImplement<UnmarshalStrictError, error>(Pointer = true)]
[assembly: GoImplement<UnsupportedTypeError, error>(Pointer = true)]
[assembly: GoImplement<UnsupportedValueError, error>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<go.encoding.json_package.RawMessage, Marshaler>(Pointer = true)]
[assembly: GoImplement<go.encoding.json_package.RawMessage, Unmarshaler>(Pointer = true)]
[assembly: GoImplement<jsonError, error>(Promoted = true)]
[assembly: GoImplement<strictError, error>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("sigs.k8s.io/json")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Decoder))]
[assembly: GoFieldAccess(typeof(UnmarshalTypeError))]
[assembly: GoFieldAccess(typeof(decodeState))]
[assembly: GoFieldAccess(typeof(encodeState))]
[assembly: GoFieldAccess(typeof(errorContext))]
[assembly: GoFieldAccess(typeof(field))]
[assembly: GoFieldAccess(typeof(scanner))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/decode.go", "decode.cs", "ABbAAaiUgqaCgqaCAAZ8ooKCpoKGgoKUgpSClAAYZIIABBCigoKCgoSWgqqCgrqCgpSCgoKUtqiiooKCgoKCgoLMooKClIK8oqKCgoKCgoK4ggACFqKSgpSClLSC+ILI+LS0xIKUlKyilLaCgqaUtoKCppS4gpSCktgABRKilLaCtoKk1gACEAAAGIKagoKUhoKCgoKCuIKmgqyCgpSClIKAgqSCgsqCgpSmqqSCgoKClIKCgpSWpISCgpakgoK0toKEpoKEgoKogoKUgriChIKogqiCloKUgpSCuIKCgqamgpSmgpikgoKCgpSCgoKUgpaCgoKmgpyYyoKCgsaCpoKCgoKUgpTslIKEgoKClLqCkoKUgpQABxCCgqaCgoKUlISChJSCqIKCkoKCqIKUgoKClJSCgpSUgoKkgoKUgoKClIKCjIKGgoKUlJSC2pSCgoKCuoKUgpSUgqSAgtaAgua2gryCgoKCgoKUlJSCtIKCgoKUgrSCgoKClIK0xoK6gpSIgpaCgpSCpqqCgqqCgriCgpSmnoSEgpSCgoKUgoKCgpSClLS0gpSCgoKUlKaUqIKClJTohoKClJSClMa0gpT6goKClJSUtIKClIKCgoKUtIKClLSClPqCgpSUlIaClIKUtIKCgpSCgpS2goKilLaCgqKUtqKCopTmAAIQspS0grSCtLSoooKEpoKEgoKmgoSWgpSClIKmqKKChKaChIKElIKogoKSgoKogpSClJSCgrqChJaClIKUgqaspIKUpKSmpoKClKaClIKClMyCgpSCopS0tLSklKqygoKmsoKUmoKCgoKUgoKUgoKUlIKmgoKIgoKClKSCgpSUpIKCtIKCtIKCtIKCtIKCtIKCtIKCgpSCgoKEgoKWlOqogoK4goLG", "563-566:1;685-694:1;704-710:2;714-723:3;1148-1151:1;1183-1186:1", "", "638=Type/1/1/2,Field/1/1/2", "", "411:56,412:9,1017:65,1018:9,1049:66,1050:9")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/encode.go", "encode.cs", "ABnUAoKClIKClJSsgoKClIKCgpQACh6CAAcUggAGGoIACBaCgoKUrAAOKoKCgoKClIKUAAYQgoKCkpS4gqiCpoKUrKSmggAMHIKClKaCgq6YgoKClIKogoKCuJKaioKUgpSClIKmlKSkpKSkpKSkpKSkpMiCpqKCgpSCgoKUgoKCgoKUgriigoKClIKCgoKCgpSCuKKCgpSCgoKUgoKUxqKCgoKUgoKClMaCgoKCgqaCgoKCgqaCgoKCgsqigoIAAhCCgoKEgoKmgoSCgoKmgriSlqKChoKUgpSCgoKCgpSCgrTqioKogoKCupSmtoKCyoKCgryCgoKCgqaCuqaCgoKUpqIADBqCgoKCloKCgoKUlKaElIKCgpSUgrSClLiCgv6igoKUgIaCgpSCpJaqgoKUlJiCgpSCgpSCgpSCyoLGgraCgoKmgoKCgoIACxCigoKUgIqIgpSCpIKClISCgoKmgv6CgoKCgpSUpoKC/qKCgpSAhoKClIKkgoKUgoL+goKUvIKCtoKClILMtqaCgoKUlAAHEIKClIKClIKUlKSkpqKCgoKCgoKUgpS0tLS0tL60goKcgoKUgoKCgoKCAAESgoKCgoKUlIKCABc4moSClpaWlpSCgpSCgpSWgoKCgoKUhJiElIKClIKClIKClIKEqIKCnNqCgoKUAAgSloKClIKElAADELq4goSCgpTqgoqUqIKC3IiAgqSAgqSCgpSUAAISgoaCgoKCgqaCgpSCgriCmIKClIKCgoKEgqYAAhKIgpTcgoKUgqaCgpQ=", "299-307:1;367-370:1;763-765:1;1173-1179:1;1181-1184:2;1186-1188:3;1190-1198:4;1222-1239:5;1270-1272:6", "727=sigs.k8s.io/json/internal/golang/encoding/json.structEncoder.encode;790=sigs.k8s.io/json/internal/golang/encoding/json.mapEncoder.encode;845=sigs.k8s.io/json/internal/golang/encoding/json.sliceEncoder.encode;866=sigs.k8s.io/json/internal/golang/encoding/json.arrayEncoder.encode;894=sigs.k8s.io/json/internal/golang/encoding/json.ptrEncoder.encode;913=sigs.k8s.io/json/internal/golang/encoding/json.condAddrEncoder.encode", "92=String/1/1/1,Error/1/1/2;534=IsZero/1/1/1,Invoke/1/1/1;657=UnsafePointer/1/1/3,Len/1/1/3;968=Contains/1/2/5,Contains/2/2/6", "580:31,662:31,721:31", "128:58,129:9")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/fold.go", "fold.cs", "AAwchIKmgoSCgpSCgpaCgpSogoKCgpQ=")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/indent.go", "indent.cs", "AAocooKmhoKCgoKCloKCgqaqooKCgoKmgoKCgoKCgoKUgpaCgpSClIKCgpSClKaClIKUpoKCgoKUAAQsooKCgoKmgoKCgoKCgoKCgpSClIKCgqqCgqiWgrSCtLSElIKUtMaClA==")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/kubernetes_patch.go", "kubernetes_patch.cs", "ACJKopSiqqKUggACEKKUgqiilIKmgoLKAAYSpIKWgpSCqIKmgoKUgpS4goKUAA0kgraCpoIABhKCgoKCgpSU", "", "", "75=Join/1/1/2")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/scanner.go", "scanner.cs", "AAssgoKCrKKCgoKCpoKUAAcUAAlGzIKEgoKmpIKUABVYgoKCgqqigpSClIKClIKUqoKCgpSqgoKCgoKUuIKogoKUgpSoooKUlIKkgqSCpIKkgqSCpIKkgqSCgpSoooKUgoKClKiigpSCgpSqooKEgoKUgoKUgpSCgoKUpIKCgpSCgpSkgoKUgoKUpKyihJSoooKClIKClIKUqKKUgqSCpKiigoKWqKKCgpaoooKClqiigoKWqKKCgpSCgpSqooKClKiigoKUgoKUqqKCgpSqooKUgoKUqqKCgpSqooKClKyCgpSoooKClKiigoKUqKKCgpSoooKClKiigoKUqKKCgpSoooKClKiigoKUqKKCgpSoooKClKqCqIKCgqiEgpSCqII=")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/stream.go", "stream.cs", "ABg8gqqanqKCpoKmgqiCgpSCmpaUqoKqopSCgoaGgoKCmoK6goLGgsyCgoKUgqaCpoKCtKaGgoKCgqiCgoKCqIKUpoKCgqYACx6CAAISooKmgpSCggACEpSCgoKClJSClKyCggACFIIAAjaCAAs2iJSCgpSClIK0goKUgpSCtKaClKSmgpS0AAUwooKCgpSUgpSCgoKmgpSCgoKCpoKUgoKCpoKUgoKCgqaClIKCpoKCgpSCgoKUpoKCgoKCgoKUgpSmgpSCgpTagoKUtLS0tLS0qoKCpoKCgoKCgpSCloKUvoI=")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/tables.go", "tables.cs", "AAseAGLUAQ==")]
[assembly: GoPositionMap("sigs.k8s.io/json@v0.0.0-20250730193827-2d320260d730/internal/golang/encoding/json/tags.go", "tags.cs", "AAwigoKsgoKUgoKCgoKm")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using static go.sigs.k8s.io.json.@internal.golang.encoding.json_package;
using io = go.io_package;
using json = go.encoding.json_package;
using reflect = go.reflect_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("json", ImportPath = "sigs.k8s.io/json/internal/golang/encoding/json")]
public static partial class json_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct arrayEncoder {}
    internal partial struct condAddrEncoder {}
    internal partial struct encOpts {}
    [GoBoxViews] internal partial struct encodeState {}
    internal partial struct encode_ptr {}
    internal partial struct errorContext {}
    internal partial struct field {}
    internal partial struct floatEncoder {}
    internal partial struct jsonError {}
    internal partial struct mapEncoder {}
    internal partial struct ptrEncoder {}
    internal partial struct reflectWithString {}
    internal partial struct scanner {}
    internal partial struct sliceEncoder {}
    internal partial struct strictError {}
    internal partial struct structEncoder {}
    internal partial struct structFields {}
    internal partial struct tagOptions {}
    internal partial struct unquotedValue {}
    public partial interface Marshaler {}
    public partial interface Unmarshaler {}
    public partial interface isZeroer {}
    [GoBoxViews] public partial struct Decoder {}
    public partial struct Encoder {}
    public partial struct InvalidUTF8Error {}
    public partial struct MarshalerError {}
    public partial struct SyntaxError {}
    public partial struct UnmarshalStrictError {}
    public partial struct UnsupportedTypeError {}
    public partial struct UnsupportedValueError {}
    [GoBoxViews] public partial struct decodeState {}
    public partial struct strictErrType {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(go.encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(go.encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(json_package.Decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛDecoder;
[GoMethodHost(typeof(json_package.Encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛEncoder;
[GoMethodHost(typeof(json_package.InvalidUTF8Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛInvalidUTF8Error;
[GoMethodHost(typeof(json_package.MarshalerError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛMarshalerError;
[GoMethodHost(typeof(json_package.SyntaxError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛSyntaxError;
[GoMethodHost(typeof(json_package.UnmarshalStrictError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛUnmarshalStrictError;
[GoMethodHost(typeof(json_package.UnsupportedTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛUnsupportedTypeError;
[GoMethodHost(typeof(json_package.UnsupportedValueError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛUnsupportedValueError;
[GoMethodHost(typeof(json_package.arrayEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛarrayEncoder;
[GoMethodHost(typeof(json_package.condAddrEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛcondAddrEncoder;
[GoMethodHost(typeof(json_package.decodeState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛdecodeState;
[GoMethodHost(typeof(json_package.encodeState)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛencodeState;
[GoMethodHost(typeof(json_package.floatEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛfloatEncoder;
[GoMethodHost(typeof(json_package.mapEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛmapEncoder;
[GoMethodHost(typeof(json_package.ptrEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛptrEncoder;
[GoMethodHost(typeof(json_package.scanner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛscanner;
[GoMethodHost(typeof(json_package.sliceEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛsliceEncoder;
[GoMethodHost(typeof(json_package.strictError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstrictError;
[GoMethodHost(typeof(json_package.structEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛstructEncoder;
[GoMethodHost(typeof(json_package.tagOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛtagOptions;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonᴛDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CaseSensitive(this ref Decoder d) => json_package.CaseSensitive⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void PreserveInts(this ref Decoder d) => json_package.PreserveInts⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DisallowDuplicateFields(this ref Decoder d) => json_package.DisallowDuplicateFields⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UseNumber(this ref Decoder dec) => json_package.UseNumber⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DisallowUnknownFields(this ref Decoder dec) => json_package.DisallowUnknownFields⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Decode(this ж<Decoder> Ꮡdec, any v) => json_package.Decode⁔(Ꮡdec, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Reader Buffered(this ref Decoder dec) => json_package.Buffered⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) readValue(this ж<Decoder> Ꮡdec) => json_package.readValue⁔(Ꮡdec);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error refill(this ref Decoder dec) => json_package.refill⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error tokenPrepareForDecode(this ref Decoder dec) => json_package.tokenPrepareForDecode⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tokenValueAllowed(this ref Decoder dec) => json_package.tokenValueAllowed⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void tokenValueEnd(this ref Decoder dec) => json_package.tokenValueEnd⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (jsonꓸToken, error) Token(this ж<Decoder> Ꮡdec) => json_package.Token⁔(Ꮡdec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (jsonꓸToken, error) tokenError(this ref Decoder dec, byte c) => json_package.tokenError⁔(ref dec, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool More(this ref Decoder dec) => json_package.More⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (byte, error) peek(this ref Decoder dec) => json_package.peek⁔(ref dec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 InputOffset(this ref Decoder dec) => json_package.InputOffset⁔(ref dec);
}
partial class jsonᴛEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Encode(this ж<Encoder> Ꮡenc, any v) => json_package.Encode⁔(Ꮡenc, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIndent(this ref Encoder enc, @string prefix, @string indent) => json_package.SetIndent⁔(ref enc, prefix, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetEscapeHTML(this ref Encoder enc, bool on) => json_package.SetEscapeHTML⁔(ref enc, on);
}
partial class jsonᴛInvalidUTF8Error {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref InvalidUTF8Error e) => json_package.Error⁔(ref e);
}
partial class jsonᴛMarshalerError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref MarshalerError e) => json_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this ref MarshalerError e) => json_package.Unwrap⁔(ref e);
}
partial class jsonᴛSyntaxError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref SyntaxError e) => json_package.Error⁔(ref e);
}
partial class jsonᴛUnmarshalStrictError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref UnmarshalStrictError e) => json_package.Error⁔(ref e);
}
partial class jsonᴛUnsupportedTypeError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref UnsupportedTypeError e) => json_package.Error⁔(ref e);
}
partial class jsonᴛUnsupportedValueError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref UnsupportedValueError e) => json_package.Error⁔(ref e);
}
partial class jsonᴛarrayEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this arrayEncoder ae, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(ae, Ꮡe, v, opts);
}
partial class jsonᴛcondAddrEncoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void encode(this condAddrEncoder ce, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(ce, Ꮡe, v, opts);
}
partial class jsonᴛdecodeState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshal(this ж<decodeState> Ꮡd, any v) => json_package.unmarshal⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint readIndex(this ref decodeState d) => json_package.readIndex⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<decodeState> init(this ж<decodeState> Ꮡd, slice<byte> data) => json_package.init⁔(Ꮡd, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void saveError(this ref decodeState d, error err) => json_package.saveError⁔(ref d, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error addErrorContext(this ref decodeState d, error err) => json_package.addErrorContext⁔(ref d, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void skip(this ж<decodeState> Ꮡd) => json_package.skip⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void scanNext(this ж<decodeState> Ꮡd) => json_package.scanNext⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scanWhile(this ж<decodeState> Ꮡd, nint op) => json_package.scanWhile⁔(Ꮡd, op);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void rescanLiteral(this ж<decodeState> Ꮡd) => json_package.rescanLiteral⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error value(this ж<decodeState> Ꮡd, reflect.Value v) => json_package.value⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any valueQuoted(this ж<decodeState> Ꮡd) => json_package.valueQuoted⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Δarray(this ж<decodeState> Ꮡd, reflect.Value v) => json_package.Δarray⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error @object(this ж<decodeState> Ꮡd, reflect.Value v) => json_package.object⁔(Ꮡd, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) convertNumber(this ref decodeState d, @string s) => json_package.convertNumber⁔(ref d, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error literalStore(this ref decodeState d, slice<byte> item, reflect.Value v, bool fromQuoted) => json_package.literalStore⁔(ref d, item, v, fromQuoted);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any /*val*/ valueInterface(this ж<decodeState> Ꮡd) => json_package.valueInterface⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<any> arrayInterface(this ж<decodeState> Ꮡd) => json_package.arrayInterface⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, any> objectInterface(this ж<decodeState> Ꮡd) => json_package.objectInterface⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any literalInterface(this ж<decodeState> Ꮡd) => json_package.literalInterface⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<strictError> newFieldError(this ref decodeState d, strictErrType errType, @string field) => json_package.newFieldError⁔(ref d, errType, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void saveStrictError(this ref decodeState d, ж<strictError> Ꮡerr) => json_package.saveStrictError⁔(ref d, Ꮡerr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendStrictFieldStackKey(this ref decodeState d, @string key) => json_package.appendStrictFieldStackKey⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendStrictFieldStackIndex(this ref decodeState d, nint i) => json_package.appendStrictFieldStackIndex⁔(ref d, i);
}
partial class jsonᴛencodeState {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ marshal(this ж<encodeState> Ꮡe, any v, encOpts opts) => json_package.marshal⁔(Ꮡe, v, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void error(this ref encodeState e, error err) => json_package.error⁔(ref e, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void reflectValue(this ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.reflectValue⁔(Ꮡe, v, opts);
}
partial class jsonᴛfloatEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this floatEncoder bits, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(bits, Ꮡe, v, opts);
}
partial class jsonᴛmapEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this mapEncoder me, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(me, Ꮡe, v, opts);
}
partial class jsonᴛptrEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this ptrEncoder pe, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(pe, Ꮡe, v, opts);
}
partial class jsonᴛscanner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref scanner s) => json_package.reset⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint eof(this ж<scanner> Ꮡs) => json_package.eof⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint pushParseState(this ref scanner s, byte c, nint newParseState, nint successState) => json_package.pushParseState⁔(ref s, c, newParseState, successState);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popParseState(this ref scanner s) => json_package.popParseState⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint error(this ref scanner s, byte c, @string context) => json_package.error⁔(ref s, c, context);
}
partial class jsonᴛsliceEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this sliceEncoder se, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(se, Ꮡe, v, opts);
}
partial class jsonᴛstrictError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref strictError e) => json_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string FieldPath(this ref strictError e) => json_package.FieldPath⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetFieldPath(this ref strictError e, @string path) => json_package.SetFieldPath⁔(ref e, path);
}
partial class jsonᴛstructEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void encode(this structEncoder se, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) => json_package.encode⁔(se, Ꮡe, v, opts);
}
partial class jsonᴛtagOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Contains(this tagOptions o, @string optionName) => json_package.Contains⁔(o, optionName);
}
// </MethodForwarders>
