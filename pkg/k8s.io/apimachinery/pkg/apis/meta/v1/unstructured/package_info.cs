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
using io = go.io_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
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
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Object>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime_package.Unstructured>(Pointer = true)]
[assembly: GoImplement<UnstructuredList, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListInterface>(Pointer = true)]
[assembly: GoImplement<UnstructuredList, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<UnstructuredList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<UnstructuredList, go.k8s.io.apimachinery.pkg.runtime_package.Unstructured>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<jsonFallbackEncoder, go.k8s.io.apimachinery.pkg.runtime_package.Encoder>(Pointer = true)]
[assembly: GoImplement<unstructuredJSONScheme, go.k8s.io.apimachinery.pkg.runtime_package.Serializer>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Unstructured))]
[assembly: GoFieldAccess(typeof(UnstructuredList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.Unknown))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/unstructured/helpers.go", "helpers.cs", "AChQooKClAACEqKUgoKUgoKCpqaqooKClIKClKqigoKUgoKUqqKCgpSCgpSqooKClIKClK6igoKUlIKClKS0vKKCgpSCgpSCgoKUpqqigoKUgoKUqqKCgpSCgoKUpq6igoKUgoKCgoKUpqqigoKUqqKCgpSClIKClKqipqKUgoKClKaCgqaCqqKCgpSqoqqigoKUqqKoooKCgpSmpqKCgpSmopKClKaCpoaCgJKkgoCSpAAJGuyCgoKUpoKmgoKopoKAgsSmgpSkgoKUgoKUgqaCtLqC5oKIgqaCgoKogoKmgpSktLiigoKmlOaiioCCtoCCuoKClIKCgoKCmIKClJQABxCCuIKElNyGgoKktqiC", "", "399=k8s.io/apimachinery/pkg/apis/meta/v1/unstructured.unstructuredJSONScheme.doEncode", "367=getNestedString/1/4/1,getNestedString/2/4/2,getNestedString/3/4/3,getNestedString/4/4/4;540=Identifier/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/unstructured/unstructured.go", "unstructured.cs", "ACdggoKUlIKCgpSClIKEpoKUkoKClIKmpoKCgpSCgpSCgoKUgqamhKaCgpSmgqqCgoKqgoKqgoKClKaigpSCgoKmooKUpqKClKaigpSmooKUpoKCgpSCgpSCgoKElJSmgoKCpoKygoKClJSmgqaCpoKmgqaCpoKCgpSmgqaCgoKUpoKmgoKClKaCpoKCgpSmgqaCgoKUpoKCgpSmgoKClKaCpoKCgpSmgqaCgoKUpoKmooKUuIKCgqaCgoKClKaCgoKClKaCgoKUgqaCkoKUpqKCgpSmgoKmgoKClKaCgqaCgoKUpoKCpoKCgpSCpoKCpoKCgpSmgoKClIKClIKCgoKClIKCgpSUpoKCgpSCsoKCgpSU", "71-75:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/unstructured/unstructured_list.go", "unstructured_list.cs", "AB42ggAGHJSUgoKCpqaCgoKmqqKCgpSqgpaCpoKilIKsgoKCgpSCgpSCgoKCgpSClIKmooKUgoKCgoKUqoKCgqqCgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmooKUuIKCpoKCgpSCpqKClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/unstructured/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABY6ooKCqIKClKiigoKogoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

using static global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using io = global::go.io_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("unstructured", ImportPath = "k8s.io/apimachinery/pkg/apis/meta/v1/unstructured")]
public static partial class unstructured_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("decodeList")] internal partial struct decodeToList_decodeList {}
    [GoLocalName("detector")] internal partial struct decode_detector {}
    internal partial struct jsonFallbackEncoder {}
    internal partial struct unstructuredJSONScheme {}
    public partial struct Unstructured {}
    [GoBoxViews] public partial struct UnstructuredList {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(unstructured_package.Unstructured)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class unstructuredᴛUnstructured;
[GoMethodHost(typeof(unstructured_package.UnstructuredList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class unstructuredᴛUnstructuredList;
[GoMethodHost(typeof(unstructured_package.jsonFallbackEncoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class unstructuredᴛjsonFallbackEncoder;
[GoMethodHost(typeof(unstructured_package.unstructuredJSONScheme)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class unstructuredᴛunstructuredJSONScheme;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class unstructuredᴛUnstructured {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<Unstructured> Ꮡobj) => unstructured_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsList(this ref Unstructured obj) => unstructured_package.IsList⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<UnstructuredList>, error) ToList(this ref Unstructured obj) => unstructured_package.ToList⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItem(this ref Unstructured obj, Func<runtime.Object, error> fn) => unstructured_package.EachListItem⁔(ref obj, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItemWithAlloc(this ref Unstructured obj, Func<runtime.Object, error> fn) => unstructured_package.EachListItemWithAlloc⁔(ref obj, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, any> UnstructuredContent(this ref Unstructured obj) => unstructured_package.UnstructuredContent⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUnstructuredContent(this ref Unstructured obj, map<@string, any> content) => unstructured_package.SetUnstructuredContent⁔(ref obj, content);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) MarshalJSON(this ж<Unstructured> Ꮡu) => unstructured_package.MarshalJSON⁔(Ꮡu);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error UnmarshalJSON(this ж<Unstructured> Ꮡu, slice<byte> b) => unstructured_package.UnmarshalJSON⁔(Ꮡu, b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static runtime.Unstructured NewEmptyInstance(this ж<Unstructured> Ꮡin) => unstructured_package.NewEmptyInstance⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Unstructured> DeepCopy(this ж<Unstructured> Ꮡin) => unstructured_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setNestedField(this ref Unstructured u, any value, params ꓸꓸꓸstring fieldsʗp) => unstructured_package.setNestedField⁔(ref u, value, fieldsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setNestedStringSlice(this ref Unstructured u, slice<@string> value, params ꓸꓸꓸstring fieldsʗp) => unstructured_package.setNestedStringSlice⁔(ref u, value, fieldsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setNestedSlice(this ref Unstructured u, slice<any> value, params ꓸꓸꓸstring fieldsʗp) => unstructured_package.setNestedSlice⁔(ref u, value, fieldsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setNestedMap(this ref Unstructured u, map<@string, @string> value, params ꓸꓸꓸstring fieldsʗp) => unstructured_package.setNestedMap⁔(ref u, value, fieldsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<metav1.OwnerReference> GetOwnerReferences(this ref Unstructured u) => unstructured_package.GetOwnerReferences⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetOwnerReferences(this ref Unstructured u, slice<metav1.OwnerReference> references) => unstructured_package.SetOwnerReferences⁔(ref u, references);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetAPIVersion(this ref Unstructured u) => unstructured_package.GetAPIVersion⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetAPIVersion(this ref Unstructured u, @string version) => unstructured_package.SetAPIVersion⁔(ref u, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetKind(this ref Unstructured u) => unstructured_package.GetKind⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetKind(this ref Unstructured u, @string kind) => unstructured_package.SetKind⁔(ref u, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamespace(this ref Unstructured u) => unstructured_package.GetNamespace⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetNamespace(this ref Unstructured u, @string @namespace) => unstructured_package.SetNamespace⁔(ref u, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref Unstructured u) => unstructured_package.GetName⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetName(this ref Unstructured u, @string name) => unstructured_package.SetName⁔(ref u, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetGenerateName(this ref Unstructured u) => unstructured_package.GetGenerateName⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGenerateName(this ref Unstructured u, @string generateName) => unstructured_package.SetGenerateName⁔(ref u, generateName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static types.UID GetUID(this ref Unstructured u) => unstructured_package.GetUID⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUID(this ref Unstructured u, types.UID uid) => unstructured_package.SetUID⁔(ref u, uid);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetResourceVersion(this ref Unstructured u) => unstructured_package.GetResourceVersion⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetResourceVersion(this ref Unstructured u, @string resourceVersion) => unstructured_package.SetResourceVersion⁔(ref u, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 GetGeneration(this ref Unstructured u) => unstructured_package.GetGeneration⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGeneration(this ref Unstructured u, int64 generation) => unstructured_package.SetGeneration⁔(ref u, generation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSelfLink(this ref Unstructured u) => unstructured_package.GetSelfLink⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSelfLink(this ref Unstructured u, @string selfLink) => unstructured_package.SetSelfLink⁔(ref u, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetContinue(this ref Unstructured u) => unstructured_package.GetContinue⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetContinue(this ref Unstructured u, @string c) => unstructured_package.SetContinue⁔(ref u, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<int64> GetRemainingItemCount(this ref Unstructured u) => unstructured_package.GetRemainingItemCount⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRemainingItemCount(this ref Unstructured u, ж<int64> Ꮡc) => unstructured_package.SetRemainingItemCount⁔(ref u, Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static metav1.Time GetCreationTimestamp(this ref Unstructured u) => unstructured_package.GetCreationTimestamp⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCreationTimestamp(this ref Unstructured u, metav1.Time timestamp) => unstructured_package.SetCreationTimestamp⁔(ref u, timestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<metav1.Time> GetDeletionTimestamp(this ref Unstructured u) => unstructured_package.GetDeletionTimestamp⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDeletionTimestamp(this ref Unstructured u, ж<metav1.Time> Ꮡtimestamp) => unstructured_package.SetDeletionTimestamp⁔(ref u, Ꮡtimestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<int64> GetDeletionGracePeriodSeconds(this ref Unstructured u) => unstructured_package.GetDeletionGracePeriodSeconds⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDeletionGracePeriodSeconds(this ref Unstructured u, ж<int64> ᏑdeletionGracePeriodSeconds) => unstructured_package.SetDeletionGracePeriodSeconds⁔(ref u, ᏑdeletionGracePeriodSeconds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> GetLabels(this ref Unstructured u) => unstructured_package.GetLabels⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetLabels(this ref Unstructured u, map<@string, @string> labels) => unstructured_package.SetLabels⁔(ref u, labels);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> GetAnnotations(this ref Unstructured u) => unstructured_package.GetAnnotations⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetAnnotations(this ref Unstructured u, map<@string, @string> annotations) => unstructured_package.SetAnnotations⁔(ref u, annotations);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref Unstructured u, schema.GroupVersionKind gvk) => unstructured_package.SetGroupVersionKind⁔(ref u, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref Unstructured u) => unstructured_package.GroupVersionKind⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetFinalizers(this ref Unstructured u) => unstructured_package.GetFinalizers⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetFinalizers(this ref Unstructured u, slice<@string> finalizers) => unstructured_package.SetFinalizers⁔(ref u, finalizers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<metav1.ManagedFieldsEntry> GetManagedFields(this ref Unstructured u) => unstructured_package.GetManagedFields⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetManagedFields(this ref Unstructured u, slice<metav1.ManagedFieldsEntry> managedFields) => unstructured_package.SetManagedFields⁔(ref u, managedFields);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Unstructured> Ꮡin, ж<Unstructured> Ꮡout) => unstructured_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Unstructured> Ꮡin) => unstructured_package.DeepCopyObject⁔(Ꮡin);
}
partial class unstructuredᴛUnstructuredList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<UnstructuredList> Ꮡu) => unstructured_package.GetObjectKind⁔(Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsList(this ref UnstructuredList u) => unstructured_package.IsList⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItem(this ref UnstructuredList u, Func<runtime.Object, error> fn) => unstructured_package.EachListItem⁔(ref u, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItemWithAlloc(this ref UnstructuredList u, Func<runtime.Object, error> fn) => unstructured_package.EachListItemWithAlloc⁔(ref u, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Unstructured NewEmptyInstance(this ж<UnstructuredList> Ꮡu) => unstructured_package.NewEmptyInstance⁔(Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, any> UnstructuredContent(this ref UnstructuredList u) => unstructured_package.UnstructuredContent⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUnstructuredContent(this ref UnstructuredList obj, map<@string, any> content) => unstructured_package.SetUnstructuredContent⁔(ref obj, content);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UnstructuredList> DeepCopy(this ж<UnstructuredList> Ꮡu) => unstructured_package.DeepCopy⁔(Ꮡu);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) MarshalJSON(this ж<UnstructuredList> Ꮡu) => unstructured_package.MarshalJSON⁔(Ꮡu);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error UnmarshalJSON(this ж<UnstructuredList> Ꮡu, slice<byte> b) => unstructured_package.UnmarshalJSON⁔(Ꮡu, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetAPIVersion(this ref UnstructuredList u) => unstructured_package.GetAPIVersion⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetAPIVersion(this ref UnstructuredList u, @string version) => unstructured_package.SetAPIVersion⁔(ref u, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetKind(this ref UnstructuredList u) => unstructured_package.GetKind⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetKind(this ref UnstructuredList u, @string kind) => unstructured_package.SetKind⁔(ref u, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetResourceVersion(this ref UnstructuredList u) => unstructured_package.GetResourceVersion⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetResourceVersion(this ref UnstructuredList u, @string version) => unstructured_package.SetResourceVersion⁔(ref u, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSelfLink(this ref UnstructuredList u) => unstructured_package.GetSelfLink⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSelfLink(this ref UnstructuredList u, @string selfLink) => unstructured_package.SetSelfLink⁔(ref u, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetContinue(this ref UnstructuredList u) => unstructured_package.GetContinue⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetContinue(this ref UnstructuredList u, @string c) => unstructured_package.SetContinue⁔(ref u, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<int64> GetRemainingItemCount(this ref UnstructuredList u) => unstructured_package.GetRemainingItemCount⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRemainingItemCount(this ref UnstructuredList u, ж<int64> Ꮡc) => unstructured_package.SetRemainingItemCount⁔(ref u, Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref UnstructuredList u, schema.GroupVersionKind gvk) => unstructured_package.SetGroupVersionKind⁔(ref u, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref UnstructuredList u) => unstructured_package.GroupVersionKind⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setNestedField(this ref UnstructuredList u, any value, params ꓸꓸꓸstring fieldsʗp) => unstructured_package.setNestedField⁔(ref u, value, fieldsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<UnstructuredList> Ꮡin, ж<UnstructuredList> Ꮡout) => unstructured_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<UnstructuredList> Ꮡin) => unstructured_package.DeepCopyObject⁔(Ꮡin);
}
partial class unstructuredᴛjsonFallbackEncoder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Encode(this ref jsonFallbackEncoder c, runtime.Object obj, io.Writer w) => unstructured_package.Encode⁔(ref c, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Identifier Identifier(this ref jsonFallbackEncoder c) => unstructured_package.Identifier⁔(ref c);
}
partial class unstructuredᴛunstructuredJSONScheme {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode(this unstructuredJSONScheme s, slice<byte> data, ж<schema.GroupVersionKind> _, runtime.Object obj) => unstructured_package.Decode⁔(s, data, _, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Encode(this unstructuredJSONScheme s, runtime.Object obj, io.Writer w) => unstructured_package.Encode⁔(s, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error doEncode(this unstructuredJSONScheme _Δp0, runtime.Object obj, io.Writer w) => unstructured_package.doEncode⁔(_Δp0, obj, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Identifier Identifier(this unstructuredJSONScheme _) => unstructured_package.Identifier⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Object, error) decode(this unstructuredJSONScheme s, slice<byte> data) => unstructured_package.decode⁔(s, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decodeInto(this unstructuredJSONScheme s, slice<byte> data, runtime.Object obj) => unstructured_package.decodeInto⁔(s, data, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decodeToUnstructured(this unstructuredJSONScheme _, slice<byte> data, ж<Unstructured> Ꮡunstruct) => unstructured_package.decodeToUnstructured⁔(_, data, Ꮡunstruct);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decodeToList(this unstructuredJSONScheme s, slice<byte> data, ж<UnstructuredList> Ꮡlist) => unstructured_package.decodeToList⁔(s, data, Ꮡlist);
}
// </MethodForwarders>
