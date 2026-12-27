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
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_openapi.jsonpointer_package;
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
[assembly: GoImplement<go.github.com.go_openapi.jsonpointer.jsonname_package.GoNameProvider, NameProvider>(Pointer = true)]
[assembly: GoImplement<go.github.com.go_openapi.jsonpointer.jsonname_package.NameProvider, NameProvider>(Pointer = true)]
[assembly: GoImplement<pointerError, error>]
[assembly: GoImplement<strings_package.Reader, io_package.Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(options))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-openapi/jsonpointer@v1.0.0/errors.go", "errors.cs", "AAsUggAJNoKmgqaCpoKmgqaC")]
[assembly: GoPositionMap("github.com/go-openapi/jsonpointer@v1.0.0/options.go", "options.cs", "AA0iAAUggoKmgpSCAAEWgqiCgpSogoIABxCCgpSCpg==", "67-69:1")]
[assembly: GoPositionMap("github.com/go-openapi/jsonpointer@v1.0.0/pointer.go", "pointer.cs", "ABhigoKUrKKUAAIuopSogoKCpqyCqIKCpgACVoKCgoKCgpSUlIKCxoKCxuamAAIYgoKClIKUgpSmgqiCgqaEpoKUpoKCppaCpoKUgoKUpoKUpoKUggAFEIKmgqYAAhSClIKmgoKmgoKmAAIagoKmlJSCgpSCgpSCpoKmgpSCgpSCgpSCps6CgoKUgoKUgriEgqaCgoKCpoKCpqaClJSCgqamgpSCpqaClIKCpoKCpqbIgoKmgpSkyIKCpqiilK6ilKaCgoKCppSCgpSkppSCgqaUpoKUgqamgpSCgpSCgqaCpsiEgqaCppSUgoKmgoKmgoKUgqaUpoKUpoqCgoKUgoKClKaCgqaCgqaCgqaCgpSCppSmyKKCgoKClIKClIKqgoKUgpSC/KaigpSCgpSCgoKCpoKUgsaC/IKmrKKCgoKUgpSCxoL+gIK2AAgakpiCAAIWgg==", "", "", "172=Errorf/1/1/1")]
// </GoSourcePositionMaps>

namespace go.github.com.go_openapi;

using static go.github.com.go_openapi.jsonpointer_package;
using reflect = go.reflect_package;
using ꓸꓸꓸOption = variadic<jsonpointer_package.Option>;

[GoPackage("jsonpointer", ImportPath = "github.com/go-openapi/jsonpointer")]
public static partial class jsonpointer_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface JSONPointable {}
    public partial interface JSONSetable {}
    public partial interface NameProvider {}
    public partial struct Pointer {}
    public partial struct options {}
    public partial struct pointerError {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_openapiꓸjsonpointerꓸjsonname() => builtin.initPackage(typeof(go.github.com.go_openapi.jsonpointer.jsonname_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(jsonpointer_package.Pointer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpointerᴛPointer;
[GoMethodHost(typeof(jsonpointer_package.pointerError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpointerᴛpointerError;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonpointerᴛPointer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, reflect.Kind, error) Get(this ref Pointer p, any document, params ꓸꓸꓸOption optsʗp) => jsonpointer_package.Get⁔(ref p, document, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) Set(this ref Pointer p, any document, any value, params ꓸꓸꓸOption optsʗp) => jsonpointer_package.Set⁔(ref p, document, value, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> DecodedTokens(this ref Pointer p) => jsonpointer_package.DecodedTokens⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEmpty(this ref Pointer p) => jsonpointer_package.IsEmpty⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Pointer p) => jsonpointer_package.String⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, error) Offset(this ref Pointer p, @string document) => jsonpointer_package.Offset⁔(ref p, document);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parse(this ref Pointer p, @string jsonPointerString) => jsonpointer_package.parse⁔(ref p, jsonPointerString);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, reflect.Kind, error) get(this ref Pointer p, any node, NameProvider nameProvider) => jsonpointer_package.get⁔(ref p, node, nameProvider);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) set(this ref Pointer p, any node, any data, NameProvider nameProvider) => jsonpointer_package.set⁔(ref p, node, data, nameProvider);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) setAt(this ref Pointer p, any node, slice<@string> tokens, any data, NameProvider nameProvider) => jsonpointer_package.setAt⁔(ref p, node, tokens, data, nameProvider);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any next, error err) resolveNodeForToken(this ref Pointer p, any node, @string decodedToken, NameProvider nameProvider) => jsonpointer_package.resolveNodeForToken⁔(ref p, node, decodedToken, nameProvider);
}
partial class jsonpointerᴛpointerError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this pointerError e) => jsonpointer_package.Error⁔(e);
}
// </MethodForwarders>
