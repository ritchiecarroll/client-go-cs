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
using static go.k8s.io.api.resource.v1alpha3_package;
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
[assembly: GoImplement<DeviceTaint, fmt_package.Stringer>]
[assembly: GoImplement<DeviceTaintRule, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeviceTaintRuleList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourcePoolStatusRequest, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourcePoolStatusRequestList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(DeviceSelector))]
[assembly: GoFieldAccess(typeof(DeviceTaint))]
[assembly: GoFieldAccess(typeof(DeviceTaintRule))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleList))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleSpec))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleStatus))]
[assembly: GoFieldAccess(typeof(DeviceTaintSelector))]
[assembly: GoFieldAccess(typeof(PartitionTypeStatus))]
[assembly: GoFieldAccess(typeof(PoolStatus))]
[assembly: GoFieldAccess(typeof(ResourcePoolStatusRequest))]
[assembly: GoFieldAccess(typeof(ResourcePoolStatusRequestList))]
[assembly: GoFieldAccess(typeof(ResourcePoolStatusRequestSpec))]
[assembly: GoFieldAccess(typeof(ResourcePoolStatusRequestStatus))]
[assembly: GoFieldAccess(typeof(ShareableCapacityStatus))]
[assembly: GoFieldAccess(typeof(ShareableSummaryStatus))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/devicetaint.go", "devicetaint.cs", "ABYqloKCgpSUgpQ=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/generated.pb.go", "generated.pb.cs", "AB5GlJSUlJSUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKCgoKCgoKCgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKCgoKClKbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgpSCgoKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKUgpSCpoKCgoKClIKCgoKCgpSCgoKUgoKClIKCgpSCgoKUgoKCgoKUgoKCgoKCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKClIKUgpSCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKUgoKCgoKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKClIKUgqaCgoKCgpSClIKmpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKUgpSClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgoKClKaCgoKCgoKUgpSygpSCgoKCprKClIKCgoKUprKClIKCgoKCgoKCgoKUpqKClIKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKmsoKUgoKCsoKmprKClIKCgoKUgoKUgoKUprKClIKCgoKClIKUgoKmsoKUgoKCgoKCgoKUgpSClIKUgpSClIKCgpSCsoKmgoKUprKClIKCgoKCgoKClKaygpSCgoKCgrKCpqaygpSCgoKCgoKUgpSCgpSmsoKUgoKCsoKmgrKCpoKUprKClIKCgoKCgpSCgpSCgpSmsoKUgoKClIKUgrKCpqaClIKUooKUuJSigpS4lKKClNyUooKUgrKUgsqUooKUypSigpSCgpSCuJSigpTclKKClO6UooKUgrKUggAOHpSigpTclKKClIKylILKlKKClO6UooKUgrKUgoKClILclKKClO6UooKUgrKUgtyUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "1363=Sprintf/1/1/1;1375=String/1/1/1,Replace/1/1/1;1387=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;1409=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;1422=String/1/1/1,Replace/1/3/1,Sprintf/1/1/2,Replace/2/3/2,Replace/3/3/2;1452=valueToStringGenerated/1/3/1,valueToStringGenerated/2/3/2,valueToStringGenerated/3/3/3;1466=Sprintf/1/2/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3,Sprintf/2/2/4;1489=Sprintf/1/3/1,Sprintf/2/3/2,valueToStringGenerated/1/7/3,valueToStringGenerated/2/7/4,valueToStringGenerated/3/7/5,valueToStringGenerated/4/7/6,valueToStringGenerated/5/7/7,valueToStringGenerated/6/7/8,Sprintf/3/3/9,valueToStringGenerated/7/7/10,String/1/1/12,Replace/1/1/12;1512=Sprintf/1/1/1,Replace/1/5/1,Replace/2/5/1,String/1/2/2,Replace/3/5/2,Replace/4/5/2,String/2/2/3,Replace/5/5/3;1534=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;1547=Sprintf/1/1/1,valueToStringGenerated/1/3/2,valueToStringGenerated/2/3/3,valueToStringGenerated/3/3/4;1575=valueToStringGenerated/1/1/3;1589=Sprintf/1/4/1,Sprintf/2/4/2,Replace/1/3/2,Sprintf/3/4/3,Replace/2/3/3,Sprintf/4/4/4,Replace/3/3/4;1612=valueToStringGenerated/1/2/1,valueToStringGenerated/2/2/2")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/register.go", "register.cs", "ABw6poLOopiiAAUQgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8yoKmyoKmAAcQgqbugqbcgqbcgqbKgqbugqYABxCCpgAPIIKm7oKm3IKmAAcQgqbugqYABxCCpu6C")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABo8ooKoooKUgoKosoKCgoKUqIKClIKCqLKCgoKUqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSCqIKClIKCqLKCgoKCgqaogoKUgoKosoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKCpoKCgpSogoKUgoKosoKCgoKCgoKUqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClIKCgoKmgoKCgqaogoKUgoKosoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgoKmqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1alpha3/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.resource;

using static global::go.k8s.io.api.resource.v1alpha3_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1alpha3", ImportPath = "k8s.io/api/resource/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CELDeviceSelector {}
    [GoBoxViews] public partial struct DeviceSelector {}
    [GoBoxViews] public partial struct DeviceTaint {}
    public partial struct DeviceTaintEffect {}
    [GoBoxViews] public partial struct DeviceTaintRule {}
    [GoBoxViews] public partial struct DeviceTaintRuleList {}
    [GoBoxViews] public partial struct DeviceTaintRuleSpec {}
    [GoBoxViews] public partial struct DeviceTaintRuleStatus {}
    [GoBoxViews] public partial struct DeviceTaintSelector {}
    [GoBoxViews] public partial struct PartitionTypeStatus {}
    [GoBoxViews] public partial struct PoolStatus {}
    [GoBoxViews] public partial struct ResourcePoolStatusRequest {}
    [GoBoxViews] public partial struct ResourcePoolStatusRequestList {}
    [GoBoxViews] public partial struct ResourcePoolStatusRequestSpec {}
    [GoBoxViews] public partial struct ResourcePoolStatusRequestStatus {}
    [GoBoxViews] public partial struct ShareableCapacityStatus {}
    [GoBoxViews] public partial struct ShareableSummaryStatus {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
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
[GoMethodHost(typeof(v1alpha3_package.CELDeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCELDeviceSelector;
[GoMethodHost(typeof(v1alpha3_package.DeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceSelector;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaint;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRule;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleList;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleSpec;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleStatus;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintSelector;
[GoMethodHost(typeof(v1alpha3_package.PartitionTypeStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPartitionTypeStatus;
[GoMethodHost(typeof(v1alpha3_package.PoolStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPoolStatus;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequest;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestList;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestSpec;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestStatus;
[GoMethodHost(typeof(v1alpha3_package.ShareableCapacityStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛShareableCapacityStatus;
[GoMethodHost(typeof(v1alpha3_package.ShareableSummaryStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛShareableSummaryStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛCELDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CELDeviceSelector m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CELDeviceSelector> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CELDeviceSelector> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CELDeviceSelector m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CELDeviceSelector> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CELDeviceSelector> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CELDeviceSelector m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CELDeviceSelector _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CELDeviceSelector @in, ж<CELDeviceSelector> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CELDeviceSelector> DeepCopy(this ж<CELDeviceSelector> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CELDeviceSelector @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceSelector m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceSelector> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceSelector> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceSelector m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceSelector> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceSelector> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceSelector m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceSelector _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceSelector> Ꮡin, ж<DeviceSelector> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSelector> DeepCopy(this ж<DeviceSelector> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceSelector @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDeviceTaint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this DeviceTaint t) => v1alpha3_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaint m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaint> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaint> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaint m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaint> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaint m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaint _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaint> Ꮡin, ж<DeviceTaint> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaint> DeepCopy(this ж<DeviceTaint> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaint @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDeviceTaintRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRule m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRule> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRule> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRule> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRule m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRule _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRule> Ꮡin, ж<DeviceTaintRule> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRule> DeepCopy(this ж<DeviceTaintRule> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRule> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRule @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRule @in) => v1alpha3_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceTaintRule @in) => v1alpha3_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceTaintRule @in) => v1alpha3_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha3ᴛDeviceTaintRuleList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleList m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleList> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleList> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleList> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleList> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleList _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleList> Ꮡin, ж<DeviceTaintRuleList> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleList> DeepCopy(this ж<DeviceTaintRuleList> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRuleList> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleList @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRuleList @in) => v1alpha3_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceTaintRuleList @in) => v1alpha3_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceTaintRuleList @in) => v1alpha3_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha3ᴛDeviceTaintRuleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleSpec m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleSpec> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleSpec> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleSpec> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleSpec> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleSpec _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleSpec> Ꮡin, ж<DeviceTaintRuleSpec> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpec> DeepCopy(this ж<DeviceTaintRuleSpec> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleSpec @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDeviceTaintRuleStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleStatus> Ꮡin, ж<DeviceTaintRuleStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleStatus> DeepCopy(this ж<DeviceTaintRuleStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDeviceTaintSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintSelector m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintSelector> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintSelector> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintSelector> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintSelector> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintSelector _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintSelector> Ꮡin, ж<DeviceTaintSelector> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelector> DeepCopy(this ж<DeviceTaintSelector> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintSelector @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPartitionTypeStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PartitionTypeStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PartitionTypeStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PartitionTypeStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PartitionTypeStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PartitionTypeStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PartitionTypeStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PartitionTypeStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PartitionTypeStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PartitionTypeStatus> Ꮡin, ж<PartitionTypeStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartitionTypeStatus> DeepCopy(this ж<PartitionTypeStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PartitionTypeStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPoolStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PoolStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PoolStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PoolStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PoolStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PoolStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PoolStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PoolStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PoolStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PoolStatus> Ꮡin, ж<PoolStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatus> DeepCopy(this ж<PoolStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PoolStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛResourcePoolStatusRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePoolStatusRequest m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePoolStatusRequest> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePoolStatusRequest> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourcePoolStatusRequest> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePoolStatusRequest> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePoolStatusRequest> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePoolStatusRequest m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePoolStatusRequest _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourcePoolStatusRequest> Ꮡin, ж<ResourcePoolStatusRequest> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequest> DeepCopy(this ж<ResourcePoolStatusRequest> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourcePoolStatusRequest> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePoolStatusRequest @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourcePoolStatusRequest @in) => v1alpha3_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourcePoolStatusRequest @in) => v1alpha3_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourcePoolStatusRequest @in) => v1alpha3_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha3ᴛResourcePoolStatusRequestList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePoolStatusRequestList m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePoolStatusRequestList> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePoolStatusRequestList> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePoolStatusRequestList m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePoolStatusRequestList> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePoolStatusRequestList> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePoolStatusRequestList m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePoolStatusRequestList _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourcePoolStatusRequestList> Ꮡin, ж<ResourcePoolStatusRequestList> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestList> DeepCopy(this ж<ResourcePoolStatusRequestList> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourcePoolStatusRequestList> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePoolStatusRequestList @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourcePoolStatusRequestList @in) => v1alpha3_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourcePoolStatusRequestList @in) => v1alpha3_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourcePoolStatusRequestList @in) => v1alpha3_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha3ᴛResourcePoolStatusRequestSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePoolStatusRequestSpec m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePoolStatusRequestSpec> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePoolStatusRequestSpec> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePoolStatusRequestSpec m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePoolStatusRequestSpec> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePoolStatusRequestSpec> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePoolStatusRequestSpec m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePoolStatusRequestSpec _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourcePoolStatusRequestSpec> Ꮡin, ж<ResourcePoolStatusRequestSpec> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestSpec> DeepCopy(this ж<ResourcePoolStatusRequestSpec> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePoolStatusRequestSpec @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛResourcePoolStatusRequestStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePoolStatusRequestStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePoolStatusRequestStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePoolStatusRequestStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePoolStatusRequestStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePoolStatusRequestStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePoolStatusRequestStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePoolStatusRequestStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePoolStatusRequestStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourcePoolStatusRequestStatus> Ꮡin, ж<ResourcePoolStatusRequestStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestStatus> DeepCopy(this ж<ResourcePoolStatusRequestStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePoolStatusRequestStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛShareableCapacityStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ShareableCapacityStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ShareableCapacityStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ShareableCapacityStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ShareableCapacityStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ShareableCapacityStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ShareableCapacityStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ShareableCapacityStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ShareableCapacityStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ShareableCapacityStatus> Ꮡin, ж<ShareableCapacityStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableCapacityStatus> DeepCopy(this ж<ShareableCapacityStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ShareableCapacityStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛShareableSummaryStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ShareableSummaryStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ShareableSummaryStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ShareableSummaryStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ShareableSummaryStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ShareableSummaryStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ShareableSummaryStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ShareableSummaryStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ShareableSummaryStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ShareableSummaryStatus> Ꮡin, ж<ShareableSummaryStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableSummaryStatus> DeepCopy(this ж<ShareableSummaryStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ShareableSummaryStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
