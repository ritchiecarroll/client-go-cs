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
using static go.k8s.io.api.admissionregistration.v1beta1_package;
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
[assembly: GoTypeAlias("OperationType", "go.k8s.io.api.admissionregistration.v1_package.OperationType")]
[assembly: GoTypeAlias("ReinvocationPolicyType", "go.k8s.io.api.admissionregistration.v1_package.ReinvocationPolicyType")]
[assembly: GoTypeAlias("Rule", "go.k8s.io.api.admissionregistration.v1_package.Rule")]
[assembly: GoTypeAlias("RuleWithOperations", "go.k8s.io.api.admissionregistration.v1_package.RuleWithOperations")]
[assembly: GoTypeAlias("ScopeType", "go.k8s.io.api.admissionregistration.v1_package.ScopeType")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<MutatingAdmissionPolicy, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MutatingAdmissionPolicyBinding, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MutatingAdmissionPolicyBindingList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MutatingAdmissionPolicyList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MutatingWebhookConfiguration, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MutatingWebhookConfigurationList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingAdmissionPolicy, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingAdmissionPolicyBinding, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingAdmissionPolicyBindingList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingAdmissionPolicyList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingWebhookConfiguration, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ValidatingWebhookConfigurationList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(MatchResources))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicy))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicyBinding))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicyBindingList))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicyBindingSpec))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicyList))]
[assembly: GoFieldAccess(typeof(MutatingAdmissionPolicySpec))]
[assembly: GoFieldAccess(typeof(MutatingWebhook))]
[assembly: GoFieldAccess(typeof(MutatingWebhookConfiguration))]
[assembly: GoFieldAccess(typeof(MutatingWebhookConfigurationList))]
[assembly: GoFieldAccess(typeof(Mutation))]
[assembly: GoFieldAccess(typeof(NamedRuleWithOperations))]
[assembly: GoFieldAccess(typeof(ParamRef))]
[assembly: GoFieldAccess(typeof(ServiceReference))]
[assembly: GoFieldAccess(typeof(TypeChecking))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicy))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicyBinding))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicyBindingList))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicyBindingSpec))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicyList))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicySpec))]
[assembly: GoFieldAccess(typeof(ValidatingAdmissionPolicyStatus))]
[assembly: GoFieldAccess(typeof(ValidatingWebhook))]
[assembly: GoFieldAccess(typeof(ValidatingWebhookConfiguration))]
[assembly: GoFieldAccess(typeof(ValidatingWebhookConfigurationList))]
[assembly: GoFieldAccess(typeof(Validation))]
[assembly: GoFieldAccess(typeof(WebhookClientConfig))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/generated.pb.go", "generated.pb.cs", "ACBKlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKUgqaCgoKCgpSClIKmgoKCgpSClIKUgoKCgpSClIKUprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKUgpSCpoKCgoKClIKCgoKClIKUgqaCgoKCgpSClIKmgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgpSCgoKCgpSCgoKCgoKmgoKClIKCgoKClIKCgoKUgpSClIKCgoKClIKCgoKClIKUgqaCgoKUgpSCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgoKmpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgoKCgpSClIKUgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKUgoKCgoKUgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgpSClIKUgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKClIKCgoKClIKUgqaCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgoKUgpSClIKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgpSClIKUgoKCgoKUgoKCgoKCpoKCgpSCgoKCgpSCgoKClIKUgpSCgoKCgpSCgoKCgpSClIKmgoKClIKUgoKCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKUgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKCgoKUgpSClKaCgoKCgoKUgpSygpSCgoKCprKClIKCgoKCgqaygpSCgoKCgoKmsoKUgoKCgqaygpSCgoKCgoKmsoKUgoKCgpSCgpSCsoKmgrKCpoKClKaigpSCgoKCgoKmooKUgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKCgpSCgpSmsoKUgoKCgoKygqamsoKUgoKCgpSCgpSCsoKmgrKCpoKClIKygqaCgqaygpSCgoKCgoKCsoKmgoKUgoKUgoKUgpSCgoKmgoKUgoKUgoKUgrKCpqaygpSCgoKCgrKCpqaygpSCgoKCgrKCpqaygpSCgoKCgoKUgoKUprKClIKCgoKCpoKCprKClIKCgoKCgqaygpSCgoKCgoKCgpSCgpSmsoKUgoKCgoKCgoKUgpSmsoKUgoKCsoKmpqKClIKCgoKCgoKCpqKClIKCgoKCgqaygpSCgoKCgrKCpqaygpSCgoKCgoKUgoKUgoKCpqaygpSCgoKCgrKCpqaygpSCgoKClIKClIKygqaCgpSCsoKmgrKCpoKygqamsoKUgoKCgoKUgrKCpqaygpSCgoKCgoKCsoKmgoKUgoKUgoKUgpSCgoKmgoKUgoKUgrKCpqaygpSCgoKCgrKCpqaygpSCgoKCgrKCpqaygpSCgoKCgoKCgpSCgqaygpSCgoKCgoKmsoKUgoKCgpSCgpSCgpSmgpSClKKClLiUooKUypSigpTKlKKClLiUooKUypSigpSCspSCgrKUggAHEJSigpTKlKKClMqUooKUgrKUgsqUooKU3JSigpSCspSCypSigpSCspSCgrKUgoKylIIACRSUooKUgoKUgoKylIIADh6UooKUgrKUgsqUooKUgrKUgsqUooKU3JSigpTKlKKClMqUooKU7pSigpTulKKClIKylIK4lKKClNyUooKUypSigpSCspSCypSigpTulKKClIKylILKlKKClIKylIKCspSCgrKUgoKylIIACRSUooKUgoKUgtyUooKUgoKUgoKylIIADRyUooKUgrKUgsqUooKUgrKUgsqUooKU7pSigpTKlKKClNyUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKClLSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "3009=Sprintf/1/1/1;3021=Sprintf/1/2/1,Sprintf/2/2/2;3034=Sprintf/1/2/1,Sprintf/2/2/2;3047=Sprintf/1/1/1;3059=Sprintf/1/2/1,Sprintf/2/2/2;3088=Sprintf/1/2/1,Replace/1/2/1,Sprintf/2/2/2,Replace/2/2/2,valueToStringGenerated/1/1/5;3104=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;3117=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;3138=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3151=Sprintf/1/1/1,String/1/2/2,Replace/1/2/2,String/2/2/3,Replace/2/2/3;3173=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3210=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2,valueToStringGenerated/1/1/5,Sprintf/1/1/7;3241=Sprintf/1/4/1,String/1/1/2,Replace/1/4/2,Replace/2/4/2,valueToStringGenerated/1/5/4,Sprintf/2/4/5,Replace/3/4/5,valueToStringGenerated/2/5/6,valueToStringGenerated/3/5/7,Sprintf/3/4/8,valueToStringGenerated/4/5/9,valueToStringGenerated/5/5/10,Sprintf/4/4/11,Replace/4/4/11;3272=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3293=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3306=Sprintf/1/1/1,String/1/2/2,Replace/1/2/2,String/2/2/3,Replace/2/2/3;3320=Sprintf/1/2/1,Sprintf/2/2/2,Replace/1/2/2,Replace/2/2/2;3333=Sprintf/1/2/1,Sprintf/2/2/2;3346=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3,Replace/1/1/3,valueToStringGenerated/1/1/4;3361=Sprintf/1/2/1,Sprintf/2/2/2,valueToStringGenerated/1/2/3,valueToStringGenerated/2/2/4;3396=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;3410=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;3431=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3444=Sprintf/1/2/1,String/1/2/2,Replace/1/2/2,String/2/2/3,Replace/2/2/3,Sprintf/2/2/4;3467=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3512=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2,valueToStringGenerated/1/1/4;3535=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;3562=Sprintf/1/4/1,String/1/1/2,Replace/1/4/2,Replace/2/4/2,valueToStringGenerated/1/4/4,Sprintf/2/4/5,Replace/3/4/5,valueToStringGenerated/2/4/6,valueToStringGenerated/3/4/7,Sprintf/3/4/8,valueToStringGenerated/4/4/9,Sprintf/4/4/10,Replace/4/4/10;3592=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3613=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3626=Sprintf/1/3/1,Sprintf/2/3/2,valueToStringGenerated/1/1/3,Sprintf/3/3/4;3641=Sprintf/1/2/1,Sprintf/2/2/2;3654=String/1/1/1,Replace/1/1/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/register.go", "register.cs", "ABw6poLOkqSYogAMHII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8yoKm3IKm3IKmyoKm3IKmAAgSgqbcgqbcgqbcgqbugqbcgqYAChaCpgAPIIKm3IKm3IKm7oKmyoKm3IKmAAcQgqYABxCCpsqCpu6CptyCptyCpgAHEIKm3IKmAAoWgqbugqYADh6CptyCptyCpgAHEIKm3IKm7oI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABo+ooKoooKUgoKoooKoooKUgoKoooKoooKUgoKoooKoooKUgoKoooKoooKUgoKosoKCgoKUgoKClIKCgoKmgoKCgqaCgoKUqIKClIKCqLKCgoKCqIKClIKCqIKClKiygoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClIKCgpSCgoKCpoKCgpSCgoKUqIKClIKCqLKCgoKCgoKmgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKClIKogoKUgoKoooKoooKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKCqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClIKCgoKmgoKClIKCgpSCgoKUgoKClKiCgpSCgqiygoKCgpSCgoKCpqiCgpSCgqiygoKCgoKCpoKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSogoKUgoKoooKoooKUgoKosoKCgoKUgoKClIKCgpSogoKUgoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/admissionregistration/v1beta1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABY8gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.admissionregistration;

using static global::go.k8s.io.api.admissionregistration.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/api/admissionregistration/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ApplyConfiguration {}
    public partial struct AuditAnnotation {}
    public partial struct ExpressionWarning {}
    public partial struct FailurePolicyType {}
    public partial struct JSONPatch {}
    public partial struct MatchCondition {}
    public partial struct MatchPolicyType {}
    [GoBoxViews] public partial struct MatchResources {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicy {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicyBinding {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicyBindingList {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicyBindingSpec {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicyList {}
    [GoBoxViews] public partial struct MutatingAdmissionPolicySpec {}
    [GoBoxViews] public partial struct MutatingWebhook {}
    [GoBoxViews] public partial struct MutatingWebhookConfiguration {}
    [GoBoxViews] public partial struct MutatingWebhookConfigurationList {}
    [GoBoxViews] public partial struct Mutation {}
    [GoBoxViews] public partial struct NamedRuleWithOperations {}
    public partial struct ParamKind {}
    [GoBoxViews] public partial struct ParamRef {}
    public partial struct ParameterNotFoundActionType {}
    public partial struct PatchType {}
    [GoBoxViews] public partial struct ServiceReference {}
    public partial struct SideEffectClass {}
    [GoBoxViews] public partial struct TypeChecking {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicy {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicyBinding {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicyBindingList {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicyBindingSpec {}
    public partial struct ValidatingAdmissionPolicyConditionType {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicyList {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicySpec {}
    [GoBoxViews] public partial struct ValidatingAdmissionPolicyStatus {}
    [GoBoxViews] public partial struct ValidatingWebhook {}
    [GoBoxViews] public partial struct ValidatingWebhookConfiguration {}
    [GoBoxViews] public partial struct ValidatingWebhookConfigurationList {}
    [GoBoxViews] public partial struct Validation {}
    public partial struct ValidationAction {}
    public partial struct Variable {}
    [GoBoxViews] public partial struct WebhookClientConfig {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1_package));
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
[GoMethodHost(typeof(v1beta1_package.ApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.AuditAnnotation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛAuditAnnotation;
[GoMethodHost(typeof(v1beta1_package.ExpressionWarning)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛExpressionWarning;
[GoMethodHost(typeof(v1beta1_package.JSONPatch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛJSONPatch;
[GoMethodHost(typeof(v1beta1_package.MatchCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMatchCondition;
[GoMethodHost(typeof(v1beta1_package.MatchResources)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMatchResources;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicy;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicyBinding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicyBinding;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicyBindingList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicyBindingList;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicyBindingSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicyBindingSpec;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicyList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicyList;
[GoMethodHost(typeof(v1beta1_package.MutatingAdmissionPolicySpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingAdmissionPolicySpec;
[GoMethodHost(typeof(v1beta1_package.MutatingWebhook)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingWebhook;
[GoMethodHost(typeof(v1beta1_package.MutatingWebhookConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingWebhookConfiguration;
[GoMethodHost(typeof(v1beta1_package.MutatingWebhookConfigurationList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutatingWebhookConfigurationList;
[GoMethodHost(typeof(v1beta1_package.Mutation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛMutation;
[GoMethodHost(typeof(v1beta1_package.NamedRuleWithOperations)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNamedRuleWithOperations;
[GoMethodHost(typeof(v1beta1_package.ParamKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛParamKind;
[GoMethodHost(typeof(v1beta1_package.ParamRef)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛParamRef;
[GoMethodHost(typeof(v1beta1_package.ServiceReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛServiceReference;
[GoMethodHost(typeof(v1beta1_package.TypeChecking)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛTypeChecking;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicy;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicyBinding)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicyBinding;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicyBindingList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicyBindingList;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicyBindingSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicyBindingSpec;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicyList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicyList;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicySpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicySpec;
[GoMethodHost(typeof(v1beta1_package.ValidatingAdmissionPolicyStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingAdmissionPolicyStatus;
[GoMethodHost(typeof(v1beta1_package.ValidatingWebhook)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingWebhook;
[GoMethodHost(typeof(v1beta1_package.ValidatingWebhookConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingWebhookConfiguration;
[GoMethodHost(typeof(v1beta1_package.ValidatingWebhookConfigurationList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidatingWebhookConfigurationList;
[GoMethodHost(typeof(v1beta1_package.Validation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛValidation;
[GoMethodHost(typeof(v1beta1_package.Variable)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVariable;
[GoMethodHost(typeof(v1beta1_package.WebhookClientConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛWebhookClientConfig;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ApplyConfiguration m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ApplyConfiguration> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ApplyConfiguration> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ApplyConfiguration m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ApplyConfiguration> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ApplyConfiguration> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ApplyConfiguration m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ApplyConfiguration _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ApplyConfiguration @in, ж<ApplyConfiguration> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ApplyConfiguration> DeepCopy(this ж<ApplyConfiguration> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ApplyConfiguration @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛAuditAnnotation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AuditAnnotation m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AuditAnnotation> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AuditAnnotation> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AuditAnnotation m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AuditAnnotation> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AuditAnnotation> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AuditAnnotation m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AuditAnnotation _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref AuditAnnotation @in, ж<AuditAnnotation> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AuditAnnotation> DeepCopy(this ж<AuditAnnotation> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AuditAnnotation @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛExpressionWarning {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExpressionWarning m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExpressionWarning> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExpressionWarning> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExpressionWarning m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExpressionWarning> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExpressionWarning> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExpressionWarning m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExpressionWarning _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExpressionWarning @in, ж<ExpressionWarning> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExpressionWarning> DeepCopy(this ж<ExpressionWarning> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExpressionWarning @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛJSONPatch {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref JSONPatch m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<JSONPatch> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<JSONPatch> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref JSONPatch m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<JSONPatch> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<JSONPatch> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref JSONPatch m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this JSONPatch _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref JSONPatch @in, ж<JSONPatch> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSONPatch> DeepCopy(this ж<JSONPatch> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this JSONPatch @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMatchCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MatchCondition m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MatchCondition> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MatchCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MatchCondition m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MatchCondition> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MatchCondition> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MatchCondition m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MatchCondition _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref MatchCondition @in, ж<MatchCondition> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchCondition> DeepCopy(this ж<MatchCondition> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MatchCondition @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMatchResources {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MatchResources m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MatchResources> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MatchResources> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MatchResources m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MatchResources> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MatchResources> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MatchResources m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MatchResources _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MatchResources> Ꮡin, ж<MatchResources> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MatchResources> DeepCopy(this ж<MatchResources> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MatchResources @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMutatingAdmissionPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<MutatingAdmissionPolicy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicy> Ꮡin, ж<MutatingAdmissionPolicy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicy> DeepCopy(this ж<MutatingAdmissionPolicy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingAdmissionPolicy> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingAdmissionPolicy @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingAdmissionPolicy @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingAdmissionPolicy @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingAdmissionPolicy @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutatingAdmissionPolicyBinding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicyBinding m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicyBinding> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicyBinding> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<MutatingAdmissionPolicyBinding> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicyBinding> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicyBinding> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicyBinding m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicyBinding _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicyBinding> Ꮡin, ж<MutatingAdmissionPolicyBinding> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBinding> DeepCopy(this ж<MutatingAdmissionPolicyBinding> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingAdmissionPolicyBinding> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicyBinding @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutatingAdmissionPolicyBindingList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicyBindingList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicyBindingList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicyBindingList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingAdmissionPolicyBindingList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicyBindingList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicyBindingList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicyBindingList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicyBindingList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicyBindingList> Ꮡin, ж<MutatingAdmissionPolicyBindingList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingList> DeepCopy(this ж<MutatingAdmissionPolicyBindingList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingAdmissionPolicyBindingList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicyBindingList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutatingAdmissionPolicyBindingSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicyBindingSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingAdmissionPolicyBindingSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicyBindingSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicyBindingSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡin, ж<MutatingAdmissionPolicyBindingSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyBindingSpec> DeepCopy(this ж<MutatingAdmissionPolicyBindingSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicyBindingSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMutatingAdmissionPolicyList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicyList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicyList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicyList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingAdmissionPolicyList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicyList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicyList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicyList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicyList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicyList> Ꮡin, ж<MutatingAdmissionPolicyList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicyList> DeepCopy(this ж<MutatingAdmissionPolicyList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingAdmissionPolicyList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicyList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutatingAdmissionPolicySpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingAdmissionPolicySpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingAdmissionPolicySpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingAdmissionPolicySpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingAdmissionPolicySpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingAdmissionPolicySpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingAdmissionPolicySpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingAdmissionPolicySpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingAdmissionPolicySpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingAdmissionPolicySpec> Ꮡin, ж<MutatingAdmissionPolicySpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingAdmissionPolicySpec> DeepCopy(this ж<MutatingAdmissionPolicySpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingAdmissionPolicySpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMutatingWebhook {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingWebhook m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingWebhook> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingWebhook> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingWebhook m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingWebhook> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingWebhook> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingWebhook m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingWebhook _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingWebhook> Ꮡin, ж<MutatingWebhook> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhook> DeepCopy(this ж<MutatingWebhook> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingWebhook @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛMutatingWebhookConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingWebhookConfiguration m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingWebhookConfiguration> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingWebhookConfiguration> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<MutatingWebhookConfiguration> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingWebhookConfiguration> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingWebhookConfiguration> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingWebhookConfiguration m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingWebhookConfiguration _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingWebhookConfiguration> Ꮡin, ж<MutatingWebhookConfiguration> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfiguration> DeepCopy(this ж<MutatingWebhookConfiguration> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingWebhookConfiguration> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingWebhookConfiguration @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingWebhookConfiguration @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingWebhookConfiguration @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingWebhookConfiguration @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingWebhookConfiguration @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutatingWebhookConfigurationList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MutatingWebhookConfigurationList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<MutatingWebhookConfigurationList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MutatingWebhookConfigurationList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref MutatingWebhookConfigurationList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MutatingWebhookConfigurationList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<MutatingWebhookConfigurationList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MutatingWebhookConfigurationList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this MutatingWebhookConfigurationList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<MutatingWebhookConfigurationList> Ꮡin, ж<MutatingWebhookConfigurationList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MutatingWebhookConfigurationList> DeepCopy(this ж<MutatingWebhookConfigurationList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<MutatingWebhookConfigurationList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MutatingWebhookConfigurationList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref MutatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref MutatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref MutatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref MutatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛMutation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Mutation m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Mutation> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Mutation> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Mutation m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Mutation> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Mutation> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Mutation m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Mutation _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Mutation> Ꮡin, ж<Mutation> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Mutation> DeepCopy(this ж<Mutation> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Mutation @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛNamedRuleWithOperations {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NamedRuleWithOperations m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NamedRuleWithOperations> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NamedRuleWithOperations> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NamedRuleWithOperations m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NamedRuleWithOperations> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NamedRuleWithOperations> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NamedRuleWithOperations m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NamedRuleWithOperations _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NamedRuleWithOperations> Ꮡin, ж<NamedRuleWithOperations> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamedRuleWithOperations> DeepCopy(this ж<NamedRuleWithOperations> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NamedRuleWithOperations @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛParamKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ParamKind m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ParamKind> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ParamKind> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ParamKind m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ParamKind> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ParamKind> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ParamKind m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ParamKind _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ParamKind @in, ж<ParamKind> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamKind> DeepCopy(this ж<ParamKind> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ParamKind @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛParamRef {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ParamRef m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ParamRef> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ParamRef> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ParamRef m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ParamRef> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ParamRef> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ParamRef m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ParamRef _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ParamRef> Ꮡin, ж<ParamRef> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParamRef> DeepCopy(this ж<ParamRef> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ParamRef @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛServiceReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServiceReference m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServiceReference> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServiceReference> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServiceReference m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServiceReference> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServiceReference> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServiceReference m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServiceReference _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ServiceReference> Ꮡin, ж<ServiceReference> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceReference> DeepCopy(this ж<ServiceReference> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServiceReference @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛTypeChecking {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TypeChecking m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TypeChecking> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TypeChecking> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TypeChecking m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TypeChecking> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TypeChecking> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TypeChecking m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TypeChecking _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<TypeChecking> Ꮡin, ж<TypeChecking> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypeChecking> DeepCopy(this ж<TypeChecking> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TypeChecking @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛValidatingAdmissionPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ValidatingAdmissionPolicy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicy> Ꮡin, ж<ValidatingAdmissionPolicy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicy> DeepCopy(this ж<ValidatingAdmissionPolicy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingAdmissionPolicy> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingAdmissionPolicy @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingAdmissionPolicy @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingAdmissionPolicy @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidatingAdmissionPolicyBinding {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicyBinding m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicyBinding> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicyBinding> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ValidatingAdmissionPolicyBinding> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicyBinding> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicyBinding> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicyBinding m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicyBinding _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicyBinding> Ꮡin, ж<ValidatingAdmissionPolicyBinding> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBinding> DeepCopy(this ж<ValidatingAdmissionPolicyBinding> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingAdmissionPolicyBinding> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicyBinding @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingAdmissionPolicyBinding @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidatingAdmissionPolicyBindingList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicyBindingList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicyBindingList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicyBindingList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingAdmissionPolicyBindingList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicyBindingList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicyBindingList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicyBindingList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicyBindingList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicyBindingList> Ꮡin, ж<ValidatingAdmissionPolicyBindingList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingList> DeepCopy(this ж<ValidatingAdmissionPolicyBindingList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingAdmissionPolicyBindingList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicyBindingList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingAdmissionPolicyBindingList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidatingAdmissionPolicyBindingSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicyBindingSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingAdmissionPolicyBindingSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicyBindingSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicyBindingSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡin, ж<ValidatingAdmissionPolicyBindingSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyBindingSpec> DeepCopy(this ж<ValidatingAdmissionPolicyBindingSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicyBindingSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛValidatingAdmissionPolicyList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicyList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicyList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicyList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingAdmissionPolicyList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicyList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicyList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicyList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicyList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicyList> Ꮡin, ж<ValidatingAdmissionPolicyList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyList> DeepCopy(this ж<ValidatingAdmissionPolicyList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingAdmissionPolicyList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicyList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingAdmissionPolicyList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidatingAdmissionPolicySpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicySpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicySpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicySpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingAdmissionPolicySpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicySpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicySpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicySpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicySpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicySpec> Ꮡin, ж<ValidatingAdmissionPolicySpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicySpec> DeepCopy(this ж<ValidatingAdmissionPolicySpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicySpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛValidatingAdmissionPolicyStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingAdmissionPolicyStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingAdmissionPolicyStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingAdmissionPolicyStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingAdmissionPolicyStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingAdmissionPolicyStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingAdmissionPolicyStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingAdmissionPolicyStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingAdmissionPolicyStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingAdmissionPolicyStatus> Ꮡin, ж<ValidatingAdmissionPolicyStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingAdmissionPolicyStatus> DeepCopy(this ж<ValidatingAdmissionPolicyStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingAdmissionPolicyStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛValidatingWebhook {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingWebhook m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingWebhook> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingWebhook> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingWebhook m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingWebhook> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingWebhook> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingWebhook m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingWebhook _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingWebhook> Ꮡin, ж<ValidatingWebhook> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhook> DeepCopy(this ж<ValidatingWebhook> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingWebhook @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛValidatingWebhookConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingWebhookConfiguration m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingWebhookConfiguration> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingWebhookConfiguration> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ValidatingWebhookConfiguration> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingWebhookConfiguration> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingWebhookConfiguration> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingWebhookConfiguration m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingWebhookConfiguration _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingWebhookConfiguration> Ꮡin, ж<ValidatingWebhookConfiguration> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfiguration> DeepCopy(this ж<ValidatingWebhookConfiguration> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingWebhookConfiguration> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingWebhookConfiguration @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingWebhookConfiguration @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingWebhookConfiguration @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref ValidatingWebhookConfiguration @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingWebhookConfiguration @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidatingWebhookConfigurationList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ValidatingWebhookConfigurationList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ValidatingWebhookConfigurationList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ValidatingWebhookConfigurationList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ValidatingWebhookConfigurationList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ValidatingWebhookConfigurationList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ValidatingWebhookConfigurationList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ValidatingWebhookConfigurationList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ValidatingWebhookConfigurationList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ValidatingWebhookConfigurationList> Ꮡin, ж<ValidatingWebhookConfigurationList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ValidatingWebhookConfigurationList> DeepCopy(this ж<ValidatingWebhookConfigurationList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ValidatingWebhookConfigurationList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ValidatingWebhookConfigurationList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ValidatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ValidatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref ValidatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ValidatingWebhookConfigurationList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛValidation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Validation m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Validation> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Validation> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Validation m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Validation> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Validation> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Validation m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Validation _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Validation> Ꮡin, ж<Validation> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Validation> DeepCopy(this ж<Validation> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Validation @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVariable {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Variable m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Variable> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Variable> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Variable m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Variable> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Variable> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Variable m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Variable _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Variable @in, ж<Variable> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Variable> DeepCopy(this ж<Variable> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Variable @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛWebhookClientConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WebhookClientConfig m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WebhookClientConfig> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WebhookClientConfig> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WebhookClientConfig m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WebhookClientConfig> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WebhookClientConfig> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WebhookClientConfig m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WebhookClientConfig _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WebhookClientConfig> Ꮡin, ж<WebhookClientConfig> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WebhookClientConfig> DeepCopy(this ж<WebhookClientConfig> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WebhookClientConfig @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
