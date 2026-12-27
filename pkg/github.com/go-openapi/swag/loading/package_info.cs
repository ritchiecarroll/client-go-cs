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
using static go.github.com.go_openapi.swag.loading_package;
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
[assembly: GoImplement<loadingError, error>]
[assembly: GoImplement<readFileFS, go.io.fs_package.FS>(Promoted = true)]
[assembly: GoImplement<readFileFS, go.io.fs_package.ReadFileFS>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(options))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/swag/loading@v0.27.1/errors.go", "errors.cs", "AAsagg==")]
[assembly: GoPositionMap("github.com/go-openapi/swag/loading@v0.27.1/json.go", "json.cs", "AA4agoKoooKClA==")]
[assembly: GoPositionMap("github.com/go-openapi/swag/loading@v0.27.1/loading.go", "loading.cs", "ABcyooIAAkKigpSChpSCgoKmgoaEpoamrIKCpoyChqiCgoa4AAMSgoKCuKailJKCgpSCkraCgqaCpoKmgpKCgriCpoKm", "70-126:1;147-187:1;171-177:1.1", "", "", "", "125:55,126:13")]
[assembly: GoPositionMap("github.com/go-openapi/swag/loading@v0.27.1/options.go", "options.cs", "ACNKgoKUgoKClJCkuIKmrIKCuoKCgrqCkoKmggAEEKKCAAMkgoKCgpSUAAMmgoKCAAcQgqaClAAGEIKm", "41-49:1;46-46:1.1;63-65:1;70-73:1;78-86:1;93-95:1;113-121:1;140-143:1", "", "", "", "46:70,47:17")]
[assembly: GoPositionMap("github.com/go-openapi/swag/loading@v0.27.1/yaml.go", "yaml.cs", "AA8cgoKoooKCpqiigoKm")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi.swag;

using static global::go.github.com.go_openapi.swag.loading_package;

[GoPackage("loading", ImportPath = "github.com/go-openapi/swag/loading")]
public static partial class loading_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fileOptions {}
    internal partial struct httpOptions {}
    internal partial struct readFileFS {}
    public partial struct loadingError {}
    [GoBoxViews] public partial struct options {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸembed() => builtin.initPackage(typeof(embed_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸswagꓸyamlutils() => builtin.initPackage(typeof(global::go.github.com.go_openapi.swag.yamlutils_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸfs() => builtin.initPackage(typeof(global::go.io.fs_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(global::go.path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(loading_package.fileOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class loadingᴛfileOptions;
[GoMethodHost(typeof(loading_package.loadingError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class loadingᴛloadingError;
[GoMethodHost(typeof(loading_package.readFileFS)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class loadingᴛreadFileFS;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class loadingᴛfileOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Func<@string, (slice<byte>, error)> ReadFileFunc(this fileOptions fo) => loading_package.ReadFileFunc⁔(fo);
}
partial class loadingᴛloadingError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this loadingError e) => loading_package.Error⁔(e);
}
partial class loadingᴛreadFileFS {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) ReadFile(this readFileFS r, @string name) => loading_package.ReadFile⁔(r, name);
}
// </MethodForwarders>
