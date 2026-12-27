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
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.@internal.encoding.text_package;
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
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("google.golang.org/protobuf")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Encoder))]
[assembly: GoFieldAccess(typeof(strconv_package.NumError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/encoding/text/decode.go", "decode.cs", "ABtWgqgABhaigJKClKqigJKCpoKCppSCgsaCAAUSpIKCgqaUqIKUqIKUgKSCpIKk6IKYgpSUpKTagpSApIKkpKSk6oKUgKSCpKQACQyClIKApIKkpOiCmIKUgKSkpOqClICkgqSkpKTqgpSApIKkpAAJDIKUgKSCpIKk6IKYgpSApKSk6oKUgKSCpKSkpAAMEIKWgpSogpSApIKkpOiIloKUgKSCpAAJCoKmAAQSgoKUgpSkpKSmgqaCqKKCgrqCqIKqgoKCgqamAAIqhoKCqIKCgpSCtoK4gpSCtsiCqoKCgpiCvIKCuoKCuIKCgpQACBKCzIKqggACEoKUpAAEEIKUgoKmgoKCgriYgrSmiIKmgqaogoKmgIK2gIK2rIKCgpSqhNyCqqKCgqqygoKClIKmgoKClKiCgqiCgoKUtIKUxraqgoKCgpSCgoiUlJaogg==", "60-60:1;70-70:1;396-400:1", "", "", "", "42:51,43:9,54:51,55:9,462:61,463:9")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/encoding/text/decode_number.go", "decode_number.cs", "AAgQgoKCgpSCgpQABxCCAA4sgoKCgpSEgoKCgpQAAhiCgoKUgoKogoKCgoaCgoKCgriUgpaCgoKGgpSClLiCgoKCgpS2goKUpoK2goKCgpS6tqiCgoaClIKClIKogoKCgoKCgoKmgoKUqIKCgqiCpg==", "", "", "19=string/1/1/5")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/encoding/text/decode_string.go", "decode_string.cs", "ABIwjIKCgoKClJYACBSCgoKUgoKCgoKkpKSCgqSClKS0tLS0tLS0toKClIKClLaCgpSCgpS2goKUgpSCgpSUgoKClIKCgpSUtNaCxqqagoI=", "", "", "29=Join/1/1/5")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/encoding/text/decode_token.go", "decode_token.cs", "AB5QgpSkpKSkpKSkpKSkAAocgpSkpKQAFV6CqIKogqqCgpSqgoKUqIKClKiCgpSsgoKYgqiCgpSogoKUqIKClJSCyoKClKToqAAIFIKElIKClKiChJSCgpSogoKUgIKogoKmqIKClICCqIKCpqiCgpSUksaCgpSCgsaogoKUlJLGgoSUgoLGugAHEoI=", "", "", "320=NaN/1/1/1,Inf/1/4/2,Inf/2/4/3,Inf/3/4/4,Inf/4/4/5;329=Equal/1/1/4")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/encoding/text/encode.go", "encode.cs", "AChwoqaCgpSUlLS0pJSogqiigqiigqiigoKogoKUuqKCpoKCgoKCqIKkgpS0tLS0goK0pIKCgoKUgoKUpIK2gqqCgoKmqKKCpoKUpKSkyqKCqKKCqqKCqqKCqISChIKmqJSEgsiCgraClIK0loKogqiC", "219-221:1", "", "", "", "231:58,232:9")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal.encoding;

using static global::go.google.golang.org.protobuf.@internal.encoding.text_package;
using ꓸꓸꓸany = variadic<any>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("text", ImportPath = "google.golang.org/protobuf/internal/encoding/text")]
public static partial class text_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct call {}
    internal partial struct encType {}
    internal partial struct number {}
    public partial struct Decoder {}
    [GoValueClone("delims")] public partial struct Encoder {}
    public partial struct Kind {}
    public partial struct NameKind {}
    public partial struct Token {}
    public partial struct encoderState {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸdetrand() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.detrand_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸerrors() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸstrs() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.strs_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(global::go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(global::go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(text_package.Decoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛDecoder;
[GoMethodHost(typeof(text_package.Encoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛEncoder;
[GoMethodHost(typeof(text_package.Kind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛKind;
[GoMethodHost(typeof(text_package.NameKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛNameKind;
[GoMethodHost(typeof(text_package.Token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛToken;
[GoMethodHost(typeof(text_package.number)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textᴛnumber;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class textᴛDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Token, error) Peek(this ж<Decoder> Ꮡd) => text_package.Peek⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Token, error) Read(this ж<Decoder> Ꮡd) => text_package.Read⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, error) parseNext(this ж<Decoder> Ꮡd, Kind lastKind) => text_package.parseNext⁔(Ꮡd, lastKind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Kind, byte) currentOpenKind(this ref Decoder d) => text_package.currentOpenKind⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pushOpenStack(this ref Decoder d, byte ch) => text_package.pushOpenStack⁔(ref d, ch);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void popOpenStack(this ref Decoder d) => text_package.popOpenStack⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token tok, error err) parseFieldName(this ж<Decoder> Ꮡd) => text_package.parseFieldName⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, error) parseTypeName(this ref Decoder d) => text_package.parseTypeName⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseTypeNameError(this ref Decoder d, slice<byte> s, nint numUnconsumedChars) => text_package.parseTypeNameError⁔(ref d, s, numUnconsumedChars);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, error) parseScalar(this ref Decoder d) => text_package.parseScalar⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, bool) parseLiteralValue(this ref Decoder d) => text_package.parseLiteralValue⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Token consumeToken(this ref Decoder d, Kind kind, nint size, uint8 attrs) => text_package.consumeToken⁔(ref d, kind, size, attrs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error newSyntaxError(this ref Decoder d, @string f, params ꓸꓸꓸany xʗp) => text_package.newSyntaxError⁔(ref d, f, xʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint line, nint column) Position(this ref Decoder d, nint idx) => text_package.Position⁔(ref d, idx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool tryConsumeChar(this ref Decoder d, byte c) => text_package.tryConsumeChar⁔(ref d, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void consume(this ref Decoder d, nint n) => text_package.consume⁔(ref d, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, bool) parseNumberValue(this ref Decoder d) => text_package.parseNumberValue⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Token, error) parseStringValue(this ref Decoder d) => text_package.parseStringValue⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) parseString(this ref Decoder d) => text_package.parseString⁔(ref d);
}
partial class textᴛEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Bytes(this ref Encoder e) => text_package.Bytes⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void StartMessage(this ж<Encoder> Ꮡe) => text_package.StartMessage⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void EndMessage(this ж<Encoder> Ꮡe) => text_package.EndMessage⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteName(this ж<Encoder> Ꮡe, @string s) => text_package.WriteName⁔(Ꮡe, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteBool(this ж<Encoder> Ꮡe, bool b) => text_package.WriteBool⁔(Ꮡe, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteString(this ж<Encoder> Ꮡe, @string s) => text_package.WriteString⁔(Ꮡe, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteFloat(this ж<Encoder> Ꮡe, float64 n, nint bitSize) => text_package.WriteFloat⁔(Ꮡe, n, bitSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteInt(this ж<Encoder> Ꮡe, int64 n) => text_package.WriteInt⁔(Ꮡe, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteUint(this ж<Encoder> Ꮡe, uint64 n) => text_package.WriteUint⁔(Ꮡe, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteLiteral(this ж<Encoder> Ꮡe, @string s) => text_package.WriteLiteral⁔(Ꮡe, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void prepareNext(this ж<Encoder> Ꮡe, encType next) => text_package.prepareNext⁔(Ꮡe, next);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static encoderState Snapshot(this ref Encoder e) => text_package.Snapshot⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Encoder e, encoderState es) => text_package.Reset⁔(ref e, es);
}
partial class textᴛKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Kind t) => text_package.String⁔(t);
}
partial class textᴛNameKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this NameKind t) => text_package.String⁔(t);
}
partial class textᴛToken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Kind Kind(this Token t) => text_package.Kind⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string RawString(this Token t) => text_package.RawString⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Pos(this Token t) => text_package.Pos⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NameKind NameKind(this Token t) => text_package.NameKind⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasSeparator(this Token t) => text_package.HasSeparator⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string IdentName(this Token t) => text_package.IdentName⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string TypeName(this Token t) => text_package.TypeName⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int32 FieldNumber(this Token t) => text_package.FieldNumber⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) String(this Token t) => text_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, bool) Enum(this Token t) => text_package.Enum⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, bool) Bool(this Token t) => text_package.Bool⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint64, bool) Uint64(this Token t) => text_package.Uint64⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uint32, bool) Uint32(this Token t) => text_package.Uint32⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, bool) Int64(this Token t) => text_package.Int64⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int32, bool) Int32(this Token t) => text_package.Int32⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (float64, bool) Float64(this Token t) => text_package.Float64⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (float32, bool) Float32(this Token t) => text_package.Float32⁔(t);
}
partial class textᴛnumber {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string @string(this number num, slice<byte> data) => text_package.string⁔(num, data);
}
// </MethodForwarders>
