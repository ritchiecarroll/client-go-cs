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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using testing = go.testing_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.api.apitesting.roundtrip_package;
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
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion, go.k8s.io.apimachinery.pkg.runtime_package.GroupVersioner>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package.Serializer, go.k8s.io.apimachinery.pkg.runtime_package.Decoder>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package.Serializer, go.k8s.io.apimachinery.pkg.runtime_package.Encoder>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.MicroTime))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.RawExtension))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.util.intstr_package.IntOrString))]
[assembly: GoFieldAccess(typeof(go.os.exec_package.Cmd))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/apitesting/roundtrip/compatibility.go", "compatibility.cs", "AEO+AYKo/KKWgqiClIKUgoKClIKogoKChJSElISUlKiCgpSClIKUqIKUgoKUgoKUgoKUpoKUgpSCpqailLKkoqaCkgAFEJKCgpSCgqaC6qKClIKCpoKCgpSCgoKmgoKCpoKCgrqCgoKCgoKUlKaCgpSEgoKmgpKCgoKmgoKCgoKCpoKCgoKCgsqCgoCCpIKAgqSCgIKkpoKCgoKCgoKCgoKUgpSClIKU1oKAgqSAgsiCgriigoKClIKmgoKogoKmgpKClIKClJSCgoKCgpSCgpSUgoKCgoKUgoKUlIKClIKCgoKClIKCgoKUgoKCgqaCgpSCgoKmgoKCpoKCgqiCgoKCgoKmgoKCpoKCgpSUlLiCgoKUpoKCgoKClIKCgoKClA==", "152-163:1;201-213:1;203-205:1.1;208-210:1.2;217-230:2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/apitesting/roundtrip/construct.go", "construct.cs", "ACVCgoKGlISClIKUhJSElISClKikgoKmloKUgqamgoSUgpaCgoKCuISCppaEgpTKhISEgraClIKogoKElISogoKClKaEpoKUyLi4uLi2tA==", "35-39:1;40-44:2;45-47:3;48-51:4;52-55:5;56-60:6", "", "", "88:23")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/apitesting/roundtrip/roundtrip.go", "roundtrip.cs", "ADpigoKUqIKCuqqCgpSogoK6tqgABjSCqoKmgqaigoKClIKCpoKmvKKCsoKUss6igrKClLLKgqaCpoKCgqiCgpSUgs6ClIKClIKUpqKCgpSmooKClIKmmIKClIKUgoKUlJaCgoLKooKClIKCppSClJaCAAMegpaCgoKCgoKogoKClJSsgoKogoKClJSqgqiCgoKqgoKqgoKCrIKCgpSCgoKUgoKClIK8goKsgoKCuKKCgpSCgoKUpqqCgoKU", "158-160:1;172-174:1", "", "68=MergeFuzzerFuncs/1/1/1,Int63/1/1/2,NewSource/1/1/2;84=MergeFuzzerFuncs/1/1/1,Int63/1/1/2,NewSource/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/apitesting/roundtrip/unstructured.go", "unstructured.cs", "ADZmopSCgoKClIKUpoKygqaCpoKCprKCppSCgoKmgpSCgpSUgryUgpaCgpSCgoKogoKUgoKCgqiCqIKClIKCgoKogqiCgpSCgoKUgqiCgpSCgoKClIKogoKUgoKCgpSCqIKClIKClIKogoKUgoKClIKogoKUgoKClII=", "81-245:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.api.apitesting;

using static global::go.k8s.io.apimachinery.pkg.api.apitesting.roundtrip_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using testing = global::go.testing_package;

[GoPackage("roundtrip", ImportPath = "k8s.io/apimachinery/pkg/api/apitesting/roundtrip")]
public static partial class roundtrip_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CompatibilityTestOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgo_cmpꓸcmp() => builtin.initPackage(typeof(github.com.google.go_cmp.cmp_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸspf13ꓸpflag() => builtin.initPackage(typeof(github.com.spf13.pflag_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(global::go.io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸfuzzer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitesting() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.apitesting_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitestingꓸfuzzer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸequality() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.equality_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcbor() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸprotobuf() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸdump() => builtin.initPackage(typeof(global::go.k8s.io.utils.dump_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸosꓸexec() => builtin.initPackage(typeof(global::go.os.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfill() => builtin.initPackage(typeof(sigs.k8s.io.randfill_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸtesting() => builtin.initPackage(typeof(testing_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(roundtrip_package.CompatibilityTestOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class roundtripᴛCompatibilityTestOptions;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class roundtripᴛCompatibilityTestOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompatibilityTestOptions> Complete(this ж<CompatibilityTestOptions> Ꮡc, ж<testing.T> Ꮡt) => roundtrip_package.Complete⁔(Ꮡc, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Run(this ж<CompatibilityTestOptions> Ꮡc, ж<testing.T> Ꮡt) => roundtrip_package.Run⁔(Ꮡc, Ꮡt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void runCurrentVersionTest(this ref CompatibilityTestOptions c, ж<testing.T> Ꮡt, schema.GroupVersionKind gvkʗp, sets.String usedFiles) => roundtrip_package.runCurrentVersionTest⁔(ref c, Ꮡt, gvkʗp, usedFiles);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<byte> json, slice<byte> yaml, slice<byte> proto) encode(this ref CompatibilityTestOptions c, ж<testing.T> Ꮡt, runtime.Object obj) => roundtrip_package.encode⁔(ref c, Ꮡt, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void runPreviousVersionTest(this ref CompatibilityTestOptions c, ж<testing.T> Ꮡt, schema.GroupVersionKind gvkʗp, @string previousVersionDir, sets.String usedFiles) => roundtrip_package.runPreviousVersionTest⁔(ref c, Ꮡt, gvkʗp, previousVersionDir, usedFiles);
}
// </MethodForwarders>
