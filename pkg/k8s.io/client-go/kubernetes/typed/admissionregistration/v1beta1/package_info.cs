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
using rest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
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
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingExpansion", "object")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyExpansion", "object")]
[assembly: GoTypeAlias("MutatingWebhookConfigurationExpansion", "object")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingExpansion", "object")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyExpansion", "object")]
[assembly: GoTypeAlias("ValidatingWebhookConfigurationExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<AdmissionregistrationV1beta1Client, AdmissionregistrationV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, MutatingAdmissionPoliciesGetter>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, MutatingAdmissionPolicyBindingsGetter>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, MutatingWebhookConfigurationsGetter>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, ValidatingAdmissionPoliciesGetter>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, ValidatingAdmissionPolicyBindingsGetter>(Pointer = true)]
[assembly: GoImplement<AdmissionregistrationV1beta1Client, ValidatingWebhookConfigurationsGetter>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicies, MutatingAdmissionPolicyInterface>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyBindings, MutatingAdmissionPolicyBindingInterface>(Pointer = true)]
[assembly: GoImplement<mutatingWebhookConfigurations, MutatingWebhookConfigurationInterface>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicies, ValidatingAdmissionPolicyInterface>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindings, ValidatingAdmissionPolicyBindingInterface>(Pointer = true)]
[assembly: GoImplement<validatingWebhookConfigurations, ValidatingWebhookConfigurationInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/admissionregistration_client.go", "admissionregistration_client.cs", "ACxYgqaCpoKmgqaCpoKsooKCgoKUqqKCgoKClKqCgoKUqIKmgoKCgpSCvKKClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/mutatingadmissionpolicy.go", "mutatingadmissionpolicy.cs", "ADR2gg==", "66-68:1;69-71:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/mutatingadmissionpolicybinding.go", "mutatingadmissionpolicybinding.cs", "ADR2gg==", "66-68:1;69-71:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/mutatingwebhookconfiguration.go", "mutatingwebhookconfiguration.cs", "ADR2gg==", "66-68:1;69-71:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/validatingadmissionpolicy.go", "validatingadmissionpolicy.cs", "ADZ+gg==", "70-72:1;73-75:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/validatingadmissionpolicybinding.go", "validatingadmissionpolicybinding.cs", "ADR2gg==", "66-68:1;69-71:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/admissionregistration/v1beta1/validatingwebhookconfiguration.go", "validatingwebhookconfiguration.cs", "ADR2gg==", "66-68:1;69-71:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.admissionregistration;

using static global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/kubernetes/typed/admissionregistration/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct mutatingAdmissionPolicies {}
    internal partial struct mutatingAdmissionPolicyBindings {}
    internal partial struct mutatingWebhookConfigurations {}
    internal partial struct validatingAdmissionPolicies {}
    internal partial struct validatingAdmissionPolicyBindings {}
    internal partial struct validatingWebhookConfigurations {}
    public partial interface AdmissionregistrationV1beta1Interface {}
    public partial interface MutatingAdmissionPoliciesGetter {}
    [GoLocalName("MutatingAdmissionPolicyBindingExpansion", Stored = typeof(object))] public partial interface MutatingAdmissionPolicyBindingExpansionᴅ {}
    public partial interface MutatingAdmissionPolicyBindingInterface {}
    public partial interface MutatingAdmissionPolicyBindingsGetter {}
    [GoLocalName("MutatingAdmissionPolicyExpansion", Stored = typeof(object))] public partial interface MutatingAdmissionPolicyExpansionᴅ {}
    public partial interface MutatingAdmissionPolicyInterface {}
    [GoLocalName("MutatingWebhookConfigurationExpansion", Stored = typeof(object))] public partial interface MutatingWebhookConfigurationExpansionᴅ {}
    public partial interface MutatingWebhookConfigurationInterface {}
    public partial interface MutatingWebhookConfigurationsGetter {}
    public partial interface ValidatingAdmissionPoliciesGetter {}
    [GoLocalName("ValidatingAdmissionPolicyBindingExpansion", Stored = typeof(object))] public partial interface ValidatingAdmissionPolicyBindingExpansionᴅ {}
    public partial interface ValidatingAdmissionPolicyBindingInterface {}
    public partial interface ValidatingAdmissionPolicyBindingsGetter {}
    [GoLocalName("ValidatingAdmissionPolicyExpansion", Stored = typeof(object))] public partial interface ValidatingAdmissionPolicyExpansionᴅ {}
    public partial interface ValidatingAdmissionPolicyInterface {}
    [GoLocalName("ValidatingWebhookConfigurationExpansion", Stored = typeof(object))] public partial interface ValidatingWebhookConfigurationExpansionᴅ {}
    public partial interface ValidatingWebhookConfigurationInterface {}
    public partial interface ValidatingWebhookConfigurationsGetter {}
    public partial struct AdmissionregistrationV1beta1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta1_package.AdmissionregistrationV1beta1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛAdmissionregistrationV1beta1Client;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛAdmissionregistrationV1beta1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MutatingAdmissionPolicyInterface MutatingAdmissionPolicies(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.MutatingAdmissionPolicies⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MutatingAdmissionPolicyBindingInterface MutatingAdmissionPolicyBindings(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.MutatingAdmissionPolicyBindings⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MutatingWebhookConfigurationInterface MutatingWebhookConfigurations(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.MutatingWebhookConfigurations⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidatingAdmissionPolicyInterface ValidatingAdmissionPolicies(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.ValidatingAdmissionPolicies⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidatingAdmissionPolicyBindingInterface ValidatingAdmissionPolicyBindings(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.ValidatingAdmissionPolicyBindings⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidatingWebhookConfigurationInterface ValidatingWebhookConfigurations(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.ValidatingWebhookConfigurations⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<AdmissionregistrationV1beta1Client> Ꮡc) => v1beta1_package.RESTClient⁔(Ꮡc);
}
// </MethodForwarders>
