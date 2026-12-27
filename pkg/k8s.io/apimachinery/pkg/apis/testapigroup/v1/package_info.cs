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
using static go.k8s.io.apimachinery.pkg.apis.testapigroup.v1_package;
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
[assembly: GoImplement<Carp, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CarpList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Carp))]
[assembly: GoFieldAccess(typeof(CarpCondition))]
[assembly: GoFieldAccess(typeof(CarpInfo))]
[assembly: GoFieldAccess(typeof(CarpList))]
[assembly: GoFieldAccess(typeof(CarpSpec))]
[assembly: GoFieldAccess(typeof(CarpStatus))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.testapigroup_package.Carp))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.testapigroup_package.CarpList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.testapigroup_package.CarpSpec))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/conversion.go", "conversion.cs", "ABcuhA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/defaults.go", "defaults.cs", "ABcuhA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/generated.pb.go", "generated.pb.cs", "AB1GlJSUlJSUsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCprKCgoKClKaCgqaigoKCgoKCgoKCgoKCgoKCgoKUgpSCgoKCgpSClIKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgpSUgoKCgpSUgoKCgpSUgoKCgoKCgoKCgoKCgoKCgoKCgoKUgoKCgoKCgoKCgoKCgoKCgqaCgoKUgoKClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKClIKUgqaCgoKCgqaCgoKCgoKUgpSigpSCgoKCgoKCgqaygpSCgoKCgoKCgoKCgoKCgqaygpSCgoKCgoKCgoKUprKClIKCgoKCsoKmprKClIKCgoKClIKUgoKCgoKmgoKCgoKCgoKCgoKCgoKCprKClIKCgoKCsoKmgoKCgoKCgoKCgpSCsoKmpoKUgpSigpTclKKClAAIEpSigpTulKKClIKylILKlKKClIKClIKCgpSCAA8glKKClIKylIKCspSCAAoWlIKCgpSClIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKClIKClIKUgpSCgoKUgpSClKaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "687=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;701=Sprintf/1/6/1,Sprintf/2/6/2,Sprintf/3/6/3,Replace/1/4/3,Replace/2/4/3,Sprintf/4/6/4,Replace/3/4/4,Replace/4/4/4,Sprintf/5/6/5,Sprintf/6/6/6;718=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3,valueToStringGenerated/1/1/4;741=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;764=Sprintf/1/10/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3,Sprintf/2/10/5,Sprintf/3/10/6,Sprintf/4/10/7,Sprintf/5/10/8,Sprintf/6/10/9,Sprintf/7/10/10,Sprintf/8/10/11,Sprintf/9/10/12,Sprintf/10/10/13;804=Sprintf/1/6/1,Sprintf/2/6/3,Sprintf/3/6/4,Sprintf/4/6/5,Sprintf/5/6/6,Sprintf/6/6/7,Replace/1/1/7")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/register.go", "register.cs", "ABw6poKogs6CpoiooqiC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/zz_generated.conversion.go", "zz_generated.conversion.cs", "ABpAgqqigIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakprKCgIKkgIKkqIKmsoKAgqSAgqSogqaCgqiCpoKCqIKmgoKogqaCgqiCprKCgoKCgoK4lKiCprKCgoKCgoK4lKiCpqKCgoKChIiCgoKogqaigoKCgoKCgoKCqIKmgoKogqaCgqiC", "39-41:1;44-46:2;49-51:3;54-56:4;59-61:5;64-66:6;69-71:7;74-76:8;79-81:9;84-86:10;89-91:11;94-96:12")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABg6soKCgoKCqIKClIKCqIKClKiigoKCqKKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKCpqiCgpSCgqiygoKCgoKmgoKUgoKCgqaogoKUgoI=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/zz_generated.defaults.go", "zz_generated.defaults.cs", "ABY+gg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/testapigroup/v1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.apis.testapigroup;

using static global::go.k8s.io.apimachinery.pkg.apis.testapigroup.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1", ImportPath = "k8s.io/apimachinery/pkg/apis/testapigroup/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct Carp {}
    [GoBoxViews] public partial struct CarpCondition {}
    public partial struct CarpConditionType {}
    [GoBoxViews] public partial struct CarpInfo {}
    [GoBoxViews] public partial struct CarpList {}
    public partial struct CarpPhase {}
    [GoBoxViews] public partial struct CarpSpec {}
    [GoBoxViews] public partial struct CarpStatus {}
    public partial struct ConditionStatus {}
    public partial struct RestartPolicy {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸtestapigroup() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.testapigroup_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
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
[GoMethodHost(typeof(v1_package.Carp)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarp;
[GoMethodHost(typeof(v1_package.CarpCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarpCondition;
[GoMethodHost(typeof(v1_package.CarpInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarpInfo;
[GoMethodHost(typeof(v1_package.CarpList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarpList;
[GoMethodHost(typeof(v1_package.CarpSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarpSpec;
[GoMethodHost(typeof(v1_package.CarpStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCarpStatus;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛCarp {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Carp m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Carp> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Carp> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Carp> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Carp> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Carp> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Carp m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Carp> Ꮡin, ж<Carp> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Carp> DeepCopy(this ж<Carp> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Carp> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Carp @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref Carp @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛCarpCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CarpCondition m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CarpCondition> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CarpCondition> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CarpCondition> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CarpCondition> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CarpCondition> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CarpCondition m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CarpCondition @in, ж<CarpCondition> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CarpCondition> DeepCopy(this ж<CarpCondition> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CarpCondition @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCarpInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CarpInfo m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CarpInfo> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CarpInfo> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CarpInfo m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CarpInfo> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CarpInfo> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CarpInfo m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CarpInfo> Ꮡin, ж<CarpInfo> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CarpInfo> DeepCopy(this ж<CarpInfo> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CarpInfo @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCarpList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CarpList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CarpList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CarpList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CarpList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CarpList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CarpList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CarpList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CarpList> Ꮡin, ж<CarpList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CarpList> DeepCopy(this ж<CarpList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CarpList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CarpList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CarpList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛCarpSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CarpSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CarpSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CarpSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CarpSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CarpSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CarpSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CarpSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CarpSpec> Ꮡin, ж<CarpSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CarpSpec> DeepCopy(this ж<CarpSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CarpSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCarpStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CarpStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CarpStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CarpStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CarpStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CarpStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CarpStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CarpStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CarpStatus> Ꮡin, ж<CarpStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CarpStatus> DeepCopy(this ж<CarpStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CarpStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
