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
using admissionregistrationv1 = go.k8s.io.api.admissionregistration.v1_package;
using apismetav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/applyconfiguration.go", "applyconfiguration.cs", "ABiOAYKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/auditannotation.go", "auditannotation.cs", "ABl8gqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/expressionwarning.go", "expressionwarning.cs", "ABlMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/jsonpatch.go", "jsonpatch.cs", "ABi+AYKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/matchcondition.go", "matchcondition.cs", "ABlsgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/matchresources.go", "matchresources.cs", "ACDkAYKsooKsooKssoKClJSssoKClJSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingadmissionpolicy.go", "mutatingadmissionpolicy.cs", "ACZYgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingadmissionpolicybinding.go", "mutatingadmissionpolicybinding.cs", "ACZsgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingadmissionpolicybindingspec.go", "mutatingadmissionpolicybindingspec.cs", "ABpigqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingadmissionpolicyspec.go", "mutatingadmissionpolicyspec.cs", "ACTGAYKsooKsooKssoKClJSssoKClJSssoKssoKClJSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingwebhook.go", "mutatingwebhook.cs", "ACncAoKssoKsooKssoKClJSssoKssoKsooKsooKssoKssoKssoKUrLKCrLKCgpSU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutatingwebhookconfiguration.go", "mutatingwebhookconfiguration.cs", "ACdYgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/mutation.go", "mutation.cs", "AB1cgqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/namedrulewithoperations.go", "namedrulewithoperations.cs", "AB5MgqyygpSssoKUrLKClKyygpSssoKUrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/paramkind.go", "paramkind.cs", "ABlKgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/paramref.go", "paramref.cs", "AB6gAYKssoKssoKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/rule.go", "rule.cs", "AB+IAYKssoKUrLKClKyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/rulewithoperations.go", "rulewithoperations.cs", "AB5WgqyygpSssoKUrLKClKyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/servicereference.go", "servicereference.cs", "ABtWgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/typechecking.go", "typechecking.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingadmissionpolicy.go", "validatingadmissionpolicy.cs", "ACdigoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingadmissionpolicybinding.go", "validatingadmissionpolicybinding.cs", "ACZsgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingadmissionpolicybindingspec.go", "validatingadmissionpolicybindingspec.cs", "AB+yAYKssoKsooKsooKssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingadmissionpolicyspec.go", "validatingadmissionpolicyspec.cs", "ACW2AYKsooKsooKssoKClJSssoKssoKClJSssoKClJSssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingadmissionpolicystatus.go", "validatingadmissionpolicystatus.cs", "AB5SgqyygqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingwebhook.go", "validatingwebhook.cs", "ACi8AoKssoKsooKssoKClJSssoKssoKsooKsooKssoKssoKssoKUrLKCgpSU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validatingwebhookconfiguration.go", "validatingwebhookconfiguration.cs", "ACdYgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/validation.go", "validation.cs", "AB7MAYKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/variable.go", "variable.cs", "ABlKgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/admissionregistration/v1/webhookclientconfig.go", "webhookclientconfig.cs", "AByCAYKssoKsooKssoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using static global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
using admissionregistrationv1 = global::go.k8s.io.api.admissionregistration.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸbyte = variadic<byte>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸOperationType = variadic<global::go.k8s.io.api.admissionregistration.v1_package.OperationType>;
using ꓸꓸꓸv1ꓸValidationAction = variadic<global::go.k8s.io.api.admissionregistration.v1_package.ValidationAction>;
using ꓸꓸꓸжAuditAnnotationApplyConfiguration = variadic<ж<v1_package.AuditAnnotationApplyConfiguration>>;
using ꓸꓸꓸжExpressionWarningApplyConfiguration = variadic<ж<v1_package.ExpressionWarningApplyConfiguration>>;
using ꓸꓸꓸжMatchConditionApplyConfiguration = variadic<ж<v1_package.MatchConditionApplyConfiguration>>;
using ꓸꓸꓸжMutatingWebhookApplyConfiguration = variadic<ж<v1_package.MutatingWebhookApplyConfiguration>>;
using ꓸꓸꓸжMutationApplyConfiguration = variadic<ж<v1_package.MutationApplyConfiguration>>;
using ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration = variadic<ж<v1_package.NamedRuleWithOperationsApplyConfiguration>>;
using ꓸꓸꓸжRuleWithOperationsApplyConfiguration = variadic<ж<v1_package.RuleWithOperationsApplyConfiguration>>;
using ꓸꓸꓸжValidatingWebhookApplyConfiguration = variadic<ж<v1_package.ValidatingWebhookApplyConfiguration>>;
using ꓸꓸꓸжValidationApplyConfiguration = variadic<ж<v1_package.ValidationApplyConfiguration>>;
using ꓸꓸꓸжVariableApplyConfiguration = variadic<ж<v1_package.VariableApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/admissionregistration/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ApplyConfigurationApplyConfiguration {}
    public partial struct AuditAnnotationApplyConfiguration {}
    public partial struct ExpressionWarningApplyConfiguration {}
    public partial struct JSONPatchApplyConfiguration {}
    public partial struct MatchConditionApplyConfiguration {}
    public partial struct MatchResourcesApplyConfiguration {}
    public partial struct MutatingAdmissionPolicyApplyConfiguration {}
    public partial struct MutatingAdmissionPolicyBindingApplyConfiguration {}
    public partial struct MutatingAdmissionPolicyBindingSpecApplyConfiguration {}
    public partial struct MutatingAdmissionPolicySpecApplyConfiguration {}
    public partial struct MutatingWebhookApplyConfiguration {}
    public partial struct MutatingWebhookConfigurationApplyConfiguration {}
    public partial struct MutationApplyConfiguration {}
    public partial struct NamedRuleWithOperationsApplyConfiguration {}
    public partial struct ParamKindApplyConfiguration {}
    public partial struct ParamRefApplyConfiguration {}
    public partial struct RuleApplyConfiguration {}
    public partial struct RuleWithOperationsApplyConfiguration {}
    public partial struct ServiceReferenceApplyConfiguration {}
    public partial struct TypeCheckingApplyConfiguration {}
    public partial struct ValidatingAdmissionPolicyApplyConfiguration {}
    public partial struct ValidatingAdmissionPolicyBindingApplyConfiguration {}
    public partial struct ValidatingAdmissionPolicyBindingSpecApplyConfiguration {}
    public partial struct ValidatingAdmissionPolicySpecApplyConfiguration {}
    public partial struct ValidatingAdmissionPolicyStatusApplyConfiguration {}
    public partial struct ValidatingWebhookApplyConfiguration {}
    public partial struct ValidatingWebhookConfigurationApplyConfiguration {}
    public partial struct ValidationApplyConfiguration {}
    public partial struct VariableApplyConfiguration {}
    public partial struct WebhookClientConfigApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1_package));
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
[GoMethodHost(typeof(v1_package.ApplyConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛApplyConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1_package.AuditAnnotationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAuditAnnotationApplyConfiguration;
[GoMethodHost(typeof(v1_package.ExpressionWarningApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExpressionWarningApplyConfiguration;
[GoMethodHost(typeof(v1_package.JSONPatchApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJSONPatchApplyConfiguration;
[GoMethodHost(typeof(v1_package.MatchConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMatchConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.MatchResourcesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMatchResourcesApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingAdmissionPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingAdmissionPolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingAdmissionPolicyBindingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingAdmissionPolicyBindingApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingAdmissionPolicyBindingSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingAdmissionPolicyBindingSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingAdmissionPolicySpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingAdmissionPolicySpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingWebhookApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingWebhookApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutatingWebhookConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutatingWebhookConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1_package.MutationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMutationApplyConfiguration;
[GoMethodHost(typeof(v1_package.NamedRuleWithOperationsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamedRuleWithOperationsApplyConfiguration;
[GoMethodHost(typeof(v1_package.ParamKindApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛParamKindApplyConfiguration;
[GoMethodHost(typeof(v1_package.ParamRefApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛParamRefApplyConfiguration;
[GoMethodHost(typeof(v1_package.RuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRuleApplyConfiguration;
[GoMethodHost(typeof(v1_package.RuleWithOperationsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRuleWithOperationsApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.TypeCheckingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTypeCheckingApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingAdmissionPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingAdmissionPolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingAdmissionPolicyBindingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingAdmissionPolicyBindingApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingAdmissionPolicyBindingSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingAdmissionPolicyBindingSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingAdmissionPolicySpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingAdmissionPolicySpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingAdmissionPolicyStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingAdmissionPolicyStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingWebhookApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingWebhookApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidatingWebhookConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidatingWebhookConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1_package.ValidationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛValidationApplyConfiguration;
[GoMethodHost(typeof(v1_package.VariableApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVariableApplyConfiguration;
[GoMethodHost(typeof(v1_package.WebhookClientConfigApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛWebhookClientConfigApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛApplyConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ApplyConfigurationApplyConfiguration> WithExpression(this ж<ApplyConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAuditAnnotationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuditAnnotationApplyConfiguration> WithKey(this ж<AuditAnnotationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuditAnnotationApplyConfiguration> WithValueExpression(this ж<AuditAnnotationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValueExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛExpressionWarningApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExpressionWarningApplyConfiguration> WithFieldRef(this ж<ExpressionWarningApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFieldRef⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExpressionWarningApplyConfiguration> WithWarning(this ж<ExpressionWarningApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithWarning⁔(Ꮡb, valueʗp);
}
partial class v1ᴛJSONPatchApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSONPatchApplyConfiguration> WithExpression(this ж<JSONPatchApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛMatchConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchConditionApplyConfiguration> WithName(this ж<MatchConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchConditionApplyConfiguration> WithExpression(this ж<MatchConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛMatchResourcesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResourcesApplyConfiguration> WithNamespaceSelector(this ж<MatchResourcesApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithNamespaceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResourcesApplyConfiguration> WithObjectSelector(this ж<MatchResourcesApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithObjectSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResourcesApplyConfiguration> WithResourceRules(this ж<MatchResourcesApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration valuesʗp) => v1_package.WithResourceRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResourcesApplyConfiguration> WithExcludeResourceRules(this ж<MatchResourcesApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration valuesʗp) => v1_package.WithExcludeResourceRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResourcesApplyConfiguration> WithMatchPolicy(this ж<MatchResourcesApplyConfiguration> Ꮡb, admissionregistrationv1.MatchPolicyType valueʗp) => v1_package.WithMatchPolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛMutatingAdmissionPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this MutatingAdmissionPolicyApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithKind(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithAPIVersion(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithName(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithGenerateName(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithNamespace(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithUID(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithResourceVersion(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithGeneration(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithCreationTimestamp(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithDeletionTimestamp(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithLabels(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithAnnotations(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithOwnerReferences(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithFinalizers(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref MutatingAdmissionPolicyApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyApplyConfiguration> WithSpec(this ж<MutatingAdmissionPolicyApplyConfiguration> Ꮡb, ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref MutatingAdmissionPolicyApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref MutatingAdmissionPolicyApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref MutatingAdmissionPolicyApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref MutatingAdmissionPolicyApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛMutatingAdmissionPolicyBindingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithKind(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithAPIVersion(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithName(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithGenerateName(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithNamespace(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithUID(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithResourceVersion(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithGeneration(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithCreationTimestamp(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithDeletionTimestamp(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithLabels(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithAnnotations(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithOwnerReferences(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithFinalizers(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithSpec(this ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref MutatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛMutatingAdmissionPolicyBindingSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithPolicyName(this ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPolicyName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithParamRef(this ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<ParamRefApplyConfiguration> Ꮡvalue) => v1_package.WithParamRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithMatchResources(this ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> Ꮡvalue) => v1_package.WithMatchResources⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛMutatingAdmissionPolicySpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithParamKind(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<ParamKindApplyConfiguration> Ꮡvalue) => v1_package.WithParamKind⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMatchConstraints(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> Ꮡvalue) => v1_package.WithMatchConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithVariables(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVariableApplyConfiguration valuesʗp) => v1_package.WithVariables⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMutations(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMutationApplyConfiguration valuesʗp) => v1_package.WithMutations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithFailurePolicy(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, admissionregistrationv1.FailurePolicyType valueʗp) => v1_package.WithFailurePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMatchConditions(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) => v1_package.WithMatchConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithReinvocationPolicy(this ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, admissionregistrationv1.ReinvocationPolicyType valueʗp) => v1_package.WithReinvocationPolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛMutatingWebhookApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithName(this ж<MutatingWebhookApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithClientConfig(this ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<WebhookClientConfigApplyConfiguration> Ꮡvalue) => v1_package.WithClientConfig⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithRules(this ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжRuleWithOperationsApplyConfiguration valuesʗp) => v1_package.WithRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithFailurePolicy(this ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.FailurePolicyType valueʗp) => v1_package.WithFailurePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithMatchPolicy(this ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.MatchPolicyType valueʗp) => v1_package.WithMatchPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithNamespaceSelector(this ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithNamespaceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithObjectSelector(this ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithObjectSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithSideEffects(this ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.SideEffectClass valueʗp) => v1_package.WithSideEffects⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithTimeoutSeconds(this ж<MutatingWebhookApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTimeoutSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithAdmissionReviewVersions(this ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAdmissionReviewVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithReinvocationPolicy(this ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.ReinvocationPolicyType valueʗp) => v1_package.WithReinvocationPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookApplyConfiguration> WithMatchConditions(this ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) => v1_package.WithMatchConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛMutatingWebhookConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this MutatingWebhookConfigurationApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithKind(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithAPIVersion(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithName(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithGenerateName(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithNamespace(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithUID(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithResourceVersion(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithGeneration(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithCreationTimestamp(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithDeletionTimestamp(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithLabels(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithAnnotations(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithOwnerReferences(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithFinalizers(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref MutatingWebhookConfigurationApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationApplyConfiguration> WithWebhooks(this ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжMutatingWebhookApplyConfiguration valuesʗp) => v1_package.WithWebhooks⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref MutatingWebhookConfigurationApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref MutatingWebhookConfigurationApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref MutatingWebhookConfigurationApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref MutatingWebhookConfigurationApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛMutationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutationApplyConfiguration> WithPatchType(this ж<MutationApplyConfiguration> Ꮡb, admissionregistrationv1.PatchType valueʗp) => v1_package.WithPatchType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutationApplyConfiguration> WithApplyConfiguration(this ж<MutationApplyConfiguration> Ꮡb, ж<ApplyConfigurationApplyConfiguration> Ꮡvalue) => v1_package.WithApplyConfiguration⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutationApplyConfiguration> WithJSONPatch(this ж<MutationApplyConfiguration> Ꮡb, ж<JSONPatchApplyConfiguration> Ꮡvalue) => v1_package.WithJSONPatch⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛNamedRuleWithOperationsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithResourceNames(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithResourceNames⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithOperations(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸOperationType valuesʗp) => v1_package.WithOperations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithAPIGroups(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithAPIVersions(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithResources(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithResources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperationsApplyConfiguration> WithScope(this ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, admissionregistrationv1.ScopeType valueʗp) => v1_package.WithScope⁔(Ꮡb, valueʗp);
}
partial class v1ᴛParamKindApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamKindApplyConfiguration> WithAPIVersion(this ж<ParamKindApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamKindApplyConfiguration> WithKind(this ж<ParamKindApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
}
partial class v1ᴛParamRefApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamRefApplyConfiguration> WithName(this ж<ParamRefApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamRefApplyConfiguration> WithNamespace(this ж<ParamRefApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamRefApplyConfiguration> WithSelector(this ж<ParamRefApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamRefApplyConfiguration> WithParameterNotFoundAction(this ж<ParamRefApplyConfiguration> Ꮡb, admissionregistrationv1.ParameterNotFoundActionType valueʗp) => v1_package.WithParameterNotFoundAction⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleApplyConfiguration> WithAPIGroups(this ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleApplyConfiguration> WithAPIVersions(this ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleApplyConfiguration> WithResources(this ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithResources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleApplyConfiguration> WithScope(this ж<RuleApplyConfiguration> Ꮡb, admissionregistrationv1.ScopeType valueʗp) => v1_package.WithScope⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRuleWithOperationsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleWithOperationsApplyConfiguration> WithOperations(this ж<RuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸOperationType valuesʗp) => v1_package.WithOperations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleWithOperationsApplyConfiguration> WithAPIGroups(this ж<RuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleWithOperationsApplyConfiguration> WithAPIVersions(this ж<RuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAPIVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleWithOperationsApplyConfiguration> WithResources(this ж<RuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithResources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuleWithOperationsApplyConfiguration> WithScope(this ж<RuleWithOperationsApplyConfiguration> Ꮡb, admissionregistrationv1.ScopeType valueʗp) => v1_package.WithScope⁔(Ꮡb, valueʗp);
}
partial class v1ᴛServiceReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceReferenceApplyConfiguration> WithNamespace(this ж<ServiceReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceReferenceApplyConfiguration> WithName(this ж<ServiceReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceReferenceApplyConfiguration> WithPath(this ж<ServiceReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceReferenceApplyConfiguration> WithPort(this ж<ServiceReferenceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTypeCheckingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeCheckingApplyConfiguration> WithExpressionWarnings(this ж<TypeCheckingApplyConfiguration> Ꮡb, params ꓸꓸꓸжExpressionWarningApplyConfiguration valuesʗp) => v1_package.WithExpressionWarnings⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛValidatingAdmissionPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithKind(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithAPIVersion(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithName(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithGenerateName(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithNamespace(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithUID(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithResourceVersion(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithGeneration(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithCreationTimestamp(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithDeletionTimestamp(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithLabels(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithAnnotations(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithOwnerReferences(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithFinalizers(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithSpec(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyApplyConfiguration> WithStatus(this ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ValidatingAdmissionPolicyApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛValidatingAdmissionPolicyBindingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithKind(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithAPIVersion(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithName(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithGenerateName(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithNamespace(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithUID(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithResourceVersion(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithGeneration(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithCreationTimestamp(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithDeletionTimestamp(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithLabels(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithAnnotations(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithOwnerReferences(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithFinalizers(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingApplyConfiguration> WithSpec(this ж<ValidatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ValidatingAdmissionPolicyBindingApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛValidatingAdmissionPolicyBindingSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithPolicyName(this ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPolicyName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithParamRef(this ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<ParamRefApplyConfiguration> Ꮡvalue) => v1_package.WithParamRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithMatchResources(this ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> Ꮡvalue) => v1_package.WithMatchResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithValidationActions(this ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸValidationAction valuesʗp) => v1_package.WithValidationActions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛValidatingAdmissionPolicySpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithParamKind(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<ParamKindApplyConfiguration> Ꮡvalue) => v1_package.WithParamKind⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithMatchConstraints(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> Ꮡvalue) => v1_package.WithMatchConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithValidations(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжValidationApplyConfiguration valuesʗp) => v1_package.WithValidations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithFailurePolicy(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, admissionregistrationv1.FailurePolicyType valueʗp) => v1_package.WithFailurePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithAuditAnnotations(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжAuditAnnotationApplyConfiguration valuesʗp) => v1_package.WithAuditAnnotations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithMatchConditions(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) => v1_package.WithMatchConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithVariables(this ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVariableApplyConfiguration valuesʗp) => v1_package.WithVariables⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛValidatingAdmissionPolicyStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithObservedGeneration(this ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithTypeChecking(this ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, ж<TypeCheckingApplyConfiguration> Ꮡvalue) => v1_package.WithTypeChecking⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithConditions(this ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛValidatingWebhookApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithName(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithClientConfig(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, ж<WebhookClientConfigApplyConfiguration> Ꮡvalue) => v1_package.WithClientConfig⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithRules(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжRuleWithOperationsApplyConfiguration valuesʗp) => v1_package.WithRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithFailurePolicy(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.FailurePolicyType valueʗp) => v1_package.WithFailurePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithMatchPolicy(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.MatchPolicyType valueʗp) => v1_package.WithMatchPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithNamespaceSelector(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithNamespaceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithObjectSelector(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithObjectSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithSideEffects(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.SideEffectClass valueʗp) => v1_package.WithSideEffects⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithTimeoutSeconds(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTimeoutSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithAdmissionReviewVersions(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAdmissionReviewVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookApplyConfiguration> WithMatchConditions(this ж<ValidatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) => v1_package.WithMatchConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛValidatingWebhookConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithKind(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithAPIVersion(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithName(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithGenerateName(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithNamespace(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithUID(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithResourceVersion(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithGeneration(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithCreationTimestamp(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithDeletionTimestamp(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithLabels(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithAnnotations(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithOwnerReferences(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithFinalizers(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationApplyConfiguration> WithWebhooks(this ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжValidatingWebhookApplyConfiguration valuesʗp) => v1_package.WithWebhooks⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ValidatingWebhookConfigurationApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛValidationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidationApplyConfiguration> WithExpression(this ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExpression⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidationApplyConfiguration> WithMessage(this ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidationApplyConfiguration> WithReason(this ж<ValidationApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.StatusReason valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidationApplyConfiguration> WithMessageExpression(this ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessageExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVariableApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VariableApplyConfiguration> WithName(this ж<VariableApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VariableApplyConfiguration> WithExpression(this ж<VariableApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1ᴛWebhookClientConfigApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WebhookClientConfigApplyConfiguration> WithURL(this ж<WebhookClientConfigApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithURL⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WebhookClientConfigApplyConfiguration> WithService(this ж<WebhookClientConfigApplyConfiguration> Ꮡb, ж<ServiceReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithService⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WebhookClientConfigApplyConfiguration> WithCABundle(this ж<WebhookClientConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) => v1_package.WithCABundle⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
