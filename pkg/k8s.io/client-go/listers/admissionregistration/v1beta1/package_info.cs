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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.listers.admissionregistration.v1beta1_package;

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
[assembly: GoTypeAlias("MutatingAdmissionPolicyBindingListerExpansion", "object")]
[assembly: GoTypeAlias("MutatingAdmissionPolicyListerExpansion", "object")]
[assembly: GoTypeAlias("MutatingWebhookConfigurationListerExpansion", "object")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyBindingListerExpansion", "object")]
[assembly: GoTypeAlias("ValidatingAdmissionPolicyListerExpansion", "object")]
[assembly: GoTypeAlias("ValidatingWebhookConfigurationListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<mutatingAdmissionPolicyBindingLister, MutatingAdmissionPolicyBindingLister>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyBindingLister, MutatingAdmissionPolicyBindingLister>]
[assembly: GoImplement<mutatingAdmissionPolicyLister, MutatingAdmissionPolicyLister>(Pointer = true)]
[assembly: GoImplement<mutatingAdmissionPolicyLister, MutatingAdmissionPolicyLister>]
[assembly: GoImplement<mutatingWebhookConfigurationLister, MutatingWebhookConfigurationLister>(Pointer = true)]
[assembly: GoImplement<mutatingWebhookConfigurationLister, MutatingWebhookConfigurationLister>]
[assembly: GoImplement<validatingAdmissionPolicyBindingLister, ValidatingAdmissionPolicyBindingLister>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyBindingLister, ValidatingAdmissionPolicyBindingLister>]
[assembly: GoImplement<validatingAdmissionPolicyLister, ValidatingAdmissionPolicyLister>(Pointer = true)]
[assembly: GoImplement<validatingAdmissionPolicyLister, ValidatingAdmissionPolicyLister>]
[assembly: GoImplement<validatingWebhookConfigurationLister, ValidatingWebhookConfigurationLister>(Pointer = true)]
[assembly: GoImplement<validatingWebhookConfigurationLister, ValidatingWebhookConfigurationLister>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/mutatingadmissionpolicy.go", "mutatingadmissionpolicy.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/mutatingadmissionpolicybinding.go", "mutatingadmissionpolicybinding.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/mutatingwebhookconfiguration.go", "mutatingwebhookconfiguration.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/validatingadmissionpolicy.go", "validatingadmissionpolicy.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/validatingadmissionpolicybinding.go", "validatingadmissionpolicybinding.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/admissionregistration/v1beta1/validatingwebhookconfiguration.go", "validatingwebhookconfiguration.cs", "ACRcgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.admissionregistration;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/listers/admissionregistration/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct mutatingAdmissionPolicyBindingLister {}
    internal partial struct mutatingAdmissionPolicyLister {}
    internal partial struct mutatingWebhookConfigurationLister {}
    internal partial struct validatingAdmissionPolicyBindingLister {}
    internal partial struct validatingAdmissionPolicyLister {}
    internal partial struct validatingWebhookConfigurationLister {}
    public partial interface MutatingAdmissionPolicyBindingLister {}
    [GoLocalName("MutatingAdmissionPolicyBindingListerExpansion", Stored = typeof(object))] public partial interface MutatingAdmissionPolicyBindingListerExpansionᴅ {}
    public partial interface MutatingAdmissionPolicyLister {}
    [GoLocalName("MutatingAdmissionPolicyListerExpansion", Stored = typeof(object))] public partial interface MutatingAdmissionPolicyListerExpansionᴅ {}
    public partial interface MutatingWebhookConfigurationLister {}
    [GoLocalName("MutatingWebhookConfigurationListerExpansion", Stored = typeof(object))] public partial interface MutatingWebhookConfigurationListerExpansionᴅ {}
    public partial interface ValidatingAdmissionPolicyBindingLister {}
    [GoLocalName("ValidatingAdmissionPolicyBindingListerExpansion", Stored = typeof(object))] public partial interface ValidatingAdmissionPolicyBindingListerExpansionᴅ {}
    public partial interface ValidatingAdmissionPolicyLister {}
    [GoLocalName("ValidatingAdmissionPolicyListerExpansion", Stored = typeof(object))] public partial interface ValidatingAdmissionPolicyListerExpansionᴅ {}
    public partial interface ValidatingWebhookConfigurationLister {}
    [GoLocalName("ValidatingWebhookConfigurationListerExpansion", Stored = typeof(object))] public partial interface ValidatingWebhookConfigurationListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlisters() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    // </ImportInitializers>
}
