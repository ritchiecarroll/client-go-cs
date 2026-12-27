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
using types = go.k8s.io.apimachinery.pkg.types_package;
using v1 = go.k8s.io.client_go.applyconfigurations.meta.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package;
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
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/aggregationrule.go", "aggregationrule.cs", "ABtKgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/clusterrole.go", "clusterrole.cs", "ACligoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/clusterrolebinding.go", "clusterrolebinding.cs", "ACligoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/policyrule.go", "policyrule.cs", "AB5ggqyygpSssoKUrLKClKyygpSssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/role.go", "role.cs", "AChagoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygoKUlKiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/rolebinding.go", "rolebinding.cs", "AClkgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygoKUlKyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/roleref.go", "roleref.cs", "ABpIgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/rbac/v1alpha1/subject.go", "subject.cs", "ABtWgqyygqyygqyygqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.rbac;

using static global::go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжPolicyRuleApplyConfiguration = variadic<ж<v1alpha1_package.PolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжSubjectApplyConfiguration = variadic<ж<v1alpha1_package.SubjectApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸLabelSelectorApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/applyconfigurations/rbac/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct AggregationRuleApplyConfiguration {}
    public partial struct ClusterRoleApplyConfiguration {}
    public partial struct ClusterRoleBindingApplyConfiguration {}
    public partial struct PolicyRuleApplyConfiguration {}
    public partial struct RoleApplyConfiguration {}
    public partial struct RoleBindingApplyConfiguration {}
    public partial struct RoleRefApplyConfiguration {}
    public partial struct SubjectApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.meta.v1_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1alpha1_package.AggregationRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛAggregationRuleApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.ClusterRoleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛClusterRoleApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.ClusterRoleBindingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛClusterRoleBindingApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.PolicyRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛPolicyRuleApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.RoleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRoleApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.RoleBindingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRoleBindingApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.RoleRefApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRoleRefApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.SubjectApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛSubjectApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛAggregationRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AggregationRuleApplyConfiguration> WithClusterRoleSelectors(this ж<AggregationRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸLabelSelectorApplyConfiguration valuesʗp) => v1alpha1_package.WithClusterRoleSelectors⁔(Ꮡb, valuesʗp);
}
partial class v1alpha1ᴛClusterRoleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ClusterRoleApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithKind(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithAPIVersion(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithName(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithGenerateName(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithNamespace(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithUID(this ж<ClusterRoleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithResourceVersion(this ж<ClusterRoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithGeneration(this ж<ClusterRoleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithCreationTimestamp(this ж<ClusterRoleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithDeletionTimestamp(this ж<ClusterRoleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ClusterRoleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithLabels(this ж<ClusterRoleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithAnnotations(this ж<ClusterRoleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithOwnerReferences(this ж<ClusterRoleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithFinalizers(this ж<ClusterRoleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ClusterRoleApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithRules(this ж<ClusterRoleApplyConfiguration> Ꮡb, params ꓸꓸꓸжPolicyRuleApplyConfiguration valuesʗp) => v1alpha1_package.WithRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleApplyConfiguration> WithAggregationRule(this ж<ClusterRoleApplyConfiguration> Ꮡb, ж<AggregationRuleApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithAggregationRule⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ClusterRoleApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ClusterRoleApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ClusterRoleApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ClusterRoleApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛClusterRoleBindingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithKind(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithAPIVersion(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithName(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithGenerateName(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithNamespace(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithUID(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithResourceVersion(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithGeneration(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithCreationTimestamp(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithDeletionTimestamp(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithLabels(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithAnnotations(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithOwnerReferences(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithFinalizers(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithSubjects(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжSubjectApplyConfiguration valuesʗp) => v1alpha1_package.WithSubjects⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterRoleBindingApplyConfiguration> WithRoleRef(this ж<ClusterRoleBindingApplyConfiguration> Ꮡb, ж<RoleRefApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithRoleRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ClusterRoleBindingApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛPolicyRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRuleApplyConfiguration> WithVerbs(this ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithVerbs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRuleApplyConfiguration> WithAPIGroups(this ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithAPIGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRuleApplyConfiguration> WithResources(this ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithResources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRuleApplyConfiguration> WithResourceNames(this ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithResourceNames⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRuleApplyConfiguration> WithNonResourceURLs(this ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithNonResourceURLs⁔(Ꮡb, valuesʗp);
}
partial class v1alpha1ᴛRoleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this RoleApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithKind(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithAPIVersion(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithName(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithGenerateName(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithNamespace(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithUID(this ж<RoleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithResourceVersion(this ж<RoleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithGeneration(this ж<RoleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithCreationTimestamp(this ж<RoleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithDeletionTimestamp(this ж<RoleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<RoleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithLabels(this ж<RoleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithAnnotations(this ж<RoleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithOwnerReferences(this ж<RoleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithFinalizers(this ж<RoleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref RoleApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleApplyConfiguration> WithRules(this ж<RoleApplyConfiguration> Ꮡb, params ꓸꓸꓸжPolicyRuleApplyConfiguration valuesʗp) => v1alpha1_package.WithRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref RoleApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref RoleApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref RoleApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref RoleApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛRoleBindingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this RoleBindingApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithKind(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithAPIVersion(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithName(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithGenerateName(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithNamespace(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithUID(this ж<RoleBindingApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithResourceVersion(this ж<RoleBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithGeneration(this ж<RoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithCreationTimestamp(this ж<RoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithDeletionTimestamp(this ж<RoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<RoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithLabels(this ж<RoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithAnnotations(this ж<RoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithOwnerReferences(this ж<RoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithFinalizers(this ж<RoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref RoleBindingApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithSubjects(this ж<RoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжSubjectApplyConfiguration valuesʗp) => v1alpha1_package.WithSubjects⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleBindingApplyConfiguration> WithRoleRef(this ж<RoleBindingApplyConfiguration> Ꮡb, ж<RoleRefApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithRoleRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref RoleBindingApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref RoleBindingApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref RoleBindingApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref RoleBindingApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛRoleRefApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleRefApplyConfiguration> WithAPIGroup(this ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleRefApplyConfiguration> WithKind(this ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RoleRefApplyConfiguration> WithName(this ж<RoleRefApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛSubjectApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithKind(this ж<SubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithAPIVersion(this ж<SubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithName(this ж<SubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithNamespace(this ж<SubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
