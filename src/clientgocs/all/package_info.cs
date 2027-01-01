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
using static go.clientgocs.main_package;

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

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("clientgocs/all@/main.go", "main.cs", "AJsEvAg=")]
// </GoSourcePositionMaps>

namespace go.clientgocs;

[GoPackage("main", ImportPath = "main")]
public static partial class main_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    // </TypeAccessibility>

    // Go initializes the packages of a program, then runs main. This program's packages initialize from
    // ᴛᴛinit (package_init.cs), which the entry point runs before main, outside every
    // module initializer. Registering it here, first, tells the imported packages that it will.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛprogram() => builtin.initProgram(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸasn1() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.asn1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸfuzzer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸinternalversion() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.internalversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸinternalversionꓸscheme() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.internalversion.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸinternalversionꓸvalidation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.internalversion.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1beta1() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1beta1ꓸvalidation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1beta1.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructuredꓸunstructuredscheme() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1.unstructured.unstructuredscheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸvalidation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.meta.v1.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸtestapigroup() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.testapigroup_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸtestapigroupꓸfuzzer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.testapigroup.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸtestapigroupꓸinstall() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.testapigroup.install_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸtestapigroupꓸv1() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.apis.testapigroup.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitesting() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.apitesting_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitestingꓸfuzzer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitestingꓸnaming() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.apitesting.naming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸapitestingꓸroundtrip() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.apitesting.roundtrip_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸequality() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.equality_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmetaꓸtable() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.meta.table_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmetaꓸtestrestmapper() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.meta.testrestmapper_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸoperation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.operation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidate() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.validate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidateꓸcontent() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.validate.content_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidationꓸpath() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.api.validation.path_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversionꓸqueryparams() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.conversion.queryparams_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcbor() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸjson() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸprotobuf() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸrecognizer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸstreaming() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.streaming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸversioning() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.versioning_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸyaml() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.serializer.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸtesting() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸtestingꓸv1() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.runtime.testing.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸsharding() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.sharding_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸtest() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.test_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸtestꓸcoverage() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.test.coverage_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸcache() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸdiff() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.diff_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸdump() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.dump_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸduration() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.duration_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸerrors() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸframer() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.framer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstream() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstreamꓸspdy() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.httpstream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstreamꓸwsstream() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.httpstream.wsstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjsonmergepatch() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.jsonmergepatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfieldsꓸmanagedfieldstest() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.managedfields.managedfieldstest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmergepatch() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.mergepatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnaming() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.naming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnetꓸtesting() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.net.testing.nettesting_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸproxy() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.proxy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸrand() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸremotecommand() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.remotecommand_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸresourceversion() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.resourceversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsort() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.sort_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸstrategicpatch() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.strategicpatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸstrategicpatchꓸtesting() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.strategicpatch.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸuuid() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.uuid_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸversion() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwaitgroup() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.waitgroup_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸyaml() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.util.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸversion() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸthird_partyꓸforkedꓸgolangꓸjson() => builtin.initPackage(typeof(k8s.io.apimachinery.third_party.forked.golang.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸthird_partyꓸforkedꓸgolangꓸnetutil() => builtin.initPackage(typeof(k8s.io.apimachinery.third_party.forked.golang.netutil_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸthird_partyꓸforkedꓸgolangꓸreflect() => builtin.initPackage(typeof(k8s.io.apimachinery.third_party.forked.golang.reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(k8s.io.api.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionꓸv1() => builtin.initPackage(typeof(k8s.io.api.admission.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.admission.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapidiscoveryꓸv2() => builtin.initPackage(typeof(k8s.io.api.apidiscovery.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapidiscoveryꓸv2beta1() => builtin.initPackage(typeof(k8s.io.api.apidiscovery.v2beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1() => builtin.initPackage(typeof(k8s.io.api.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta2() => builtin.initPackage(typeof(k8s.io.api.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1() => builtin.initPackage(typeof(k8s.io.api.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.authentication.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.authentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthorizationꓸv1() => builtin.initPackage(typeof(k8s.io.api.authorization.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthorizationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.authorization.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv2() => builtin.initPackage(typeof(k8s.io.api.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1() => builtin.initPackage(typeof(k8s.io.api.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1() => builtin.initPackage(typeof(k8s.io.api.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1() => builtin.initPackage(typeof(k8s.io.api.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(k8s.io.api.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸdiscoveryꓸv1() => builtin.initPackage(typeof(k8s.io.api.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1() => builtin.initPackage(typeof(k8s.io.api.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1() => builtin.initPackage(typeof(k8s.io.api.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(k8s.io.api.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(k8s.io.api.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸimagepolicyꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.imagepolicy.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1() => builtin.initPackage(typeof(k8s.io.api.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1() => builtin.initPackage(typeof(k8s.io.api.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1() => builtin.initPackage(typeof(k8s.io.api.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1() => builtin.initPackage(typeof(k8s.io.api.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1() => builtin.initPackage(typeof(k8s.io.api.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.api.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta2() => builtin.initPackage(typeof(k8s.io.api.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1() => builtin.initPackage(typeof(k8s.io.api.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.api.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(k8s.io.api.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1() => builtin.initPackage(typeof(k8s.io.api.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.api.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1beta1() => builtin.initPackage(typeof(k8s.io.api.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurations() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸappsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸappsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸappsꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸautoscalingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸautoscalingꓸv2() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸbatchꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸbatchꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcertificatesꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoordinationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸdiscoveryꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸeventsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸeventsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸflowcontrolꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸimagepolicyꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.imagepolicy.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnetworkingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnodeꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸnodeꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸpolicyꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸrbacꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸrbacꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸresourceꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸresourceꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸresourceꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸschedulingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstorageꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstorageꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.applyconfigurations.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸcached() => builtin.initPackage(typeof(k8s.io.client_go.discovery.cachedΔ.memory_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸcachedꓸdisk() => builtin.initPackage(typeof(k8s.io.client_go.discovery.cached.disk_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸcachedꓸmemory() => builtin.initPackage(typeof(k8s.io.client_go.discovery.cached.memory_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.discovery.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamic() => builtin.initPackage(typeof(k8s.io.client_go.dynamic_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamicꓸdynamicinformer() => builtin.initPackage(typeof(k8s.io.client_go.dynamic.dynamicinformer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamicꓸdynamiclister() => builtin.initPackage(typeof(k8s.io.client_go.dynamic.dynamiclister_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdynamicꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.dynamic.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeatures() => builtin.initPackage(typeof(k8s.io.client_go.features_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeaturesꓸtesting() => builtin.initPackage(typeof(k8s.io.client_go.features.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformers() => builtin.initPackage(typeof(k8s.io.client_go.informers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸadmissionregistration() => builtin.initPackage(typeof(k8s.io.client_go.informers.admissionregistration_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸapiserverinternal() => builtin.initPackage(typeof(k8s.io.client_go.informers.apiserverinternal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸapps() => builtin.initPackage(typeof(k8s.io.client_go.informers.apps_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸappsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸappsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸappsꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.informers.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸautoscaling() => builtin.initPackage(typeof(k8s.io.client_go.informers.autoscaling_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸautoscalingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸautoscalingꓸv2() => builtin.initPackage(typeof(k8s.io.client_go.informers.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸbatch() => builtin.initPackage(typeof(k8s.io.client_go.informers.batch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸbatchꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸbatchꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcertificates() => builtin.initPackage(typeof(k8s.io.client_go.informers.certificates_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcertificatesꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoordination() => builtin.initPackage(typeof(k8s.io.client_go.informers.coordination_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoordinationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(k8s.io.client_go.informers.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcore() => builtin.initPackage(typeof(k8s.io.client_go.informers.core_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoreꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸdiscovery() => builtin.initPackage(typeof(k8s.io.client_go.informers.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸdiscoveryꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸevents() => builtin.initPackage(typeof(k8s.io.client_go.informers.events_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸeventsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸeventsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸextensions() => builtin.initPackage(typeof(k8s.io.client_go.informers.extensions_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrol() => builtin.initPackage(typeof(k8s.io.client_go.informers.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrolꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.informers.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(k8s.io.client_go.informers.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸlifecycle() => builtin.initPackage(typeof(k8s.io.client_go.informers.lifecycle_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnetworking() => builtin.initPackage(typeof(k8s.io.client_go.informers.networking_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnetworkingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnode() => builtin.initPackage(typeof(k8s.io.client_go.informers.node_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnodeꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnodeꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸpolicy() => builtin.initPackage(typeof(k8s.io.client_go.informers.policy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸpolicyꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸrbac() => builtin.initPackage(typeof(k8s.io.client_go.informers.rbac_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸrbacꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸrbacꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresource() => builtin.initPackage(typeof(k8s.io.client_go.informers.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresourceꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.informers.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresourceꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresourceꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.informers.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸscheduling() => builtin.initPackage(typeof(k8s.io.client_go.informers.scheduling_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸschedulingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.informers.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstorage() => builtin.initPackage(typeof(k8s.io.client_go.informers.storage_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstoragemigration() => builtin.initPackage(typeof(k8s.io.client_go.informers.storagemigration_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstorageꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.informers.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.informers.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstorageꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.informers.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.admissionregistration.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸapiserverinternalꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta2ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.apps.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authentication.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authorization.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authorization.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.authorization.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.autoscaling.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv2() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv2ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.autoscaling.v2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.batch.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.batch.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.certificates.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1alpha2ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1alpha2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.coordination.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.core.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.discovery.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.discovery.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.events.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.events.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta2ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta3ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.flowcontrol.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸlifecycleꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.networking.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.networking.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.node.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.policy.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.policy.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.rbac.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1alpha3ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1alpha3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta2ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.resource.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1alpha3ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.scheduling.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storagemigration.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1beta1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1ꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.kubernetes.typed.storage.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlisters() => builtin.initPackage(typeof(k8s.io.client_go.listers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸappsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸappsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸappsꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.listers.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸautoscalingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸautoscalingꓸv2() => builtin.initPackage(typeof(k8s.io.client_go.listers.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸbatchꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸbatchꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcertificatesꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoordinationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(k8s.io.client_go.listers.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoreꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸdiscoveryꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸeventsꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸeventsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸflowcontrolꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.listers.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(k8s.io.client_go.listers.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸimagepolicyꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.imagepolicy.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnetworkingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnodeꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸnodeꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸpolicyꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸrbacꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸrbacꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.listers.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.listers.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸschedulingꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(k8s.io.client_go.listers.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstorageꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.listers.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(k8s.io.client_go.listers.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstorageꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.listers.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadata() => builtin.initPackage(typeof(k8s.io.client_go.metadata_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadataꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.metadata.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadataꓸmetadatainformer() => builtin.initPackage(typeof(k8s.io.client_go.metadata.metadatainformer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadataꓸmetadatalister() => builtin.initPackage(typeof(k8s.io.client_go.metadata.metadatalister_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi() => builtin.initPackage(typeof(k8s.io.client_go.openapi_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi3() => builtin.initPackage(typeof(k8s.io.client_go.openapi3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapiꓸcached() => builtin.initPackage(typeof(k8s.io.client_go.openapi.cached_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapiꓸopenapitest() => builtin.initPackage(typeof(k8s.io.client_go.openapi.openapitest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthentication() => builtin.initPackage(typeof(k8s.io.client_go.pkg.apis.clientauthentication_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸinstall() => builtin.initPackage(typeof(k8s.io.client_go.pkg.apis.clientauthentication.install_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.pkg.apis.clientauthentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.pkg.apis.clientauthentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸversion() => builtin.initPackage(typeof(k8s.io.client_go.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauth() => builtin.initPackage(typeof(k8s.io.client_go.plugin.pkg.client.auth_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸazure() => builtin.initPackage(typeof(k8s.io.client_go.plugin.pkg.client.auth.azure_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸexec() => builtin.initPackage(typeof(k8s.io.client_go.plugin.pkg.client.auth.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸgcp() => builtin.initPackage(typeof(k8s.io.client_go.plugin.pkg.client.auth.gcp_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸoidc() => builtin.initPackage(typeof(k8s.io.client_go.plugin.pkg.client.auth.oidc_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrestmapper() => builtin.initPackage(typeof(k8s.io.client_go.restmapper_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrestꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.rest.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrestꓸwatch() => builtin.initPackage(typeof(k8s.io.client_go.rest.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscale() => builtin.initPackage(typeof(k8s.io.client_go.scale_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸfake() => builtin.initPackage(typeof(k8s.io.client_go.scale.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸscheme() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsint() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.appsint_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.appsv1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸappsv1beta2() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.appsv1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸautoscalingv1() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.autoscalingv1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸextensionsint() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.extensionsint_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸscaleꓸschemeꓸextensionsv1beta1() => builtin.initPackage(typeof(k8s.io.client_go.scale.scheme.extensionsv1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(k8s.io.client_go.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸthird_partyꓸforkedꓸgolangꓸtemplate() => builtin.initPackage(typeof(k8s.io.client_go.third_party.forked.golang.template_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸthird_partyꓸforkedꓸhttpcache() => builtin.initPackage(typeof(k8s.io.client_go.third_party.forked.httpcache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸauth() => builtin.initPackage(typeof(k8s.io.client_go.tools.auth_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸauthꓸexec() => builtin.initPackage(typeof(k8s.io.client_go.tools.auth.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcacheꓸsynctrack() => builtin.initPackage(typeof(k8s.io.client_go.tools.cache.synctrack_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcacheꓸtesting() => builtin.initPackage(typeof(k8s.io.client_go.tools.cache.testing.framework_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmd() => builtin.initPackage(typeof(k8s.io.client_go.tools.clientcmd_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapi() => builtin.initPackage(typeof(k8s.io.client_go.tools.clientcmd.api_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapiꓸlatest() => builtin.initPackage(typeof(k8s.io.client_go.tools.clientcmd.api.latest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapiꓸv1() => builtin.initPackage(typeof(k8s.io.client_go.tools.clientcmd.api.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸevents() => builtin.initPackage(typeof(k8s.io.client_go.tools.events_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸleaderelection() => builtin.initPackage(typeof(k8s.io.client_go.tools.leaderelection_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸleaderelectionꓸresourcelock() => builtin.initPackage(typeof(k8s.io.client_go.tools.leaderelection.resourcelock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸmetrics() => builtin.initPackage(typeof(k8s.io.client_go.tools.metrics_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸpager() => builtin.initPackage(typeof(k8s.io.client_go.tools.pager_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸportforward() => builtin.initPackage(typeof(k8s.io.client_go.tools.portforward_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸrecord() => builtin.initPackage(typeof(k8s.io.client_go.tools.record_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸrecordꓸutil() => builtin.initPackage(typeof(k8s.io.client_go.tools.@record.util_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸreference() => builtin.initPackage(typeof(k8s.io.client_go.tools.reference_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸremotecommand() => builtin.initPackage(typeof(k8s.io.client_go.tools.remotecommand_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸwatch() => builtin.initPackage(typeof(k8s.io.client_go.tools.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransport() => builtin.initPackage(typeof(k8s.io.client_go.transport_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransportꓸspdy() => builtin.initPackage(typeof(k8s.io.client_go.transport.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransportꓸwebsocket() => builtin.initPackage(typeof(k8s.io.client_go.transport.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸapply() => builtin.initPackage(typeof(k8s.io.client_go.util.apply_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcert() => builtin.initPackage(typeof(k8s.io.client_go.util.cert_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcertificate() => builtin.initPackage(typeof(k8s.io.client_go.util.certificate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcertificateꓸcsr() => builtin.initPackage(typeof(k8s.io.client_go.util.certificate.csr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸconnrotation() => builtin.initPackage(typeof(k8s.io.client_go.util.connrotation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸconsistencydetector() => builtin.initPackage(typeof(k8s.io.client_go.util.consistencydetector_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcsaupgrade() => builtin.initPackage(typeof(k8s.io.client_go.util.csaupgrade_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸexec() => builtin.initPackage(typeof(k8s.io.client_go.util.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸflowcontrol() => builtin.initPackage(typeof(k8s.io.client_go.util.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸhomedir() => builtin.initPackage(typeof(k8s.io.client_go.util.homedir_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸjsonpath() => builtin.initPackage(typeof(k8s.io.client_go.util.jsonpath_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸkeyutil() => builtin.initPackage(typeof(k8s.io.client_go.util.keyutil_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸretry() => builtin.initPackage(typeof(k8s.io.client_go.util.retry_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸtesting() => builtin.initPackage(typeof(k8s.io.client_go.util.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸwatchlist() => builtin.initPackage(typeof(k8s.io.client_go.util.watchlist_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸworkqueue() => builtin.initPackage(typeof(k8s.io.client_go.util.workqueue_package));
    // </ImportInitializers>
}
