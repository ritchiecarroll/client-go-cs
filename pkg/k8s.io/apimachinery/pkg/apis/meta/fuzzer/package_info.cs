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
global using runtimeꓸCodec = go.k8s.io.apimachinery.pkg.runtime_package.Serializer;
global using v1beta1ꓸTableOptions = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableOptions;
global using v1beta1ꓸTableRow = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableRow;
using rand = go.math.rand_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.apis.meta.fuzzer_package;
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

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.LabelSelector))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.RawExtension))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.TypeMeta))]
[assembly: GoFieldAccess(typeof(v1beta1ꓸTableOptions))]
[assembly: GoFieldAccess(typeof(v1beta1ꓸTableRow))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/fuzzer/fuzzer.go", "fuzzer.cs", "AC5OgqSmpoKClLyCqILMgoKCuoKCmJaCgqiCqAAIFKKCpKqCgqaCgqaCgqaCgpSUpoKClIKUgoKUlKaCgpSChIKCgpSmpoSYgqaUgpiSgoKUgoKCgqaClJSClJSClIK4gqaCpoaCpoKCgpSm7oyCgoKCgoKElIKklJSmuILKgpSGpoKCgpSCgpSCgpTExMSCgpS0goKUtAAKDg==", "41-43:1;44-46:2;47-54:3;55-60:4;61-75:5;76-99:6;178-183:1;184-220:2;221-224:3;225-228:4;229-280:5;278-278:5.1;281-284:6;290-295:1;296-331:2")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using static global::go.k8s.io.apimachinery.pkg.apis.meta.fuzzer_package;
using rand = global::go.math.rand_package;

[GoPackage("fuzzer", ImportPath = "k8s.io/apimachinery/pkg/apis/meta/fuzzer")]
public static partial class fuzzer_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct charRange {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitesting() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.apitesting_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitestingꓸfuzzer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfill() => builtin.initPackage(typeof(sigs.k8s.io.randfill_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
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
[GoMethodHost(typeof(fuzzer_package.charRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fuzzerᴛcharRange;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fuzzerᴛcharRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune choose(this ref charRange c, ж<rand.Rand> Ꮡr) => fuzzer_package.choose⁔(ref c, Ꮡr);
}
// </MethodForwarders>
