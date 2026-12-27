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
using anypb = go.google.golang.org.protobuf.types.known.anypb_package;
using yaml = go.go.yaml.@in.yaml.v3.yaml_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.google.gnostic_models.compiler_package;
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
[assembly: GoImplement<Error, error>(Pointer = true)]
[assembly: GoImplement<ErrorGroup, error>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Context))]
[assembly: GoFieldAccess(typeof(go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package.ExtensionHandlerResponse))]
[assembly: GoFieldAccess(typeof(go.go.yaml.@in.yaml.v3.yaml_package.Node))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(go.os.exec_package.Cmd))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/compiler/context.go", "context.cs", "ABs8gqiigpSogoKClA==")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/compiler/error.go", "error.cs", "ABk0gqaCgqSogoKUAAYSgoKCgpS4goKCgpSU")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/compiler/extensions.go", "extensions.cs", "ACRI0oKUgqKCgpSCpqaCgoIACxiCgoKCgpSCgoKUgqSU")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/compiler/helpers.go", "helpers.cs", "ABo+goKUqKKCgoKmgqiigpSCgoKCuKiigpSCgoKCuKiCgoKCgqaoooKUqKKClIKUgpSClIKClKiigpSClIKUgpSCgpSoooKUgpSClIKUgoKUqKKClIKUlKSkpKSk1sqigoKCgqaogoKCgqaoooKClIKChIKCgqaEgoKCpoK4qIK4qILegrioggAGEIK4gqSoggAGEIIABhCCAAYQgoKUqIKCgqaogoKCpqiygoKUgoKUqIKCgpSoopSk1qiChJSmgoKC", "", "", "302=Sprintf/1/1/3;310=Sprintf/1/1/3;318=Sprintf/1/1/3")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/compiler/reader.go", "reader.cs", "AC1igoK4goK6goKCgpaCgoKCloKCgoKWgoKCgpaCgoKClIKCloKCgoKUgoKWgoKCgpSogoKCgpaCgoKCloKCqIKCgqaCgoKCgoKClJSCpoKClIKClIKClKiCgoKmhIKEgoKUloKClKiCgoKmgoKCgoKClJSCpoKCgpSClKiCgoKCgoKCgoKClJSCpoKCgoKChKaUgoKUgoKUgpSClIKCgoKCgoKCgoKmgoLugpQ=")]
// </GoSourcePositionMaps>

namespace go.github.com.google.gnostic_models;

using static global::go.github.com.google.gnostic_models.compiler_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

[GoPackage("compiler", ImportPath = "github.com/google/gnostic-models/compiler")]
public static partial class compiler_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct Context {}
    public partial struct Error {}
    public partial struct ErrorGroup {}
    public partial struct ExtensionHandler {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸextensions() => builtin.initPackage(typeof(global::go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸjsonschema() => builtin.initPackage(typeof(global::go.github.com.google.gnostic_models.jsonschema_package));
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv3() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v3.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸtypesꓸknownꓸanypb() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.types.known.anypb_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸosꓸexec() => builtin.initPackage(typeof(os.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(compiler_package.Context)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛContext;
[GoMethodHost(typeof(compiler_package.Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛError;
[GoMethodHost(typeof(compiler_package.ErrorGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛErrorGroup;
[GoMethodHost(typeof(compiler_package.ExtensionHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class compilerᴛExtensionHandler;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class compilerᴛContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Description(this ref Context context) => compiler_package.Description⁔(ref context);
}
partial class compilerᴛError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string locationDescription(this ref Error err) => compiler_package.locationDescription⁔(ref err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref Error err) => compiler_package.Error⁔(ref err);
}
partial class compilerᴛErrorGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ErrorGroup group) => compiler_package.Error⁔(ref group);
}
partial class compilerᴛExtensionHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<anypb.Any>, error) handle(this ref ExtensionHandler extensionHandlers, ж<yaml.Node> Ꮡin, @string extensionName) => compiler_package.handle⁔(ref extensionHandlers, Ꮡin, extensionName);
}
// </MethodForwarders>
