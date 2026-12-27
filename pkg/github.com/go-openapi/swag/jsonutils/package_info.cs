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
using iter = go.iter_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_openapi.swag.jsonutils_package;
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
[assembly: GoImplement<JSONMapSlice, go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package.Ordered>]
[assembly: GoImplement<JSONMapSlice, go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package.SetOrdered>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/concat.go", "concat.cs", "AAkW3IIABRSigqaChIKEpoKmgoKUgoSUgqaCpoKCgpSmgoKCpoKUlKiCgqY=")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/json.go", "json.cs", "AA8wgoCClIKUzIKClKwAAiaClICGlIKUzIKClKwAAiCCgoKm")]
[assembly: GoPositionMap("github.com/go-openapi/swag/jsonutils@v0.27.1/ordered_map.go", "ordered_map.cs", "ABEsgpKCggAFGoKElKaChJSCpoCAkIKCgpSmgpCUlKaAgICCgpCUrIKClAACEKKEpoKU", "23-29:1;56-65:1;72-74:2")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi.swag;

using static go.github.com.go_openapi.swag.jsonutils_package;
using iter = go.iter_package;

[GoPackage("jsonutils", ImportPath = "github.com/go-openapi/swag/jsonutils")]
public static partial class jsonutils_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct JSONMapItem {}
    public partial struct JSONMapSlice {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸjsonutilsꓸadapters() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.jsonutils.adapters_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸjsonutilsꓸadaptersꓸifaces() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸtypeutils() => builtin.initPackage(typeof(go.github.com.go_openapi.swag.typeutils_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(jsonutils_package.JSONMapSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonutilsᴛJSONMapSlice;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonutilsᴛJSONMapSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq2<@string, any> OrderedItems(this JSONMapSlice s) => jsonutils_package.OrderedItems⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetOrderedItems(this ref JSONMapSlice s, iter.Seq2<@string, any> items) => jsonutils_package.SetOrderedItems⁔(ref s, items);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this JSONMapSlice s) => jsonutils_package.MarshalJSON⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<JSONMapSlice> Ꮡs, slice<byte> data) => jsonutils_package.UnmarshalJSON⁔(Ꮡs, data);
}
// </MethodForwarders>
