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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.authorization.v1_package;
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
[assembly: GoImplement<LocalSubjectAccessReview, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<SelfSubjectAccessReview, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<SelfSubjectRulesReview, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<SubjectAccessReview, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(FieldSelectorAttributes))]
[assembly: GoFieldAccess(typeof(LabelSelectorAttributes))]
[assembly: GoFieldAccess(typeof(LocalSubjectAccessReview))]
[assembly: GoFieldAccess(typeof(NonResourceRule))]
[assembly: GoFieldAccess(typeof(ResourceAttributes))]
[assembly: GoFieldAccess(typeof(ResourceRule))]
[assembly: GoFieldAccess(typeof(SelfSubjectAccessReview))]
[assembly: GoFieldAccess(typeof(SelfSubjectAccessReviewSpec))]
[assembly: GoFieldAccess(typeof(SelfSubjectRulesReview))]
[assembly: GoFieldAccess(typeof(SubjectAccessReview))]
[assembly: GoFieldAccess(typeof(SubjectAccessReviewSpec))]
[assembly: GoFieldAccess(typeof(SubjectRulesReviewStatus))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/generated.pb.go", "generated.pb.cs", "AB1GlJSUlJSUlJSUlJSUlJSUlLKCgoKClKaCgqaCgoKCgoKCgoKCgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCpqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCpoKCgoKCgqaCgoKCgoKmprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgpSCgoKCgoKClIKUgoKCgoKCgoKCpoKCgoKCgqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgpSUgoKCgoKCgoKCgoKCgoKUlIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKUlIKCgoKCgoKUgpSCpoKCgoKClIKUgqamgoKCgoKClIKUooKUgoKCgoKmprKClIKCgoKCsoKmprKClIKCgoKCsoKmpqKClIKCgoKCgoKCprKClIKCgoKCgqaygpSCgoKCgqaCgoKmprKClIKCgoKCgoKCgoKCgoKCgoKCgpSCgpSmsoKUgoKCgoKmgoKCpoKCgqaCgoKmpqKClIKCgoKCgoKCprKClIKCgoKUgoKUpqKClIKCgoKCgoKCprKClIKCgoKmooKUgoKCgoKCgoKmsoKUgoKCgpSCgpSCgoKCgqaCgoKCgoKmgoKmsoKUgoKCgoKCgoKmsoKUgoKCsoKmgrKCpoKCgqaClIKUooKUgoKUgsqUooKUgoKUgsqUooKU3JSigpTKlKKClMqUooKUAAsYlKKClO6UooKU3JSigpTKlKKClNyUooKUuJSigpTclKKClIKClIKCgpSCAAgSlKKClO6UooKUgrKUgoKylILulIKCgpSClIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgpSUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaClIKClIKUgoLYtIKCgpSClIKCgoKmgpS0tIKUtLSkgpSCpqiCgg==", "", "", "1370=Sprintf/1/1/1;1388=Sprintf/1/1/1;1401=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1415=Sprintf/1/2/1,Sprintf/2/2/2;1428=Sprintf/1/2/1,Sprintf/2/2/2;1441=Sprintf/1/7/1,Sprintf/2/7/2,Sprintf/3/7/3,Sprintf/4/7/4,Sprintf/5/7/5,Sprintf/6/7/6,Sprintf/7/7/7,String/1/2/8,Replace/1/2/8,String/2/2/9,Replace/2/2/9;1461=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4;1476=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1490=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;1503=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1517=Sprintf/1/1/1;1529=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1553=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2,Sprintf/1/3/3,Sprintf/2/3/4,Sprintf/3/3/6;1570=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4;1601=Sprintf/1/2/3,Sprintf/2/2/4")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/register.go", "register.cs", "ABw6poLMkqKYot6C")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/types.go", "types.cs", "AFPWA4I=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ83IKm3IKm7oKm3IKm3IKmAAwagqYABxCCpu6CptyCpu6CpsqCpu6CpgAJFIKmAAcQgqYABxCC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABk8soKCgoK6goKUgoKosoKCgoKCpqiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSoooKoooKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUgoKClKiCgpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKClIKCgpSogoKUgoKosoKCgoKCqIKClIKCqIKClKiigqiigpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUgoKCsoKClIKClKaogoKUgoKoooKoooKUgoKosoKCgoKCpoKCgoKmqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/authorization/v1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.authorization;

using static global::go.k8s.io.api.authorization.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1", ImportPath = "k8s.io/api/authorization/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ExtraValue {}
    [GoBoxViews] public partial struct FieldSelectorAttributes {}
    [GoBoxViews] public partial struct LabelSelectorAttributes {}
    [GoBoxViews] public partial struct LocalSubjectAccessReview {}
    public partial struct NonResourceAttributes {}
    [GoBoxViews] public partial struct NonResourceRule {}
    [GoBoxViews] public partial struct ResourceAttributes {}
    [GoBoxViews] public partial struct ResourceRule {}
    [GoBoxViews] public partial struct SelfSubjectAccessReview {}
    [GoBoxViews] public partial struct SelfSubjectAccessReviewSpec {}
    [GoBoxViews] public partial struct SelfSubjectRulesReview {}
    public partial struct SelfSubjectRulesReviewSpec {}
    [GoBoxViews] public partial struct SubjectAccessReview {}
    [GoBoxViews] public partial struct SubjectAccessReviewSpec {}
    public partial struct SubjectAccessReviewStatus {}
    [GoBoxViews] public partial struct SubjectRulesReviewStatus {}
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
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.ExtraValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExtraValue;
[GoMethodHost(typeof(v1_package.FieldSelectorAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFieldSelectorAttributes;
[GoMethodHost(typeof(v1_package.LabelSelectorAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLabelSelectorAttributes;
[GoMethodHost(typeof(v1_package.LocalSubjectAccessReview)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLocalSubjectAccessReview;
[GoMethodHost(typeof(v1_package.NonResourceAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNonResourceAttributes;
[GoMethodHost(typeof(v1_package.NonResourceRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNonResourceRule;
[GoMethodHost(typeof(v1_package.ResourceAttributes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceAttributes;
[GoMethodHost(typeof(v1_package.ResourceRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceRule;
[GoMethodHost(typeof(v1_package.SelfSubjectAccessReview)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSelfSubjectAccessReview;
[GoMethodHost(typeof(v1_package.SelfSubjectAccessReviewSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSelfSubjectAccessReviewSpec;
[GoMethodHost(typeof(v1_package.SelfSubjectRulesReview)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSelfSubjectRulesReview;
[GoMethodHost(typeof(v1_package.SelfSubjectRulesReviewSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSelfSubjectRulesReviewSpec;
[GoMethodHost(typeof(v1_package.SubjectAccessReview)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSubjectAccessReview;
[GoMethodHost(typeof(v1_package.SubjectAccessReviewSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSubjectAccessReviewSpec;
[GoMethodHost(typeof(v1_package.SubjectAccessReviewStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSubjectAccessReviewStatus;
[GoMethodHost(typeof(v1_package.SubjectRulesReviewStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSubjectRulesReviewStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛExtraValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExtraValue m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ExtraValue m) => v1_package.Marshal⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ExtraValue m, slice<byte> dAtA) => v1_package.MarshalTo⁔(m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ExtraValue m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ExtraValue m) => v1_package.Size⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExtraValue m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ExtraValue t) => v1_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ExtraValue @inʗp, ж<ExtraValue> Ꮡout) => v1_package.DeepCopyInto⁔(@inʗp, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ExtraValue DeepCopy(this ExtraValue @in) => v1_package.DeepCopy⁔(@in);
}
partial class v1ᴛFieldSelectorAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FieldSelectorAttributes m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FieldSelectorAttributes> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FieldSelectorAttributes> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FieldSelectorAttributes m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FieldSelectorAttributes> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldSelectorAttributes> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FieldSelectorAttributes m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FieldSelectorAttributes _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FieldSelectorAttributes> Ꮡin, ж<FieldSelectorAttributes> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldSelectorAttributes> DeepCopy(this ж<FieldSelectorAttributes> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FieldSelectorAttributes @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛLabelSelectorAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LabelSelectorAttributes m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LabelSelectorAttributes> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LabelSelectorAttributes> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref LabelSelectorAttributes m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LabelSelectorAttributes> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LabelSelectorAttributes> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LabelSelectorAttributes m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LabelSelectorAttributes _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LabelSelectorAttributes> Ꮡin, ж<LabelSelectorAttributes> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorAttributes> DeepCopy(this ж<LabelSelectorAttributes> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LabelSelectorAttributes @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛLocalSubjectAccessReview {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LocalSubjectAccessReview m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LocalSubjectAccessReview> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LocalSubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<LocalSubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LocalSubjectAccessReview> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LocalSubjectAccessReview> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LocalSubjectAccessReview m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LocalSubjectAccessReview _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LocalSubjectAccessReview> Ꮡin, ж<LocalSubjectAccessReview> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalSubjectAccessReview> DeepCopy(this ж<LocalSubjectAccessReview> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<LocalSubjectAccessReview> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LocalSubjectAccessReview @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref LocalSubjectAccessReview @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛNonResourceAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NonResourceAttributes m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NonResourceAttributes> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NonResourceAttributes> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NonResourceAttributes m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NonResourceAttributes> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NonResourceAttributes> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NonResourceAttributes m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NonResourceAttributes _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref NonResourceAttributes @in, ж<NonResourceAttributes> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonResourceAttributes> DeepCopy(this ж<NonResourceAttributes> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NonResourceAttributes @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNonResourceRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NonResourceRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NonResourceRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NonResourceRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NonResourceRule m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NonResourceRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NonResourceRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NonResourceRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NonResourceRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NonResourceRule> Ꮡin, ж<NonResourceRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonResourceRule> DeepCopy(this ж<NonResourceRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NonResourceRule @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceAttributes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceAttributes m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceAttributes> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceAttributes> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceAttributes m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceAttributes> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceAttributes> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceAttributes m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceAttributes _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceAttributes> Ꮡin, ж<ResourceAttributes> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceAttributes> DeepCopy(this ж<ResourceAttributes> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceAttributes @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceRule m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceRule> Ꮡin, ж<ResourceRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceRule> DeepCopy(this ж<ResourceRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceRule @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛSelfSubjectAccessReview {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SelfSubjectAccessReview m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SelfSubjectAccessReview> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SelfSubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<SelfSubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SelfSubjectAccessReview> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SelfSubjectAccessReview> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SelfSubjectAccessReview m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SelfSubjectAccessReview _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SelfSubjectAccessReview> Ꮡin, ж<SelfSubjectAccessReview> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SelfSubjectAccessReview> DeepCopy(this ж<SelfSubjectAccessReview> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<SelfSubjectAccessReview> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SelfSubjectAccessReview @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref SelfSubjectAccessReview @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛSelfSubjectAccessReviewSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SelfSubjectAccessReviewSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SelfSubjectAccessReviewSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SelfSubjectAccessReviewSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SelfSubjectAccessReviewSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SelfSubjectAccessReviewSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SelfSubjectAccessReviewSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SelfSubjectAccessReviewSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SelfSubjectAccessReviewSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SelfSubjectAccessReviewSpec> Ꮡin, ж<SelfSubjectAccessReviewSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SelfSubjectAccessReviewSpec> DeepCopy(this ж<SelfSubjectAccessReviewSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SelfSubjectAccessReviewSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛSelfSubjectRulesReview {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SelfSubjectRulesReview m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SelfSubjectRulesReview> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SelfSubjectRulesReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<SelfSubjectRulesReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SelfSubjectRulesReview> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SelfSubjectRulesReview> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SelfSubjectRulesReview m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SelfSubjectRulesReview _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SelfSubjectRulesReview> Ꮡin, ж<SelfSubjectRulesReview> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SelfSubjectRulesReview> DeepCopy(this ж<SelfSubjectRulesReview> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<SelfSubjectRulesReview> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SelfSubjectRulesReview @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref SelfSubjectRulesReview @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛSelfSubjectRulesReviewSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SelfSubjectRulesReviewSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SelfSubjectRulesReviewSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SelfSubjectRulesReviewSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SelfSubjectRulesReviewSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SelfSubjectRulesReviewSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SelfSubjectRulesReviewSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SelfSubjectRulesReviewSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SelfSubjectRulesReviewSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref SelfSubjectRulesReviewSpec @in, ж<SelfSubjectRulesReviewSpec> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SelfSubjectRulesReviewSpec> DeepCopy(this ж<SelfSubjectRulesReviewSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SelfSubjectRulesReviewSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛSubjectAccessReview {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SubjectAccessReview m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SubjectAccessReview> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<SubjectAccessReview> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SubjectAccessReview> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SubjectAccessReview> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SubjectAccessReview m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SubjectAccessReview _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SubjectAccessReview> Ꮡin, ж<SubjectAccessReview> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectAccessReview> DeepCopy(this ж<SubjectAccessReview> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<SubjectAccessReview> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SubjectAccessReview @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref SubjectAccessReview @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛSubjectAccessReviewSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SubjectAccessReviewSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SubjectAccessReviewSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SubjectAccessReviewSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SubjectAccessReviewSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SubjectAccessReviewSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SubjectAccessReviewSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SubjectAccessReviewSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SubjectAccessReviewSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SubjectAccessReviewSpec> Ꮡin, ж<SubjectAccessReviewSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectAccessReviewSpec> DeepCopy(this ж<SubjectAccessReviewSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SubjectAccessReviewSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛSubjectAccessReviewStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SubjectAccessReviewStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SubjectAccessReviewStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SubjectAccessReviewStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SubjectAccessReviewStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SubjectAccessReviewStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SubjectAccessReviewStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SubjectAccessReviewStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SubjectAccessReviewStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref SubjectAccessReviewStatus @in, ж<SubjectAccessReviewStatus> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectAccessReviewStatus> DeepCopy(this ж<SubjectAccessReviewStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SubjectAccessReviewStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛSubjectRulesReviewStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SubjectRulesReviewStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SubjectRulesReviewStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SubjectRulesReviewStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SubjectRulesReviewStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SubjectRulesReviewStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SubjectRulesReviewStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SubjectRulesReviewStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SubjectRulesReviewStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<SubjectRulesReviewStatus> Ꮡin, ж<SubjectRulesReviewStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectRulesReviewStatus> DeepCopy(this ж<SubjectRulesReviewStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SubjectRulesReviewStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
