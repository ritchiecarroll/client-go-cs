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
using discovery = go.k8s.io.client_go.discovery_package;
using testing = go.k8s.io.client_go.testing_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.fake_package;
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
[assembly: GoImplement<Clientset, go.k8s.io.client_go.kubernetes_package.Interface>(Pointer = true)]
[assembly: GoImplement<Clientset, go.k8s.io.client_go.testing_package.FakeClient>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime_package.Scheme, go.k8s.io.client_go.testing_package.ObjectScheme>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.discovery.fake_package.FakeDiscovery, go.k8s.io.client_go.discovery_package.DiscoveryInterfaces>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1.fake_package.FakeAdmissionregistrationV1, go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package.AdmissionregistrationV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1.fake_package.FakeAdmissionregistrationV1alpha1, go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package.AdmissionregistrationV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1.fake_package.FakeAdmissionregistrationV1beta1, go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package.AdmissionregistrationV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1.fake_package.FakeInternalV1alpha1, go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package.InternalV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.apps.v1.fake_package.FakeAppsV1, go.k8s.io.client_go.kubernetes.typed.apps.v1_package.AppsV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.apps.v1beta1.fake_package.FakeAppsV1beta1, go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package.AppsV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.apps.v1beta2.fake_package.FakeAppsV1beta2, go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package.AppsV1beta2Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.authentication.v1.fake_package.FakeAuthenticationV1, go.k8s.io.client_go.kubernetes.typed.authentication.v1_package.AuthenticationV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1.fake_package.FakeAuthenticationV1alpha1, go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package.AuthenticationV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1.fake_package.FakeAuthenticationV1beta1, go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package.AuthenticationV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.authorization.v1.fake_package.FakeAuthorizationV1, go.k8s.io.client_go.kubernetes.typed.authorization.v1_package.AuthorizationV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1.fake_package.FakeAuthorizationV1beta1, go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package.AuthorizationV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.autoscaling.v1.fake_package.FakeAutoscalingV1, go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package.AutoscalingV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.autoscaling.v2.fake_package.FakeAutoscalingV2, go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package.AutoscalingV2Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.batch.v1.fake_package.FakeBatchV1, go.k8s.io.client_go.kubernetes.typed.batch.v1_package.BatchV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.batch.v1beta1.fake_package.FakeBatchV1beta1, go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package.BatchV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.certificates.v1.fake_package.FakeCertificatesV1, go.k8s.io.client_go.kubernetes.typed.certificates.v1_package.CertificatesV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1.fake_package.FakeCertificatesV1alpha1, go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package.CertificatesV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1.fake_package.FakeCertificatesV1beta1, go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package.CertificatesV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.coordination.v1.fake_package.FakeCoordinationV1, go.k8s.io.client_go.kubernetes.typed.coordination.v1_package.CoordinationV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2.fake_package.FakeCoordinationV1alpha2, go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package.CoordinationV1alpha2Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1.fake_package.FakeCoordinationV1beta1, go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package.CoordinationV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.core.v1.fake_package.FakeCoreV1, go.k8s.io.client_go.kubernetes.typed.core.v1_package.CoreV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.discovery.v1.fake_package.FakeDiscoveryV1, go.k8s.io.client_go.kubernetes.typed.discovery.v1_package.DiscoveryV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1.fake_package.FakeDiscoveryV1beta1, go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package.DiscoveryV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.events.v1.fake_package.FakeEventsV1, go.k8s.io.client_go.kubernetes.typed.events.v1_package.EventsV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.events.v1beta1.fake_package.FakeEventsV1beta1, go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package.EventsV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package.FakeExtensionsV1beta1, go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.ExtensionsV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1.fake_package.FakeFlowcontrolV1, go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package.FlowcontrolV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1.fake_package.FakeFlowcontrolV1beta1, go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package.FlowcontrolV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2.fake_package.FakeFlowcontrolV1beta2, go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package.FlowcontrolV1beta2Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3.fake_package.FakeFlowcontrolV1beta3, go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package.FlowcontrolV1beta3Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1.fake_package.FakeLifecycleV1alpha1, go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package.LifecycleV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.networking.v1.fake_package.FakeNetworkingV1, go.k8s.io.client_go.kubernetes.typed.networking.v1_package.NetworkingV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.networking.v1beta1.fake_package.FakeNetworkingV1beta1, go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package.NetworkingV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.node.v1.fake_package.FakeNodeV1, go.k8s.io.client_go.kubernetes.typed.node.v1_package.NodeV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.node.v1alpha1.fake_package.FakeNodeV1alpha1, go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package.NodeV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.node.v1beta1.fake_package.FakeNodeV1beta1, go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package.NodeV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.policy.v1.fake_package.FakePolicyV1, go.k8s.io.client_go.kubernetes.typed.policy.v1_package.PolicyV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.policy.v1beta1.fake_package.FakePolicyV1beta1, go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package.PolicyV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.rbac.v1.fake_package.FakeRbacV1, go.k8s.io.client_go.kubernetes.typed.rbac.v1_package.RbacV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1.fake_package.FakeRbacV1alpha1, go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package.RbacV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1.fake_package.FakeRbacV1beta1, go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package.RbacV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.resource.v1.fake_package.FakeResourceV1, go.k8s.io.client_go.kubernetes.typed.resource.v1_package.ResourceV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3.fake_package.FakeResourceV1alpha3, go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package.ResourceV1alpha3Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.resource.v1beta1.fake_package.FakeResourceV1beta1, go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package.ResourceV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.resource.v1beta2.fake_package.FakeResourceV1beta2, go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package.ResourceV1beta2Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.scheduling.v1.fake_package.FakeSchedulingV1, go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package.SchedulingV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3.fake_package.FakeSchedulingV1alpha3, go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package.SchedulingV1alpha3Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1.fake_package.FakeSchedulingV1beta1, go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package.SchedulingV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.storage.v1.fake_package.FakeStorageV1, go.k8s.io.client_go.kubernetes.typed.storage.v1_package.StorageV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1.fake_package.FakeStorageV1alpha1, go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package.StorageV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.storage.v1beta1.fake_package.FakeStorageV1beta1, go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package.StorageV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.storagemigration.v1.fake_package.FakeStoragemigrationV1, go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package.StoragemigrationV1Interface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1.fake_package.FakeStoragemigrationV1beta1, go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package.StoragemigrationV1beta1Interface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Clientset))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/fake/clientset_generated.go", "clientset_generated.cs", "AJYBpAKikoKCuIKCgqKCgpSCgoKClKYACBiCpoIAAhSCAAIWotqCgriCgoKigoKUgoKCgpSmqIKYgqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==", "157-169:1;225-237:1", "", "205=UniversalDecoder/1/1/2,NewTypeConverter/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/fake/register.go", "register.cs", "AFKoAYKUADqQAaSCgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes;

using static global::go.k8s.io.client_go.kubernetes.fake_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using testing = global::go.k8s.io.client_go.testing_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/kubernetes/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct Clientset {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.authentication.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.authentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthorizationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.authorization.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthorizationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.authorization.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸdiscoveryꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(global::go.k8s.io.api.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnodeꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸrbacꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurations() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸadmissionregistrationꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸapiserverinternalꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1beta2ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸappsꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.apps.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthenticationꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authentication.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸauthorizationꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.authorization.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸautoscalingꓸv2ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸbatchꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.batch.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcertificatesꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.certificates.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1alpha2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1alpha2ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸdiscoveryꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.discovery.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸextensionsꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta2ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1beta3ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸflowcontrolꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸlifecycleꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnetworkingꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.networking.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸnodeꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.node.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸpolicyꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.policy.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸrbacꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.rbac.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1alpha3ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1beta2ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸresourceꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.resource.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1alpha3ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸschedulingꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstoragemigrationꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1alpha1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1beta1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸstorageꓸv1ꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.storage.v1.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fake_package.Clientset)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛClientset;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛClientset {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterfaces Discovery(this ref Clientset c) => fake_package.Discovery⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static testing.ObjectTracker Tracker(this ref Clientset c) => fake_package.Tracker⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsWatchListSemanticsUnSupported(this ref Clientset c) => fake_package.IsWatchListSemanticsUnSupported⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1_package.AdmissionregistrationV1Interface AdmissionregistrationV1(this ж<Clientset> Ꮡc) => fake_package.AdmissionregistrationV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package.AdmissionregistrationV1alpha1Interface AdmissionregistrationV1alpha1(this ж<Clientset> Ꮡc) => fake_package.AdmissionregistrationV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package.AdmissionregistrationV1beta1Interface AdmissionregistrationV1beta1(this ж<Clientset> Ꮡc) => fake_package.AdmissionregistrationV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package.InternalV1alpha1Interface InternalV1alpha1(this ж<Clientset> Ꮡc) => fake_package.InternalV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1_package.AppsV1Interface AppsV1(this ж<Clientset> Ꮡc) => fake_package.AppsV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package.AppsV1beta1Interface AppsV1beta1(this ж<Clientset> Ꮡc) => fake_package.AppsV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package.AppsV1beta2Interface AppsV1beta2(this ж<Clientset> Ꮡc) => fake_package.AppsV1beta2⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.authentication.v1_package.AuthenticationV1Interface AuthenticationV1(this ж<Clientset> Ꮡc) => fake_package.AuthenticationV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package.AuthenticationV1alpha1Interface AuthenticationV1alpha1(this ж<Clientset> Ꮡc) => fake_package.AuthenticationV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.authentication.v1beta1_package.AuthenticationV1beta1Interface AuthenticationV1beta1(this ж<Clientset> Ꮡc) => fake_package.AuthenticationV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.authorization.v1_package.AuthorizationV1Interface AuthorizationV1(this ж<Clientset> Ꮡc) => fake_package.AuthorizationV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package.AuthorizationV1beta1Interface AuthorizationV1beta1(this ж<Clientset> Ꮡc) => fake_package.AuthorizationV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package.AutoscalingV1Interface AutoscalingV1(this ж<Clientset> Ꮡc) => fake_package.AutoscalingV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package.AutoscalingV2Interface AutoscalingV2(this ж<Clientset> Ꮡc) => fake_package.AutoscalingV2⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package.BatchV1Interface BatchV1(this ж<Clientset> Ꮡc) => fake_package.BatchV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package.BatchV1beta1Interface BatchV1beta1(this ж<Clientset> Ꮡc) => fake_package.BatchV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package.CertificatesV1Interface CertificatesV1(this ж<Clientset> Ꮡc) => fake_package.CertificatesV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package.CertificatesV1beta1Interface CertificatesV1beta1(this ж<Clientset> Ꮡc) => fake_package.CertificatesV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package.CertificatesV1alpha1Interface CertificatesV1alpha1(this ж<Clientset> Ꮡc) => fake_package.CertificatesV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package.CoordinationV1alpha2Interface CoordinationV1alpha2(this ж<Clientset> Ꮡc) => fake_package.CoordinationV1alpha2⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package.CoordinationV1beta1Interface CoordinationV1beta1(this ж<Clientset> Ꮡc) => fake_package.CoordinationV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package.CoordinationV1Interface CoordinationV1(this ж<Clientset> Ꮡc) => fake_package.CoordinationV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.CoreV1Interface CoreV1(this ж<Clientset> Ꮡc) => fake_package.CoreV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.discovery.v1_package.DiscoveryV1Interface DiscoveryV1(this ж<Clientset> Ꮡc) => fake_package.DiscoveryV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package.DiscoveryV1beta1Interface DiscoveryV1beta1(this ж<Clientset> Ꮡc) => fake_package.DiscoveryV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.events.v1_package.EventsV1Interface EventsV1(this ж<Clientset> Ꮡc) => fake_package.EventsV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package.EventsV1beta1Interface EventsV1beta1(this ж<Clientset> Ꮡc) => fake_package.EventsV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package.ExtensionsV1beta1Interface ExtensionsV1beta1(this ж<Clientset> Ꮡc) => fake_package.ExtensionsV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1_package.FlowcontrolV1Interface FlowcontrolV1(this ж<Clientset> Ꮡc) => fake_package.FlowcontrolV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta1_package.FlowcontrolV1beta1Interface FlowcontrolV1beta1(this ж<Clientset> Ꮡc) => fake_package.FlowcontrolV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package.FlowcontrolV1beta2Interface FlowcontrolV1beta2(this ж<Clientset> Ꮡc) => fake_package.FlowcontrolV1beta2⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package.FlowcontrolV1beta3Interface FlowcontrolV1beta3(this ж<Clientset> Ꮡc) => fake_package.FlowcontrolV1beta3⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package.LifecycleV1alpha1Interface LifecycleV1alpha1(this ж<Clientset> Ꮡc) => fake_package.LifecycleV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1_package.NetworkingV1Interface NetworkingV1(this ж<Clientset> Ꮡc) => fake_package.NetworkingV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package.NetworkingV1beta1Interface NetworkingV1beta1(this ж<Clientset> Ꮡc) => fake_package.NetworkingV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.node.v1_package.NodeV1Interface NodeV1(this ж<Clientset> Ꮡc) => fake_package.NodeV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package.NodeV1alpha1Interface NodeV1alpha1(this ж<Clientset> Ꮡc) => fake_package.NodeV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.node.v1beta1_package.NodeV1beta1Interface NodeV1beta1(this ж<Clientset> Ꮡc) => fake_package.NodeV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.policy.v1_package.PolicyV1Interface PolicyV1(this ж<Clientset> Ꮡc) => fake_package.PolicyV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package.PolicyV1beta1Interface PolicyV1beta1(this ж<Clientset> Ꮡc) => fake_package.PolicyV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.rbac.v1_package.RbacV1Interface RbacV1(this ж<Clientset> Ꮡc) => fake_package.RbacV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package.RbacV1beta1Interface RbacV1beta1(this ж<Clientset> Ꮡc) => fake_package.RbacV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package.RbacV1alpha1Interface RbacV1alpha1(this ж<Clientset> Ꮡc) => fake_package.RbacV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package.ResourceV1Interface ResourceV1(this ж<Clientset> Ꮡc) => fake_package.ResourceV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package.ResourceV1beta2Interface ResourceV1beta2(this ж<Clientset> Ꮡc) => fake_package.ResourceV1beta2⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package.ResourceV1beta1Interface ResourceV1beta1(this ж<Clientset> Ꮡc) => fake_package.ResourceV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package.ResourceV1alpha3Interface ResourceV1alpha3(this ж<Clientset> Ꮡc) => fake_package.ResourceV1alpha3⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package.SchedulingV1alpha3Interface SchedulingV1alpha3(this ж<Clientset> Ꮡc) => fake_package.SchedulingV1alpha3⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package.SchedulingV1beta1Interface SchedulingV1beta1(this ж<Clientset> Ꮡc) => fake_package.SchedulingV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1_package.SchedulingV1Interface SchedulingV1(this ж<Clientset> Ꮡc) => fake_package.SchedulingV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package.StorageV1beta1Interface StorageV1beta1(this ж<Clientset> Ꮡc) => fake_package.StorageV1beta1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.storage.v1_package.StorageV1Interface StorageV1(this ж<Clientset> Ꮡc) => fake_package.StorageV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package.StorageV1alpha1Interface StorageV1alpha1(this ж<Clientset> Ꮡc) => fake_package.StorageV1alpha1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1_package.StoragemigrationV1Interface StoragemigrationV1(this ж<Clientset> Ꮡc) => fake_package.StoragemigrationV1⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package.StoragemigrationV1beta1Interface StoragemigrationV1beta1(this ж<Clientset> Ꮡc) => fake_package.StoragemigrationV1beta1⁔(Ꮡc);
}
// </MethodForwarders>
