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
using static go.k8s.io.apimachinery.pkg.util.yaml_package;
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
[assembly: GoImplement<JSONSyntaxError, error>]
[assembly: GoImplement<LineReader, Reader>(Pointer = true)]
[assembly: GoImplement<StreamReader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<YAMLDecoder, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<YAMLReader, Reader>(Pointer = true)]
[assembly: GoImplement<YAMLSyntaxError, error>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(YAMLOrJSONDecoder))]
[assembly: GoFieldAccess(typeof(go.encoding.json_package.SyntaxError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/yaml/decoder.go", "decoder.cs", "ACNMgoKClJSAgqSkgIKkpICCpLS8goKClJSAgqSkgIKkpICCpLQAAxCCgpQABx6CggAEEIKCgqaCgoKmgqaCAAgggoSEgoIABRKCgoSCgoKUlIKCqIKCgqiCgqaC3oKClIKEgoKEgpSUgpSWgpYAEDSC7oKugpSCgoKUlKqMgoKCgoKCgoKUgpSCgsqUiJyCgpSUgoKCgoKCgpSClIKmgpSmgoKCgoKUgoKUgoKCgpSCgoKUgqYAChaCzIKCgoKCpoKEgoSCuIKUgqaChJSUAAcUgs6CgpSCrIKCgqqCppiCgg==", "39-42:1;67-70:1", "", "122=NewYAMLReader/1/1/1;371=Errorf/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/yaml/stream_reader.go", "stream_reader.cs", "AB1CgoKUAAUUtIKCgqiCqIKCgpSClISUAAIQgoKCgoKClJSqgoKCgpSogqqCroKCgoKogg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static global::go.k8s.io.apimachinery.pkg.util.yaml_package;

[GoPackage("yaml", ImportPath = "k8s.io/apimachinery/pkg/util/yaml")]
public static partial class yaml_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Reader {}
    public partial struct JSONSyntaxError {}
    public partial struct LineReader {}
    public partial struct StreamReader {}
    public partial struct YAMLDecoder {}
    public partial struct YAMLOrJSONDecoder {}
    public partial struct YAMLReader {}
    public partial struct YAMLSyntaxError {}
    public partial struct YAMLToJSONDecoder {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸyaml() => builtin.initPackage(typeof(sigs.k8s.io.yaml_package));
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
[GoMethodHost(typeof(yaml_package.JSONSyntaxError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛJSONSyntaxError;
[GoMethodHost(typeof(yaml_package.LineReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛLineReader;
[GoMethodHost(typeof(yaml_package.StreamReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛStreamReader;
[GoMethodHost(typeof(yaml_package.YAMLDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛYAMLDecoder;
[GoMethodHost(typeof(yaml_package.YAMLOrJSONDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛYAMLOrJSONDecoder;
[GoMethodHost(typeof(yaml_package.YAMLReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛYAMLReader;
[GoMethodHost(typeof(yaml_package.YAMLSyntaxError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛYAMLSyntaxError;
[GoMethodHost(typeof(yaml_package.YAMLToJSONDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class yamlᴛYAMLToJSONDecoder;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class yamlᴛJSONSyntaxError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this JSONSyntaxError e) => yaml_package.Error⁔(e);
}
partial class yamlᴛLineReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Read(this ref LineReader r) => yaml_package.Read⁔(ref r);
}
partial class yamlᴛStreamReader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (nint n, error err) Read(this ref StreamReader r, slice<byte> p) => yaml_package.Read⁔(ref r, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) ReadN(this ref StreamReader r, nint want) => yaml_package.ReadN⁔(ref r, want);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Peek(this ref StreamReader r, nint n) => yaml_package.Peek⁔(ref r, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Rewind(this ref StreamReader r) => yaml_package.Rewind⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RewindN(this ref StreamReader r, nint n) => yaml_package.RewindN⁔(ref r, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Consume(this ref StreamReader r, nint n) => yaml_package.Consume⁔(ref r, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Consumed(this ref StreamReader r) => yaml_package.Consumed⁔(ref r);
}
partial class yamlᴛYAMLDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Read(this ref YAMLDecoder d, slice<byte> data) => yaml_package.Read⁔(ref d, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ref YAMLDecoder d) => yaml_package.Close⁔(ref d);
}
partial class yamlᴛYAMLOrJSONDecoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Decode(this ref YAMLOrJSONDecoder d, any into) => yaml_package.Decode⁔(ref d, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error consumeWhitespace(this ref YAMLOrJSONDecoder d) => yaml_package.consumeWhitespace⁔(ref d);
}
partial class yamlᴛYAMLReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Read(this ref YAMLReader r) => yaml_package.Read⁔(ref r);
}
partial class yamlᴛYAMLSyntaxError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this YAMLSyntaxError e) => yaml_package.Error⁔(e);
}
partial class yamlᴛYAMLToJSONDecoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Decode(this ref YAMLToJSONDecoder d, any into) => yaml_package.Decode⁔(ref d, into);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint InputOffset(this ref YAMLToJSONDecoder d) => yaml_package.InputOffset⁔(ref d);
}
// </MethodForwarders>
