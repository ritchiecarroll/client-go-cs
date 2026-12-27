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
using flowcontrolv1beta2 = go.k8s.io.api.flowcontrol.v1beta2_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/exemptprioritylevelconfiguration.go", "exemptprioritylevelconfiguration.cs", "ABlwgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/flowdistinguishermethod.go", "flowdistinguishermethod.cs", "ABtMgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/flowschema.go", "flowschema.cs", "AChkgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/flowschemacondition.go", "flowschemacondition.cs", "ACBegqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/flowschemaspec.go", "flowschemaspec.cs", "AB1cgqyigqyygqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/flowschemastatus.go", "flowschemastatus.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/groupsubject.go", "groupsubject.cs", "ABhGgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/limitedprioritylevelconfiguration.go", "limitedprioritylevelconfiguration.cs", "ABuWAYKssoKsooKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/limitresponse.go", "limitresponse.cs", "ABxagqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/nonresourcepolicyrule.go", "nonresourcepolicyrule.cs", "ABtcgqyygpSssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/policyruleswithsubjects.go", "policyruleswithsubjects.cs", "AB5agqyygoKUlKyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/prioritylevelconfiguration.go", "prioritylevelconfiguration.cs", "AChigoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/prioritylevelconfigurationcondition.go", "prioritylevelconfigurationcondition.cs", "ACBegqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/prioritylevelconfigurationreference.go", "prioritylevelconfigurationreference.cs", "ABhCgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/prioritylevelconfigurationspec.go", "prioritylevelconfigurationspec.cs", "AB1qgqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/prioritylevelconfigurationstatus.go", "prioritylevelconfigurationstatus.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/queuingconfiguration.go", "queuingconfiguration.cs", "ABpsgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/resourcepolicyrule.go", "resourcepolicyrule.cs", "AB6GAYKssoKUrLKClKyygpSssoKssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/serviceaccountsubject.go", "serviceaccountsubject.cs", "ABlIgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/subject.go", "subject.cs", "AB5Ygqyygqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/flowcontrol/v1beta2/usersubject.go", "usersubject.cs", "ABhCgqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using static global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package;
using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжFlowSchemaConditionApplyConfiguration = variadic<ж<v1beta2_package.FlowSchemaConditionApplyConfiguration>>;
using ꓸꓸꓸжNonResourcePolicyRuleApplyConfiguration = variadic<ж<v1beta2_package.NonResourcePolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжPolicyRulesWithSubjectsApplyConfiguration = variadic<ж<v1beta2_package.PolicyRulesWithSubjectsApplyConfiguration>>;
using ꓸꓸꓸжPriorityLevelConfigurationConditionApplyConfiguration = variadic<ж<v1beta2_package.PriorityLevelConfigurationConditionApplyConfiguration>>;
using ꓸꓸꓸжResourcePolicyRuleApplyConfiguration = variadic<ж<v1beta2_package.ResourcePolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжSubjectApplyConfiguration = variadic<ж<v1beta2_package.SubjectApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/applyconfigurations/flowcontrol/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ExemptPriorityLevelConfigurationApplyConfiguration {}
    public partial struct FlowDistinguisherMethodApplyConfiguration {}
    public partial struct FlowSchemaApplyConfiguration {}
    public partial struct FlowSchemaConditionApplyConfiguration {}
    public partial struct FlowSchemaSpecApplyConfiguration {}
    public partial struct FlowSchemaStatusApplyConfiguration {}
    public partial struct GroupSubjectApplyConfiguration {}
    public partial struct LimitResponseApplyConfiguration {}
    public partial struct LimitedPriorityLevelConfigurationApplyConfiguration {}
    public partial struct NonResourcePolicyRuleApplyConfiguration {}
    public partial struct PolicyRulesWithSubjectsApplyConfiguration {}
    public partial struct PriorityLevelConfigurationApplyConfiguration {}
    public partial struct PriorityLevelConfigurationConditionApplyConfiguration {}
    public partial struct PriorityLevelConfigurationReferenceApplyConfiguration {}
    public partial struct PriorityLevelConfigurationSpecApplyConfiguration {}
    public partial struct PriorityLevelConfigurationStatusApplyConfiguration {}
    public partial struct QueuingConfigurationApplyConfiguration {}
    public partial struct ResourcePolicyRuleApplyConfiguration {}
    public partial struct ServiceAccountSubjectApplyConfiguration {}
    public partial struct SubjectApplyConfiguration {}
    public partial struct UserSubjectApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.flowcontrol.v1beta2_package));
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
[GoMethodHost(typeof(v1beta2_package.ExemptPriorityLevelConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛExemptPriorityLevelConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowDistinguisherMethodApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowDistinguisherMethodApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.FlowSchemaStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛFlowSchemaStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.GroupSubjectApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛGroupSubjectApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.LimitResponseApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛLimitResponseApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.LimitedPriorityLevelConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛLimitedPriorityLevelConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.NonResourcePolicyRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNonResourcePolicyRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PolicyRulesWithSubjectsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPolicyRulesWithSubjectsApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationReferenceApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.PriorityLevelConfigurationStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛPriorityLevelConfigurationStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.QueuingConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛQueuingConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourcePolicyRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourcePolicyRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ServiceAccountSubjectApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛServiceAccountSubjectApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.SubjectApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛSubjectApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.UserSubjectApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛUserSubjectApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛExemptPriorityLevelConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExemptPriorityLevelConfigurationApplyConfiguration> WithNominalConcurrencyShares(this ж<ExemptPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithNominalConcurrencyShares⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExemptPriorityLevelConfigurationApplyConfiguration> WithLendablePercent(this ж<ExemptPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithLendablePercent⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛFlowDistinguisherMethodApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowDistinguisherMethodApplyConfiguration> WithType(this ж<FlowDistinguisherMethodApplyConfiguration> Ꮡb, flowcontrolv1beta2.FlowDistinguisherMethodType valueʗp) => v1beta2_package.WithType⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛFlowSchemaApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this FlowSchemaApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithKind(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithAPIVersion(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithName(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithGenerateName(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithNamespace(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithUID(this ж<FlowSchemaApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithResourceVersion(this ж<FlowSchemaApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithGeneration(this ж<FlowSchemaApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithCreationTimestamp(this ж<FlowSchemaApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithDeletionTimestamp(this ж<FlowSchemaApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<FlowSchemaApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithLabels(this ж<FlowSchemaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithAnnotations(this ж<FlowSchemaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithOwnerReferences(this ж<FlowSchemaApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithFinalizers(this ж<FlowSchemaApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref FlowSchemaApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithSpec(this ж<FlowSchemaApplyConfiguration> Ꮡb, ж<FlowSchemaSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaApplyConfiguration> WithStatus(this ж<FlowSchemaApplyConfiguration> Ꮡb, ж<FlowSchemaStatusApplyConfiguration> Ꮡvalue) => v1beta2_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref FlowSchemaApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref FlowSchemaApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref FlowSchemaApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref FlowSchemaApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛFlowSchemaConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaConditionApplyConfiguration> WithType(this ж<FlowSchemaConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.FlowSchemaConditionType valueʗp) => v1beta2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaConditionApplyConfiguration> WithStatus(this ж<FlowSchemaConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.ConditionStatus valueʗp) => v1beta2_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaConditionApplyConfiguration> WithLastTransitionTime(this ж<FlowSchemaConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1beta2_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaConditionApplyConfiguration> WithReason(this ж<FlowSchemaConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaConditionApplyConfiguration> WithMessage(this ж<FlowSchemaConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛFlowSchemaSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaSpecApplyConfiguration> WithPriorityLevelConfiguration(this ж<FlowSchemaSpecApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationReferenceApplyConfiguration> Ꮡvalue) => v1beta2_package.WithPriorityLevelConfiguration⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaSpecApplyConfiguration> WithMatchingPrecedence(this ж<FlowSchemaSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithMatchingPrecedence⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaSpecApplyConfiguration> WithDistinguisherMethod(this ж<FlowSchemaSpecApplyConfiguration> Ꮡb, ж<FlowDistinguisherMethodApplyConfiguration> Ꮡvalue) => v1beta2_package.WithDistinguisherMethod⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaSpecApplyConfiguration> WithRules(this ж<FlowSchemaSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPolicyRulesWithSubjectsApplyConfiguration valuesʗp) => v1beta2_package.WithRules⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛFlowSchemaStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlowSchemaStatusApplyConfiguration> WithConditions(this ж<FlowSchemaStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжFlowSchemaConditionApplyConfiguration valuesʗp) => v1beta2_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛGroupSubjectApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupSubjectApplyConfiguration> WithName(this ж<GroupSubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛLimitResponseApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitResponseApplyConfiguration> WithType(this ж<LimitResponseApplyConfiguration> Ꮡb, flowcontrolv1beta2.LimitResponseType valueʗp) => v1beta2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitResponseApplyConfiguration> WithQueuing(this ж<LimitResponseApplyConfiguration> Ꮡb, ж<QueuingConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithQueuing⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛLimitedPriorityLevelConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithAssuredConcurrencyShares(this ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithAssuredConcurrencyShares⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithLimitResponse(this ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<LimitResponseApplyConfiguration> Ꮡvalue) => v1beta2_package.WithLimitResponse⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithLendablePercent(this ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithLendablePercent⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithBorrowingLimitPercent(this ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithBorrowingLimitPercent⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛNonResourcePolicyRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonResourcePolicyRuleApplyConfiguration> WithVerbs(this ж<NonResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithVerbs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NonResourcePolicyRuleApplyConfiguration> WithNonResourceURLs(this ж<NonResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithNonResourceURLs⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛPolicyRulesWithSubjectsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRulesWithSubjectsApplyConfiguration> WithSubjects(this ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжSubjectApplyConfiguration valuesʗp) => v1beta2_package.WithSubjects⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRulesWithSubjectsApplyConfiguration> WithResourceRules(this ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourcePolicyRuleApplyConfiguration valuesʗp) => v1beta2_package.WithResourceRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PolicyRulesWithSubjectsApplyConfiguration> WithNonResourceRules(this ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжNonResourcePolicyRuleApplyConfiguration valuesʗp) => v1beta2_package.WithNonResourceRules⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛPriorityLevelConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithKind(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithAPIVersion(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithName(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithGenerateName(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithNamespace(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithUID(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithResourceVersion(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithGeneration(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithCreationTimestamp(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithDeletionTimestamp(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithLabels(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithAnnotations(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithOwnerReferences(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithFinalizers(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithSpec(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationApplyConfiguration> WithStatus(this ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationStatusApplyConfiguration> Ꮡvalue) => v1beta2_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PriorityLevelConfigurationApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛPriorityLevelConfigurationConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationConditionApplyConfiguration> WithType(this ж<PriorityLevelConfigurationConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.PriorityLevelConfigurationConditionType valueʗp) => v1beta2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationConditionApplyConfiguration> WithStatus(this ж<PriorityLevelConfigurationConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.ConditionStatus valueʗp) => v1beta2_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationConditionApplyConfiguration> WithLastTransitionTime(this ж<PriorityLevelConfigurationConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1beta2_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationConditionApplyConfiguration> WithReason(this ж<PriorityLevelConfigurationConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationConditionApplyConfiguration> WithMessage(this ж<PriorityLevelConfigurationConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛPriorityLevelConfigurationReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationReferenceApplyConfiguration> WithName(this ж<PriorityLevelConfigurationReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛPriorityLevelConfigurationSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithType(this ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, flowcontrolv1beta2.PriorityLevelEnablement valueʗp) => v1beta2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithLimited(this ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithLimited⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithExempt(this ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, ж<ExemptPriorityLevelConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithExempt⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛPriorityLevelConfigurationStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PriorityLevelConfigurationStatusApplyConfiguration> WithConditions(this ж<PriorityLevelConfigurationStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPriorityLevelConfigurationConditionApplyConfiguration valuesʗp) => v1beta2_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛQueuingConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QueuingConfigurationApplyConfiguration> WithQueues(this ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithQueues⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QueuingConfigurationApplyConfiguration> WithHandSize(this ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithHandSize⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QueuingConfigurationApplyConfiguration> WithQueueLengthLimit(this ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta2_package.WithQueueLengthLimit⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛResourcePolicyRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRuleApplyConfiguration> WithVerbs(this ж<ResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithVerbs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRuleApplyConfiguration> WithAPIGroups(this ж<ResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithAPIGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRuleApplyConfiguration> WithResources(this ж<ResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithResources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRuleApplyConfiguration> WithClusterScope(this ж<ResourcePolicyRuleApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithClusterScope⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePolicyRuleApplyConfiguration> WithNamespaces(this ж<ResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithNamespaces⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛServiceAccountSubjectApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountSubjectApplyConfiguration> WithNamespace(this ж<ServiceAccountSubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountSubjectApplyConfiguration> WithName(this ж<ServiceAccountSubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛSubjectApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithKind(this ж<SubjectApplyConfiguration> Ꮡb, flowcontrolv1beta2.SubjectKind valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithUser(this ж<SubjectApplyConfiguration> Ꮡb, ж<UserSubjectApplyConfiguration> Ꮡvalue) => v1beta2_package.WithUser⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithGroup(this ж<SubjectApplyConfiguration> Ꮡb, ж<GroupSubjectApplyConfiguration> Ꮡvalue) => v1beta2_package.WithGroup⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SubjectApplyConfiguration> WithServiceAccount(this ж<SubjectApplyConfiguration> Ꮡb, ж<ServiceAccountSubjectApplyConfiguration> Ꮡvalue) => v1beta2_package.WithServiceAccount⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛUserSubjectApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UserSubjectApplyConfiguration> WithName(this ж<UserSubjectApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
