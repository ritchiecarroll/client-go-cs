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
using admissionregistration = go.k8s.io.client_go.informers.admissionregistration_package;
using apiserverinternal = go.k8s.io.client_go.informers.apiserverinternal_package;
using apps = go.k8s.io.client_go.informers.apps_package;
using autoscaling = go.k8s.io.client_go.informers.autoscaling_package;
using batch = go.k8s.io.client_go.informers.batch_package;
using cache = go.k8s.io.client_go.tools.cache_package;
using certificates = go.k8s.io.client_go.informers.certificates_package;
using context = go.context_package;
using coordination = go.k8s.io.client_go.informers.coordination_package;
using core = go.k8s.io.client_go.informers.core_package;
using discovery = go.k8s.io.client_go.informers.discovery_package;
using events = go.k8s.io.client_go.informers.events_package;
using extensions = go.k8s.io.client_go.informers.extensions_package;
using flowcontrol = go.k8s.io.client_go.informers.flowcontrol_package;
using internalinterfaces = go.k8s.io.client_go.informers.internalinterfaces_package;
using lifecycle = go.k8s.io.client_go.informers.lifecycle_package;
using networking = go.k8s.io.client_go.informers.networking_package;
using node = go.k8s.io.client_go.informers.node_package;
using policy = go.k8s.io.client_go.informers.policy_package;
using rbac = go.k8s.io.client_go.informers.rbac_package;
using reflect = go.reflect_package;
using resource = go.k8s.io.client_go.informers.resource_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using scheduling = go.k8s.io.client_go.informers.scheduling_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using storage = go.k8s.io.client_go.informers.storage_package;
using storagemigration = go.k8s.io.client_go.informers.storagemigration_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers_package;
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
[assembly: GoImplement<genericInformer, GenericInformer>(Pointer = true)]
[assembly: GoImplement<sharedInformerFactory, SharedInformerFactory>(Pointer = true)]
[assembly: GoImplement<sharedInformerFactory, go.k8s.io.client_go.informers.internalinterfaces_package.SharedInformerFactory>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(sharedInformerFactory))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/factory.go", "factory.cs", "AEikAYKSgqS6goKCuoKCgrqCgoIAAxCigoK4gqiCAAIQgqiiAAgUgqamgqaigpSCpoKCkpSmlKKCgpaCpoKCpoKCgpSCgoKmqIKClJSmgoKCgpSUiKaqooKUgoKCpoKCpoKClJQAI9QBoqaipqKmoqaipqKmoqaipqKmoqaipqKmoqaipqKmoqaipqKmoqaipqI=", "83-88:1;93-96:1;101-104:1;109-112:1;120-123:1;177-179:1;201-212:1", "", "187=Invoke/1/1/11")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/generic.go", "generic.cs", "AIEBtgGCqIKqgpakpKSkpKikpKSopKSkpKSopKSkpKikpKikpKSkqKiopKiopKSoqKSkqKiopKikpKSkpKSkpKSkpKSkpKSoqKioqKSkpKSopKikqKSopKiopKikpKSkqKSkpKioqKioqKSkpKikpKSopKSkqKSkpKSopKikpKSopKSkpKiopKSopKSopKSkpKSopKSopKSkpKSoqKg=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.informers_package;
using admissionregistration = global::go.k8s.io.client_go.informers.admissionregistration_package;
using apiserverinternal = global::go.k8s.io.client_go.informers.apiserverinternal_package;
using apps = global::go.k8s.io.client_go.informers.apps_package;
using autoscaling = global::go.k8s.io.client_go.informers.autoscaling_package;
using batch = global::go.k8s.io.client_go.informers.batch_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using certificates = global::go.k8s.io.client_go.informers.certificates_package;
using context = global::go.context_package;
using coordination = global::go.k8s.io.client_go.informers.coordination_package;
using core = global::go.k8s.io.client_go.informers.core_package;
using discovery = global::go.k8s.io.client_go.informers.discovery_package;
using events = global::go.k8s.io.client_go.informers.events_package;
using extensions = global::go.k8s.io.client_go.informers.extensions_package;
using flowcontrol = global::go.k8s.io.client_go.informers.flowcontrol_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using lifecycle = global::go.k8s.io.client_go.informers.lifecycle_package;
using networking = global::go.k8s.io.client_go.informers.networking_package;
using node = global::go.k8s.io.client_go.informers.node_package;
using policy = global::go.k8s.io.client_go.informers.policy_package;
using rbac = global::go.k8s.io.client_go.informers.rbac_package;
using reflect = global::go.reflect_package;
using resource = global::go.k8s.io.client_go.informers.resource_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using scheduling = global::go.k8s.io.client_go.informers.scheduling_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using storage = global::go.k8s.io.client_go.informers.storage_package;
using storagemigration = global::go.k8s.io.client_go.informers.storagemigration_package;

[GoPackage("informers", ImportPath = "k8s.io/client-go/informers")]
public static partial class informers_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct genericInformer {}
    public partial interface GenericInformer {}
    public partial interface SharedInformerFactory {}
    [GoBoxViews] public partial struct sharedInformerFactory {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸadmissionregistrationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.admissionregistration.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.apiserverinternal.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸappsꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.apps.v1beta2_package));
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸadmissionregistration() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.admissionregistration_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸapiserverinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.apiserverinternal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸapps() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.apps_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸautoscaling() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.autoscaling_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸbatch() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.batch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcertificates() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.certificates_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcoordination() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.coordination_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸcore() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.core_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸevents() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.events_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸextensions() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.extensions_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸflowcontrol() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸlifecycle() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.lifecycle_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnetworking() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.networking_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸnode() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.node_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸpolicy() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.policy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸrbac() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.rbac_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸscheduling() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.scheduling_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstorage() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.storage_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸstoragemigration() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.storagemigration_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(informers_package.genericInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class informersᴛgenericInformer;
[GoMethodHost(typeof(informers_package.sharedInformerFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class informersᴛsharedInformerFactory;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class informersᴛgenericInformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static cache.SharedIndexInformer Informer(this ref genericInformer f) => informers_package.Informer⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.GenericLister Lister(this ref genericInformer f) => informers_package.Lister⁔(ref f);
}
partial class informersᴛsharedInformerFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<cache.InformerName> InformerName(this ref sharedInformerFactory f) => informers_package.InformerName⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Start(this ж<sharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) => informers_package.Start⁔(Ꮡf, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void StartWithContext(this ж<sharedInformerFactory> Ꮡf, context.Context ctx) => informers_package.StartWithContext⁔(Ꮡf, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Shutdown(this ж<sharedInformerFactory> Ꮡf) => informers_package.Shutdown⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<reflect.Type, bool> WaitForCacheSync(this ж<sharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) => informers_package.WaitForCacheSync⁔(Ꮡf, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static cache.SyncResult WaitForCacheSyncWithContext(this ж<sharedInformerFactory> Ꮡf, context.Context ctx) => informers_package.WaitForCacheSyncWithContext⁔(Ꮡf, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static cache.SharedIndexInformer InformerFor(this ж<sharedInformerFactory> Ꮡf, runtime.Object obj, internalinterfaces.NewInformerFunc newFunc) => informers_package.InformerFor⁔(Ꮡf, obj, newFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static admissionregistration.Interface Admissionregistration(this ж<sharedInformerFactory> Ꮡf) => informers_package.Admissionregistration⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static apiserverinternal.Interface Internal(this ж<sharedInformerFactory> Ꮡf) => informers_package.Internal⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static apps.Interface Apps(this ж<sharedInformerFactory> Ꮡf) => informers_package.Apps⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static autoscaling.Interface Autoscaling(this ж<sharedInformerFactory> Ꮡf) => informers_package.Autoscaling⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static batch.Interface Batch(this ж<sharedInformerFactory> Ꮡf) => informers_package.Batch⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static certificates.Interface Certificates(this ж<sharedInformerFactory> Ꮡf) => informers_package.Certificates⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static coordination.Interface Coordination(this ж<sharedInformerFactory> Ꮡf) => informers_package.Coordination⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static core.Interface Core(this ж<sharedInformerFactory> Ꮡf) => informers_package.Core⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.Interface Discovery(this ж<sharedInformerFactory> Ꮡf) => informers_package.Discovery⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static events.Interface Events(this ж<sharedInformerFactory> Ꮡf) => informers_package.Events⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static extensions.Interface Extensions(this ж<sharedInformerFactory> Ꮡf) => informers_package.Extensions⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrol.Interface Flowcontrol(this ж<sharedInformerFactory> Ꮡf) => informers_package.Flowcontrol⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static lifecycle.Interface Lifecycle(this ж<sharedInformerFactory> Ꮡf) => informers_package.Lifecycle⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static networking.Interface Networking(this ж<sharedInformerFactory> Ꮡf) => informers_package.Networking⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static node.Interface Node(this ж<sharedInformerFactory> Ꮡf) => informers_package.Node⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static policy.Interface Policy(this ж<sharedInformerFactory> Ꮡf) => informers_package.Policy⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rbac.Interface Rbac(this ж<sharedInformerFactory> Ꮡf) => informers_package.Rbac⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static resource.Interface Resource(this ж<sharedInformerFactory> Ꮡf) => informers_package.Resource⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static scheduling.Interface Scheduling(this ж<sharedInformerFactory> Ꮡf) => informers_package.Scheduling⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storage.Interface Storage(this ж<sharedInformerFactory> Ꮡf) => informers_package.Storage⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static storagemigration.Interface Storagemigration(this ж<sharedInformerFactory> Ꮡf) => informers_package.Storagemigration⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (GenericInformer, error) ForResource(this ж<sharedInformerFactory> Ꮡf, schema.GroupVersionResource resource) => informers_package.ForResource⁔(Ꮡf, resource);
}
// </MethodForwarders>
