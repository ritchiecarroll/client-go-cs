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
using static go.github.com.go_openapi.swag_package;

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
[assembly: GoTypeAlias("CommandLineOptionsGroup", "go.github.com.go_openapi.swag.cmdutils_package.CommandLineOptionsGroup")]
[assembly: GoTypeAlias("File", "go.github.com.go_openapi.swag.fileutils_package.File")]
[assembly: GoTypeAlias("JSONMapItem", "go.github.com.go_openapi.swag.jsonutils_package.JSONMapItem")]
[assembly: GoTypeAlias("JSONMapSlice", "go.github.com.go_openapi.swag.jsonutils_package.JSONMapSlice")]
[assembly: GoTypeAlias("NameProvider", "go.github.com.go_openapi.jsonpointer.jsonname_package.NameProvider")]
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

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/conv_iface.go", "conv_iface.cs", "AAsempqampqampqampqampqampqampqampqcmpqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqampqamg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/fileutils_iface.go", "fileutils_iface.cs", "AA4qgqya")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/jsonname_iface.go", "jsonname_iface.cs", "AAwaAAEW")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/jsonutils_iface.go", "jsonutils_iface.cs", "AA4ympqCrKCugoKCpgACFA==")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/loading_iface.go", "loading_iface.cs", "ABRErKKuopSsoqyagqyCqoKCgsqU", "", "", "57=WithTimeout/1/1/1,WithBasicAuth/1/1/2,WithCustomHeaders/1/1/3")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/mangling_iface.go", "mangling_iface.cs", "ABAkAAISoqyampqampqa", "", "", "17=WithGoNamePrefixFuncPtr/1/1/1")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/netutils_iface.go", "netutils_iface.cs", "AAoWgg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/stringutils_iface.go", "stringutils_iface.cs", "AAoWgqyCrIKsgg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/typeutils_iface.go", "typeutils_iface.cs", "AAoY")]
[assembly: GoPositionMap("github.com/go-openapi/swag@v0.27.1/yamlutils_iface.go", "yamlutils_iface.cs", "AAwemg==")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi;

[GoPackage("swag", ImportPath = "github.com/go-openapi/swag")]
public static partial class swag_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸjsonpointerꓸjsonname() => builtin.initPackage(typeof(global::go.github.com.go_openapi.jsonpointer.jsonname_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸconv() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.conv_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸfileutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.fileutils_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸjsonutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.jsonutils_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸloading() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.loading_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸmangling() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.mangling_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸnetutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.netutils_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸstringutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.stringutils_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸtypeutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.typeutils_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸyamlutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.yamlutils_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}
