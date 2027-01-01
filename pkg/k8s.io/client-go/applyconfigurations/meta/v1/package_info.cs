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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using typed = go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using unstructured = go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.meta.v1_package;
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
[assembly: GoImplement<extractor, UnstructuredExtractor>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/condition.go", "condition.cs", "ACCWAYKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/deleteoptions.go", "deleteoptions.cs", "ACKYAYKCgoKmmrKCrLKCrLKCrKKCrLKCrLKCrLKClKyygqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/groupresource.go", "groupresource.cs", "ABlCgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/labelselector.go", "labelselector.cs", "ABtWgq6igpSClKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/labelselectorrequirement.go", "labelselectorrequirement.cs", "AB5agqyygqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/managedfieldsentry.go", "managedfieldsentry.cs", "ACGAAYKssoKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/objectmeta.go", "objectmeta.cs", "ACqqAoKssoKssoKssoKssoKssoKssoKssoKssoKssoKuooKUgpSuooKUgpSssoKClJSssoKUqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/ownerreference.go", "ownerreference.cs", "AB90gqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/preconditions.go", "preconditions.cs", "ABtMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/typemeta.go", "typemeta.cs", "ABlWgqyygqyygqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/meta/v1/unstructured.go", "unstructured.cs", "ADR0goKCpoKCpqiigoaCgoKClJQABhKCgoKUAAcUgqyCpqKCgoKUgoKClIKCgoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.meta;

using static global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using typed = global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжLabelSelectorRequirementApplyConfiguration = variadic<ж<v1_package.LabelSelectorRequirementApplyConfiguration>>;
using ꓸꓸꓸжOwnerReferenceApplyConfiguration = variadic<ж<v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/meta/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct extractor {}
    internal partial struct gvkParserCache {}
    public partial interface UnstructuredExtractor {}
    public partial struct ConditionApplyConfiguration {}
    public partial struct DeleteOptionsApplyConfiguration {}
    public partial struct GroupResourceApplyConfiguration {}
    public partial struct LabelSelectorApplyConfiguration {}
    public partial struct LabelSelectorRequirementApplyConfiguration {}
    public partial struct ManagedFieldsEntryApplyConfiguration {}
    public partial struct ObjectMetaApplyConfiguration {}
    public partial struct OwnerReferenceApplyConfiguration {}
    public partial struct PreconditionsApplyConfiguration {}
    public partial struct TypeMetaApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸutilꓸproto() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.util.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸtyped() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.typed_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.ConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.DeleteOptionsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeleteOptionsApplyConfiguration;
[GoMethodHost(typeof(v1_package.GroupResourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupResourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.LabelSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLabelSelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.LabelSelectorRequirementApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLabelSelectorRequirementApplyConfiguration;
[GoMethodHost(typeof(v1_package.ManagedFieldsEntryApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛManagedFieldsEntryApplyConfiguration;
[GoMethodHost(typeof(v1_package.ObjectMetaApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛObjectMetaApplyConfiguration;
[GoMethodHost(typeof(v1_package.OwnerReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛOwnerReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PreconditionsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPreconditionsApplyConfiguration;
[GoMethodHost(typeof(v1_package.TypeMetaApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTypeMetaApplyConfiguration;
[GoMethodHost(typeof(v1_package.extractor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛextractor;
[GoMethodHost(typeof(v1_package.gvkParserCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛgvkParserCache;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithType(this ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithStatus(this ж<ConditionApplyConfiguration> Ꮡb, metav1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithObservedGeneration(this ж<ConditionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithLastTransitionTime(this ж<ConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithReason(this ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConditionApplyConfiguration> WithMessage(this ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDeleteOptionsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeleteOptionsApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithKind(this ж<DeleteOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithAPIVersion(this ж<DeleteOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithGracePeriodSeconds(this ж<DeleteOptionsApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithPreconditions(this ж<DeleteOptionsApplyConfiguration> Ꮡb, ж<PreconditionsApplyConfiguration> Ꮡvalue) => v1_package.WithPreconditions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithOrphanDependents(this ж<DeleteOptionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOrphanDependents⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithPropagationPolicy(this ж<DeleteOptionsApplyConfiguration> Ꮡb, metav1.DeletionPropagation valueʗp) => v1_package.WithPropagationPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithDryRun(this ж<DeleteOptionsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithDryRun⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptionsApplyConfiguration> WithIgnoreStoreReadErrorWithClusterBreakingPotential(this ж<DeleteOptionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithIgnoreStoreReadErrorWithClusterBreakingPotential⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeleteOptionsApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeleteOptionsApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
}
partial class v1ᴛGroupResourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupResourceApplyConfiguration> WithGroup(this ж<GroupResourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupResourceApplyConfiguration> WithResource(this ж<GroupResourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResource⁔(Ꮡb, valueʗp);
}
partial class v1ᴛLabelSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorApplyConfiguration> WithMatchLabels(this ж<LabelSelectorApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithMatchLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorApplyConfiguration> WithMatchExpressions(this ж<LabelSelectorApplyConfiguration> Ꮡb, params ꓸꓸꓸжLabelSelectorRequirementApplyConfiguration valuesʗp) => v1_package.WithMatchExpressions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛLabelSelectorRequirementApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorRequirementApplyConfiguration> WithKey(this ж<LabelSelectorRequirementApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorRequirementApplyConfiguration> WithOperator(this ж<LabelSelectorRequirementApplyConfiguration> Ꮡb, metav1.LabelSelectorOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorRequirementApplyConfiguration> WithValues(this ж<LabelSelectorRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛManagedFieldsEntryApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithManager(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithManager⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithOperation(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.ManagedFieldsOperationType valueʗp) => v1_package.WithOperation⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithAPIVersion(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithTime(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1_package.WithTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithFieldsType(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFieldsType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithFieldsV1(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.FieldsV1 valueʗp) => v1_package.WithFieldsV1⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntryApplyConfiguration> WithSubresource(this ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSubresource⁔(Ꮡb, valueʗp);
}
partial class v1ᴛObjectMetaApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithName(this ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithGenerateName(this ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithNamespace(this ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithUID(this ж<ObjectMetaApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithResourceVersion(this ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithGeneration(this ж<ObjectMetaApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithCreationTimestamp(this ж<ObjectMetaApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithDeletionTimestamp(this ж<ObjectMetaApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ObjectMetaApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithLabels(this ж<ObjectMetaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithAnnotations(this ж<ObjectMetaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithOwnerReferences(this ж<ObjectMetaApplyConfiguration> Ꮡb, params ꓸꓸꓸжOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetaApplyConfiguration> WithFinalizers(this ж<ObjectMetaApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ObjectMetaApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ObjectMetaApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛOwnerReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithAPIVersion(this ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithKind(this ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithName(this ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithUID(this ж<OwnerReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithController(this ж<OwnerReferenceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithController⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReferenceApplyConfiguration> WithBlockOwnerDeletion(this ж<OwnerReferenceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithBlockOwnerDeletion⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPreconditionsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PreconditionsApplyConfiguration> WithUID(this ж<PreconditionsApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PreconditionsApplyConfiguration> WithResourceVersion(this ж<PreconditionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTypeMetaApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeMetaApplyConfiguration> WithKind(this ж<TypeMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeMetaApplyConfiguration> WithAPIVersion(this ж<TypeMetaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref TypeMetaApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref TypeMetaApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
}
partial class v1ᴛextractor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) Extract(this ref extractor e, ж<unstructured.Unstructured> Ꮡobject, @string fieldManager) => v1_package.Extract⁔(ref e, Ꮡobject, fieldManager);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) ExtractStatus(this ref extractor e, ж<unstructured.Unstructured> Ꮡobject, @string fieldManager) => v1_package.ExtractStatus⁔(ref e, Ꮡobject, fieldManager);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<unstructured.Unstructured>, error) extractUnstructured(this ref extractor e, ж<unstructured.Unstructured> Ꮡobject, @string fieldManager, @string subresource) => v1_package.extractUnstructured⁔(ref e, Ꮡobject, fieldManager, subresource);
}
partial class v1ᴛgvkParserCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<typed.ParseableType>, error) objectTypeForGVK(this ж<gvkParserCache> Ꮡc, schema.GroupVersionKind gvk) => v1_package.objectTypeForGVK⁔(Ꮡc, gvk);
}
// </MethodForwarders>
