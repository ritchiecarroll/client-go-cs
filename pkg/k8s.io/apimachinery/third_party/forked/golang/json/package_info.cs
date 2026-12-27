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
using static go.k8s.io.apimachinery.third_party.forked.golang.json_package;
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
[assembly: GoDynamicTypeLift("7374727563747b73796e632e52574d757465783b206d206d61705b7265666c6563742e547970655d5b5d6b38732e696f2f6170696d616368696e6572792f74686972645f70617274792f666f726b65642f676f6c616e672f6a736f6e2e6669656c647d", "fieldCacheᴛ1")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<byIndex, sort_package.Interface>]
[assembly: GoImplement<byName, sort_package.Interface>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(field))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/third_party/forked/golang/json/fields.go", "fields.cs", "ABU61IKmgpSUhIKCgoKCgpaCpoSEgpSCgoKClIIADSaCpoKCggAEEJSUgoKUgpSClMyUlIKCgpSCpqyEgpaClpaUgoKUgoKUloKCgpSCgpSCgpSCgpSChKiCgoKUAAcQipSogoLcAAEQgoaCgoKCgqaCgpSCgriClAACEoiCgoKCgpSChpSmgpqClAAKEoKCgoKCqoKCpoKClIKCpoKClILMgtgABjCCgoKCgpSCgoKEpoKUgpSugoKClIKCgoKCgqamgpiClILGgsakloKUroKClIKCgpSCgqamroKClIKCpgAEEoKClKyCgpSCgoKCgpSClJQ=", "", "", "33=Kind/1/1/1,String/1/1/1;171=Contains/1/2/5,Contains/2/2/6")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.third_party.forked.golang;

using static go.k8s.io.apimachinery.third_party.forked.golang.json_package;

[GoPackage("json", ImportPath = "k8s.io/apimachinery/third_party/forked/golang/json")]
public static partial class json_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct byIndex {}
    internal partial struct byName {}
    internal partial struct field {}
    [GoBoxViews] internal partial struct fieldCacheᴛ1 {}
    internal partial struct tagOptions {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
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
[GoMethodHost(typeof(json_package.byIndex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛbyIndex;
[GoMethodHost(typeof(json_package.byName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛbyName;
[GoMethodHost(typeof(json_package.field)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛfield;
[GoMethodHost(typeof(json_package.tagOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonᴛtagOptions;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonᴛbyIndex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this byIndex x) => json_package.Len⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this byIndex x, nint i, nint j) => json_package.Swap⁔(x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this byIndex x, nint i, nint j) => json_package.Less⁔(x, i, j);
}
partial class jsonᴛbyName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this byName x) => json_package.Len⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this byName x, nint i, nint j) => json_package.Swap⁔(x, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this byName x, nint i, nint j) => json_package.Less⁔(x, i, j);
}
partial class jsonᴛfield {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this field f) => json_package.String⁔(f);
}
partial class jsonᴛtagOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Contains(this tagOptions o, @string optionName) => json_package.Contains⁔(o, optionName);
}
// </MethodForwarders>
