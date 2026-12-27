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
using static go.k8s.io.api.storage.v1alpha1_package;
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
[assembly: GoImplement<CSIStorageCapacity, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSIStorageCapacityList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttachment, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttachmentList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttributesClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttributesClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CSIStorageCapacity))]
[assembly: GoFieldAccess(typeof(CSIStorageCapacityList))]
[assembly: GoFieldAccess(typeof(VolumeAttachment))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentList))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentSource))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentSpec))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentStatus))]
[assembly: GoFieldAccess(typeof(VolumeAttributesClass))]
[assembly: GoFieldAccess(typeof(VolumeAttributesClassList))]
[assembly: GoFieldAccess(typeof(VolumeError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/generated.pb.go", "generated.pb.cs", "ACFKlJSUlJSUlJSUlLKCgoKClKaCgqaigoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKCgoKCgpSClIKUgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKCgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKUgoKCgoKCgoKCgoKCgoKCgqaCgpSUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKCgoKCgoKCgoKCgoKCgoKmgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKCgoKCgoKClIKUgoKmgoKCgoKClIKUsoKUgoKCgoKClIKCgoKUgoKUprKClIKCgoKCsoKmpqKClIKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKUprKClIKCgoKCgoKCprKClIKCgoKCgoKCpoKClIKClKaygpSCgoKCgoKCgoKCgqamsoKUgoKCgoKygqamsoKUgoKCgoKCgpSmgpSClKKClAAHEJSigpSCspSCypSigpTclKKClIKylILKlKKClMqUooKU3JSigpSCgpSCgoKUgu6UooKUgoKUgoKClILclKKClIKylILKlKKClNyUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKClIKClIKUgpSCgoKUgpSClKaCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaClIKClIKUgoLYtIKCgpSClIKCgoKmgpS0tIKUtLSkgpSCpqiCgg==", "", "", "894=Sprintf/1/5/1,Replace/1/5/1,Replace/2/5/1,Sprintf/2/5/2,Replace/3/5/2,Sprintf/3/5/3,Sprintf/4/5/4,Replace/4/5/4,Sprintf/5/5/5,Replace/5/5/5;918=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;931=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;953=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;966=valueToStringGenerated/1/1/1,Sprintf/1/1/2,Replace/1/1/2;979=Sprintf/1/2/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,Sprintf/2/2/3;1003=Sprintf/1/1/1,String/1/2/3,Replace/1/2/3,String/2/2/4,Replace/2/2/4;1028=Sprintf/1/2/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/2/2;1050=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;1063=Sprintf/1/2/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/2/2,valueToStringGenerated/1/1/3")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/register.go", "register.cs", "ABw6poLIopiiAAcSgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8AAgSgqbcgqbugqbcgqbcgqbugqYABxCCpu6CptyCpu6C")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABw+soKCgoKCgpSCgoKUgoKClKiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClKiCgpSCgqiygoKogoKUgoKosoKCgoKCpoKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKUqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1alpha1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABY8gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.storage;

using static global::go.k8s.io.api.storage.v1alpha1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/api/storage/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct CSIStorageCapacity {}
    [GoBoxViews] public partial struct CSIStorageCapacityList {}
    [GoBoxViews] public partial struct VolumeAttachment {}
    [GoBoxViews] public partial struct VolumeAttachmentList {}
    [GoBoxViews] public partial struct VolumeAttachmentSource {}
    [GoBoxViews] public partial struct VolumeAttachmentSpec {}
    [GoBoxViews] public partial struct VolumeAttachmentStatus {}
    [GoBoxViews] public partial struct VolumeAttributesClass {}
    [GoBoxViews] public partial struct VolumeAttributesClassList {}
    [GoBoxViews] public partial struct VolumeError {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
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
[GoMethodHost(typeof(v1alpha1_package.CSIStorageCapacity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛCSIStorageCapacity;
[GoMethodHost(typeof(v1alpha1_package.CSIStorageCapacityList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛCSIStorageCapacityList;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachment;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentList;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentSource;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentSpec;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentStatus;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttributesClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttributesClass;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttributesClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttributesClassList;
[GoMethodHost(typeof(v1alpha1_package.VolumeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeError;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛCSIStorageCapacity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIStorageCapacity m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIStorageCapacity> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIStorageCapacity> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIStorageCapacity> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIStorageCapacity m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIStorageCapacity _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIStorageCapacity> Ꮡin, ж<CSIStorageCapacity> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacity> DeepCopy(this ж<CSIStorageCapacity> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIStorageCapacity> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIStorageCapacity @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIStorageCapacity @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIStorageCapacity @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIStorageCapacity @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIStorageCapacity @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛCSIStorageCapacityList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIStorageCapacityList m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIStorageCapacityList> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIStorageCapacityList> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSIStorageCapacityList m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIStorageCapacityList> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIStorageCapacityList> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIStorageCapacityList m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIStorageCapacityList _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIStorageCapacityList> Ꮡin, ж<CSIStorageCapacityList> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityList> DeepCopy(this ж<CSIStorageCapacityList> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIStorageCapacityList> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIStorageCapacityList @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIStorageCapacityList @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIStorageCapacityList @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIStorageCapacityList @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIStorageCapacityList @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛVolumeAttachment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachment m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachment> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachment> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachment> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachment m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachment _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachment> Ꮡin, ж<VolumeAttachment> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachment> DeepCopy(this ж<VolumeAttachment> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttachment> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachment @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttachment @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttachment @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttachment @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttachment @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛVolumeAttachmentList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentList m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentList> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentList> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentList m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentList> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentList> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentList m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentList _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentList> Ꮡin, ж<VolumeAttachmentList> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentList> DeepCopy(this ж<VolumeAttachmentList> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttachmentList> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentList @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttachmentList @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttachmentList @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttachmentList @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttachmentList @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛVolumeAttachmentSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentSource m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentSource> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentSource> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentSource m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentSource> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentSource> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentSource m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentSource _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentSource> Ꮡin, ж<VolumeAttachmentSource> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSource> DeepCopy(this ж<VolumeAttachmentSource> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentSource @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛVolumeAttachmentSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentSpec m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentSpec> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentSpec> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentSpec m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentSpec> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentSpec> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentSpec m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentSpec _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentSpec> Ꮡin, ж<VolumeAttachmentSpec> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpec> DeepCopy(this ж<VolumeAttachmentSpec> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentSpec @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛVolumeAttachmentStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentStatus m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentStatus> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentStatus> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentStatus m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentStatus> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentStatus> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentStatus m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentStatus _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentStatus> Ꮡin, ж<VolumeAttachmentStatus> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatus> DeepCopy(this ж<VolumeAttachmentStatus> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentStatus @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛVolumeAttributesClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttributesClass m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttributesClass> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttributesClass> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttributesClass> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttributesClass m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttributesClass _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttributesClass> Ꮡin, ж<VolumeAttributesClass> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClass> DeepCopy(this ж<VolumeAttributesClass> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttributesClass> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttributesClass @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttributesClass @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttributesClass @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttributesClass @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttributesClass @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛVolumeAttributesClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttributesClassList m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttributesClassList> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttributesClassList> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttributesClassList m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttributesClassList> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttributesClassList> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttributesClassList m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttributesClassList _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttributesClassList> Ꮡin, ж<VolumeAttributesClassList> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassList> DeepCopy(this ж<VolumeAttributesClassList> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttributesClassList> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttributesClassList @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttributesClassList @in) => v1alpha1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttributesClassList @in) => v1alpha1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttributesClassList @in) => v1alpha1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttributesClassList @in) => v1alpha1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1alpha1ᴛVolumeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeError m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeError> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeError> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeError> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeError> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeError> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeError m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeError _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeError> Ꮡin, ж<VolumeError> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeError> DeepCopy(this ж<VolumeError> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeError @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
