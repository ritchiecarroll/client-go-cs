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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.flowcontrol.v1beta2_package;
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
[assembly: GoImplement<FlowSchema, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<FlowSchemaList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PriorityLevelConfiguration, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PriorityLevelConfigurationList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ExemptPriorityLevelConfiguration))]
[assembly: GoFieldAccess(typeof(FlowSchema))]
[assembly: GoFieldAccess(typeof(FlowSchemaCondition))]
[assembly: GoFieldAccess(typeof(FlowSchemaList))]
[assembly: GoFieldAccess(typeof(FlowSchemaSpec))]
[assembly: GoFieldAccess(typeof(FlowSchemaStatus))]
[assembly: GoFieldAccess(typeof(LimitResponse))]
[assembly: GoFieldAccess(typeof(LimitedPriorityLevelConfiguration))]
[assembly: GoFieldAccess(typeof(NonResourcePolicyRule))]
[assembly: GoFieldAccess(typeof(PolicyRulesWithSubjects))]
[assembly: GoFieldAccess(typeof(PriorityLevelConfiguration))]
[assembly: GoFieldAccess(typeof(PriorityLevelConfigurationCondition))]
[assembly: GoFieldAccess(typeof(PriorityLevelConfigurationList))]
[assembly: GoFieldAccess(typeof(PriorityLevelConfigurationSpec))]
[assembly: GoFieldAccess(typeof(PriorityLevelConfigurationStatus))]
[assembly: GoFieldAccess(typeof(ResourcePolicyRule))]
[assembly: GoFieldAccess(typeof(Subject))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/generated.pb.go", "generated.pb.cs", "ABtAlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJTCgoKCgpSmooKmgoKCgoKCgoKUgoKClKbCgoKCgpSmooKmgoKCgoKCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKCgoKCgoKCgoKCgpSClIKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgoKUgpSClIKCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKCgpSCgoKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKClIKUgqamsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCprKCgoKClKaCgqaigoKCgoKCgoKCgoKCgoKCgoKUgpSCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgpSUgoKCgoKCgoKmgoKCgoKCpoKCgoKCgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgqaCgoKCgoKUgpSygpSCgoKUgpSmsoKUgoKCgqaigpSCgoKCgoKCgqaygpSCgoKCgoKCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKCgoKCgpSCsoKmprKClIKCgrKCpqaygpSCgoKCprKClIKCgoKCgpSmsoKUgoKCgoKClIKUprKClIKCgoKCpoKCgqamsoKUgoKCsoKmgrKCpoKygqamooKUgoKCgoKCgoKmsoKUgoKCgoKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKmsoKUgoKCgoKClIKClKaygpSCgoKygqamsoKUgoKCgoKmsoKUgoKCgoKmgoKCpoKCgqaCgoKCpqaygpSCgoKCgoKmsoKUgoKCgoKClIKClIKClKaygpSCgoKCpoKUgpSigpTKlKKClLiUooKU3JSigpQABxCUooKUgrKUgsqUooKUgrKUgu6UooKUgrKUgriUooKUuJSigpTKlKKClO6UooKUypSigpSCspSCgrKUgoKylILclKKClNyUooKUAAcQlKKClIKylILKlKKClLiUooKU3JSigpSCspSCuJSigpTclKKClAAHEJSigpTKlKKClO6UooKUuJSCgoKUgpSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "1744=valueToStringGenerated/1/2/1,valueToStringGenerated/2/2/2;1757=Sprintf/1/1/1;1769=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1783=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Replace/1/2/3,Replace/2/2/3,Sprintf/4/5/4,Sprintf/5/5/5;1807=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;1828=String/1/2/1,Replace/1/3/1,Replace/2/3/1,Sprintf/1/1/2,String/2/2/3,Replace/3/3/3;1863=Sprintf/1/1/1;1875=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;1888=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,valueToStringGenerated/1/2/3,valueToStringGenerated/2/2/4;1903=Sprintf/1/2/1,Sprintf/2/2/2;1954=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1968=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Replace/1/2/3,Replace/2/2/3,Sprintf/4/5/4,Sprintf/5/5/5;1992=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2005=Sprintf/1/1/1;2017=Sprintf/1/1/1,String/1/2/2,Replace/1/2/2,String/2/2/3,Replace/2/2/3;2051=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;2065=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Sprintf/4/5/4,Sprintf/5/5/5;2081=Sprintf/1/2/1,Sprintf/2/2/2;2094=Sprintf/1/1/1,String/1/3/2,Replace/1/3/2,String/2/3/3,Replace/2/3/3,String/3/3/4,Replace/3/3/4;2109=Sprintf/1/1/1")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/register.go", "register.cs", "ABw6poKogsqkmKLMgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ83IKmyoKm7oKmAAgSgqbcgqYABxCCpsqCpsqCptyCpgAHEIKm3IKm7oKm7oKmAAgSgqbcgqbKgqbugqbKgqbugqYACBKCptyCpgAHEIKmyoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABg6soKCgoKUgoKClKiCgpSCgqiigqiigpSCgqiygoKCgoKogoKUgoKogoKUqKKCgqiigpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgpSCgoKCpqiCgpSCgqiygoKCgoKmqIKClIKCqKKCqKKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKUgoKClKiCgpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKCgqaCgoKCpoKCgoKmqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSoooKCqKKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSoooKoooKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCgoKmqIKClIKCqKKCqKKClIKCqLKCgoKClIKCgpSCgoKUgoKClKiCgpSCgqiigqiigpSCgqiygoKCgpSCgoKUgoKClKiCgpSCgqiigqiigpSCgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/flowcontrol/v1beta2/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABY8gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.flowcontrol;

using static global::go.k8s.io.api.flowcontrol.v1beta2_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/api/flowcontrol/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ConditionStatus {}
    [GoBoxViews] public partial struct ExemptPriorityLevelConfiguration {}
    public partial struct FlowDistinguisherMethod {}
    public partial struct FlowDistinguisherMethodType {}
    [GoBoxViews] public partial struct FlowSchema {}
    [GoBoxViews] public partial struct FlowSchemaCondition {}
    public partial struct FlowSchemaConditionType {}
    [GoBoxViews] public partial struct FlowSchemaList {}
    [GoBoxViews] public partial struct FlowSchemaSpec {}
    [GoBoxViews] public partial struct FlowSchemaStatus {}
    public partial struct GroupSubject {}
    [GoBoxViews] public partial struct LimitResponse {}
    public partial struct LimitResponseType {}
    [GoBoxViews] public partial struct LimitedPriorityLevelConfiguration {}
    [GoBoxViews] public partial struct NonResourcePolicyRule {}
    [GoBoxViews] public partial struct PolicyRulesWithSubjects {}
    [GoBoxViews] public partial struct PriorityLevelConfiguration {}
    [GoBoxViews] public partial struct PriorityLevelConfigurationCondition {}
    public partial struct PriorityLevelConfigurationConditionType {}
    [GoBoxViews] public partial struct PriorityLevelConfigurationList {}
    public partial struct PriorityLevelConfigurationReference {}
    [GoBoxViews] public partial struct PriorityLevelConfigurationSpec {}
    [GoBoxViews] public partial struct PriorityLevelConfigurationStatus {}
    public partial struct PriorityLevelEnablement {}
    public partial struct QueuingConfiguration {}
    [GoBoxViews] public partial struct ResourcePolicyRule {}
    public partial struct ServiceAccountSubject {}
    [GoBoxViews] public partial struct Subject {}
    public partial struct SubjectKind {}
    public partial struct UserSubject {}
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
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta2_package.ExemptPriorityLevelConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛExemptPriorityLevelConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowDistinguisherMethod)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowDistinguisherMethod;
[GoMethodHost(typeof(v1beta2_package.FlowSchema)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchema;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaCondition;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaList;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaSpec;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaStatus;
[GoMethodHost(typeof(v1beta2_package.GroupSubject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛGroupSubject;
[GoMethodHost(typeof(v1beta2_package.LimitResponse)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛLimitResponse;
[GoMethodHost(typeof(v1beta2_package.LimitedPriorityLevelConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛLimitedPriorityLevelConfiguration;
[GoMethodHost(typeof(v1beta2_package.NonResourcePolicyRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNonResourcePolicyRule;
[GoMethodHost(typeof(v1beta2_package.PolicyRulesWithSubjects)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPolicyRulesWithSubjects;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationCondition;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationList;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationReference;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationSpec;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationStatus;
[GoMethodHost(typeof(v1beta2_package.QueuingConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛQueuingConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourcePolicyRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourcePolicyRule;
[GoMethodHost(typeof(v1beta2_package.ServiceAccountSubject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛServiceAccountSubject;
[GoMethodHost(typeof(v1beta2_package.Subject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛSubject;
[GoMethodHost(typeof(v1beta2_package.UserSubject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛUserSubject;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛExemptPriorityLevelConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExemptPriorityLevelConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExemptPriorityLevelConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExemptPriorityLevelConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExemptPriorityLevelConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExemptPriorityLevelConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExemptPriorityLevelConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExemptPriorityLevelConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExemptPriorityLevelConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExemptPriorityLevelConfiguration> Ꮡin, ж<ExemptPriorityLevelConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExemptPriorityLevelConfiguration> DeepCopy(this ж<ExemptPriorityLevelConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExemptPriorityLevelConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛFlowDistinguisherMethod {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowDistinguisherMethod m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowDistinguisherMethod> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowDistinguisherMethod> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FlowDistinguisherMethod m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowDistinguisherMethod> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowDistinguisherMethod> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowDistinguisherMethod m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowDistinguisherMethod _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref FlowDistinguisherMethod @in, ж<FlowDistinguisherMethod> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowDistinguisherMethod> DeepCopy(this ж<FlowDistinguisherMethod> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowDistinguisherMethod @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛFlowSchema {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowSchema m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowSchema> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowSchema> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<FlowSchema> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowSchema> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowSchema> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowSchema m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowSchema _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FlowSchema> Ꮡin, ж<FlowSchema> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchema> DeepCopy(this ж<FlowSchema> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<FlowSchema> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowSchema @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref FlowSchema @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref FlowSchema @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref FlowSchema @in) => v1beta2_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref FlowSchema @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛFlowSchemaCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowSchemaCondition m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowSchemaCondition> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowSchemaCondition> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<FlowSchemaCondition> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowSchemaCondition> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowSchemaCondition> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowSchemaCondition m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowSchemaCondition _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref FlowSchemaCondition @in, ж<FlowSchemaCondition> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaCondition> DeepCopy(this ж<FlowSchemaCondition> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowSchemaCondition @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛFlowSchemaList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowSchemaList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowSchemaList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowSchemaList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FlowSchemaList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowSchemaList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowSchemaList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowSchemaList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowSchemaList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FlowSchemaList> Ꮡin, ж<FlowSchemaList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaList> DeepCopy(this ж<FlowSchemaList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<FlowSchemaList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowSchemaList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref FlowSchemaList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref FlowSchemaList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref FlowSchemaList @in) => v1beta2_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref FlowSchemaList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛFlowSchemaSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowSchemaSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowSchemaSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowSchemaSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FlowSchemaSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowSchemaSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowSchemaSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowSchemaSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowSchemaSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FlowSchemaSpec> Ꮡin, ж<FlowSchemaSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaSpec> DeepCopy(this ж<FlowSchemaSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowSchemaSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛFlowSchemaStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FlowSchemaStatus m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FlowSchemaStatus> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FlowSchemaStatus> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FlowSchemaStatus m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FlowSchemaStatus> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FlowSchemaStatus> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FlowSchemaStatus m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FlowSchemaStatus _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FlowSchemaStatus> Ꮡin, ж<FlowSchemaStatus> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaStatus> DeepCopy(this ж<FlowSchemaStatus> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FlowSchemaStatus @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛGroupSubject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupSubject m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupSubject> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupSubject> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupSubject m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupSubject> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GroupSubject> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupSubject m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this GroupSubject _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupSubject @in, ж<GroupSubject> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupSubject> DeepCopy(this ж<GroupSubject> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupSubject @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛLimitResponse {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LimitResponse m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LimitResponse> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LimitResponse> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref LimitResponse m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LimitResponse> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LimitResponse> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LimitResponse m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LimitResponse _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LimitResponse> Ꮡin, ж<LimitResponse> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitResponse> DeepCopy(this ж<LimitResponse> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LimitResponse @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛLimitedPriorityLevelConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LimitedPriorityLevelConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LimitedPriorityLevelConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LimitedPriorityLevelConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref LimitedPriorityLevelConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LimitedPriorityLevelConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LimitedPriorityLevelConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LimitedPriorityLevelConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LimitedPriorityLevelConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LimitedPriorityLevelConfiguration> Ꮡin, ж<LimitedPriorityLevelConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitedPriorityLevelConfiguration> DeepCopy(this ж<LimitedPriorityLevelConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LimitedPriorityLevelConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛNonResourcePolicyRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NonResourcePolicyRule m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NonResourcePolicyRule> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NonResourcePolicyRule> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NonResourcePolicyRule m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NonResourcePolicyRule> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NonResourcePolicyRule> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NonResourcePolicyRule m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NonResourcePolicyRule _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NonResourcePolicyRule> Ꮡin, ж<NonResourcePolicyRule> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonResourcePolicyRule> DeepCopy(this ж<NonResourcePolicyRule> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NonResourcePolicyRule @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛPolicyRulesWithSubjects {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PolicyRulesWithSubjects m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PolicyRulesWithSubjects> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PolicyRulesWithSubjects> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PolicyRulesWithSubjects m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PolicyRulesWithSubjects> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PolicyRulesWithSubjects> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PolicyRulesWithSubjects m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PolicyRulesWithSubjects _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PolicyRulesWithSubjects> Ꮡin, ж<PolicyRulesWithSubjects> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRulesWithSubjects> DeepCopy(this ж<PolicyRulesWithSubjects> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PolicyRulesWithSubjects @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛPriorityLevelConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<PriorityLevelConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PriorityLevelConfiguration> Ꮡin, ж<PriorityLevelConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfiguration> DeepCopy(this ж<PriorityLevelConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PriorityLevelConfiguration> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref PriorityLevelConfiguration @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref PriorityLevelConfiguration @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref PriorityLevelConfiguration @in) => v1beta2_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref PriorityLevelConfiguration @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛPriorityLevelConfigurationCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfigurationCondition m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfigurationCondition> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfigurationCondition> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<PriorityLevelConfigurationCondition> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfigurationCondition> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfigurationCondition> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfigurationCondition m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfigurationCondition _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref PriorityLevelConfigurationCondition @in, ж<PriorityLevelConfigurationCondition> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationCondition> DeepCopy(this ж<PriorityLevelConfigurationCondition> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfigurationCondition @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛPriorityLevelConfigurationList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfigurationList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfigurationList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfigurationList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PriorityLevelConfigurationList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfigurationList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfigurationList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfigurationList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfigurationList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PriorityLevelConfigurationList> Ꮡin, ж<PriorityLevelConfigurationList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationList> DeepCopy(this ж<PriorityLevelConfigurationList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PriorityLevelConfigurationList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfigurationList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref PriorityLevelConfigurationList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref PriorityLevelConfigurationList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref PriorityLevelConfigurationList @in) => v1beta2_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref PriorityLevelConfigurationList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛPriorityLevelConfigurationReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfigurationReference m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfigurationReference> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfigurationReference> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PriorityLevelConfigurationReference m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfigurationReference> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfigurationReference> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfigurationReference m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfigurationReference _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref PriorityLevelConfigurationReference @in, ж<PriorityLevelConfigurationReference> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationReference> DeepCopy(this ж<PriorityLevelConfigurationReference> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfigurationReference @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛPriorityLevelConfigurationSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfigurationSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfigurationSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfigurationSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PriorityLevelConfigurationSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfigurationSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfigurationSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfigurationSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfigurationSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PriorityLevelConfigurationSpec> Ꮡin, ж<PriorityLevelConfigurationSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationSpec> DeepCopy(this ж<PriorityLevelConfigurationSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfigurationSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛPriorityLevelConfigurationStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PriorityLevelConfigurationStatus m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PriorityLevelConfigurationStatus> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PriorityLevelConfigurationStatus> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PriorityLevelConfigurationStatus m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PriorityLevelConfigurationStatus> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PriorityLevelConfigurationStatus> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PriorityLevelConfigurationStatus m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PriorityLevelConfigurationStatus _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PriorityLevelConfigurationStatus> Ꮡin, ж<PriorityLevelConfigurationStatus> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationStatus> DeepCopy(this ж<PriorityLevelConfigurationStatus> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PriorityLevelConfigurationStatus @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛQueuingConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref QueuingConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<QueuingConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<QueuingConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref QueuingConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<QueuingConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<QueuingConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref QueuingConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this QueuingConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref QueuingConfiguration @in, ж<QueuingConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QueuingConfiguration> DeepCopy(this ж<QueuingConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this QueuingConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourcePolicyRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePolicyRule m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePolicyRule> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePolicyRule> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePolicyRule m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePolicyRule> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePolicyRule> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePolicyRule m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePolicyRule _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourcePolicyRule> Ꮡin, ж<ResourcePolicyRule> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRule> DeepCopy(this ж<ResourcePolicyRule> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePolicyRule @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛServiceAccountSubject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceAccountSubject m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceAccountSubject> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceAccountSubject> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceAccountSubject m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceAccountSubject> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceAccountSubject> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceAccountSubject m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceAccountSubject _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ServiceAccountSubject @in, ж<ServiceAccountSubject> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountSubject> DeepCopy(this ж<ServiceAccountSubject> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceAccountSubject @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛSubject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Subject m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Subject> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Subject> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Subject m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Subject> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Subject> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Subject m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Subject _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Subject> Ꮡin, ж<Subject> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Subject> DeepCopy(this ж<Subject> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Subject @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛUserSubject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref UserSubject m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<UserSubject> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<UserSubject> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref UserSubject m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<UserSubject> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<UserSubject> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref UserSubject m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this UserSubject _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref UserSubject @in, ж<UserSubject> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UserSubject> DeepCopy(this ж<UserSubject> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this UserSubject @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
