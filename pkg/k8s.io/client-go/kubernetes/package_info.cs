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
using admissionregistrationv1 = go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;
using admissionregistrationv1beta1 = go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using appsv1 = go.k8s.io.client_go.kubernetes.typed.apps.v1_package;
using appsv1beta1 = go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using appsv1beta2 = go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using authenticationv1 = go.k8s.io.client_go.kubernetes.typed.authentication.v1_package;
using authenticationv1alpha1 = go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package;
using authenticationv1beta1 = go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package;
using authorizationv1 = go.k8s.io.client_go.kubernetes.typed.authorization.v1_package;
using authorizationv1beta1 = go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package;
using autoscalingv1 = go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;
using autoscalingv2 = go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using batchv1 = go.k8s.io.client_go.kubernetes.typed.batch.v1_package;
using batchv1beta1 = go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package;
using certificatesv1 = go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using certificatesv1alpha1 = go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;
using certificatesv1beta1 = go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using coordinationv1 = go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using coordinationv1alpha2 = go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using coordinationv1beta1 = go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using corev1 = go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using discovery = go.k8s.io.client_go.discovery_package;
using discoveryv1 = go.k8s.io.client_go.kubernetes.typed.discovery.v1_package;
using discoveryv1beta1 = go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;
using eventsv1 = go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using eventsv1beta1 = go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
using extensionsv1beta1 = go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using flowcontrolv1 = go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package;
using flowcontrolv1beta1 = go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package;
using flowcontrolv1beta2 = go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;
using flowcontrolv1beta3 = go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using internalv1alpha1 = go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;
using lifecyclev1alpha1 = go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using networkingv1 = go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using networkingv1beta1 = go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;
using nodev1 = go.k8s.io.client_go.kubernetes.typed.node.v1_package;
using nodev1alpha1 = go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;
using nodev1beta1 = go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package;
using policyv1 = go.k8s.io.client_go.kubernetes.typed.policy.v1_package;
using policyv1beta1 = go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using rbacv1 = go.k8s.io.client_go.kubernetes.typed.rbac.v1_package;
using rbacv1alpha1 = go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using rbacv1beta1 = go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package;
using resourcev1 = go.k8s.io.client_go.kubernetes.typed.resource.v1_package;
using resourcev1alpha3 = go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;
using resourcev1beta1 = go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package;
using resourcev1beta2 = go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using schedulingv1 = go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package;
using schedulingv1alpha3 = go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;
using schedulingv1beta1 = go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using storagemigrationv1 = go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package;
using storagemigrationv1beta1 = go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;
using storagev1 = go.k8s.io.client_go.kubernetes.typed.storage.v1_package;
using storagev1alpha1 = go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using storagev1beta1 = go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes_package;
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
[assembly: GoImplement<Clientset, Interface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/clientset.go", "clientset.cs", "AMoBmgOCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqKKClAACEKKUgqiCgqauooKCgpSmgoKCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgpSCgqaCgpSqgoKClKiCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgpSC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.kubernetes_package;
using admissionregistrationv1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using appsv1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package;
using appsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using appsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using authenticationv1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package;
using authenticationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package;
using authenticationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package;
using authorizationv1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package;
using authorizationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package;
using autoscalingv1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;
using autoscalingv2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using batchv1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package;
using batchv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package;
using certificatesv1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using certificatesv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using coordinationv1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;
using coordinationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using corev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using discoveryv1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package;
using discoveryv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;
using eventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using eventsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using flowcontrolv1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package;
using flowcontrolv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package;
using flowcontrolv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using internalv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;
using networkingv1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package;
using networkingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;
using nodev1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1_package;
using nodev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;
using nodev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package;
using policyv1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using rbacv1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using rbacv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package;
using resourcev1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;
using resourcev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package;
using resourcev1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using schedulingv1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using storagemigrationv1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package;
using storagemigrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;
using storagev1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package;
using storagev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using storagev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;

[GoPackage("kubernetes", ImportPath = "k8s.io/client-go/kubernetes")]
public static partial class kubernetes_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Interface {}
    public partial struct Clientset {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸflowcontrol() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(kubernetes_package.Clientset)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class kubernetesᴛClientset;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class kubernetesᴛClientset {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static admissionregistrationv1.AdmissionregistrationV1Interface AdmissionregistrationV1(this ref Clientset c) => kubernetes_package.AdmissionregistrationV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static admissionregistrationv1alpha1.AdmissionregistrationV1alpha1Interface AdmissionregistrationV1alpha1(this ref Clientset c) => kubernetes_package.AdmissionregistrationV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static admissionregistrationv1beta1.AdmissionregistrationV1beta1Interface AdmissionregistrationV1beta1(this ref Clientset c) => kubernetes_package.AdmissionregistrationV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static internalv1alpha1.InternalV1alpha1Interface InternalV1alpha1(this ref Clientset c) => kubernetes_package.InternalV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static appsv1.AppsV1Interface AppsV1(this ref Clientset c) => kubernetes_package.AppsV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static appsv1beta1.AppsV1beta1Interface AppsV1beta1(this ref Clientset c) => kubernetes_package.AppsV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static appsv1beta2.AppsV1beta2Interface AppsV1beta2(this ref Clientset c) => kubernetes_package.AppsV1beta2⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static authenticationv1.AuthenticationV1Interface AuthenticationV1(this ref Clientset c) => kubernetes_package.AuthenticationV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static authenticationv1alpha1.AuthenticationV1alpha1Interface AuthenticationV1alpha1(this ref Clientset c) => kubernetes_package.AuthenticationV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static authenticationv1beta1.AuthenticationV1beta1Interface AuthenticationV1beta1(this ref Clientset c) => kubernetes_package.AuthenticationV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static authorizationv1.AuthorizationV1Interface AuthorizationV1(this ref Clientset c) => kubernetes_package.AuthorizationV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static authorizationv1beta1.AuthorizationV1beta1Interface AuthorizationV1beta1(this ref Clientset c) => kubernetes_package.AuthorizationV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static autoscalingv1.AutoscalingV1Interface AutoscalingV1(this ref Clientset c) => kubernetes_package.AutoscalingV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static autoscalingv2.AutoscalingV2Interface AutoscalingV2(this ref Clientset c) => kubernetes_package.AutoscalingV2⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static batchv1.BatchV1Interface BatchV1(this ref Clientset c) => kubernetes_package.BatchV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static batchv1beta1.BatchV1beta1Interface BatchV1beta1(this ref Clientset c) => kubernetes_package.BatchV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static certificatesv1.CertificatesV1Interface CertificatesV1(this ref Clientset c) => kubernetes_package.CertificatesV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static certificatesv1beta1.CertificatesV1beta1Interface CertificatesV1beta1(this ref Clientset c) => kubernetes_package.CertificatesV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static certificatesv1alpha1.CertificatesV1alpha1Interface CertificatesV1alpha1(this ref Clientset c) => kubernetes_package.CertificatesV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static coordinationv1alpha2.CoordinationV1alpha2Interface CoordinationV1alpha2(this ref Clientset c) => kubernetes_package.CoordinationV1alpha2⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static coordinationv1beta1.CoordinationV1beta1Interface CoordinationV1beta1(this ref Clientset c) => kubernetes_package.CoordinationV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static coordinationv1.CoordinationV1Interface CoordinationV1(this ref Clientset c) => kubernetes_package.CoordinationV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static corev1.CoreV1Interface CoreV1(this ref Clientset c) => kubernetes_package.CoreV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discoveryv1.DiscoveryV1Interface DiscoveryV1(this ref Clientset c) => kubernetes_package.DiscoveryV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discoveryv1beta1.DiscoveryV1beta1Interface DiscoveryV1beta1(this ref Clientset c) => kubernetes_package.DiscoveryV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static eventsv1.EventsV1Interface EventsV1(this ref Clientset c) => kubernetes_package.EventsV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static eventsv1beta1.EventsV1beta1Interface EventsV1beta1(this ref Clientset c) => kubernetes_package.EventsV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static extensionsv1beta1.ExtensionsV1beta1Interface ExtensionsV1beta1(this ref Clientset c) => kubernetes_package.ExtensionsV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrolv1.FlowcontrolV1Interface FlowcontrolV1(this ref Clientset c) => kubernetes_package.FlowcontrolV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrolv1beta1.FlowcontrolV1beta1Interface FlowcontrolV1beta1(this ref Clientset c) => kubernetes_package.FlowcontrolV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrolv1beta2.FlowcontrolV1beta2Interface FlowcontrolV1beta2(this ref Clientset c) => kubernetes_package.FlowcontrolV1beta2⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrolv1beta3.FlowcontrolV1beta3Interface FlowcontrolV1beta3(this ref Clientset c) => kubernetes_package.FlowcontrolV1beta3⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static lifecyclev1alpha1.LifecycleV1alpha1Interface LifecycleV1alpha1(this ref Clientset c) => kubernetes_package.LifecycleV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static networkingv1.NetworkingV1Interface NetworkingV1(this ref Clientset c) => kubernetes_package.NetworkingV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static networkingv1beta1.NetworkingV1beta1Interface NetworkingV1beta1(this ref Clientset c) => kubernetes_package.NetworkingV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nodev1.NodeV1Interface NodeV1(this ref Clientset c) => kubernetes_package.NodeV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nodev1alpha1.NodeV1alpha1Interface NodeV1alpha1(this ref Clientset c) => kubernetes_package.NodeV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nodev1beta1.NodeV1beta1Interface NodeV1beta1(this ref Clientset c) => kubernetes_package.NodeV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static policyv1.PolicyV1Interface PolicyV1(this ref Clientset c) => kubernetes_package.PolicyV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static policyv1beta1.PolicyV1beta1Interface PolicyV1beta1(this ref Clientset c) => kubernetes_package.PolicyV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rbacv1.RbacV1Interface RbacV1(this ref Clientset c) => kubernetes_package.RbacV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rbacv1beta1.RbacV1beta1Interface RbacV1beta1(this ref Clientset c) => kubernetes_package.RbacV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rbacv1alpha1.RbacV1alpha1Interface RbacV1alpha1(this ref Clientset c) => kubernetes_package.RbacV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static resourcev1.ResourceV1Interface ResourceV1(this ref Clientset c) => kubernetes_package.ResourceV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static resourcev1beta2.ResourceV1beta2Interface ResourceV1beta2(this ref Clientset c) => kubernetes_package.ResourceV1beta2⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static resourcev1beta1.ResourceV1beta1Interface ResourceV1beta1(this ref Clientset c) => kubernetes_package.ResourceV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static resourcev1alpha3.ResourceV1alpha3Interface ResourceV1alpha3(this ref Clientset c) => kubernetes_package.ResourceV1alpha3⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schedulingv1alpha3.SchedulingV1alpha3Interface SchedulingV1alpha3(this ref Clientset c) => kubernetes_package.SchedulingV1alpha3⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schedulingv1beta1.SchedulingV1beta1Interface SchedulingV1beta1(this ref Clientset c) => kubernetes_package.SchedulingV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schedulingv1.SchedulingV1Interface SchedulingV1(this ref Clientset c) => kubernetes_package.SchedulingV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagev1beta1.StorageV1beta1Interface StorageV1beta1(this ref Clientset c) => kubernetes_package.StorageV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagev1.StorageV1Interface StorageV1(this ref Clientset c) => kubernetes_package.StorageV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagev1alpha1.StorageV1alpha1Interface StorageV1alpha1(this ref Clientset c) => kubernetes_package.StorageV1alpha1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagemigrationv1.StoragemigrationV1Interface StoragemigrationV1(this ref Clientset c) => kubernetes_package.StoragemigrationV1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagemigrationv1beta1.StoragemigrationV1beta1Interface StoragemigrationV1beta1(this ref Clientset c) => kubernetes_package.StoragemigrationV1beta1⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterfaces Discovery(this ж<Clientset> Ꮡc) => kubernetes_package.Discovery⁔(Ꮡc);
}
// </MethodForwarders>
