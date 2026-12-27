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
using apismetav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using corev1 = go.k8s.io.api.core.v1_package;
using intstr = go.k8s.io.apimachinery.pkg.util.intstr_package;
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.core.v1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/affinity.go", "affinity.cs", "ABpIgqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/apparmorprofile.go", "apparmorprofile.cs", "ABxagqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/attachedvolume.go", "attachedvolume.cs", "ABxMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/awselasticblockstorevolumesource.go", "awselasticblockstorevolumesource.cs", "ABtogqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/azurediskvolumesource.go", "azurediskvolumesource.cs", "ACBigqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/azurefilepersistentvolumesource.go", "azurefilepersistentvolumesource.cs", "ABtQgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/azurefilevolumesource.go", "azurefilevolumesource.cs", "ABpKgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/capabilities.go", "capabilities.cs", "AB1MgqyygpSssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/cephfspersistentvolumesource.go", "cephfspersistentvolumesource.cs", "AB9igqyygpSssoKssoKssoKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/cephfsvolumesource.go", "cephfsvolumesource.cs", "AB9igqyygpSssoKssoKssoKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/cinderpersistentvolumesource.go", "cinderpersistentvolumesource.cs", "ABtggqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/cindervolumesource.go", "cindervolumesource.cs", "ABtggqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/clientipconfig.go", "clientipconfig.cs", "ABhEgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/clustertrustbundleprojection.go", "clustertrustbundleprojection.cs", "ACB4gqyygqyygqyigqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/componentcondition.go", "componentcondition.cs", "AB5cgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/componentstatus.go", "componentstatus.cs", "ACdcgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmap.go", "configmap.cs", "ACiAAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKuooKUgpSuooKUgpSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmapenvsource.go", "configmapenvsource.cs", "ABlOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmapkeyselector.go", "configmapkeyselector.cs", "ABpKgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmapnodeconfigsource.go", "configmapnodeconfigsource.cs", "AB5kgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmapprojection.go", "configmapprojection.cs", "ABxegqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/configmapvolumesource.go", "configmapvolumesource.cs", "AB50gqyygqyygoKUlKyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/container.go", "container.cs", "ADv0AoKssoKssoKssoKUrLKClKyygqyygoKUlKyygoKUlKyygoKUlKyigqyygoKUlKyygqyygoKUlKyygoKUlKyygoKUlKyigqyigqyigqyigqyygqyygqyygqyigqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerextendedresourcerequest.go", "containerextendedresourcerequest.cs", "ABpKgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerimage.go", "containerimage.cs", "ABtGgqyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerport.go", "containerport.cs", "AB9mgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerresizepolicy.go", "containerresizepolicy.cs", "ABxQgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerrestartrule.go", "containerrestartrule.cs", "ABxQgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerrestartruleonexitcodes.go", "containerrestartruleonexitcodes.cs", "AB1agqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerstate.go", "containerstate.cs", "ABpMgqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerstaterunning.go", "containerstaterunning.cs", "ABtIgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerstateterminated.go", "containerstateterminated.cs", "ACFggqyygqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerstatewaiting.go", "containerstatewaiting.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containerstatus.go", "containerstatus.cs", "ACu+AYKssoKsooKsooKssoKssoKssoKssoKssoKssoKssoKsooKssoKClJSsooKssoKClJSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/containeruser.go", "containeruser.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/csipersistentvolumesource.go", "csipersistentvolumesource.cs", "ACGWAYKssoKssoKssoKssoKuooKUgpSsooKsooKsooKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/csivolumesource.go", "csivolumesource.cs", "ABxigqyygqyygqyygq6igpSClKyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/daemonendpoint.go", "daemonendpoint.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/downwardapiprojection.go", "downwardapiprojection.cs", "ABpEgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/downwardapivolumefile.go", "downwardapivolumefile.cs", "ABxggqyygqyigqyigqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/downwardapivolumesource.go", "downwardapivolumesource.cs", "ABxcgqyygoKUlKyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/emptydirvolumesource.go", "emptydirvolumesource.cs", "AB5ygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/endpointaddress.go", "endpointaddress.cs", "ABtSgqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/endpointport.go", "endpointport.cs", "AB58gqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/endpoints.go", "endpoints.cs", "ACeIAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKClJSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/endpointsubset.go", "endpointsubset.cs", "AB1qgqyygoKUlKyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/envfromsource.go", "envfromsource.cs", "ABpKgqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/envvar.go", "envvar.cs", "ABpagqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/envvarsource.go", "envvarsource.cs", "ABxWgqyigqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/ephemeralcontainer.go", "ephemeralcontainer.cs", "ACRqgqyygqyygqyygpSssoKUrLKCrLKCgpSUrLKCgpSUrLKCgpSUrKKCrLKCgpSUrLKCrLKCgpSUrLKCgpSUrLKCgpSUrKKCrKKCrKKCrKKCrLKCrLKCrLKCrKKCrLKCrLKCrLKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/ephemeralcontainercommon.go", "ephemeralcontainercommon.cs", "ADugAoKssoKssoKssoKUrLKClKyygqyygoKUlKyygoKUlKyygoKUlKyigqyygoKUlKyygqyygoKUlKyygoKUlKyygoKUlKyigqyigqyigqyigqyygqyygqyygqyigqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/ephemeralvolumesource.go", "ephemeralvolumesource.cs", "ABhogqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/event.go", "event.cs", "ADOeAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKssoKssoKsooKssoKssoKssoKssoKssoKsooKssoKsooKssoKssoKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/eventseries.go", "eventseries.cs", "ABxOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/eventsource.go", "eventsource.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/evictionresponder.go", "evictionresponder.cs", "ABlogqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/execaction.go", "execaction.cs", "ABpIgqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/fcvolumesource.go", "fcvolumesource.cs", "AB5egqyygpSssoKssoKssoKssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/filekeyselector.go", "filekeyselector.cs", "ABtegqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/flexpersistentvolumesource.go", "flexpersistentvolumesource.cs", "ABxggqyygqyygqyigqyygq6igpSClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/flexvolumesource.go", "flexvolumesource.cs", "ABxggqyygqyygqyigqyygq6igpSClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/flockervolumesource.go", "flockervolumesource.cs", "ABlKgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/gcepersistentdiskvolumesource.go", "gcepersistentdiskvolumesource.cs", "ABtsgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/gitrepovolumesource.go", "gitrepovolumesource.cs", "ABpagqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/glusterfspersistentvolumesource.go", "glusterfspersistentvolumesource.cs", "ABtagqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/glusterfsvolumesource.go", "glusterfsvolumesource.cs", "ABpQgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/grpcaction.go", "grpcaction.cs", "AB1cgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/hostalias.go", "hostalias.cs", "ABtGgqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/hostip.go", "hostip.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/hostpathvolumesource.go", "hostpathvolumesource.cs", "ABxWgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/httpgetaction.go", "httpgetaction.cs", "ACJogqyygqyygqyygqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/httpheader.go", "httpheader.cs", "ABlGgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/imagevolumesource.go", "imagevolumesource.cs", "ABxegqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/imagevolumestatus.go", "imagevolumestatus.cs", "ABhEgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/iscsipersistentvolumesource.go", "iscsipersistentvolumesource.cs", "ACSAAYKssoKssoKssoKssoKssoKssoKssoKUrLKCrLKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/iscsivolumesource.go", "iscsivolumesource.cs", "ACSAAYKssoKssoKssoKssoKssoKssoKssoKUrLKCrLKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/keytopath.go", "keytopath.cs", "ABtggqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/lifecycle.go", "lifecycle.cs", "AB1ugqyigqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/lifecyclehandler.go", "lifecyclehandler.cs", "ABtSgqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/limitrange.go", "limitrange.cs", "ACZcgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/limitrangeitem.go", "limitrangeitem.cs", "ACBcgqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/limitrangespec.go", "limitrangespec.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/linuxcontaineruser.go", "linuxcontaineruser.cs", "ABxIgqyygqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/loadbalanceringress.go", "loadbalanceringress.cs", "AB9mgqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/loadbalancerstatus.go", "loadbalancerstatus.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/localobjectreference.go", "localobjectreference.cs", "ABhigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/localvolumesource.go", "localvolumesource.cs", "ABlMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/modifyvolumestatus.go", "modifyvolumestatus.cs", "ABxegqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/namespace.go", "namespace.cs", "ACdkgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/namespacecondition.go", "namespacecondition.cs", "AB9agqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/namespacespec.go", "namespacespec.cs", "ABxKgqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/namespacestatus.go", "namespacestatus.cs", "AB1OgqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nfsvolumesource.go", "nfsvolumesource.cs", "ABpSgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/node.go", "node.cs", "ACdogoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeaddress.go", "nodeaddress.cs", "ABxMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeaffinity.go", "nodeaffinity.cs", "ABtcgqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeallocatablemappedresources.go", "nodeallocatablemappedresources.cs", "AB1Sgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeallocatableoverheadresources.go", "nodeallocatableoverheadresources.cs", "AB5mgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeallocatableresourceclaimstatus.go", "nodeallocatableresourceclaimstatus.cs", "AB9QgqyygqyygpSssoKClJSssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodecondition.go", "nodecondition.cs", "ACBegqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeconfigsource.go", "nodeconfigsource.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeconfigstatus.go", "nodeconfigstatus.cs", "ABuKAYKsooKsooKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodedaemonendpoints.go", "nodedaemonendpoints.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodefeatures.go", "nodefeatures.cs", "ABhEgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodepodpreemptionpolicy.go", "nodepodpreemptionpolicy.cs", "ABpGgqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/noderuntimehandler.go", "noderuntimehandler.cs", "ABlGgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/noderuntimehandlerfeatures.go", "noderuntimehandlerfeatures.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeselector.go", "nodeselector.cs", "ABpEgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeselectorrequirement.go", "nodeselectorrequirement.cs", "AB5cgqyygqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeselectorterm.go", "nodeselectorterm.cs", "ABtIgqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodespec.go", "nodespec.cs", "ACJmgqyygqyygpSssoKssoKssoKClJSsooKssoKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodestatus.go", "nodestatus.cs", "AC+aAYKssoKssoKssoKssoKClJSssoKClJSsooKsooKssoKClJSssoKUrLKCgpSUrKKCrLKCgpSUrKKCrLKClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodeswapstatus.go", "nodeswapstatus.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/nodesysteminfo.go", "nodesysteminfo.cs", "ACN0gqyygqyygqyygqyygqyygqyygqyygqyygqyygqyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/objectfieldselector.go", "objectfieldselector.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/objectreference.go", "objectreference.cs", "ACCWAYKssoKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolume.go", "persistentvolume.cs", "ACdsgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaim.go", "persistentvolumeclaim.cs", "ACdkgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaimcondition.go", "persistentvolumeclaimcondition.cs", "ACBogqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaimspec.go", "persistentvolumeclaimspec.cs", "ACTEAYKssoKUrKKCrKKCrLKCrLKCrLKCrKKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaimstatus.go", "persistentvolumeclaimstatus.cs", "ACXYAYKssoKssoKUrLKCrLKCgpSUrLKCrqKClIKUrLKCrKKCrKKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaimtemplate.go", "persistentvolumeclaimtemplate.cs", "AB9cgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumeclaimvolumesource.go", "persistentvolumeclaimvolumesource.cs", "ABlOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumesource.go", "persistentvolumesource.cs", "AC3kAYKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumespec.go", "persistentvolumespec.cs", "ACaUAYKssoKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKssoKUrKKCrLKCrLKCrLKClKyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/persistentvolumestatus.go", "persistentvolumestatus.cs", "AB5cgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/photonpersistentdiskvolumesource.go", "photonpersistentdiskvolumesource.cs", "ABlIgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/pod.go", "pod.cs", "ACdqgoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podaffinity.go", "podaffinity.cs", "ABxggqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podaffinityterm.go", "podaffinityterm.cs", "ACGaAYKsooKssoKUrLKCrKKCrLKClKyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podantiaffinity.go", "podantiaffinity.cs", "ABxggqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podcertificateprojection.go", "podcertificateprojection.cs", "AB/IAYKssoKssoKssoKssoKssoKssoKuooKUgpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podcondition.go", "podcondition.cs", "ACFogqyygqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/poddnsconfig.go", "poddnsconfig.cs", "AB1YgqyygpSssoKUrLKCgpSU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/poddnsconfigoption.go", "poddnsconfigoption.cs", "ABlGgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podextendedresourceclaimstatus.go", "podextendedresourceclaimstatus.cs", "ABtMgqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podip.go", "podip.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podos.go", "podos.cs", "ABtOgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podreadinessgate.go", "podreadinessgate.cs", "ABtIgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podresourceclaim.go", "podresourceclaim.cs", "ABqcAYKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podresourceclaimstatus.go", "podresourceclaimstatus.cs", "ABlggqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podschedulinggate.go", "podschedulinggate.cs", "ABhCgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podschedulinggroup.go", "podschedulinggroup.cs", "ABhIgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podsecuritycontext.go", "podsecuritycontext.cs", "ACmQAoKsooKsooKssoKssoKssoKssoKUrLKCrLKCrLKCgpSUrLKCrKKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podspec.go", "podspec.cs", "AFDqBIKssoKClJSssoKClJSssoKClJSssoKClJSssoKssoKssoKssoKuooKUgpSssoKssoKssoKssoKssoKssoKssoKssoKsooKssoKClJSssoKssoKsooKssoKssoKClJSssoKClJSssoKssoKsooKssoKClJSssoKssoKssoKssoKssoKClJSssoKsooKssoKssoKClJSssoKClJSsooKssoKsooKssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podstatus.go", "podstatus.cs", "ADe2AoKssoKssoKssoKClJSssoKssoKssoKssoKssoKClJSssoKssoKClJSssoKssoKClJSssoKClJSssoKssoKClJSssoKssoKClJSsooKssoKsooKssoKClJSssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podtemplate.go", "podtemplate.cs", "ACZcgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podtemplatespec.go", "podtemplatespec.cs", "AB9UgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/podvolumehealth.go", "podvolumehealth.cs", "AB5WgqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/portstatus.go", "portstatus.cs", "AB1ggqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/portworxvolumesource.go", "portworxvolumesource.cs", "ABpOgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/preferredschedulingterm.go", "preferredschedulingterm.cs", "ABlGgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/probe.go", "probe.cs", "AB54gqyigqyigqyigqyigqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/probehandler.go", "probehandler.cs", "ABtOgqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/projectedvolumesource.go", "projectedvolumesource.cs", "ABxYgqyygoKUlKyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/quobytevolumesource.go", "quobytevolumesource.cs", "AB1igqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/rbdpersistentvolumesource.go", "rbdpersistentvolumesource.cs", "ACGAAYKssoKUrLKCrLKCrLKCrLKCrLKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/rbdvolumesource.go", "rbdvolumesource.cs", "ACGAAYKssoKUrLKCrLKCrLKCrLKCrLKCrKKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/replicationcontroller.go", "replicationcontroller.cs", "ACdqgoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/replicationcontrollercondition.go", "replicationcontrollercondition.cs", "AB9agqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/replicationcontrollerspec.go", "replicationcontrollerspec.cs", "ABtkgqyygqyygq6igpSClKyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/replicationcontrollerstatus.go", "replicationcontrollerstatus.cs", "AB9YgqyygqyygqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourceclaim.go", "resourceclaim.cs", "ABlMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcefieldselector.go", "resourcefieldselector.cs", "ABxQgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcehealth.go", "resourcehealth.cs", "AB1mgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcequota.go", "resourcequota.cs", "ACdigoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcequotaspec.go", "resourcequotaspec.cs", "AB5YgqyygqyygpSsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcequotastatus.go", "resourcequotastatus.cs", "ABxOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcerequirements.go", "resourcerequirements.cs", "AB5kgqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/resourcestatus.go", "resourcestatus.cs", "AB1ggqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/scaleiopersistentvolumesource.go", "scaleiopersistentvolumesource.cs", "ACFygqyygqyygqyigqyygqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/scaleiovolumesource.go", "scaleiovolumesource.cs", "ACFygqyygqyygqyigqyygqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/scopedresourceselectorrequirement.go", "scopedresourceselectorrequirement.cs", "AB5agqyygqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/scopeselector.go", "scopeselector.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/seccompprofile.go", "seccompprofile.cs", "ABxegqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secret.go", "secret.cs", "ACl8goKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygq6igpSClK6igpSClKyygqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secretenvsource.go", "secretenvsource.cs", "ABlMgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secretkeyselector.go", "secretkeyselector.cs", "ABpIgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secretprojection.go", "secretprojection.cs", "ABxcgqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secretreference.go", "secretreference.cs", "ABlGgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/secretvolumesource.go", "secretvolumesource.cs", "AB52gqyygqyygoKUlKyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/securitycontext.go", "securitycontext.cs", "ACbKAYKsooKssoKsooKsooKssoKssoKssoKssoKssoKssoKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/selinuxoptions.go", "selinuxoptions.cs", "ABtMgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/service.go", "service.cs", "ACdqgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/serviceaccount.go", "serviceaccount.cs", "ACp8goKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvrKCgpSUrLKCgpSUrLKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/serviceaccounttokenprojection.go", "serviceaccounttokenprojection.cs", "ABtogqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/serviceport.go", "serviceport.cs", "ACGiAYKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/servicespec.go", "servicespec.cs", "ADHEA4KssoKClJSuooKUgpSssoKssoKUrLKCrLKClKyygqyygqyygpSssoKssoKssoKssoKsooKssoKUrLKCrLKCrLKCrLKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/servicestatus.go", "servicestatus.cs", "AB1OgqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/sessionaffinityconfig.go", "sessionaffinityconfig.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/sleepaction.go", "sleepaction.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/storageospersistentvolumesource.go", "storageospersistentvolumesource.cs", "ABxkgqyygqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/storageosvolumesource.go", "storageosvolumesource.cs", "ABxkgqyygqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/sysctl.go", "sysctl.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/taint.go", "taint.cs", "AB5cgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/tcpsocketaction.go", "tcpsocketaction.cs", "ABtQgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/toleration.go", "toleration.cs", "AB9ugqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/topologyselectorlabelrequirement.go", "topologyselectorlabelrequirement.cs", "ABtIgqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/topologyselectorterm.go", "topologyselectorterm.cs", "ABpIgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/topologyspreadconstraint.go", "topologyspreadconstraint.cs", "ACOKAoKssoKssoKssoKsooKssoKssoKssoKssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/typedlocalobjectreference.go", "typedlocalobjectreference.cs", "ABpqgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/typedobjectreference.go", "typedobjectreference.cs", "ABtUgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volume.go", "volume.cs", "ABlMgqyygqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumedevice.go", "volumedevice.cs", "ABlEgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumehealthcondition.go", "volumehealthcondition.cs", "AB1egqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumehealthstatus.go", "volumehealthstatus.cs", "AB1SgqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumemount.go", "volumemount.cs", "ACOgAYKssoKssoKssoKssoKssoKssoKssoKssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumemountstatus.go", "volumemountstatus.cs", "AB9egqyygqyygqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumenodeaffinity.go", "volumenodeaffinity.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumeprojection.go", "volumeprojection.cs", "AB2wAYKsooKsooKsooKsooKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumeresourcerequirements.go", "volumeresourcerequirements.cs", "ABxUgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumesource.go", "volumesource.cs", "ADXaAoKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/volumestatus.go", "volumestatus.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/vspherevirtualdiskvolumesource.go", "vspherevirtualdiskvolumesource.cs", "ABtQgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/weightedpodaffinityterm.go", "weightedpodaffinityterm.cs", "ABlGgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/core/v1/windowssecuritycontextoptions.go", "windowssecuritycontextoptions.cs", "ABtcgqyygqyygqyygqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.core;

using static global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸint32 = variadic<int32>;
using ꓸꓸꓸint64 = variadic<int64>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸCapability = variadic<global::go.k8s.io.api.core.v1_package.Capability>;
using ꓸꓸꓸv1ꓸFinalizerName = variadic<global::go.k8s.io.api.core.v1_package.FinalizerName>;
using ꓸꓸꓸv1ꓸIPFamily = variadic<global::go.k8s.io.api.core.v1_package.IPFamily>;
using ꓸꓸꓸv1ꓸPersistentVolumeAccessMode = variadic<global::go.k8s.io.api.core.v1_package.PersistentVolumeAccessMode>;
using ꓸꓸꓸv1ꓸResourceQuotaScope = variadic<global::go.k8s.io.api.core.v1_package.ResourceQuotaScope>;
using ꓸꓸꓸv1ꓸUniqueVolumeName = variadic<global::go.k8s.io.api.core.v1_package.UniqueVolumeName>;
using ꓸꓸꓸжAttachedVolumeApplyConfiguration = variadic<ж<v1_package.AttachedVolumeApplyConfiguration>>;
using ꓸꓸꓸжComponentConditionApplyConfiguration = variadic<ж<v1_package.ComponentConditionApplyConfiguration>>;
using ꓸꓸꓸжContainerApplyConfiguration = variadic<ж<v1_package.ContainerApplyConfiguration>>;
using ꓸꓸꓸжContainerExtendedResourceRequestApplyConfiguration = variadic<ж<v1_package.ContainerExtendedResourceRequestApplyConfiguration>>;
using ꓸꓸꓸжContainerImageApplyConfiguration = variadic<ж<v1_package.ContainerImageApplyConfiguration>>;
using ꓸꓸꓸжContainerPortApplyConfiguration = variadic<ж<v1_package.ContainerPortApplyConfiguration>>;
using ꓸꓸꓸжContainerResizePolicyApplyConfiguration = variadic<ж<v1_package.ContainerResizePolicyApplyConfiguration>>;
using ꓸꓸꓸжContainerRestartRuleApplyConfiguration = variadic<ж<v1_package.ContainerRestartRuleApplyConfiguration>>;
using ꓸꓸꓸжContainerStatusApplyConfiguration = variadic<ж<v1_package.ContainerStatusApplyConfiguration>>;
using ꓸꓸꓸжDownwardAPIVolumeFileApplyConfiguration = variadic<ж<v1_package.DownwardAPIVolumeFileApplyConfiguration>>;
using ꓸꓸꓸжEndpointAddressApplyConfiguration = variadic<ж<v1_package.EndpointAddressApplyConfiguration>>;
using ꓸꓸꓸжEndpointPortApplyConfiguration = variadic<ж<v1_package.EndpointPortApplyConfiguration>>;
using ꓸꓸꓸжEndpointSubsetApplyConfiguration = variadic<ж<v1_package.EndpointSubsetApplyConfiguration>>;
using ꓸꓸꓸжEnvFromSourceApplyConfiguration = variadic<ж<v1_package.EnvFromSourceApplyConfiguration>>;
using ꓸꓸꓸжEnvVarApplyConfiguration = variadic<ж<v1_package.EnvVarApplyConfiguration>>;
using ꓸꓸꓸжEphemeralContainerApplyConfiguration = variadic<ж<v1_package.EphemeralContainerApplyConfiguration>>;
using ꓸꓸꓸжEvictionResponderApplyConfiguration = variadic<ж<v1_package.EvictionResponderApplyConfiguration>>;
using ꓸꓸꓸжHTTPHeaderApplyConfiguration = variadic<ж<v1_package.HTTPHeaderApplyConfiguration>>;
using ꓸꓸꓸжHostAliasApplyConfiguration = variadic<ж<v1_package.HostAliasApplyConfiguration>>;
using ꓸꓸꓸжHostIPApplyConfiguration = variadic<ж<v1_package.HostIPApplyConfiguration>>;
using ꓸꓸꓸжKeyToPathApplyConfiguration = variadic<ж<v1_package.KeyToPathApplyConfiguration>>;
using ꓸꓸꓸжLimitRangeItemApplyConfiguration = variadic<ж<v1_package.LimitRangeItemApplyConfiguration>>;
using ꓸꓸꓸжLoadBalancerIngressApplyConfiguration = variadic<ж<v1_package.LoadBalancerIngressApplyConfiguration>>;
using ꓸꓸꓸжLocalObjectReferenceApplyConfiguration = variadic<ж<v1_package.LocalObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжNamespaceConditionApplyConfiguration = variadic<ж<v1_package.NamespaceConditionApplyConfiguration>>;
using ꓸꓸꓸжNodeAddressApplyConfiguration = variadic<ж<v1_package.NodeAddressApplyConfiguration>>;
using ꓸꓸꓸжNodeAllocatableMappedResourcesApplyConfiguration = variadic<ж<v1_package.NodeAllocatableMappedResourcesApplyConfiguration>>;
using ꓸꓸꓸжNodeAllocatableOverheadResourcesApplyConfiguration = variadic<ж<v1_package.NodeAllocatableOverheadResourcesApplyConfiguration>>;
using ꓸꓸꓸжNodeAllocatableResourceClaimStatusApplyConfiguration = variadic<ж<v1_package.NodeAllocatableResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжNodeConditionApplyConfiguration = variadic<ж<v1_package.NodeConditionApplyConfiguration>>;
using ꓸꓸꓸжNodeRuntimeHandlerApplyConfiguration = variadic<ж<v1_package.NodeRuntimeHandlerApplyConfiguration>>;
using ꓸꓸꓸжNodeSelectorRequirementApplyConfiguration = variadic<ж<v1_package.NodeSelectorRequirementApplyConfiguration>>;
using ꓸꓸꓸжNodeSelectorTermApplyConfiguration = variadic<ж<v1_package.NodeSelectorTermApplyConfiguration>>;
using ꓸꓸꓸжObjectReferenceApplyConfiguration = variadic<ж<v1_package.ObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжPersistentVolumeClaimConditionApplyConfiguration = variadic<ж<v1_package.PersistentVolumeClaimConditionApplyConfiguration>>;
using ꓸꓸꓸжPodAffinityTermApplyConfiguration = variadic<ж<v1_package.PodAffinityTermApplyConfiguration>>;
using ꓸꓸꓸжPodConditionApplyConfiguration = variadic<ж<v1_package.PodConditionApplyConfiguration>>;
using ꓸꓸꓸжPodDNSConfigOptionApplyConfiguration = variadic<ж<v1_package.PodDNSConfigOptionApplyConfiguration>>;
using ꓸꓸꓸжPodIPApplyConfiguration = variadic<ж<v1_package.PodIPApplyConfiguration>>;
using ꓸꓸꓸжPodReadinessGateApplyConfiguration = variadic<ж<v1_package.PodReadinessGateApplyConfiguration>>;
using ꓸꓸꓸжPodResourceClaimApplyConfiguration = variadic<ж<v1_package.PodResourceClaimApplyConfiguration>>;
using ꓸꓸꓸжPodResourceClaimStatusApplyConfiguration = variadic<ж<v1_package.PodResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжPodSchedulingGateApplyConfiguration = variadic<ж<v1_package.PodSchedulingGateApplyConfiguration>>;
using ꓸꓸꓸжPodVolumeHealthApplyConfiguration = variadic<ж<v1_package.PodVolumeHealthApplyConfiguration>>;
using ꓸꓸꓸжPortStatusApplyConfiguration = variadic<ж<v1_package.PortStatusApplyConfiguration>>;
using ꓸꓸꓸжPreferredSchedulingTermApplyConfiguration = variadic<ж<v1_package.PreferredSchedulingTermApplyConfiguration>>;
using ꓸꓸꓸжReplicationControllerConditionApplyConfiguration = variadic<ж<v1_package.ReplicationControllerConditionApplyConfiguration>>;
using ꓸꓸꓸжResourceClaimApplyConfiguration = variadic<ж<v1_package.ResourceClaimApplyConfiguration>>;
using ꓸꓸꓸжResourceHealthApplyConfiguration = variadic<ж<v1_package.ResourceHealthApplyConfiguration>>;
using ꓸꓸꓸжResourceStatusApplyConfiguration = variadic<ж<v1_package.ResourceStatusApplyConfiguration>>;
using ꓸꓸꓸжScopedResourceSelectorRequirementApplyConfiguration = variadic<ж<v1_package.ScopedResourceSelectorRequirementApplyConfiguration>>;
using ꓸꓸꓸжServicePortApplyConfiguration = variadic<ж<v1_package.ServicePortApplyConfiguration>>;
using ꓸꓸꓸжSysctlApplyConfiguration = variadic<ж<v1_package.SysctlApplyConfiguration>>;
using ꓸꓸꓸжTaintApplyConfiguration = variadic<ж<v1_package.TaintApplyConfiguration>>;
using ꓸꓸꓸжTolerationApplyConfiguration = variadic<ж<v1_package.TolerationApplyConfiguration>>;
using ꓸꓸꓸжTopologySelectorLabelRequirementApplyConfiguration = variadic<ж<v1_package.TopologySelectorLabelRequirementApplyConfiguration>>;
using ꓸꓸꓸжTopologySpreadConstraintApplyConfiguration = variadic<ж<v1_package.TopologySpreadConstraintApplyConfiguration>>;
using ꓸꓸꓸжVolumeApplyConfiguration = variadic<ж<v1_package.VolumeApplyConfiguration>>;
using ꓸꓸꓸжVolumeDeviceApplyConfiguration = variadic<ж<v1_package.VolumeDeviceApplyConfiguration>>;
using ꓸꓸꓸжVolumeHealthConditionApplyConfiguration = variadic<ж<v1_package.VolumeHealthConditionApplyConfiguration>>;
using ꓸꓸꓸжVolumeMountApplyConfiguration = variadic<ж<v1_package.VolumeMountApplyConfiguration>>;
using ꓸꓸꓸжVolumeMountStatusApplyConfiguration = variadic<ж<v1_package.VolumeMountStatusApplyConfiguration>>;
using ꓸꓸꓸжVolumeProjectionApplyConfiguration = variadic<ж<v1_package.VolumeProjectionApplyConfiguration>>;
using ꓸꓸꓸжWeightedPodAffinityTermApplyConfiguration = variadic<ж<v1_package.WeightedPodAffinityTermApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/core/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct AWSElasticBlockStoreVolumeSourceApplyConfiguration {}
    public partial struct AffinityApplyConfiguration {}
    public partial struct AppArmorProfileApplyConfiguration {}
    public partial struct AttachedVolumeApplyConfiguration {}
    public partial struct AzureDiskVolumeSourceApplyConfiguration {}
    public partial struct AzureFilePersistentVolumeSourceApplyConfiguration {}
    public partial struct AzureFileVolumeSourceApplyConfiguration {}
    public partial struct CSIPersistentVolumeSourceApplyConfiguration {}
    public partial struct CSIVolumeSourceApplyConfiguration {}
    public partial struct CapabilitiesApplyConfiguration {}
    public partial struct CephFSPersistentVolumeSourceApplyConfiguration {}
    public partial struct CephFSVolumeSourceApplyConfiguration {}
    public partial struct CinderPersistentVolumeSourceApplyConfiguration {}
    public partial struct CinderVolumeSourceApplyConfiguration {}
    public partial struct ClientIPConfigApplyConfiguration {}
    public partial struct ClusterTrustBundleProjectionApplyConfiguration {}
    public partial struct ComponentConditionApplyConfiguration {}
    public partial struct ComponentStatusApplyConfiguration {}
    public partial struct ConfigMapApplyConfiguration {}
    public partial struct ConfigMapEnvSourceApplyConfiguration {}
    public partial struct ConfigMapKeySelectorApplyConfiguration {}
    public partial struct ConfigMapNodeConfigSourceApplyConfiguration {}
    public partial struct ConfigMapProjectionApplyConfiguration {}
    public partial struct ConfigMapVolumeSourceApplyConfiguration {}
    public partial struct ContainerApplyConfiguration {}
    public partial struct ContainerExtendedResourceRequestApplyConfiguration {}
    public partial struct ContainerImageApplyConfiguration {}
    public partial struct ContainerPortApplyConfiguration {}
    public partial struct ContainerResizePolicyApplyConfiguration {}
    public partial struct ContainerRestartRuleApplyConfiguration {}
    public partial struct ContainerRestartRuleOnExitCodesApplyConfiguration {}
    public partial struct ContainerStateApplyConfiguration {}
    public partial struct ContainerStateRunningApplyConfiguration {}
    public partial struct ContainerStateTerminatedApplyConfiguration {}
    public partial struct ContainerStateWaitingApplyConfiguration {}
    public partial struct ContainerStatusApplyConfiguration {}
    public partial struct ContainerUserApplyConfiguration {}
    public partial struct DaemonEndpointApplyConfiguration {}
    public partial struct DownwardAPIProjectionApplyConfiguration {}
    public partial struct DownwardAPIVolumeFileApplyConfiguration {}
    public partial struct DownwardAPIVolumeSourceApplyConfiguration {}
    public partial struct EmptyDirVolumeSourceApplyConfiguration {}
    public partial struct EndpointAddressApplyConfiguration {}
    public partial struct EndpointPortApplyConfiguration {}
    public partial struct EndpointSubsetApplyConfiguration {}
    public partial struct EndpointsApplyConfiguration {}
    public partial struct EnvFromSourceApplyConfiguration {}
    public partial struct EnvVarApplyConfiguration {}
    public partial struct EnvVarSourceApplyConfiguration {}
    public partial struct EphemeralContainerApplyConfiguration {}
    public partial struct EphemeralContainerCommonApplyConfiguration {}
    public partial struct EphemeralVolumeSourceApplyConfiguration {}
    public partial struct EventApplyConfiguration {}
    public partial struct EventSeriesApplyConfiguration {}
    public partial struct EventSourceApplyConfiguration {}
    public partial struct EvictionResponderApplyConfiguration {}
    public partial struct ExecActionApplyConfiguration {}
    public partial struct FCVolumeSourceApplyConfiguration {}
    public partial struct FileKeySelectorApplyConfiguration {}
    public partial struct FlexPersistentVolumeSourceApplyConfiguration {}
    public partial struct FlexVolumeSourceApplyConfiguration {}
    public partial struct FlockerVolumeSourceApplyConfiguration {}
    public partial struct GCEPersistentDiskVolumeSourceApplyConfiguration {}
    public partial struct GRPCActionApplyConfiguration {}
    public partial struct GitRepoVolumeSourceApplyConfiguration {}
    public partial struct GlusterfsPersistentVolumeSourceApplyConfiguration {}
    public partial struct GlusterfsVolumeSourceApplyConfiguration {}
    public partial struct HTTPGetActionApplyConfiguration {}
    public partial struct HTTPHeaderApplyConfiguration {}
    public partial struct HostAliasApplyConfiguration {}
    public partial struct HostIPApplyConfiguration {}
    public partial struct HostPathVolumeSourceApplyConfiguration {}
    public partial struct ISCSIPersistentVolumeSourceApplyConfiguration {}
    public partial struct ISCSIVolumeSourceApplyConfiguration {}
    public partial struct ImageVolumeSourceApplyConfiguration {}
    public partial struct ImageVolumeStatusApplyConfiguration {}
    public partial struct KeyToPathApplyConfiguration {}
    public partial struct LifecycleApplyConfiguration {}
    public partial struct LifecycleHandlerApplyConfiguration {}
    public partial struct LimitRangeApplyConfiguration {}
    public partial struct LimitRangeItemApplyConfiguration {}
    public partial struct LimitRangeSpecApplyConfiguration {}
    public partial struct LinuxContainerUserApplyConfiguration {}
    public partial struct LoadBalancerIngressApplyConfiguration {}
    public partial struct LoadBalancerStatusApplyConfiguration {}
    public partial struct LocalObjectReferenceApplyConfiguration {}
    public partial struct LocalVolumeSourceApplyConfiguration {}
    public partial struct ModifyVolumeStatusApplyConfiguration {}
    public partial struct NFSVolumeSourceApplyConfiguration {}
    public partial struct NamespaceApplyConfiguration {}
    public partial struct NamespaceConditionApplyConfiguration {}
    public partial struct NamespaceSpecApplyConfiguration {}
    public partial struct NamespaceStatusApplyConfiguration {}
    public partial struct NodeAddressApplyConfiguration {}
    public partial struct NodeAffinityApplyConfiguration {}
    public partial struct NodeAllocatableMappedResourcesApplyConfiguration {}
    public partial struct NodeAllocatableOverheadResourcesApplyConfiguration {}
    public partial struct NodeAllocatableResourceClaimStatusApplyConfiguration {}
    public partial struct NodeApplyConfiguration {}
    public partial struct NodeConditionApplyConfiguration {}
    public partial struct NodeConfigSourceApplyConfiguration {}
    public partial struct NodeConfigStatusApplyConfiguration {}
    public partial struct NodeDaemonEndpointsApplyConfiguration {}
    public partial struct NodeFeaturesApplyConfiguration {}
    public partial struct NodePodPreemptionPolicyApplyConfiguration {}
    public partial struct NodeRuntimeHandlerApplyConfiguration {}
    public partial struct NodeRuntimeHandlerFeaturesApplyConfiguration {}
    public partial struct NodeSelectorApplyConfiguration {}
    public partial struct NodeSelectorRequirementApplyConfiguration {}
    public partial struct NodeSelectorTermApplyConfiguration {}
    public partial struct NodeSpecApplyConfiguration {}
    public partial struct NodeStatusApplyConfiguration {}
    public partial struct NodeSwapStatusApplyConfiguration {}
    public partial struct NodeSystemInfoApplyConfiguration {}
    public partial struct ObjectFieldSelectorApplyConfiguration {}
    public partial struct ObjectReferenceApplyConfiguration {}
    public partial struct PersistentVolumeApplyConfiguration {}
    public partial struct PersistentVolumeClaimApplyConfiguration {}
    public partial struct PersistentVolumeClaimConditionApplyConfiguration {}
    public partial struct PersistentVolumeClaimSpecApplyConfiguration {}
    public partial struct PersistentVolumeClaimStatusApplyConfiguration {}
    public partial struct PersistentVolumeClaimTemplateApplyConfiguration {}
    public partial struct PersistentVolumeClaimVolumeSourceApplyConfiguration {}
    public partial struct PersistentVolumeSourceApplyConfiguration {}
    public partial struct PersistentVolumeSpecApplyConfiguration {}
    public partial struct PersistentVolumeStatusApplyConfiguration {}
    public partial struct PhotonPersistentDiskVolumeSourceApplyConfiguration {}
    public partial struct PodAffinityApplyConfiguration {}
    public partial struct PodAffinityTermApplyConfiguration {}
    public partial struct PodAntiAffinityApplyConfiguration {}
    public partial struct PodApplyConfiguration {}
    public partial struct PodCertificateProjectionApplyConfiguration {}
    public partial struct PodConditionApplyConfiguration {}
    public partial struct PodDNSConfigApplyConfiguration {}
    public partial struct PodDNSConfigOptionApplyConfiguration {}
    public partial struct PodExtendedResourceClaimStatusApplyConfiguration {}
    public partial struct PodIPApplyConfiguration {}
    public partial struct PodOSApplyConfiguration {}
    public partial struct PodReadinessGateApplyConfiguration {}
    public partial struct PodResourceClaimApplyConfiguration {}
    public partial struct PodResourceClaimStatusApplyConfiguration {}
    public partial struct PodSchedulingGateApplyConfiguration {}
    public partial struct PodSchedulingGroupApplyConfiguration {}
    public partial struct PodSecurityContextApplyConfiguration {}
    public partial struct PodSpecApplyConfiguration {}
    public partial struct PodStatusApplyConfiguration {}
    public partial struct PodTemplateApplyConfiguration {}
    public partial struct PodTemplateSpecApplyConfiguration {}
    public partial struct PodVolumeHealthApplyConfiguration {}
    public partial struct PortStatusApplyConfiguration {}
    public partial struct PortworxVolumeSourceApplyConfiguration {}
    public partial struct PreferredSchedulingTermApplyConfiguration {}
    public partial struct ProbeApplyConfiguration {}
    public partial struct ProbeHandlerApplyConfiguration {}
    public partial struct ProjectedVolumeSourceApplyConfiguration {}
    public partial struct QuobyteVolumeSourceApplyConfiguration {}
    public partial struct RBDPersistentVolumeSourceApplyConfiguration {}
    public partial struct RBDVolumeSourceApplyConfiguration {}
    public partial struct ReplicationControllerApplyConfiguration {}
    public partial struct ReplicationControllerConditionApplyConfiguration {}
    public partial struct ReplicationControllerSpecApplyConfiguration {}
    public partial struct ReplicationControllerStatusApplyConfiguration {}
    public partial struct ResourceClaimApplyConfiguration {}
    public partial struct ResourceFieldSelectorApplyConfiguration {}
    public partial struct ResourceHealthApplyConfiguration {}
    public partial struct ResourceQuotaApplyConfiguration {}
    public partial struct ResourceQuotaSpecApplyConfiguration {}
    public partial struct ResourceQuotaStatusApplyConfiguration {}
    public partial struct ResourceRequirementsApplyConfiguration {}
    public partial struct ResourceStatusApplyConfiguration {}
    public partial struct SELinuxOptionsApplyConfiguration {}
    public partial struct ScaleIOPersistentVolumeSourceApplyConfiguration {}
    public partial struct ScaleIOVolumeSourceApplyConfiguration {}
    public partial struct ScopeSelectorApplyConfiguration {}
    public partial struct ScopedResourceSelectorRequirementApplyConfiguration {}
    public partial struct SeccompProfileApplyConfiguration {}
    public partial struct SecretApplyConfiguration {}
    public partial struct SecretEnvSourceApplyConfiguration {}
    public partial struct SecretKeySelectorApplyConfiguration {}
    public partial struct SecretProjectionApplyConfiguration {}
    public partial struct SecretReferenceApplyConfiguration {}
    public partial struct SecretVolumeSourceApplyConfiguration {}
    public partial struct SecurityContextApplyConfiguration {}
    public partial struct ServiceAccountApplyConfiguration {}
    public partial struct ServiceAccountTokenProjectionApplyConfiguration {}
    public partial struct ServiceApplyConfiguration {}
    public partial struct ServicePortApplyConfiguration {}
    public partial struct ServiceSpecApplyConfiguration {}
    public partial struct ServiceStatusApplyConfiguration {}
    public partial struct SessionAffinityConfigApplyConfiguration {}
    public partial struct SleepActionApplyConfiguration {}
    public partial struct StorageOSPersistentVolumeSourceApplyConfiguration {}
    public partial struct StorageOSVolumeSourceApplyConfiguration {}
    public partial struct SysctlApplyConfiguration {}
    public partial struct TCPSocketActionApplyConfiguration {}
    public partial struct TaintApplyConfiguration {}
    public partial struct TolerationApplyConfiguration {}
    public partial struct TopologySelectorLabelRequirementApplyConfiguration {}
    public partial struct TopologySelectorTermApplyConfiguration {}
    public partial struct TopologySpreadConstraintApplyConfiguration {}
    public partial struct TypedLocalObjectReferenceApplyConfiguration {}
    public partial struct TypedObjectReferenceApplyConfiguration {}
    public partial struct VolumeApplyConfiguration {}
    public partial struct VolumeDeviceApplyConfiguration {}
    public partial struct VolumeHealthConditionApplyConfiguration {}
    public partial struct VolumeHealthStatusApplyConfiguration {}
    public partial struct VolumeMountApplyConfiguration {}
    public partial struct VolumeMountStatusApplyConfiguration {}
    public partial struct VolumeNodeAffinityApplyConfiguration {}
    public partial struct VolumeProjectionApplyConfiguration {}
    public partial struct VolumeResourceRequirementsApplyConfiguration {}
    public partial struct VolumeSourceApplyConfiguration {}
    public partial struct VolumeStatusApplyConfiguration {}
    public partial struct VsphereVirtualDiskVolumeSourceApplyConfiguration {}
    public partial struct WeightedPodAffinityTermApplyConfiguration {}
    public partial struct WindowsSecurityContextOptionsApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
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
[GoMethodHost(typeof(v1_package.AWSElasticBlockStoreVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAWSElasticBlockStoreVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.AffinityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAffinityApplyConfiguration;
[GoMethodHost(typeof(v1_package.AppArmorProfileApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAppArmorProfileApplyConfiguration;
[GoMethodHost(typeof(v1_package.AttachedVolumeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAttachedVolumeApplyConfiguration;
[GoMethodHost(typeof(v1_package.AzureDiskVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAzureDiskVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.AzureFilePersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAzureFilePersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.AzureFileVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAzureFileVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CSIPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCSIPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CSIVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCSIVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CapabilitiesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCapabilitiesApplyConfiguration;
[GoMethodHost(typeof(v1_package.CephFSPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCephFSPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CephFSVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCephFSVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CinderPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCinderPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.CinderVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCinderVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ClientIPConfigApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛClientIPConfigApplyConfiguration;
[GoMethodHost(typeof(v1_package.ClusterTrustBundleProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛClusterTrustBundleProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ComponentConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛComponentConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ComponentStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛComponentStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapEnvSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapEnvSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapKeySelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapKeySelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapNodeConfigSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapNodeConfigSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ConfigMapVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛConfigMapVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerExtendedResourceRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerExtendedResourceRequestApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerImageApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerImageApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerPortApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerPortApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerResizePolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerResizePolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerRestartRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerRestartRuleApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerRestartRuleOnExitCodesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerRestartRuleOnExitCodesApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerStateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerStateApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerStateRunningApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerStateRunningApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerStateTerminatedApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerStateTerminatedApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerStateWaitingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerStateWaitingApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ContainerUserApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛContainerUserApplyConfiguration;
[GoMethodHost(typeof(v1_package.DaemonEndpointApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDaemonEndpointApplyConfiguration;
[GoMethodHost(typeof(v1_package.DownwardAPIProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDownwardAPIProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.DownwardAPIVolumeFileApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDownwardAPIVolumeFileApplyConfiguration;
[GoMethodHost(typeof(v1_package.DownwardAPIVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDownwardAPIVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EmptyDirVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEmptyDirVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointAddressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointAddressApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointPortApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointPortApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointSubsetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointSubsetApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointsApplyConfiguration;
[GoMethodHost(typeof(v1_package.EnvFromSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEnvFromSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EnvVarApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEnvVarApplyConfiguration;
[GoMethodHost(typeof(v1_package.EnvVarSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEnvVarSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EphemeralContainerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEphemeralContainerApplyConfiguration;
[GoMethodHost(typeof(v1_package.EphemeralContainerCommonApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEphemeralContainerCommonApplyConfiguration;
[GoMethodHost(typeof(v1_package.EphemeralVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEphemeralVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EventApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEventApplyConfiguration;
[GoMethodHost(typeof(v1_package.EventSeriesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEventSeriesApplyConfiguration;
[GoMethodHost(typeof(v1_package.EventSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEventSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.EvictionResponderApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEvictionResponderApplyConfiguration;
[GoMethodHost(typeof(v1_package.ExecActionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExecActionApplyConfiguration;
[GoMethodHost(typeof(v1_package.FCVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFCVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.FileKeySelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFileKeySelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.FlexPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFlexPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.FlexVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFlexVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.FlockerVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFlockerVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.GCEPersistentDiskVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGCEPersistentDiskVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.GRPCActionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGRPCActionApplyConfiguration;
[GoMethodHost(typeof(v1_package.GitRepoVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGitRepoVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.GlusterfsPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGlusterfsPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.GlusterfsVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGlusterfsVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.HTTPGetActionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHTTPGetActionApplyConfiguration;
[GoMethodHost(typeof(v1_package.HTTPHeaderApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHTTPHeaderApplyConfiguration;
[GoMethodHost(typeof(v1_package.HostAliasApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHostAliasApplyConfiguration;
[GoMethodHost(typeof(v1_package.HostIPApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHostIPApplyConfiguration;
[GoMethodHost(typeof(v1_package.HostPathVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHostPathVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ISCSIPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛISCSIPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ISCSIVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛISCSIVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ImageVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛImageVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ImageVolumeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛImageVolumeStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.KeyToPathApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛKeyToPathApplyConfiguration;
[GoMethodHost(typeof(v1_package.LifecycleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLifecycleApplyConfiguration;
[GoMethodHost(typeof(v1_package.LifecycleHandlerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLifecycleHandlerApplyConfiguration;
[GoMethodHost(typeof(v1_package.LimitRangeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLimitRangeApplyConfiguration;
[GoMethodHost(typeof(v1_package.LimitRangeItemApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLimitRangeItemApplyConfiguration;
[GoMethodHost(typeof(v1_package.LimitRangeSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLimitRangeSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.LinuxContainerUserApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLinuxContainerUserApplyConfiguration;
[GoMethodHost(typeof(v1_package.LoadBalancerIngressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLoadBalancerIngressApplyConfiguration;
[GoMethodHost(typeof(v1_package.LoadBalancerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLoadBalancerStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.LocalObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLocalObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.LocalVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLocalVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ModifyVolumeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛModifyVolumeStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NFSVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNFSVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.NamespaceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamespaceApplyConfiguration;
[GoMethodHost(typeof(v1_package.NamespaceConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamespaceConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.NamespaceSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamespaceSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.NamespaceStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNamespaceStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeAddressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAddressApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeAffinityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAffinityApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeAllocatableMappedResourcesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableMappedResourcesApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeAllocatableOverheadResourcesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableOverheadResourcesApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeAllocatableResourceClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableResourceClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeConfigSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeConfigSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeConfigStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeConfigStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeDaemonEndpointsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeDaemonEndpointsApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeFeaturesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeFeaturesApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodePodPreemptionPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodePodPreemptionPolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeRuntimeHandlerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeRuntimeHandlerApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeRuntimeHandlerFeaturesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeRuntimeHandlerFeaturesApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSelectorRequirementApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSelectorRequirementApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSelectorTermApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSelectorTermApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSwapStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSwapStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.NodeSystemInfoApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeSystemInfoApplyConfiguration;
[GoMethodHost(typeof(v1_package.ObjectFieldSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛObjectFieldSelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.ObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimTemplateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimTemplateApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeClaimVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeClaimVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PersistentVolumeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPersistentVolumeStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PhotonPersistentDiskVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPhotonPersistentDiskVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodAffinityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodAffinityApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodAffinityTermApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodAffinityTermApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodAntiAffinityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodAntiAffinityApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodCertificateProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodCertificateProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodDNSConfigApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodDNSConfigApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodDNSConfigOptionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodDNSConfigOptionApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodExtendedResourceClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodExtendedResourceClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodIPApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodIPApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodOSApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodOSApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodReadinessGateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodReadinessGateApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodResourceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodResourceClaimApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodResourceClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodResourceClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodSchedulingGateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodSchedulingGateApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodSchedulingGroupApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodSchedulingGroupApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodSecurityContextApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodSecurityContextApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodTemplateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodTemplateApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodTemplateSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodTemplateSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodVolumeHealthApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodVolumeHealthApplyConfiguration;
[GoMethodHost(typeof(v1_package.PortStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPortStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.PortworxVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPortworxVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.PreferredSchedulingTermApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPreferredSchedulingTermApplyConfiguration;
[GoMethodHost(typeof(v1_package.ProbeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛProbeApplyConfiguration;
[GoMethodHost(typeof(v1_package.ProbeHandlerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛProbeHandlerApplyConfiguration;
[GoMethodHost(typeof(v1_package.ProjectedVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛProjectedVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.QuobyteVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛQuobyteVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.RBDPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRBDPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.RBDVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRBDVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicationControllerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicationControllerApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicationControllerConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicationControllerConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicationControllerSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicationControllerSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ReplicationControllerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛReplicationControllerStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceFieldSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceFieldSelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceHealthApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceHealthApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceQuotaApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceQuotaApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceQuotaSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceQuotaSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceQuotaStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceQuotaStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceRequirementsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceRequirementsApplyConfiguration;
[GoMethodHost(typeof(v1_package.ResourceStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.SELinuxOptionsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSELinuxOptionsApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScaleIOPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScaleIOPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScaleIOVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScaleIOVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScopeSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScopeSelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScopedResourceSelectorRequirementApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScopedResourceSelectorRequirementApplyConfiguration;
[GoMethodHost(typeof(v1_package.SeccompProfileApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSeccompProfileApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretEnvSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretEnvSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretKeySelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretKeySelectorApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecretVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecretVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.SecurityContextApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSecurityContextApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceAccountApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceAccountApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceAccountTokenProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceAccountTokenProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServicePortApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServicePortApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ServiceStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServiceStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.SessionAffinityConfigApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSessionAffinityConfigApplyConfiguration;
[GoMethodHost(typeof(v1_package.SleepActionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSleepActionApplyConfiguration;
[GoMethodHost(typeof(v1_package.StorageOSPersistentVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStorageOSPersistentVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.StorageOSVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStorageOSVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.SysctlApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSysctlApplyConfiguration;
[GoMethodHost(typeof(v1_package.TCPSocketActionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTCPSocketActionApplyConfiguration;
[GoMethodHost(typeof(v1_package.TaintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTaintApplyConfiguration;
[GoMethodHost(typeof(v1_package.TolerationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTolerationApplyConfiguration;
[GoMethodHost(typeof(v1_package.TopologySelectorLabelRequirementApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTopologySelectorLabelRequirementApplyConfiguration;
[GoMethodHost(typeof(v1_package.TopologySelectorTermApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTopologySelectorTermApplyConfiguration;
[GoMethodHost(typeof(v1_package.TopologySpreadConstraintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTopologySpreadConstraintApplyConfiguration;
[GoMethodHost(typeof(v1_package.TypedLocalObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTypedLocalObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.TypedObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTypedObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeDeviceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeDeviceApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeHealthConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeHealthConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeHealthStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeHealthStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeMountApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeMountApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeMountStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeMountStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeNodeAffinityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeNodeAffinityApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeProjectionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeProjectionApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeResourceRequirementsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeResourceRequirementsApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.VolumeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVolumeStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.VsphereVirtualDiskVolumeSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVsphereVirtualDiskVolumeSourceApplyConfiguration;
[GoMethodHost(typeof(v1_package.WeightedPodAffinityTermApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛWeightedPodAffinityTermApplyConfiguration;
[GoMethodHost(typeof(v1_package.WindowsSecurityContextOptionsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛWindowsSecurityContextOptionsApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛAWSElasticBlockStoreVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> WithVolumeID(this ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> WithFSType(this ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> WithPartition(this ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPartition⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> WithReadOnly(this ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAffinityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AffinityApplyConfiguration> WithNodeAffinity(this ж<AffinityApplyConfiguration> Ꮡb, ж<NodeAffinityApplyConfiguration> Ꮡvalue) => v1_package.WithNodeAffinity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AffinityApplyConfiguration> WithPodAffinity(this ж<AffinityApplyConfiguration> Ꮡb, ж<PodAffinityApplyConfiguration> Ꮡvalue) => v1_package.WithPodAffinity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AffinityApplyConfiguration> WithPodAntiAffinity(this ж<AffinityApplyConfiguration> Ꮡb, ж<PodAntiAffinityApplyConfiguration> Ꮡvalue) => v1_package.WithPodAntiAffinity⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛAppArmorProfileApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AppArmorProfileApplyConfiguration> WithType(this ж<AppArmorProfileApplyConfiguration> Ꮡb, corev1.AppArmorProfileType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AppArmorProfileApplyConfiguration> WithLocalhostProfile(this ж<AppArmorProfileApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithLocalhostProfile⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAttachedVolumeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AttachedVolumeApplyConfiguration> WithName(this ж<AttachedVolumeApplyConfiguration> Ꮡb, corev1.UniqueVolumeName valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AttachedVolumeApplyConfiguration> WithDevicePath(this ж<AttachedVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDevicePath⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAzureDiskVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithDiskName(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDiskName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithDataDiskURI(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDataDiskURI⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithCachingMode(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, corev1.AzureDataDiskCachingMode valueʗp) => v1_package.WithCachingMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithFSType(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithReadOnly(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureDiskVolumeSourceApplyConfiguration> WithKind(this ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, corev1.AzureDataDiskKind valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAzureFilePersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithSecretName(this ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithShareName(this ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithShareName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithSecretNamespace(this ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretNamespace⁔(Ꮡb, valueʗp);
}
partial class v1ᴛAzureFileVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFileVolumeSourceApplyConfiguration> WithSecretName(this ж<AzureFileVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFileVolumeSourceApplyConfiguration> WithShareName(this ж<AzureFileVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithShareName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AzureFileVolumeSourceApplyConfiguration> WithReadOnly(this ж<AzureFileVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛCSIPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithDriver(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithVolumeHandle(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeHandle⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithVolumeAttributes(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithVolumeAttributes⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithControllerPublishSecretRef(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithControllerPublishSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodeStageSecretRef(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithNodeStageSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodePublishSecretRef(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithNodePublishSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithControllerExpandSecretRef(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithControllerExpandSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodeExpandSecretRef(this ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithNodeExpandSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛCSIVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIVolumeSourceApplyConfiguration> WithDriver(this ж<CSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIVolumeSourceApplyConfiguration> WithReadOnly(this ж<CSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIVolumeSourceApplyConfiguration> WithFSType(this ж<CSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIVolumeSourceApplyConfiguration> WithVolumeAttributes(this ж<CSIVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithVolumeAttributes⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIVolumeSourceApplyConfiguration> WithNodePublishSecretRef(this ж<CSIVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithNodePublishSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛCapabilitiesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapabilitiesApplyConfiguration> WithAdd(this ж<CapabilitiesApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸCapability valuesʗp) => v1_package.WithAdd⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapabilitiesApplyConfiguration> WithDrop(this ж<CapabilitiesApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸCapability valuesʗp) => v1_package.WithDrop⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛCephFSPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithMonitors(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMonitors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithPath(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithUser(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithSecretFile(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretFile⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛCephFSVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithMonitors(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMonitors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithPath(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithUser(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithSecretFile(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretFile⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithSecretRef(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CephFSVolumeSourceApplyConfiguration> WithReadOnly(this ж<CephFSVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛCinderPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderPersistentVolumeSourceApplyConfiguration> WithVolumeID(this ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛCinderVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderVolumeSourceApplyConfiguration> WithVolumeID(this ж<CinderVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderVolumeSourceApplyConfiguration> WithFSType(this ж<CinderVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderVolumeSourceApplyConfiguration> WithReadOnly(this ж<CinderVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CinderVolumeSourceApplyConfiguration> WithSecretRef(this ж<CinderVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛClientIPConfigApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClientIPConfigApplyConfiguration> WithTimeoutSeconds(this ж<ClientIPConfigApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTimeoutSeconds⁔(Ꮡb, valueʗp);
}
partial class v1ᴛClusterTrustBundleProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithName(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithSignerName(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSignerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithLabelSelector(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithLabelSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithOptional(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithPath(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleProjectionApplyConfiguration> WithUser(this ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛComponentConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentConditionApplyConfiguration> WithType(this ж<ComponentConditionApplyConfiguration> Ꮡb, corev1.ComponentConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentConditionApplyConfiguration> WithStatus(this ж<ComponentConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentConditionApplyConfiguration> WithMessage(this ж<ComponentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentConditionApplyConfiguration> WithError(this ж<ComponentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithError⁔(Ꮡb, valueʗp);
}
partial class v1ᴛComponentStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ComponentStatusApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithKind(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithAPIVersion(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithName(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithGenerateName(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithNamespace(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithUID(this ж<ComponentStatusApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithResourceVersion(this ж<ComponentStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithGeneration(this ж<ComponentStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithCreationTimestamp(this ж<ComponentStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithDeletionTimestamp(this ж<ComponentStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ComponentStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithLabels(this ж<ComponentStatusApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithAnnotations(this ж<ComponentStatusApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithOwnerReferences(this ж<ComponentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithFinalizers(this ж<ComponentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ComponentStatusApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ComponentStatusApplyConfiguration> WithConditions(this ж<ComponentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжComponentConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ComponentStatusApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ComponentStatusApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ComponentStatusApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ComponentStatusApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛConfigMapApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ConfigMapApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithKind(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithAPIVersion(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithName(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithGenerateName(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithNamespace(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithUID(this ж<ConfigMapApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithResourceVersion(this ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithGeneration(this ж<ConfigMapApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithCreationTimestamp(this ж<ConfigMapApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithDeletionTimestamp(this ж<ConfigMapApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ConfigMapApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithLabels(this ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithAnnotations(this ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithOwnerReferences(this ж<ConfigMapApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithFinalizers(this ж<ConfigMapApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ConfigMapApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithImmutable(this ж<ConfigMapApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithImmutable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithData(this ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithData⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapApplyConfiguration> WithBinaryData(this ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, slice<byte>> entries) => v1_package.WithBinaryData⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ConfigMapApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ConfigMapApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ConfigMapApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ConfigMapApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛConfigMapEnvSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapEnvSourceApplyConfiguration> WithName(this ж<ConfigMapEnvSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapEnvSourceApplyConfiguration> WithOptional(this ж<ConfigMapEnvSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛConfigMapKeySelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapKeySelectorApplyConfiguration> WithName(this ж<ConfigMapKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapKeySelectorApplyConfiguration> WithKey(this ж<ConfigMapKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapKeySelectorApplyConfiguration> WithOptional(this ж<ConfigMapKeySelectorApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛConfigMapNodeConfigSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithNamespace(this ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithName(this ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithUID(this ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithResourceVersion(this ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithKubeletConfigKey(this ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKubeletConfigKey⁔(Ꮡb, valueʗp);
}
partial class v1ᴛConfigMapProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapProjectionApplyConfiguration> WithName(this ж<ConfigMapProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapProjectionApplyConfiguration> WithItems(this ж<ConfigMapProjectionApplyConfiguration> Ꮡb, params ꓸꓸꓸжKeyToPathApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapProjectionApplyConfiguration> WithOptional(this ж<ConfigMapProjectionApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛConfigMapVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapVolumeSourceApplyConfiguration> WithName(this ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapVolumeSourceApplyConfiguration> WithItems(this ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸжKeyToPathApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapVolumeSourceApplyConfiguration> WithDefaultMode(this ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDefaultMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapVolumeSourceApplyConfiguration> WithOptional(this ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ConfigMapVolumeSourceApplyConfiguration> WithDefaultUser(this ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDefaultUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithName(this ж<ContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithImage(this ж<ContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithCommand(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCommand⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithArgs(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithArgs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithWorkingDir(this ж<ContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithWorkingDir⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithPorts(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerPortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithEnvFrom(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvFromSourceApplyConfiguration valuesʗp) => v1_package.WithEnvFrom⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithEnv(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvVarApplyConfiguration valuesʗp) => v1_package.WithEnv⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithResources(this ж<ContainerApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithResizePolicy(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerResizePolicyApplyConfiguration valuesʗp) => v1_package.WithResizePolicy⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithRestartPolicy(this ж<ContainerApplyConfiguration> Ꮡb, corev1.ContainerRestartPolicy valueʗp) => v1_package.WithRestartPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithRestartPolicyRules(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerRestartRuleApplyConfiguration valuesʗp) => v1_package.WithRestartPolicyRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithVolumeMounts(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountApplyConfiguration valuesʗp) => v1_package.WithVolumeMounts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithVolumeDevices(this ж<ContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeDeviceApplyConfiguration valuesʗp) => v1_package.WithVolumeDevices⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithLivenessProbe(this ж<ContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithLivenessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithReadinessProbe(this ж<ContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithReadinessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithStartupProbe(this ж<ContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithStartupProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithLifecycle(this ж<ContainerApplyConfiguration> Ꮡb, ж<LifecycleApplyConfiguration> Ꮡvalue) => v1_package.WithLifecycle⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithTerminationMessagePath(this ж<ContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTerminationMessagePath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithTerminationMessagePolicy(this ж<ContainerApplyConfiguration> Ꮡb, corev1.TerminationMessagePolicy valueʗp) => v1_package.WithTerminationMessagePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithImagePullPolicy(this ж<ContainerApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) => v1_package.WithImagePullPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithSecurityContext(this ж<ContainerApplyConfiguration> Ꮡb, ж<SecurityContextApplyConfiguration> Ꮡvalue) => v1_package.WithSecurityContext⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithStdin(this ж<ContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdin⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithStdinOnce(this ж<ContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdinOnce⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerApplyConfiguration> WithTTY(this ж<ContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithTTY⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerExtendedResourceRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerExtendedResourceRequestApplyConfiguration> WithContainerName(this ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerExtendedResourceRequestApplyConfiguration> WithResourceName(this ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerExtendedResourceRequestApplyConfiguration> WithRequestName(this ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRequestName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerImageApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerImageApplyConfiguration> WithNames(this ж<ContainerImageApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithNames⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerImageApplyConfiguration> WithSizeBytes(this ж<ContainerImageApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithSizeBytes⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerPortApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerPortApplyConfiguration> WithName(this ж<ContainerPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerPortApplyConfiguration> WithHostPort(this ж<ContainerPortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithHostPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerPortApplyConfiguration> WithContainerPort(this ж<ContainerPortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithContainerPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerPortApplyConfiguration> WithProtocol(this ж<ContainerPortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerPortApplyConfiguration> WithHostIP(this ж<ContainerPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostIP⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerResizePolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResizePolicyApplyConfiguration> WithResourceName(this ж<ContainerResizePolicyApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) => v1_package.WithResourceName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResizePolicyApplyConfiguration> WithRestartPolicy(this ж<ContainerResizePolicyApplyConfiguration> Ꮡb, corev1.ResourceResizeRestartPolicy valueʗp) => v1_package.WithRestartPolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerRestartRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerRestartRuleApplyConfiguration> WithAction(this ж<ContainerRestartRuleApplyConfiguration> Ꮡb, corev1.ContainerRestartRuleAction valueʗp) => v1_package.WithAction⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerRestartRuleApplyConfiguration> WithExitCodes(this ж<ContainerRestartRuleApplyConfiguration> Ꮡb, ж<ContainerRestartRuleOnExitCodesApplyConfiguration> Ꮡvalue) => v1_package.WithExitCodes⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛContainerRestartRuleOnExitCodesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerRestartRuleOnExitCodesApplyConfiguration> WithOperator(this ж<ContainerRestartRuleOnExitCodesApplyConfiguration> Ꮡb, corev1.ContainerRestartRuleOnExitCodesOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerRestartRuleOnExitCodesApplyConfiguration> WithValues(this ж<ContainerRestartRuleOnExitCodesApplyConfiguration> Ꮡb, params ꓸꓸꓸint32 valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛContainerStateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateApplyConfiguration> WithWaiting(this ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateWaitingApplyConfiguration> Ꮡvalue) => v1_package.WithWaiting⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateApplyConfiguration> WithRunning(this ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateRunningApplyConfiguration> Ꮡvalue) => v1_package.WithRunning⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateApplyConfiguration> WithTerminated(this ж<ContainerStateApplyConfiguration> Ꮡb, ж<ContainerStateTerminatedApplyConfiguration> Ꮡvalue) => v1_package.WithTerminated⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛContainerStateRunningApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateRunningApplyConfiguration> WithStartedAt(this ж<ContainerStateRunningApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithStartedAt⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerStateTerminatedApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithExitCode(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithExitCode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithSignal(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithSignal⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithReason(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithMessage(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithStartedAt(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithStartedAt⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithFinishedAt(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithFinishedAt⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateTerminatedApplyConfiguration> WithContainerID(this ж<ContainerStateTerminatedApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerID⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerStateWaitingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateWaitingApplyConfiguration> WithReason(this ж<ContainerStateWaitingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStateWaitingApplyConfiguration> WithMessage(this ж<ContainerStateWaitingApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithName(this ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithState(this ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerStateApplyConfiguration> Ꮡvalue) => v1_package.WithState⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithLastTerminationState(this ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerStateApplyConfiguration> Ꮡvalue) => v1_package.WithLastTerminationState⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithReady(this ж<ContainerStatusApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReady⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithRestartCount(this ж<ContainerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithRestartCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithImage(this ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithImageID(this ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImageID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithContainerID(this ж<ContainerStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithStarted(this ж<ContainerStatusApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStarted⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithAllocatedResources(this ж<ContainerStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithAllocatedResources⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithResources(this ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithVolumeMounts(this ж<ContainerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountStatusApplyConfiguration valuesʗp) => v1_package.WithVolumeMounts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithUser(this ж<ContainerStatusApplyConfiguration> Ꮡb, ж<ContainerUserApplyConfiguration> Ꮡvalue) => v1_package.WithUser⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithAllocatedResourcesStatus(this ж<ContainerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceStatusApplyConfiguration valuesʗp) => v1_package.WithAllocatedResourcesStatus⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerStatusApplyConfiguration> WithStopSignal(this ж<ContainerStatusApplyConfiguration> Ꮡb, corev1.Signal valueʗp) => v1_package.WithStopSignal⁔(Ꮡb, valueʗp);
}
partial class v1ᴛContainerUserApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerUserApplyConfiguration> WithLinux(this ж<ContainerUserApplyConfiguration> Ꮡb, ж<LinuxContainerUserApplyConfiguration> Ꮡvalue) => v1_package.WithLinux⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛDaemonEndpointApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonEndpointApplyConfiguration> WithPort(this ж<DaemonEndpointApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDownwardAPIProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIProjectionApplyConfiguration> WithItems(this ж<DownwardAPIProjectionApplyConfiguration> Ꮡb, params ꓸꓸꓸжDownwardAPIVolumeFileApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛDownwardAPIVolumeFileApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeFileApplyConfiguration> WithPath(this ж<DownwardAPIVolumeFileApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeFileApplyConfiguration> WithFieldRef(this ж<DownwardAPIVolumeFileApplyConfiguration> Ꮡb, ж<ObjectFieldSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithFieldRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeFileApplyConfiguration> WithResourceFieldRef(this ж<DownwardAPIVolumeFileApplyConfiguration> Ꮡb, ж<ResourceFieldSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithResourceFieldRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeFileApplyConfiguration> WithMode(this ж<DownwardAPIVolumeFileApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeFileApplyConfiguration> WithUser(this ж<DownwardAPIVolumeFileApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛDownwardAPIVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeSourceApplyConfiguration> WithItems(this ж<DownwardAPIVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸжDownwardAPIVolumeFileApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeSourceApplyConfiguration> WithDefaultMode(this ж<DownwardAPIVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDefaultMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DownwardAPIVolumeSourceApplyConfiguration> WithDefaultUser(this ж<DownwardAPIVolumeSourceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDefaultUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEmptyDirVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmptyDirVolumeSourceApplyConfiguration> WithMedium(this ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, corev1.StorageMedium valueʗp) => v1_package.WithMedium⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmptyDirVolumeSourceApplyConfiguration> WithSizeLimit(this ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1_package.WithSizeLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmptyDirVolumeSourceApplyConfiguration> WithMode(this ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMode⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEndpointAddressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointAddressApplyConfiguration> WithIP(this ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointAddressApplyConfiguration> WithHostname(this ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostname⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointAddressApplyConfiguration> WithNodeName(this ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointAddressApplyConfiguration> WithTargetRef(this ж<EndpointAddressApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithTargetRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEndpointPortApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithName(this ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithPort(this ж<EndpointPortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithProtocol(this ж<EndpointPortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithAppProtocol(this ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAppProtocol⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEndpointSubsetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSubsetApplyConfiguration> WithAddresses(this ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointAddressApplyConfiguration valuesʗp) => v1_package.WithAddresses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSubsetApplyConfiguration> WithNotReadyAddresses(this ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointAddressApplyConfiguration valuesʗp) => v1_package.WithNotReadyAddresses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSubsetApplyConfiguration> WithPorts(this ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointPortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛEndpointsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this EndpointsApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithKind(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithAPIVersion(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithName(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithGenerateName(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithNamespace(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithUID(this ж<EndpointsApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithResourceVersion(this ж<EndpointsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithGeneration(this ж<EndpointsApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithCreationTimestamp(this ж<EndpointsApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithDeletionTimestamp(this ж<EndpointsApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<EndpointsApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithLabels(this ж<EndpointsApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithAnnotations(this ж<EndpointsApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithOwnerReferences(this ж<EndpointsApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithFinalizers(this ж<EndpointsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref EndpointsApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointsApplyConfiguration> WithSubsets(this ж<EndpointsApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointSubsetApplyConfiguration valuesʗp) => v1_package.WithSubsets⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref EndpointsApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref EndpointsApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref EndpointsApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref EndpointsApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛEnvFromSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvFromSourceApplyConfiguration> WithPrefix(this ж<EnvFromSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPrefix⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvFromSourceApplyConfiguration> WithConfigMapRef(this ж<EnvFromSourceApplyConfiguration> Ꮡb, ж<ConfigMapEnvSourceApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMapRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvFromSourceApplyConfiguration> WithSecretRef(this ж<EnvFromSourceApplyConfiguration> Ꮡb, ж<SecretEnvSourceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEnvVarApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarApplyConfiguration> WithName(this ж<EnvVarApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarApplyConfiguration> WithValue(this ж<EnvVarApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarApplyConfiguration> WithValueFrom(this ж<EnvVarApplyConfiguration> Ꮡb, ж<EnvVarSourceApplyConfiguration> Ꮡvalue) => v1_package.WithValueFrom⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEnvVarSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarSourceApplyConfiguration> WithFieldRef(this ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ObjectFieldSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithFieldRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarSourceApplyConfiguration> WithResourceFieldRef(this ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ResourceFieldSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithResourceFieldRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarSourceApplyConfiguration> WithConfigMapKeyRef(this ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ConfigMapKeySelectorApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMapKeyRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarSourceApplyConfiguration> WithSecretKeyRef(this ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<SecretKeySelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSecretKeyRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EnvVarSourceApplyConfiguration> WithFileKeyRef(this ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<FileKeySelectorApplyConfiguration> Ꮡvalue) => v1_package.WithFileKeyRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEphemeralContainerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithName(this ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithImage(this ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithCommand(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCommand⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithArgs(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithArgs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithWorkingDir(this ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithWorkingDir⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithPorts(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerPortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithEnvFrom(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvFromSourceApplyConfiguration valuesʗp) => v1_package.WithEnvFrom⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithEnv(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvVarApplyConfiguration valuesʗp) => v1_package.WithEnv⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithResources(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithResizePolicy(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerResizePolicyApplyConfiguration valuesʗp) => v1_package.WithResizePolicy⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithRestartPolicy(this ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.ContainerRestartPolicy valueʗp) => v1_package.WithRestartPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithRestartPolicyRules(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerRestartRuleApplyConfiguration valuesʗp) => v1_package.WithRestartPolicyRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithVolumeMounts(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountApplyConfiguration valuesʗp) => v1_package.WithVolumeMounts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithVolumeDevices(this ж<EphemeralContainerApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeDeviceApplyConfiguration valuesʗp) => v1_package.WithVolumeDevices⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithLivenessProbe(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithLivenessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithReadinessProbe(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithReadinessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithStartupProbe(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithStartupProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithLifecycle(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<LifecycleApplyConfiguration> Ꮡvalue) => v1_package.WithLifecycle⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithTerminationMessagePath(this ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTerminationMessagePath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithTerminationMessagePolicy(this ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.TerminationMessagePolicy valueʗp) => v1_package.WithTerminationMessagePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithImagePullPolicy(this ж<EphemeralContainerApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) => v1_package.WithImagePullPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithSecurityContext(this ж<EphemeralContainerApplyConfiguration> Ꮡb, ж<SecurityContextApplyConfiguration> Ꮡvalue) => v1_package.WithSecurityContext⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithStdin(this ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdin⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithStdinOnce(this ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdinOnce⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithTTY(this ж<EphemeralContainerApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithTTY⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerApplyConfiguration> WithTargetContainerName(this ж<EphemeralContainerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTargetContainerName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEphemeralContainerCommonApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithName(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithImage(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithCommand(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCommand⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithArgs(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithArgs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithWorkingDir(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithWorkingDir⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithPorts(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerPortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithEnvFrom(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvFromSourceApplyConfiguration valuesʗp) => v1_package.WithEnvFrom⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithEnv(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжEnvVarApplyConfiguration valuesʗp) => v1_package.WithEnv⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithResources(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithResizePolicy(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerResizePolicyApplyConfiguration valuesʗp) => v1_package.WithResizePolicy⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithRestartPolicy(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.ContainerRestartPolicy valueʗp) => v1_package.WithRestartPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithRestartPolicyRules(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerRestartRuleApplyConfiguration valuesʗp) => v1_package.WithRestartPolicyRules⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithVolumeMounts(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeMountApplyConfiguration valuesʗp) => v1_package.WithVolumeMounts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithVolumeDevices(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeDeviceApplyConfiguration valuesʗp) => v1_package.WithVolumeDevices⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithLivenessProbe(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithLivenessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithReadinessProbe(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithReadinessProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithStartupProbe(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<ProbeApplyConfiguration> Ꮡvalue) => v1_package.WithStartupProbe⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithLifecycle(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<LifecycleApplyConfiguration> Ꮡvalue) => v1_package.WithLifecycle⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithTerminationMessagePath(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTerminationMessagePath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithTerminationMessagePolicy(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.TerminationMessagePolicy valueʗp) => v1_package.WithTerminationMessagePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithImagePullPolicy(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) => v1_package.WithImagePullPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithSecurityContext(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, ж<SecurityContextApplyConfiguration> Ꮡvalue) => v1_package.WithSecurityContext⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithStdin(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdin⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithStdinOnce(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithStdinOnce⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralContainerCommonApplyConfiguration> WithTTY(this ж<EphemeralContainerCommonApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithTTY⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEphemeralVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EphemeralVolumeSourceApplyConfiguration> WithVolumeClaimTemplate(this ж<EphemeralVolumeSourceApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡvalue) => v1_package.WithVolumeClaimTemplate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEventApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this EventApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithKind(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithAPIVersion(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithName(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithGenerateName(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithNamespace(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithUID(this ж<EventApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithResourceVersion(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithGeneration(this ж<EventApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithCreationTimestamp(this ж<EventApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithDeletionTimestamp(this ж<EventApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<EventApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithLabels(this ж<EventApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithAnnotations(this ж<EventApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithOwnerReferences(this ж<EventApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithFinalizers(this ж<EventApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref EventApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithInvolvedObject(this ж<EventApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithInvolvedObject⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithReason(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithMessage(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithSource(this ж<EventApplyConfiguration> Ꮡb, ж<EventSourceApplyConfiguration> Ꮡvalue) => v1_package.WithSource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithFirstTimestamp(this ж<EventApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithFirstTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithLastTimestamp(this ж<EventApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithLastTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithCount(this ж<EventApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithType(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithEventTime(this ж<EventApplyConfiguration> Ꮡb, apismetav1.MicroTime valueʗp) => v1_package.WithEventTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithSeries(this ж<EventApplyConfiguration> Ꮡb, ж<EventSeriesApplyConfiguration> Ꮡvalue) => v1_package.WithSeries⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithAction(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAction⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithRelated(this ж<EventApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithRelated⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithReportingController(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReportingController⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventApplyConfiguration> WithReportingInstance(this ж<EventApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReportingInstance⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref EventApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref EventApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref EventApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref EventApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛEventSeriesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventSeriesApplyConfiguration> WithCount(this ж<EventSeriesApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventSeriesApplyConfiguration> WithLastObservedTime(this ж<EventSeriesApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.MicroTime valueʗp) => v1_package.WithLastObservedTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEventSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventSourceApplyConfiguration> WithComponent(this ж<EventSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithComponent⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EventSourceApplyConfiguration> WithHost(this ж<EventSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHost⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEvictionResponderApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionResponderApplyConfiguration> WithName(this ж<EvictionResponderApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionResponderApplyConfiguration> WithPriority(this ж<EvictionResponderApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPriority⁔(Ꮡb, valueʗp);
}
partial class v1ᴛExecActionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExecActionApplyConfiguration> WithCommand(this ж<ExecActionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCommand⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛFCVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FCVolumeSourceApplyConfiguration> WithTargetWWNs(this ж<FCVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithTargetWWNs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FCVolumeSourceApplyConfiguration> WithLun(this ж<FCVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithLun⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FCVolumeSourceApplyConfiguration> WithFSType(this ж<FCVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FCVolumeSourceApplyConfiguration> WithReadOnly(this ж<FCVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FCVolumeSourceApplyConfiguration> WithWWIDs(this ж<FCVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithWWIDs⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛFileKeySelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileKeySelectorApplyConfiguration> WithVolumeName(this ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileKeySelectorApplyConfiguration> WithPath(this ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileKeySelectorApplyConfiguration> WithKey(this ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FileKeySelectorApplyConfiguration> WithOptional(this ж<FileKeySelectorApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛFlexPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexPersistentVolumeSourceApplyConfiguration> WithDriver(this ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexPersistentVolumeSourceApplyConfiguration> WithOptions(this ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithOptions⁔(Ꮡb, entries);
}
partial class v1ᴛFlexVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexVolumeSourceApplyConfiguration> WithDriver(this ж<FlexVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexVolumeSourceApplyConfiguration> WithFSType(this ж<FlexVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexVolumeSourceApplyConfiguration> WithSecretRef(this ж<FlexVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexVolumeSourceApplyConfiguration> WithReadOnly(this ж<FlexVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlexVolumeSourceApplyConfiguration> WithOptions(this ж<FlexVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithOptions⁔(Ꮡb, entries);
}
partial class v1ᴛFlockerVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlockerVolumeSourceApplyConfiguration> WithDatasetName(this ж<FlockerVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDatasetName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FlockerVolumeSourceApplyConfiguration> WithDatasetUUID(this ж<FlockerVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDatasetUUID⁔(Ꮡb, valueʗp);
}
partial class v1ᴛGCEPersistentDiskVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GCEPersistentDiskVolumeSourceApplyConfiguration> WithPDName(this ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPDName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GCEPersistentDiskVolumeSourceApplyConfiguration> WithFSType(this ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GCEPersistentDiskVolumeSourceApplyConfiguration> WithPartition(this ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPartition⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GCEPersistentDiskVolumeSourceApplyConfiguration> WithReadOnly(this ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛGRPCActionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GRPCActionApplyConfiguration> WithPort(this ж<GRPCActionApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GRPCActionApplyConfiguration> WithService(this ж<GRPCActionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithService⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GRPCActionApplyConfiguration> WithMode(this ж<GRPCActionApplyConfiguration> Ꮡb, corev1.GRPCProbeMode valueʗp) => v1_package.WithMode⁔(Ꮡb, valueʗp);
}
partial class v1ᴛGitRepoVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GitRepoVolumeSourceApplyConfiguration> WithRepository(this ж<GitRepoVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRepository⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GitRepoVolumeSourceApplyConfiguration> WithRevision(this ж<GitRepoVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRevision⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GitRepoVolumeSourceApplyConfiguration> WithDirectory(this ж<GitRepoVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDirectory⁔(Ꮡb, valueʗp);
}
partial class v1ᴛGlusterfsPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsPersistentVolumeSourceApplyConfiguration> WithEndpointsName(this ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithEndpointsName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsPersistentVolumeSourceApplyConfiguration> WithPath(this ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsPersistentVolumeSourceApplyConfiguration> WithEndpointsNamespace(this ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithEndpointsNamespace⁔(Ꮡb, valueʗp);
}
partial class v1ᴛGlusterfsVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsVolumeSourceApplyConfiguration> WithEndpointsName(this ж<GlusterfsVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithEndpointsName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsVolumeSourceApplyConfiguration> WithPath(this ж<GlusterfsVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GlusterfsVolumeSourceApplyConfiguration> WithReadOnly(this ж<GlusterfsVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHTTPGetActionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithPath(this ж<HTTPGetActionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithPort(this ж<HTTPGetActionApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithHost(this ж<HTTPGetActionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHost⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithScheme(this ж<HTTPGetActionApplyConfiguration> Ꮡb, corev1.URIScheme valueʗp) => v1_package.WithScheme⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithHTTPHeaders(this ж<HTTPGetActionApplyConfiguration> Ꮡb, params ꓸꓸꓸжHTTPHeaderApplyConfiguration valuesʗp) => v1_package.WithHTTPHeaders⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPGetActionApplyConfiguration> WithProtocol(this ж<HTTPGetActionApplyConfiguration> Ꮡb, corev1.HTTPProtocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHTTPHeaderApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPHeaderApplyConfiguration> WithName(this ж<HTTPHeaderApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPHeaderApplyConfiguration> WithValue(this ж<HTTPHeaderApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHostAliasApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HostAliasApplyConfiguration> WithIP(this ж<HostAliasApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HostAliasApplyConfiguration> WithHostnames(this ж<HostAliasApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithHostnames⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛHostIPApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HostIPApplyConfiguration> WithIP(this ж<HostIPApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIP⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHostPathVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HostPathVolumeSourceApplyConfiguration> WithPath(this ж<HostPathVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HostPathVolumeSourceApplyConfiguration> WithType(this ж<HostPathVolumeSourceApplyConfiguration> Ꮡb, corev1.HostPathType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
}
partial class v1ᴛISCSIPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithTargetPortal(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTargetPortal⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithIQN(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIQN⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithLun(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithLun⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithISCSIInterface(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithISCSIInterface⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithPortals(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithPortals⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithDiscoveryCHAPAuth(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithDiscoveryCHAPAuth⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithSessionCHAPAuth(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSessionCHAPAuth⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithInitiatorName(this ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithInitiatorName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛISCSIVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithTargetPortal(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTargetPortal⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithIQN(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIQN⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithLun(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithLun⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithISCSIInterface(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithISCSIInterface⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithFSType(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithReadOnly(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithPortals(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithPortals⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithDiscoveryCHAPAuth(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithDiscoveryCHAPAuth⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithSessionCHAPAuth(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSessionCHAPAuth⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithSecretRef(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ISCSIVolumeSourceApplyConfiguration> WithInitiatorName(this ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithInitiatorName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛImageVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImageVolumeSourceApplyConfiguration> WithReference(this ж<ImageVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReference⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImageVolumeSourceApplyConfiguration> WithPullPolicy(this ж<ImageVolumeSourceApplyConfiguration> Ꮡb, corev1.PullPolicy valueʗp) => v1_package.WithPullPolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛImageVolumeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ImageVolumeStatusApplyConfiguration> WithImageRef(this ж<ImageVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithImageRef⁔(Ꮡb, valueʗp);
}
partial class v1ᴛKeyToPathApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeyToPathApplyConfiguration> WithKey(this ж<KeyToPathApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeyToPathApplyConfiguration> WithPath(this ж<KeyToPathApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeyToPathApplyConfiguration> WithMode(this ж<KeyToPathApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<KeyToPathApplyConfiguration> WithUser(this ж<KeyToPathApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛLifecycleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleApplyConfiguration> WithPostStart(this ж<LifecycleApplyConfiguration> Ꮡb, ж<LifecycleHandlerApplyConfiguration> Ꮡvalue) => v1_package.WithPostStart⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleApplyConfiguration> WithPreStop(this ж<LifecycleApplyConfiguration> Ꮡb, ж<LifecycleHandlerApplyConfiguration> Ꮡvalue) => v1_package.WithPreStop⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleApplyConfiguration> WithStopSignal(this ж<LifecycleApplyConfiguration> Ꮡb, corev1.Signal valueʗp) => v1_package.WithStopSignal⁔(Ꮡb, valueʗp);
}
partial class v1ᴛLifecycleHandlerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleHandlerApplyConfiguration> WithExec(this ж<LifecycleHandlerApplyConfiguration> Ꮡb, ж<ExecActionApplyConfiguration> Ꮡvalue) => v1_package.WithExec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleHandlerApplyConfiguration> WithHTTPGet(this ж<LifecycleHandlerApplyConfiguration> Ꮡb, ж<HTTPGetActionApplyConfiguration> Ꮡvalue) => v1_package.WithHTTPGet⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleHandlerApplyConfiguration> WithTCPSocket(this ж<LifecycleHandlerApplyConfiguration> Ꮡb, ж<TCPSocketActionApplyConfiguration> Ꮡvalue) => v1_package.WithTCPSocket⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LifecycleHandlerApplyConfiguration> WithSleep(this ж<LifecycleHandlerApplyConfiguration> Ꮡb, ж<SleepActionApplyConfiguration> Ꮡvalue) => v1_package.WithSleep⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛLimitRangeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this LimitRangeApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithKind(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithAPIVersion(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithName(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithGenerateName(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithNamespace(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithUID(this ж<LimitRangeApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithResourceVersion(this ж<LimitRangeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithGeneration(this ж<LimitRangeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithCreationTimestamp(this ж<LimitRangeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithDeletionTimestamp(this ж<LimitRangeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<LimitRangeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithLabels(this ж<LimitRangeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithAnnotations(this ж<LimitRangeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithOwnerReferences(this ж<LimitRangeApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithFinalizers(this ж<LimitRangeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref LimitRangeApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeApplyConfiguration> WithSpec(this ж<LimitRangeApplyConfiguration> Ꮡb, ж<LimitRangeSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref LimitRangeApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref LimitRangeApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref LimitRangeApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref LimitRangeApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛLimitRangeItemApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithType(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.LimitType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithMax(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithMax⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithMin(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithMin⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithDefault(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithDefault⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithDefaultRequest(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithDefaultRequest⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeItemApplyConfiguration> WithMaxLimitRequestRatio(this ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithMaxLimitRequestRatio⁔(Ꮡb, valueʗp);
}
partial class v1ᴛLimitRangeSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LimitRangeSpecApplyConfiguration> WithLimits(this ж<LimitRangeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжLimitRangeItemApplyConfiguration valuesʗp) => v1_package.WithLimits⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛLinuxContainerUserApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LinuxContainerUserApplyConfiguration> WithUID(this ж<LinuxContainerUserApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LinuxContainerUserApplyConfiguration> WithGID(this ж<LinuxContainerUserApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LinuxContainerUserApplyConfiguration> WithSupplementalGroups(this ж<LinuxContainerUserApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) => v1_package.WithSupplementalGroups⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛLoadBalancerIngressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LoadBalancerIngressApplyConfiguration> WithIP(this ж<LoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LoadBalancerIngressApplyConfiguration> WithHostname(this ж<LoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostname⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LoadBalancerIngressApplyConfiguration> WithIPMode(this ж<LoadBalancerIngressApplyConfiguration> Ꮡb, corev1.LoadBalancerIPMode valueʗp) => v1_package.WithIPMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LoadBalancerIngressApplyConfiguration> WithPorts(this ж<LoadBalancerIngressApplyConfiguration> Ꮡb, params ꓸꓸꓸжPortStatusApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛLoadBalancerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LoadBalancerStatusApplyConfiguration> WithIngress(this ж<LoadBalancerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжLoadBalancerIngressApplyConfiguration valuesʗp) => v1_package.WithIngress⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛLocalObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalObjectReferenceApplyConfiguration> WithName(this ж<LocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛLocalVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalVolumeSourceApplyConfiguration> WithPath(this ж<LocalVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LocalVolumeSourceApplyConfiguration> WithFSType(this ж<LocalVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
}
partial class v1ᴛModifyVolumeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifyVolumeStatusApplyConfiguration> WithTargetVolumeAttributesClassName(this ж<ModifyVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTargetVolumeAttributesClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ModifyVolumeStatusApplyConfiguration> WithStatus(this ж<ModifyVolumeStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumeClaimModifyVolumeStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNFSVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NFSVolumeSourceApplyConfiguration> WithServer(this ж<NFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithServer⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NFSVolumeSourceApplyConfiguration> WithPath(this ж<NFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NFSVolumeSourceApplyConfiguration> WithReadOnly(this ж<NFSVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNamespaceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this NamespaceApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithKind(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithAPIVersion(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithName(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithGenerateName(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithNamespace(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithUID(this ж<NamespaceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithResourceVersion(this ж<NamespaceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithGeneration(this ж<NamespaceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithCreationTimestamp(this ж<NamespaceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithDeletionTimestamp(this ж<NamespaceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<NamespaceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithLabels(this ж<NamespaceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithAnnotations(this ж<NamespaceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithOwnerReferences(this ж<NamespaceApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithFinalizers(this ж<NamespaceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref NamespaceApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithSpec(this ж<NamespaceApplyConfiguration> Ꮡb, ж<NamespaceSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceApplyConfiguration> WithStatus(this ж<NamespaceApplyConfiguration> Ꮡb, ж<NamespaceStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref NamespaceApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref NamespaceApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref NamespaceApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref NamespaceApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛNamespaceConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceConditionApplyConfiguration> WithType(this ж<NamespaceConditionApplyConfiguration> Ꮡb, corev1.NamespaceConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceConditionApplyConfiguration> WithStatus(this ж<NamespaceConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceConditionApplyConfiguration> WithLastTransitionTime(this ж<NamespaceConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceConditionApplyConfiguration> WithReason(this ж<NamespaceConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceConditionApplyConfiguration> WithMessage(this ж<NamespaceConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNamespaceSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceSpecApplyConfiguration> WithFinalizers(this ж<NamespaceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸFinalizerName valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNamespaceStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceStatusApplyConfiguration> WithPhase(this ж<NamespaceStatusApplyConfiguration> Ꮡb, corev1.NamespacePhase valueʗp) => v1_package.WithPhase⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NamespaceStatusApplyConfiguration> WithConditions(this ж<NamespaceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamespaceConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeAddressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAddressApplyConfiguration> WithType(this ж<NodeAddressApplyConfiguration> Ꮡb, corev1.NodeAddressType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAddressApplyConfiguration> WithAddress(this ж<NodeAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAddress⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeAffinityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAffinityApplyConfiguration> WithRequiredDuringSchedulingIgnoredDuringExecution(this ж<NodeAffinityApplyConfiguration> Ꮡb, ж<NodeSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithRequiredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAffinityApplyConfiguration> WithPreferredDuringSchedulingIgnoredDuringExecution(this ж<NodeAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжPreferredSchedulingTermApplyConfiguration valuesʗp) => v1_package.WithPreferredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeAllocatableMappedResourcesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMappedResourcesApplyConfiguration> WithName(this ж<NodeAllocatableMappedResourcesApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMappedResourcesApplyConfiguration> WithQuantity(this ж<NodeAllocatableMappedResourcesApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1_package.WithQuantity⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeAllocatableOverheadResourcesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverheadResourcesApplyConfiguration> WithName(this ж<NodeAllocatableOverheadResourcesApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverheadResourcesApplyConfiguration> WithPerPod(this ж<NodeAllocatableOverheadResourcesApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1_package.WithPerPod⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverheadResourcesApplyConfiguration> WithPerContainer(this ж<NodeAllocatableOverheadResourcesApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1_package.WithPerContainer⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeAllocatableResourceClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithResourceClaimName(this ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithContainers(this ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithContainers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithMapping(this ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableMappedResourcesApplyConfiguration valuesʗp) => v1_package.WithMapping⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithOverhead(this ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableOverheadResourcesApplyConfiguration valuesʗp) => v1_package.WithOverhead⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this NodeApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithKind(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithAPIVersion(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithName(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithGenerateName(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithNamespace(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithUID(this ж<NodeApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithResourceVersion(this ж<NodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithGeneration(this ж<NodeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithCreationTimestamp(this ж<NodeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithDeletionTimestamp(this ж<NodeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<NodeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithLabels(this ж<NodeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithAnnotations(this ж<NodeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithOwnerReferences(this ж<NodeApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithFinalizers(this ж<NodeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref NodeApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithSpec(this ж<NodeApplyConfiguration> Ꮡb, ж<NodeSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeApplyConfiguration> WithStatus(this ж<NodeApplyConfiguration> Ꮡb, ж<NodeStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref NodeApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref NodeApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref NodeApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref NodeApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛNodeConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithType(this ж<NodeConditionApplyConfiguration> Ꮡb, corev1.NodeConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithStatus(this ж<NodeConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithLastHeartbeatTime(this ж<NodeConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastHeartbeatTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithLastTransitionTime(this ж<NodeConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithReason(this ж<NodeConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConditionApplyConfiguration> WithMessage(this ж<NodeConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeConfigSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConfigSourceApplyConfiguration> WithConfigMap(this ж<NodeConfigSourceApplyConfiguration> Ꮡb, ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMap⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛNodeConfigStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConfigStatusApplyConfiguration> WithAssigned(this ж<NodeConfigStatusApplyConfiguration> Ꮡb, ж<NodeConfigSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAssigned⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConfigStatusApplyConfiguration> WithActive(this ж<NodeConfigStatusApplyConfiguration> Ꮡb, ж<NodeConfigSourceApplyConfiguration> Ꮡvalue) => v1_package.WithActive⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConfigStatusApplyConfiguration> WithLastKnownGood(this ж<NodeConfigStatusApplyConfiguration> Ꮡb, ж<NodeConfigSourceApplyConfiguration> Ꮡvalue) => v1_package.WithLastKnownGood⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeConfigStatusApplyConfiguration> WithError(this ж<NodeConfigStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithError⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeDaemonEndpointsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeDaemonEndpointsApplyConfiguration> WithKubeletEndpoint(this ж<NodeDaemonEndpointsApplyConfiguration> Ꮡb, ж<DaemonEndpointApplyConfiguration> Ꮡvalue) => v1_package.WithKubeletEndpoint⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛNodeFeaturesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeFeaturesApplyConfiguration> WithSupplementalGroupsPolicy(this ж<NodeFeaturesApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSupplementalGroupsPolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodePodPreemptionPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodePodPreemptionPolicyApplyConfiguration> WithDisableResizePreemption(this ж<NodePodPreemptionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithDisableResizePreemption⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeRuntimeHandlerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeRuntimeHandlerApplyConfiguration> WithName(this ж<NodeRuntimeHandlerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeRuntimeHandlerApplyConfiguration> WithFeatures(this ж<NodeRuntimeHandlerApplyConfiguration> Ꮡb, ж<NodeRuntimeHandlerFeaturesApplyConfiguration> Ꮡvalue) => v1_package.WithFeatures⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛNodeRuntimeHandlerFeaturesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeRuntimeHandlerFeaturesApplyConfiguration> WithRecursiveReadOnlyMounts(this ж<NodeRuntimeHandlerFeaturesApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithRecursiveReadOnlyMounts⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeRuntimeHandlerFeaturesApplyConfiguration> WithUserNamespaces(this ж<NodeRuntimeHandlerFeaturesApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithUserNamespaces⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorApplyConfiguration> WithNodeSelectorTerms(this ж<NodeSelectorApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeSelectorTermApplyConfiguration valuesʗp) => v1_package.WithNodeSelectorTerms⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeSelectorRequirementApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorRequirementApplyConfiguration> WithKey(this ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorRequirementApplyConfiguration> WithOperator(this ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, corev1.NodeSelectorOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorRequirementApplyConfiguration> WithValues(this ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeSelectorTermApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorTermApplyConfiguration> WithMatchExpressions(this ж<NodeSelectorTermApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeSelectorRequirementApplyConfiguration valuesʗp) => v1_package.WithMatchExpressions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSelectorTermApplyConfiguration> WithMatchFields(this ж<NodeSelectorTermApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeSelectorRequirementApplyConfiguration valuesʗp) => v1_package.WithMatchFields⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithPodCIDR(this ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPodCIDR⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithPodCIDRs(this ж<NodeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithPodCIDRs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithProviderID(this ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithProviderID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithUnschedulable(this ж<NodeSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithUnschedulable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithTaints(this ж<NodeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTaintApplyConfiguration valuesʗp) => v1_package.WithTaints⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithConfigSource(this ж<NodeSpecApplyConfiguration> Ꮡb, ж<NodeConfigSourceApplyConfiguration> Ꮡvalue) => v1_package.WithConfigSource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithDoNotUseExternalID(this ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDoNotUseExternalID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSpecApplyConfiguration> WithPodPreemptionPolicy(this ж<NodeSpecApplyConfiguration> Ꮡb, ж<NodePodPreemptionPolicyApplyConfiguration> Ꮡvalue) => v1_package.WithPodPreemptionPolicy⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛNodeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithCapacity(this ж<NodeStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithAllocatable(this ж<NodeStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithAllocatable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithPhase(this ж<NodeStatusApplyConfiguration> Ꮡb, corev1.NodePhase valueʗp) => v1_package.WithPhase⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithConditions(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithAddresses(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAddressApplyConfiguration valuesʗp) => v1_package.WithAddresses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithDaemonEndpoints(this ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeDaemonEndpointsApplyConfiguration> Ꮡvalue) => v1_package.WithDaemonEndpoints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithNodeInfo(this ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeSystemInfoApplyConfiguration> Ꮡvalue) => v1_package.WithNodeInfo⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithImages(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerImageApplyConfiguration valuesʗp) => v1_package.WithImages⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithVolumesInUse(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸUniqueVolumeName valuesʗp) => v1_package.WithVolumesInUse⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithVolumesAttached(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжAttachedVolumeApplyConfiguration valuesʗp) => v1_package.WithVolumesAttached⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithConfig(this ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeConfigStatusApplyConfiguration> Ꮡvalue) => v1_package.WithConfig⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithRuntimeHandlers(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeRuntimeHandlerApplyConfiguration valuesʗp) => v1_package.WithRuntimeHandlers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithFeatures(this ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeFeaturesApplyConfiguration> Ꮡvalue) => v1_package.WithFeatures⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeStatusApplyConfiguration> WithDeclaredFeatures(this ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithDeclaredFeatures⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛNodeSwapStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSwapStatusApplyConfiguration> WithCapacity(this ж<NodeSwapStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithCapacity⁔(Ꮡb, valueʗp);
}
partial class v1ᴛNodeSystemInfoApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithMachineID(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMachineID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithSystemUUID(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSystemUUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithBootID(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithBootID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithKernelVersion(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKernelVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithOSImage(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithOSImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithContainerRuntimeVersion(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerRuntimeVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithKubeletVersion(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKubeletVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithKubeProxyVersion(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKubeProxyVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithOperatingSystem(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithOperatingSystem⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithArchitecture(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithArchitecture⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithSwap(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, ж<NodeSwapStatusApplyConfiguration> Ꮡvalue) => v1_package.WithSwap⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeSystemInfoApplyConfiguration> WithRunningInUserNamespace(this ж<NodeSystemInfoApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithRunningInUserNamespace⁔(Ꮡb, valueʗp);
}
partial class v1ᴛObjectFieldSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectFieldSelectorApplyConfiguration> WithAPIVersion(this ж<ObjectFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectFieldSelectorApplyConfiguration> WithFieldPath(this ж<ObjectFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFieldPath⁔(Ꮡb, valueʗp);
}
partial class v1ᴛObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithKind(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithNamespace(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithName(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithUID(this ж<ObjectReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithAPIVersion(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithResourceVersion(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectReferenceApplyConfiguration> WithFieldPath(this ж<ObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFieldPath⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPersistentVolumeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PersistentVolumeApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithKind(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithAPIVersion(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithName(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithGenerateName(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithNamespace(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithUID(this ж<PersistentVolumeApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithResourceVersion(this ж<PersistentVolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithGeneration(this ж<PersistentVolumeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithCreationTimestamp(this ж<PersistentVolumeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithDeletionTimestamp(this ж<PersistentVolumeApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PersistentVolumeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithLabels(this ж<PersistentVolumeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithAnnotations(this ж<PersistentVolumeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithOwnerReferences(this ж<PersistentVolumeApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithFinalizers(this ж<PersistentVolumeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PersistentVolumeApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithSpec(this ж<PersistentVolumeApplyConfiguration> Ꮡb, ж<PersistentVolumeSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeApplyConfiguration> WithStatus(this ж<PersistentVolumeApplyConfiguration> Ꮡb, ж<PersistentVolumeStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PersistentVolumeApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PersistentVolumeApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PersistentVolumeApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PersistentVolumeApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPersistentVolumeClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PersistentVolumeClaimApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithKind(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithAPIVersion(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithName(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithGenerateName(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithNamespace(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithUID(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithResourceVersion(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithGeneration(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithCreationTimestamp(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithDeletionTimestamp(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithLabels(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithAnnotations(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithOwnerReferences(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithFinalizers(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PersistentVolumeClaimApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithSpec(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimApplyConfiguration> WithStatus(this ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PersistentVolumeClaimApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PersistentVolumeClaimApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PersistentVolumeClaimApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PersistentVolumeClaimApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPersistentVolumeClaimConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithType(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, corev1.PersistentVolumeClaimConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithStatus(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithLastProbeTime(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastProbeTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithLastTransitionTime(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithReason(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimConditionApplyConfiguration> WithMessage(this ж<PersistentVolumeClaimConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPersistentVolumeClaimSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithAccessModes(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) => v1_package.WithAccessModes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithSelector(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithResources(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<VolumeResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeName(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithStorageClassName(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStorageClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeMode(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeMode valueʗp) => v1_package.WithVolumeMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithDataSource(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithDataSource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithDataSourceRef(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<TypedObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithDataSourceRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeAttributesClassName(this ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeAttributesClassName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPersistentVolumeClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithPhase(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumeClaimPhase valueʗp) => v1_package.WithPhase⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAccessModes(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) => v1_package.WithAccessModes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithCapacity(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithConditions(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPersistentVolumeClaimConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAllocatedResources(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithAllocatedResources⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAllocatedResourceStatuses(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, map<corev1.ResourceName, corev1.ClaimResourceStatus> entries) => v1_package.WithAllocatedResourceStatuses⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithCurrentVolumeAttributesClassName(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCurrentVolumeAttributesClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithModifyVolumeStatus(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, ж<ModifyVolumeStatusApplyConfiguration> Ꮡvalue) => v1_package.WithModifyVolumeStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimStatusApplyConfiguration> WithHealthStatus(this ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, ж<VolumeHealthStatusApplyConfiguration> Ꮡvalue) => v1_package.WithHealthStatus⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛPersistentVolumeClaimTemplateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithName(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithGenerateName(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithNamespace(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithUID(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithResourceVersion(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithGeneration(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithCreationTimestamp(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithDeletionTimestamp(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithLabels(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithAnnotations(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithOwnerReferences(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithFinalizers(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PersistentVolumeClaimTemplateApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimTemplateApplyConfiguration> WithSpec(this ж<PersistentVolumeClaimTemplateApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PersistentVolumeClaimTemplateApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PersistentVolumeClaimTemplateApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPersistentVolumeClaimVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> WithClaimName(this ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithClaimName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> WithReadOnly(this ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithGCEPersistentDisk(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGCEPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithAWSElasticBlockStore(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAWSElasticBlockStore⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithHostPath(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithHostPath⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithGlusterfs(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGlusterfs⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithNFS(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithNFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithRBD(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithRBD⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithISCSI(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithISCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithCinder(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCinder⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithCephFS(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCephFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithFC(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFC⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithFlocker(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlocker⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithFlexVolume(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlexVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithAzureFile(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureFile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithVsphereVolume(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithVsphereVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithQuobyte(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithQuobyte⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithAzureDisk(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithPhotonPersistentDisk(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPhotonPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithPortworxVolume(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPortworxVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithScaleIO(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithScaleIO⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithLocal(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<LocalVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithLocal⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithStorageOS(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithStorageOS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSourceApplyConfiguration> WithCSI(this ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCSI⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛPersistentVolumeSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithCapacity(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithGCEPersistentDisk(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGCEPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithAWSElasticBlockStore(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAWSElasticBlockStore⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithHostPath(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithHostPath⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithGlusterfs(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGlusterfs⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithNFS(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithNFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithRBD(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithRBD⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithISCSI(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithISCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithCinder(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CinderPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCinder⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithCephFS(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCephFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithFC(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFC⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithFlocker(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlocker⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithFlexVolume(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlexVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithAzureFile(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureFile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithVsphereVolume(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithVsphereVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithQuobyte(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithQuobyte⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithAzureDisk(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithPhotonPersistentDisk(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPhotonPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithPortworxVolume(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPortworxVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithScaleIO(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithScaleIO⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithLocal(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<LocalVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithLocal⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithStorageOS(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithStorageOS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithCSI(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithAccessModes(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) => v1_package.WithAccessModes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithClaimRef(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithClaimRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithPersistentVolumeReclaimPolicy(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeReclaimPolicy valueʗp) => v1_package.WithPersistentVolumeReclaimPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithStorageClassName(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStorageClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithMountOptions(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMountOptions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithVolumeMode(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeMode valueʗp) => v1_package.WithVolumeMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithNodeAffinity(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<VolumeNodeAffinityApplyConfiguration> Ꮡvalue) => v1_package.WithNodeAffinity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeSpecApplyConfiguration> WithVolumeAttributesClassName(this ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeAttributesClassName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPersistentVolumeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeStatusApplyConfiguration> WithPhase(this ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumePhase valueʗp) => v1_package.WithPhase⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeStatusApplyConfiguration> WithMessage(this ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeStatusApplyConfiguration> WithReason(this ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PersistentVolumeStatusApplyConfiguration> WithLastPhaseTransitionTime(this ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastPhaseTransitionTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPhotonPersistentDiskVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> WithPdID(this ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPdID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> WithFSType(this ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodAffinityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityApplyConfiguration> WithRequiredDuringSchedulingIgnoredDuringExecution(this ж<PodAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodAffinityTermApplyConfiguration valuesʗp) => v1_package.WithRequiredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityApplyConfiguration> WithPreferredDuringSchedulingIgnoredDuringExecution(this ж<PodAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжWeightedPodAffinityTermApplyConfiguration valuesʗp) => v1_package.WithPreferredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodAffinityTermApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithLabelSelector(this ж<PodAffinityTermApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithLabelSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithNamespaces(this ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithNamespaces⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithTopologyKey(this ж<PodAffinityTermApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTopologyKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithNamespaceSelector(this ж<PodAffinityTermApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithNamespaceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithMatchLabelKeys(this ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMatchLabelKeys⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAffinityTermApplyConfiguration> WithMismatchLabelKeys(this ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMismatchLabelKeys⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodAntiAffinityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAntiAffinityApplyConfiguration> WithRequiredDuringSchedulingIgnoredDuringExecution(this ж<PodAntiAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodAffinityTermApplyConfiguration valuesʗp) => v1_package.WithRequiredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodAntiAffinityApplyConfiguration> WithPreferredDuringSchedulingIgnoredDuringExecution(this ж<PodAntiAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжWeightedPodAffinityTermApplyConfiguration valuesʗp) => v1_package.WithPreferredDuringSchedulingIgnoredDuringExecution⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PodApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithKind(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithAPIVersion(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithName(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithGenerateName(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithNamespace(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithUID(this ж<PodApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithResourceVersion(this ж<PodApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithGeneration(this ж<PodApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithCreationTimestamp(this ж<PodApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithDeletionTimestamp(this ж<PodApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PodApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithLabels(this ж<PodApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithAnnotations(this ж<PodApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithOwnerReferences(this ж<PodApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithFinalizers(this ж<PodApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PodApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithSpec(this ж<PodApplyConfiguration> Ꮡb, ж<PodSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodApplyConfiguration> WithStatus(this ж<PodApplyConfiguration> Ꮡb, ж<PodStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PodApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PodApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PodApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PodApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPodCertificateProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithSignerName(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSignerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithKeyType(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKeyType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithMaxExpirationSeconds(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMaxExpirationSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithCredentialBundlePath(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCredentialBundlePath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithKeyPath(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKeyPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithCertificateChainPath(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCertificateChainPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithUserAnnotations(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithUserAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateProjectionApplyConfiguration> WithUser(this ж<PodCertificateProjectionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithType(this ж<PodConditionApplyConfiguration> Ꮡb, corev1.PodConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithObservedGeneration(this ж<PodConditionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithStatus(this ж<PodConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithLastProbeTime(this ж<PodConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastProbeTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithLastTransitionTime(this ж<PodConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithReason(this ж<PodConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodConditionApplyConfiguration> WithMessage(this ж<PodConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodDNSConfigApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodDNSConfigApplyConfiguration> WithNameservers(this ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithNameservers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodDNSConfigApplyConfiguration> WithSearches(this ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithSearches⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodDNSConfigApplyConfiguration> WithOptions(this ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodDNSConfigOptionApplyConfiguration valuesʗp) => v1_package.WithOptions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodDNSConfigOptionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodDNSConfigOptionApplyConfiguration> WithName(this ж<PodDNSConfigOptionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodDNSConfigOptionApplyConfiguration> WithValue(this ж<PodDNSConfigOptionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodExtendedResourceClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodExtendedResourceClaimStatusApplyConfiguration> WithRequestMappings(this ж<PodExtendedResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerExtendedResourceRequestApplyConfiguration valuesʗp) => v1_package.WithRequestMappings⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodExtendedResourceClaimStatusApplyConfiguration> WithResourceClaimName(this ж<PodExtendedResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodIPApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodIPApplyConfiguration> WithIP(this ж<PodIPApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithIP⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodOSApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodOSApplyConfiguration> WithName(this ж<PodOSApplyConfiguration> Ꮡb, corev1.OSName valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodReadinessGateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodReadinessGateApplyConfiguration> WithConditionType(this ж<PodReadinessGateApplyConfiguration> Ꮡb, corev1.PodConditionType valueʗp) => v1_package.WithConditionType⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodResourceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodResourceClaimApplyConfiguration> WithName(this ж<PodResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodResourceClaimApplyConfiguration> WithResourceClaimName(this ж<PodResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodResourceClaimApplyConfiguration> WithResourceClaimTemplateName(this ж<PodResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceClaimTemplateName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodResourceClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodResourceClaimStatusApplyConfiguration> WithName(this ж<PodResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodResourceClaimStatusApplyConfiguration> WithResourceClaimName(this ж<PodResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodSchedulingGateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSchedulingGateApplyConfiguration> WithName(this ж<PodSchedulingGateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodSchedulingGroupApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSchedulingGroupApplyConfiguration> WithPodGroupName(this ж<PodSchedulingGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPodGroupName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodSecurityContextApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSELinuxOptions(this ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<SELinuxOptionsApplyConfiguration> Ꮡvalue) => v1_package.WithSELinuxOptions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithWindowsOptions(this ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡvalue) => v1_package.WithWindowsOptions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithRunAsUser(this ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithRunAsUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithRunAsGroup(this ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithRunAsGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithRunAsNonRoot(this ж<PodSecurityContextApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithRunAsNonRoot⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSupplementalGroups(this ж<PodSecurityContextApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) => v1_package.WithSupplementalGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSupplementalGroupsPolicy(this ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.SupplementalGroupsPolicy valueʗp) => v1_package.WithSupplementalGroupsPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithFSGroup(this ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithFSGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSysctls(this ж<PodSecurityContextApplyConfiguration> Ꮡb, params ꓸꓸꓸжSysctlApplyConfiguration valuesʗp) => v1_package.WithSysctls⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithFSGroupChangePolicy(this ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.PodFSGroupChangePolicy valueʗp) => v1_package.WithFSGroupChangePolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSeccompProfile(this ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<SeccompProfileApplyConfiguration> Ꮡvalue) => v1_package.WithSeccompProfile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithAppArmorProfile(this ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<AppArmorProfileApplyConfiguration> Ꮡvalue) => v1_package.WithAppArmorProfile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSecurityContextApplyConfiguration> WithSELinuxChangePolicy(this ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.PodSELinuxChangePolicy valueʗp) => v1_package.WithSELinuxChangePolicy⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithVolumes(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeApplyConfiguration valuesʗp) => v1_package.WithVolumes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithInitContainers(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerApplyConfiguration valuesʗp) => v1_package.WithInitContainers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithContainers(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerApplyConfiguration valuesʗp) => v1_package.WithContainers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithEphemeralContainers(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжEphemeralContainerApplyConfiguration valuesʗp) => v1_package.WithEphemeralContainers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithRestartPolicy(this ж<PodSpecApplyConfiguration> Ꮡb, corev1.RestartPolicy valueʗp) => v1_package.WithRestartPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithTerminationGracePeriodSeconds(this ж<PodSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithTerminationGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithActiveDeadlineSeconds(this ж<PodSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithActiveDeadlineSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithDNSPolicy(this ж<PodSpecApplyConfiguration> Ꮡb, corev1.DNSPolicy valueʗp) => v1_package.WithDNSPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithNodeSelector(this ж<PodSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithNodeSelector⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithServiceAccountName(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithServiceAccountName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithDeprecatedServiceAccount(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDeprecatedServiceAccount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithAutomountServiceAccountToken(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithAutomountServiceAccountToken⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithNodeName(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostNetwork(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithHostNetwork⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostPID(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithHostPID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostIPC(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithHostIPC⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithShareProcessNamespace(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithShareProcessNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSecurityContext(this ж<PodSpecApplyConfiguration> Ꮡb, ж<PodSecurityContextApplyConfiguration> Ꮡvalue) => v1_package.WithSecurityContext⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithImagePullSecrets(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжLocalObjectReferenceApplyConfiguration valuesʗp) => v1_package.WithImagePullSecrets⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostname(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostname⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSubdomain(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSubdomain⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithAffinity(this ж<PodSpecApplyConfiguration> Ꮡb, ж<AffinityApplyConfiguration> Ꮡvalue) => v1_package.WithAffinity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSchedulerName(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSchedulerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithTolerations(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTolerationApplyConfiguration valuesʗp) => v1_package.WithTolerations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostAliases(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжHostAliasApplyConfiguration valuesʗp) => v1_package.WithHostAliases⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithPriorityClassName(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPriorityClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithPriority(this ж<PodSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithDNSConfig(this ж<PodSpecApplyConfiguration> Ꮡb, ж<PodDNSConfigApplyConfiguration> Ꮡvalue) => v1_package.WithDNSConfig⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithReadinessGates(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodReadinessGateApplyConfiguration valuesʗp) => v1_package.WithReadinessGates⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithRuntimeClassName(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRuntimeClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithEnableServiceLinks(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithEnableServiceLinks⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithPreemptionPolicy(this ж<PodSpecApplyConfiguration> Ꮡb, corev1.PreemptionPolicy valueʗp) => v1_package.WithPreemptionPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithOverhead(this ж<PodSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithOverhead⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithTopologySpreadConstraints(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologySpreadConstraintApplyConfiguration valuesʗp) => v1_package.WithTopologySpreadConstraints⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSetHostnameAsFQDN(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSetHostnameAsFQDN⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithOS(this ж<PodSpecApplyConfiguration> Ꮡb, ж<PodOSApplyConfiguration> Ꮡvalue) => v1_package.WithOS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostUsers(this ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithHostUsers⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSchedulingGates(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodSchedulingGateApplyConfiguration valuesʗp) => v1_package.WithSchedulingGates⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithResourceClaims(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodResourceClaimApplyConfiguration valuesʗp) => v1_package.WithResourceClaims⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithResources(this ж<PodSpecApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithHostnameOverride(this ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostnameOverride⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithSchedulingGroup(this ж<PodSpecApplyConfiguration> Ꮡb, ж<PodSchedulingGroupApplyConfiguration> Ꮡvalue) => v1_package.WithSchedulingGroup⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodSpecApplyConfiguration> WithEvictionResponders(this ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжEvictionResponderApplyConfiguration valuesʗp) => v1_package.WithEvictionResponders⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithObservedGeneration(this ж<PodStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithPhase(this ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodPhase valueʗp) => v1_package.WithPhase⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithConditions(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithMessage(this ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithReason(this ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithNominatedNodeName(this ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNominatedNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithHostIP(this ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithHostIPs(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжHostIPApplyConfiguration valuesʗp) => v1_package.WithHostIPs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithPodIP(this ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPodIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithPodIPs(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodIPApplyConfiguration valuesʗp) => v1_package.WithPodIPs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithStartTime(this ж<PodStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithStartTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithInitContainerStatuses(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) => v1_package.WithInitContainerStatuses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithContainerStatuses(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) => v1_package.WithContainerStatuses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithQOSClass(this ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodQOSClass valueʗp) => v1_package.WithQOSClass⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithEphemeralContainerStatuses(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) => v1_package.WithEphemeralContainerStatuses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithResize(this ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodResizeStatus valueʗp) => v1_package.WithResize⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithResourceClaimStatuses(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodResourceClaimStatusApplyConfiguration valuesʗp) => v1_package.WithResourceClaimStatuses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithExtendedResourceClaimStatus(this ж<PodStatusApplyConfiguration> Ꮡb, ж<PodExtendedResourceClaimStatusApplyConfiguration> Ꮡvalue) => v1_package.WithExtendedResourceClaimStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithAllocatedResources(this ж<PodStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithAllocatedResources⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithResources(this ж<PodStatusApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> Ꮡvalue) => v1_package.WithResources⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithNodeAllocatableResourceClaimStatuses(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableResourceClaimStatusApplyConfiguration valuesʗp) => v1_package.WithNodeAllocatableResourceClaimStatuses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodStatusApplyConfiguration> WithVolumeHealth(this ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodVolumeHealthApplyConfiguration valuesʗp) => v1_package.WithVolumeHealth⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodTemplateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PodTemplateApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithKind(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithAPIVersion(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithName(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithGenerateName(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithNamespace(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithUID(this ж<PodTemplateApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithResourceVersion(this ж<PodTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithGeneration(this ж<PodTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithCreationTimestamp(this ж<PodTemplateApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithDeletionTimestamp(this ж<PodTemplateApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PodTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithLabels(this ж<PodTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithAnnotations(this ж<PodTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithOwnerReferences(this ж<PodTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithFinalizers(this ж<PodTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PodTemplateApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateApplyConfiguration> WithTemplate(this ж<PodTemplateApplyConfiguration> Ꮡb, ж<PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PodTemplateApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PodTemplateApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PodTemplateApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PodTemplateApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPodTemplateSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithName(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithGenerateName(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithNamespace(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithUID(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithResourceVersion(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithGeneration(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithCreationTimestamp(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithDeletionTimestamp(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithLabels(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithAnnotations(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithOwnerReferences(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithFinalizers(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PodTemplateSpecApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodTemplateSpecApplyConfiguration> WithSpec(this ж<PodTemplateSpecApplyConfiguration> Ꮡb, ж<PodSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PodTemplateSpecApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PodTemplateSpecApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPodVolumeHealthApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodVolumeHealthApplyConfiguration> WithName(this ж<PodVolumeHealthApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodVolumeHealthApplyConfiguration> WithHealthConditions(this ж<PodVolumeHealthApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeHealthConditionApplyConfiguration valuesʗp) => v1_package.WithHealthConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodVolumeHealthApplyConfiguration> WithLastTransitionTime(this ж<PodVolumeHealthApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPortStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortStatusApplyConfiguration> WithPort(this ж<PortStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortStatusApplyConfiguration> WithProtocol(this ж<PortStatusApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortStatusApplyConfiguration> WithError(this ж<PortStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithError⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPortworxVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortworxVolumeSourceApplyConfiguration> WithVolumeID(this ж<PortworxVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortworxVolumeSourceApplyConfiguration> WithFSType(this ж<PortworxVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PortworxVolumeSourceApplyConfiguration> WithReadOnly(this ж<PortworxVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPreferredSchedulingTermApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PreferredSchedulingTermApplyConfiguration> WithWeight(this ж<PreferredSchedulingTermApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithWeight⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PreferredSchedulingTermApplyConfiguration> WithPreference(this ж<PreferredSchedulingTermApplyConfiguration> Ꮡb, ж<NodeSelectorTermApplyConfiguration> Ꮡvalue) => v1_package.WithPreference⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛProbeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithExec(this ж<ProbeApplyConfiguration> Ꮡb, ж<ExecActionApplyConfiguration> Ꮡvalue) => v1_package.WithExec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithHTTPGet(this ж<ProbeApplyConfiguration> Ꮡb, ж<HTTPGetActionApplyConfiguration> Ꮡvalue) => v1_package.WithHTTPGet⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithTCPSocket(this ж<ProbeApplyConfiguration> Ꮡb, ж<TCPSocketActionApplyConfiguration> Ꮡvalue) => v1_package.WithTCPSocket⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithGRPC(this ж<ProbeApplyConfiguration> Ꮡb, ж<GRPCActionApplyConfiguration> Ꮡvalue) => v1_package.WithGRPC⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithInitialDelaySeconds(this ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithInitialDelaySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithTimeoutSeconds(this ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTimeoutSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithPeriodSeconds(this ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithSuccessThreshold(this ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithSuccessThreshold⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithFailureThreshold(this ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithFailureThreshold⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeApplyConfiguration> WithTerminationGracePeriodSeconds(this ж<ProbeApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithTerminationGracePeriodSeconds⁔(Ꮡb, valueʗp);
}
partial class v1ᴛProbeHandlerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeHandlerApplyConfiguration> WithExec(this ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<ExecActionApplyConfiguration> Ꮡvalue) => v1_package.WithExec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeHandlerApplyConfiguration> WithHTTPGet(this ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<HTTPGetActionApplyConfiguration> Ꮡvalue) => v1_package.WithHTTPGet⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeHandlerApplyConfiguration> WithTCPSocket(this ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<TCPSocketActionApplyConfiguration> Ꮡvalue) => v1_package.WithTCPSocket⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProbeHandlerApplyConfiguration> WithGRPC(this ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<GRPCActionApplyConfiguration> Ꮡvalue) => v1_package.WithGRPC⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛProjectedVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProjectedVolumeSourceApplyConfiguration> WithSources(this ж<ProjectedVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeProjectionApplyConfiguration valuesʗp) => v1_package.WithSources⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProjectedVolumeSourceApplyConfiguration> WithDefaultMode(this ж<ProjectedVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDefaultMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ProjectedVolumeSourceApplyConfiguration> WithDefaultUser(this ж<ProjectedVolumeSourceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDefaultUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛQuobyteVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithRegistry(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRegistry⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithVolume(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolume⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithReadOnly(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithUser(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithGroup(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<QuobyteVolumeSourceApplyConfiguration> WithTenant(this ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTenant⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRBDPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithCephMonitors(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCephMonitors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRBDImage(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRBDImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRBDPool(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRBDPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRadosUser(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRadosUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithKeyring(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKeyring⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛRBDVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithCephMonitors(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithCephMonitors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithRBDImage(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRBDImage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithFSType(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithRBDPool(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRBDPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithRadosUser(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRadosUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithKeyring(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKeyring⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithSecretRef(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RBDVolumeSourceApplyConfiguration> WithReadOnly(this ж<RBDVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛReplicationControllerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ReplicationControllerApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithKind(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithAPIVersion(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithName(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithGenerateName(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithNamespace(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithUID(this ж<ReplicationControllerApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithResourceVersion(this ж<ReplicationControllerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithGeneration(this ж<ReplicationControllerApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithCreationTimestamp(this ж<ReplicationControllerApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithDeletionTimestamp(this ж<ReplicationControllerApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ReplicationControllerApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithLabels(this ж<ReplicationControllerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithAnnotations(this ж<ReplicationControllerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithOwnerReferences(this ж<ReplicationControllerApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithFinalizers(this ж<ReplicationControllerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ReplicationControllerApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithSpec(this ж<ReplicationControllerApplyConfiguration> Ꮡb, ж<ReplicationControllerSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerApplyConfiguration> WithStatus(this ж<ReplicationControllerApplyConfiguration> Ꮡb, ж<ReplicationControllerStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ReplicationControllerApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ReplicationControllerApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ReplicationControllerApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ReplicationControllerApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛReplicationControllerConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerConditionApplyConfiguration> WithType(this ж<ReplicationControllerConditionApplyConfiguration> Ꮡb, corev1.ReplicationControllerConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerConditionApplyConfiguration> WithStatus(this ж<ReplicationControllerConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerConditionApplyConfiguration> WithLastTransitionTime(this ж<ReplicationControllerConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerConditionApplyConfiguration> WithReason(this ж<ReplicationControllerConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerConditionApplyConfiguration> WithMessage(this ж<ReplicationControllerConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛReplicationControllerSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerSpecApplyConfiguration> WithReplicas(this ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerSpecApplyConfiguration> WithMinReadySeconds(this ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerSpecApplyConfiguration> WithSelector(this ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithSelector⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerSpecApplyConfiguration> WithTemplate(this ж<ReplicationControllerSpecApplyConfiguration> Ꮡb, ж<PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛReplicationControllerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithReplicas(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithFullyLabeledReplicas(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithFullyLabeledReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithReadyReplicas(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithAvailableReplicas(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithObservedGeneration(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicationControllerStatusApplyConfiguration> WithConditions(this ж<ReplicationControllerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжReplicationControllerConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛResourceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithName(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithRequest(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRequest⁔(Ꮡb, valueʗp);
}
partial class v1ᴛResourceFieldSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceFieldSelectorApplyConfiguration> WithContainerName(this ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceFieldSelectorApplyConfiguration> WithResource(this ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResource⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceFieldSelectorApplyConfiguration> WithDivisor(this ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1_package.WithDivisor⁔(Ꮡb, valueʗp);
}
partial class v1ᴛResourceHealthApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceHealthApplyConfiguration> WithResourceID(this ж<ResourceHealthApplyConfiguration> Ꮡb, corev1.ResourceID valueʗp) => v1_package.WithResourceID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceHealthApplyConfiguration> WithHealth(this ж<ResourceHealthApplyConfiguration> Ꮡb, corev1.ResourceHealthStatus valueʗp) => v1_package.WithHealth⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceHealthApplyConfiguration> WithMessage(this ж<ResourceHealthApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛResourceQuotaApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ResourceQuotaApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithKind(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithAPIVersion(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithName(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithGenerateName(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithNamespace(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithUID(this ж<ResourceQuotaApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithResourceVersion(this ж<ResourceQuotaApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithGeneration(this ж<ResourceQuotaApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithCreationTimestamp(this ж<ResourceQuotaApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithDeletionTimestamp(this ж<ResourceQuotaApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourceQuotaApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithLabels(this ж<ResourceQuotaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithAnnotations(this ж<ResourceQuotaApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithOwnerReferences(this ж<ResourceQuotaApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithFinalizers(this ж<ResourceQuotaApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourceQuotaApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithSpec(this ж<ResourceQuotaApplyConfiguration> Ꮡb, ж<ResourceQuotaSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaApplyConfiguration> WithStatus(this ж<ResourceQuotaApplyConfiguration> Ꮡb, ж<ResourceQuotaStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ResourceQuotaApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ResourceQuotaApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourceQuotaApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourceQuotaApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛResourceQuotaSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaSpecApplyConfiguration> WithHard(this ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithHard⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaSpecApplyConfiguration> WithScopes(this ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸResourceQuotaScope valuesʗp) => v1_package.WithScopes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaSpecApplyConfiguration> WithScopeSelector(this ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, ж<ScopeSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithScopeSelector⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛResourceQuotaStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaStatusApplyConfiguration> WithHard(this ж<ResourceQuotaStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithHard⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceQuotaStatusApplyConfiguration> WithUsed(this ж<ResourceQuotaStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithUsed⁔(Ꮡb, valueʗp);
}
partial class v1ᴛResourceRequirementsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceRequirementsApplyConfiguration> WithLimits(this ж<ResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithLimits⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceRequirementsApplyConfiguration> WithRequests(this ж<ResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithRequests⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceRequirementsApplyConfiguration> WithClaims(this ж<ResourceRequirementsApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceClaimApplyConfiguration valuesʗp) => v1_package.WithClaims⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛResourceStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceStatusApplyConfiguration> WithName(this ж<ResourceStatusApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceStatusApplyConfiguration> WithResources(this ж<ResourceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceHealthApplyConfiguration valuesʗp) => v1_package.WithResources⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛSELinuxOptionsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SELinuxOptionsApplyConfiguration> WithUser(this ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SELinuxOptionsApplyConfiguration> WithRole(this ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRole⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SELinuxOptionsApplyConfiguration> WithType(this ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SELinuxOptionsApplyConfiguration> WithLevel(this ж<SELinuxOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithLevel⁔(Ꮡb, valueʗp);
}
partial class v1ᴛScaleIOPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithGateway(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGateway⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSystem(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSystem⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSSLEnabled(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSSLEnabled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithProtectionDomain(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithProtectionDomain⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithStoragePool(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStoragePool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithStorageMode(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStorageMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithVolumeName(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛScaleIOVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithGateway(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGateway⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithSystem(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSystem⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithSecretRef(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithSSLEnabled(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSSLEnabled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithProtectionDomain(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithProtectionDomain⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithStoragePool(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStoragePool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithStorageMode(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStorageMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithVolumeName(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithFSType(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleIOVolumeSourceApplyConfiguration> WithReadOnly(this ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
}
partial class v1ᴛScopeSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScopeSelectorApplyConfiguration> WithMatchExpressions(this ж<ScopeSelectorApplyConfiguration> Ꮡb, params ꓸꓸꓸжScopedResourceSelectorRequirementApplyConfiguration valuesʗp) => v1_package.WithMatchExpressions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛScopedResourceSelectorRequirementApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScopedResourceSelectorRequirementApplyConfiguration> WithScopeName(this ж<ScopedResourceSelectorRequirementApplyConfiguration> Ꮡb, corev1.ResourceQuotaScope valueʗp) => v1_package.WithScopeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScopedResourceSelectorRequirementApplyConfiguration> WithOperator(this ж<ScopedResourceSelectorRequirementApplyConfiguration> Ꮡb, corev1.ScopeSelectorOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScopedResourceSelectorRequirementApplyConfiguration> WithValues(this ж<ScopedResourceSelectorRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛSeccompProfileApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SeccompProfileApplyConfiguration> WithType(this ж<SeccompProfileApplyConfiguration> Ꮡb, corev1.SeccompProfileType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SeccompProfileApplyConfiguration> WithLocalhostProfile(this ж<SeccompProfileApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithLocalhostProfile⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecretApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this SecretApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithKind(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithAPIVersion(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithName(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithGenerateName(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithNamespace(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithUID(this ж<SecretApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithResourceVersion(this ж<SecretApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithGeneration(this ж<SecretApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithCreationTimestamp(this ж<SecretApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithDeletionTimestamp(this ж<SecretApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<SecretApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithLabels(this ж<SecretApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithAnnotations(this ж<SecretApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithOwnerReferences(this ж<SecretApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithFinalizers(this ж<SecretApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref SecretApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithImmutable(this ж<SecretApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithImmutable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithData(this ж<SecretApplyConfiguration> Ꮡb, map<@string, slice<byte>> entries) => v1_package.WithData⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithStringData(this ж<SecretApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithStringData⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretApplyConfiguration> WithType(this ж<SecretApplyConfiguration> Ꮡb, corev1.SecretType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref SecretApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref SecretApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref SecretApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref SecretApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛSecretEnvSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretEnvSourceApplyConfiguration> WithName(this ж<SecretEnvSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretEnvSourceApplyConfiguration> WithOptional(this ж<SecretEnvSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecretKeySelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretKeySelectorApplyConfiguration> WithName(this ж<SecretKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretKeySelectorApplyConfiguration> WithKey(this ж<SecretKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretKeySelectorApplyConfiguration> WithOptional(this ж<SecretKeySelectorApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecretProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretProjectionApplyConfiguration> WithName(this ж<SecretProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretProjectionApplyConfiguration> WithItems(this ж<SecretProjectionApplyConfiguration> Ꮡb, params ꓸꓸꓸжKeyToPathApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretProjectionApplyConfiguration> WithOptional(this ж<SecretProjectionApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecretReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretReferenceApplyConfiguration> WithName(this ж<SecretReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretReferenceApplyConfiguration> WithNamespace(this ж<SecretReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecretVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretVolumeSourceApplyConfiguration> WithSecretName(this ж<SecretVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSecretName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretVolumeSourceApplyConfiguration> WithItems(this ж<SecretVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸжKeyToPathApplyConfiguration valuesʗp) => v1_package.WithItems⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretVolumeSourceApplyConfiguration> WithDefaultMode(this ж<SecretVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDefaultMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretVolumeSourceApplyConfiguration> WithOptional(this ж<SecretVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithOptional⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecretVolumeSourceApplyConfiguration> WithDefaultUser(this ж<SecretVolumeSourceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDefaultUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛSecurityContextApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithCapabilities(this ж<SecurityContextApplyConfiguration> Ꮡb, ж<CapabilitiesApplyConfiguration> Ꮡvalue) => v1_package.WithCapabilities⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithPrivileged(this ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithPrivileged⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithSELinuxOptions(this ж<SecurityContextApplyConfiguration> Ꮡb, ж<SELinuxOptionsApplyConfiguration> Ꮡvalue) => v1_package.WithSELinuxOptions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithWindowsOptions(this ж<SecurityContextApplyConfiguration> Ꮡb, ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡvalue) => v1_package.WithWindowsOptions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithRunAsUser(this ж<SecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithRunAsUser⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithRunAsGroup(this ж<SecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithRunAsGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithRunAsNonRoot(this ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithRunAsNonRoot⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithReadOnlyRootFilesystem(this ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnlyRootFilesystem⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithAllowPrivilegeEscalation(this ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithAllowPrivilegeEscalation⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithProcMount(this ж<SecurityContextApplyConfiguration> Ꮡb, corev1.ProcMountType valueʗp) => v1_package.WithProcMount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithSeccompProfile(this ж<SecurityContextApplyConfiguration> Ꮡb, ж<SeccompProfileApplyConfiguration> Ꮡvalue) => v1_package.WithSeccompProfile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SecurityContextApplyConfiguration> WithAppArmorProfile(this ж<SecurityContextApplyConfiguration> Ꮡb, ж<AppArmorProfileApplyConfiguration> Ꮡvalue) => v1_package.WithAppArmorProfile⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛServiceAccountApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ServiceAccountApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithKind(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithAPIVersion(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithName(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithGenerateName(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithNamespace(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithUID(this ж<ServiceAccountApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithResourceVersion(this ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithGeneration(this ж<ServiceAccountApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithCreationTimestamp(this ж<ServiceAccountApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithDeletionTimestamp(this ж<ServiceAccountApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ServiceAccountApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithLabels(this ж<ServiceAccountApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithAnnotations(this ж<ServiceAccountApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithOwnerReferences(this ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithFinalizers(this ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ServiceAccountApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithSecrets(this ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжObjectReferenceApplyConfiguration valuesʗp) => v1_package.WithSecrets⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithImagePullSecrets(this ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжLocalObjectReferenceApplyConfiguration valuesʗp) => v1_package.WithImagePullSecrets⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountApplyConfiguration> WithAutomountServiceAccountToken(this ж<ServiceAccountApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithAutomountServiceAccountToken⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ServiceAccountApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ServiceAccountApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ServiceAccountApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ServiceAccountApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛServiceAccountTokenProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountTokenProjectionApplyConfiguration> WithAudience(this ж<ServiceAccountTokenProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAudience⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountTokenProjectionApplyConfiguration> WithExpirationSeconds(this ж<ServiceAccountTokenProjectionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithExpirationSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountTokenProjectionApplyConfiguration> WithPath(this ж<ServiceAccountTokenProjectionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceAccountTokenProjectionApplyConfiguration> WithUser(this ж<ServiceAccountTokenProjectionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithUser⁔(Ꮡb, valueʗp);
}
partial class v1ᴛServiceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ServiceApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithKind(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithAPIVersion(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithName(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithGenerateName(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithNamespace(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithUID(this ж<ServiceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithResourceVersion(this ж<ServiceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithGeneration(this ж<ServiceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithCreationTimestamp(this ж<ServiceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithDeletionTimestamp(this ж<ServiceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ServiceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithLabels(this ж<ServiceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithAnnotations(this ж<ServiceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithOwnerReferences(this ж<ServiceApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithFinalizers(this ж<ServiceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ServiceApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithSpec(this ж<ServiceApplyConfiguration> Ꮡb, ж<ServiceSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceApplyConfiguration> WithStatus(this ж<ServiceApplyConfiguration> Ꮡb, ж<ServiceStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ServiceApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ServiceApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ServiceApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ServiceApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛServicePortApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithName(this ж<ServicePortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithProtocol(this ж<ServicePortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithAppProtocol(this ж<ServicePortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAppProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithPort(this ж<ServicePortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithTargetPort(this ж<ServicePortApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithTargetPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServicePortApplyConfiguration> WithNodePort(this ж<ServicePortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithNodePort⁔(Ꮡb, valueʗp);
}
partial class v1ᴛServiceSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithPorts(this ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжServicePortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithSelector(this ж<ServiceSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithSelector⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithClusterIP(this ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithClusterIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithClusterIPs(this ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithClusterIPs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithType(this ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithExternalIPs(this ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithExternalIPs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithSessionAffinity(this ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceAffinity valueʗp) => v1_package.WithSessionAffinity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithLoadBalancerIP(this ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithLoadBalancerIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithLoadBalancerSourceRanges(this ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithLoadBalancerSourceRanges⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithExternalName(this ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithExternalName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithExternalTrafficPolicy(this ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceExternalTrafficPolicy valueʗp) => v1_package.WithExternalTrafficPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithHealthCheckNodePort(this ж<ServiceSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithHealthCheckNodePort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithPublishNotReadyAddresses(this ж<ServiceSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithPublishNotReadyAddresses⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithSessionAffinityConfig(this ж<ServiceSpecApplyConfiguration> Ꮡb, ж<SessionAffinityConfigApplyConfiguration> Ꮡvalue) => v1_package.WithSessionAffinityConfig⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithIPFamilies(this ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸIPFamily valuesʗp) => v1_package.WithIPFamilies⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithIPFamilyPolicy(this ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.IPFamilyPolicy valueʗp) => v1_package.WithIPFamilyPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithAllocateLoadBalancerNodePorts(this ж<ServiceSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithAllocateLoadBalancerNodePorts⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithLoadBalancerClass(this ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithLoadBalancerClass⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithInternalTrafficPolicy(this ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceInternalTrafficPolicy valueʗp) => v1_package.WithInternalTrafficPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceSpecApplyConfiguration> WithTrafficDistribution(this ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTrafficDistribution⁔(Ꮡb, valueʗp);
}
partial class v1ᴛServiceStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceStatusApplyConfiguration> WithLoadBalancer(this ж<ServiceStatusApplyConfiguration> Ꮡb, ж<LoadBalancerStatusApplyConfiguration> Ꮡvalue) => v1_package.WithLoadBalancer⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceStatusApplyConfiguration> WithConditions(this ж<ServiceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛSessionAffinityConfigApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SessionAffinityConfigApplyConfiguration> WithClientIP(this ж<SessionAffinityConfigApplyConfiguration> Ꮡb, ж<ClientIPConfigApplyConfiguration> Ꮡvalue) => v1_package.WithClientIP⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛSleepActionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SleepActionApplyConfiguration> WithSeconds(this ж<SleepActionApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithSeconds⁔(Ꮡb, valueʗp);
}
partial class v1ᴛStorageOSPersistentVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSPersistentVolumeSourceApplyConfiguration> WithVolumeName(this ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSPersistentVolumeSourceApplyConfiguration> WithVolumeNamespace(this ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSPersistentVolumeSourceApplyConfiguration> WithFSType(this ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSPersistentVolumeSourceApplyConfiguration> WithReadOnly(this ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSPersistentVolumeSourceApplyConfiguration> WithSecretRef(this ж<StorageOSPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛStorageOSVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSVolumeSourceApplyConfiguration> WithVolumeName(this ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSVolumeSourceApplyConfiguration> WithVolumeNamespace(this ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumeNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSVolumeSourceApplyConfiguration> WithFSType(this ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSVolumeSourceApplyConfiguration> WithReadOnly(this ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageOSVolumeSourceApplyConfiguration> WithSecretRef(this ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithSecretRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛSysctlApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SysctlApplyConfiguration> WithName(this ж<SysctlApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SysctlApplyConfiguration> WithValue(this ж<SysctlApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTCPSocketActionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TCPSocketActionApplyConfiguration> WithPort(this ж<TCPSocketActionApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TCPSocketActionApplyConfiguration> WithHost(this ж<TCPSocketActionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHost⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTaintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TaintApplyConfiguration> WithKey(this ж<TaintApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TaintApplyConfiguration> WithValue(this ж<TaintApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TaintApplyConfiguration> WithEffect(this ж<TaintApplyConfiguration> Ꮡb, corev1.TaintEffect valueʗp) => v1_package.WithEffect⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TaintApplyConfiguration> WithTimeAdded(this ж<TaintApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithTimeAdded⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTolerationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TolerationApplyConfiguration> WithKey(this ж<TolerationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TolerationApplyConfiguration> WithOperator(this ж<TolerationApplyConfiguration> Ꮡb, corev1.TolerationOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TolerationApplyConfiguration> WithValue(this ж<TolerationApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TolerationApplyConfiguration> WithEffect(this ж<TolerationApplyConfiguration> Ꮡb, corev1.TaintEffect valueʗp) => v1_package.WithEffect⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TolerationApplyConfiguration> WithTolerationSeconds(this ж<TolerationApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithTolerationSeconds⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTopologySelectorLabelRequirementApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySelectorLabelRequirementApplyConfiguration> WithKey(this ж<TopologySelectorLabelRequirementApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySelectorLabelRequirementApplyConfiguration> WithValues(this ж<TopologySelectorLabelRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛTopologySelectorTermApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySelectorTermApplyConfiguration> WithMatchLabelExpressions(this ж<TopologySelectorTermApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologySelectorLabelRequirementApplyConfiguration valuesʗp) => v1_package.WithMatchLabelExpressions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛTopologySpreadConstraintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithMaxSkew(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMaxSkew⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithTopologyKey(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTopologyKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithWhenUnsatisfiable(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.UnsatisfiableConstraintAction valueʗp) => v1_package.WithWhenUnsatisfiable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithLabelSelector(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithLabelSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithMinDomains(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinDomains⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithNodeAffinityPolicy(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.NodeInclusionPolicy valueʗp) => v1_package.WithNodeAffinityPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithNodeTaintsPolicy(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.NodeInclusionPolicy valueʗp) => v1_package.WithNodeTaintsPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologySpreadConstraintApplyConfiguration> WithMatchLabelKeys(this ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithMatchLabelKeys⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛTypedLocalObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithAPIGroup(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithKind(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithName(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛTypedObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedObjectReferenceApplyConfiguration> WithAPIGroup(this ж<TypedObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedObjectReferenceApplyConfiguration> WithKind(this ж<TypedObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedObjectReferenceApplyConfiguration> WithName(this ж<TypedObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedObjectReferenceApplyConfiguration> WithNamespace(this ж<TypedObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVolumeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithName(this ж<VolumeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithHostPath(this ж<VolumeApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithHostPath⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithEmptyDir(this ж<VolumeApplyConfiguration> Ꮡb, ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithEmptyDir⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithGCEPersistentDisk(this ж<VolumeApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGCEPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithAWSElasticBlockStore(this ж<VolumeApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAWSElasticBlockStore⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithGitRepo(this ж<VolumeApplyConfiguration> Ꮡb, ж<GitRepoVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGitRepo⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithSecret(this ж<VolumeApplyConfiguration> Ꮡb, ж<SecretVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithSecret⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithNFS(this ж<VolumeApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithNFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithISCSI(this ж<VolumeApplyConfiguration> Ꮡb, ж<ISCSIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithISCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithGlusterfs(this ж<VolumeApplyConfiguration> Ꮡb, ж<GlusterfsVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGlusterfs⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithPersistentVolumeClaim(this ж<VolumeApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPersistentVolumeClaim⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithRBD(this ж<VolumeApplyConfiguration> Ꮡb, ж<RBDVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithRBD⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithFlexVolume(this ж<VolumeApplyConfiguration> Ꮡb, ж<FlexVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlexVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithCinder(this ж<VolumeApplyConfiguration> Ꮡb, ж<CinderVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCinder⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithCephFS(this ж<VolumeApplyConfiguration> Ꮡb, ж<CephFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCephFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithFlocker(this ж<VolumeApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlocker⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithDownwardAPI(this ж<VolumeApplyConfiguration> Ꮡb, ж<DownwardAPIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithDownwardAPI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithFC(this ж<VolumeApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFC⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithAzureFile(this ж<VolumeApplyConfiguration> Ꮡb, ж<AzureFileVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureFile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithConfigMap(this ж<VolumeApplyConfiguration> Ꮡb, ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMap⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithVsphereVolume(this ж<VolumeApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithVsphereVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithQuobyte(this ж<VolumeApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithQuobyte⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithAzureDisk(this ж<VolumeApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithPhotonPersistentDisk(this ж<VolumeApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPhotonPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithProjected(this ж<VolumeApplyConfiguration> Ꮡb, ж<ProjectedVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithProjected⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithPortworxVolume(this ж<VolumeApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPortworxVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithScaleIO(this ж<VolumeApplyConfiguration> Ꮡb, ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithScaleIO⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithStorageOS(this ж<VolumeApplyConfiguration> Ꮡb, ж<StorageOSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithStorageOS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithCSI(this ж<VolumeApplyConfiguration> Ꮡb, ж<CSIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithEphemeral(this ж<VolumeApplyConfiguration> Ꮡb, ж<EphemeralVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithEphemeral⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeApplyConfiguration> WithImage(this ж<VolumeApplyConfiguration> Ꮡb, ж<ImageVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithImage⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVolumeDeviceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeDeviceApplyConfiguration> WithName(this ж<VolumeDeviceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeDeviceApplyConfiguration> WithDevicePath(this ж<VolumeDeviceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithDevicePath⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVolumeHealthConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeHealthConditionApplyConfiguration> WithStatus(this ж<VolumeHealthConditionApplyConfiguration> Ꮡb, corev1.VolumeHealthStatusType valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeHealthConditionApplyConfiguration> WithReason(this ж<VolumeHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeHealthConditionApplyConfiguration> WithMessage(this ж<VolumeHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVolumeHealthStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeHealthStatusApplyConfiguration> WithHealthConditions(this ж<VolumeHealthStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeHealthConditionApplyConfiguration valuesʗp) => v1_package.WithHealthConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeHealthStatusApplyConfiguration> WithLastTransitionTime(this ж<VolumeHealthStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVolumeMountApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithName(this ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithReadOnly(this ж<VolumeMountApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithRecursiveReadOnly(this ж<VolumeMountApplyConfiguration> Ꮡb, corev1.RecursiveReadOnlyMode valueʗp) => v1_package.WithRecursiveReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithMountPath(this ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMountPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithSubPath(this ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSubPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithMountPropagation(this ж<VolumeMountApplyConfiguration> Ꮡb, corev1.MountPropagationMode valueʗp) => v1_package.WithMountPropagation⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithSubPathExpr(this ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSubPathExpr⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountApplyConfiguration> WithBindMountOptions(this ж<VolumeMountApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithBindMountOptions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛVolumeMountStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountStatusApplyConfiguration> WithName(this ж<VolumeMountStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountStatusApplyConfiguration> WithMountPath(this ж<VolumeMountStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMountPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountStatusApplyConfiguration> WithReadOnly(this ж<VolumeMountStatusApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountStatusApplyConfiguration> WithRecursiveReadOnly(this ж<VolumeMountStatusApplyConfiguration> Ꮡb, corev1.RecursiveReadOnlyMode valueʗp) => v1_package.WithRecursiveReadOnly⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeMountStatusApplyConfiguration> WithVolumeStatus(this ж<VolumeMountStatusApplyConfiguration> Ꮡb, ж<VolumeStatusApplyConfiguration> Ꮡvalue) => v1_package.WithVolumeStatus⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVolumeNodeAffinityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeNodeAffinityApplyConfiguration> WithRequired(this ж<VolumeNodeAffinityApplyConfiguration> Ꮡb, ж<NodeSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithRequired⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVolumeProjectionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithSecret(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<SecretProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithSecret⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithDownwardAPI(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<DownwardAPIProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithDownwardAPI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithConfigMap(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ConfigMapProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMap⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithServiceAccountToken(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ServiceAccountTokenProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithServiceAccountToken⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithClusterTrustBundle(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithClusterTrustBundle⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeProjectionApplyConfiguration> WithPodCertificate(this ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<PodCertificateProjectionApplyConfiguration> Ꮡvalue) => v1_package.WithPodCertificate⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVolumeResourceRequirementsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeResourceRequirementsApplyConfiguration> WithLimits(this ж<VolumeResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithLimits⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeResourceRequirementsApplyConfiguration> WithRequests(this ж<VolumeResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) => v1_package.WithRequests⁔(Ꮡb, valueʗp);
}
partial class v1ᴛVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithHostPath(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithHostPath⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithEmptyDir(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithEmptyDir⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithGCEPersistentDisk(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGCEPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithAWSElasticBlockStore(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAWSElasticBlockStore⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithGitRepo(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GitRepoVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGitRepo⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithSecret(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<SecretVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithSecret⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithNFS(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithNFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithISCSI(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ISCSIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithISCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithGlusterfs(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GlusterfsVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithGlusterfs⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithPersistentVolumeClaim(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPersistentVolumeClaim⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithRBD(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<RBDVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithRBD⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithFlexVolume(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FlexVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlexVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithCinder(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CinderVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCinder⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithCephFS(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CephFSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCephFS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithFlocker(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFlocker⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithDownwardAPI(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<DownwardAPIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithDownwardAPI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithFC(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithFC⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithAzureFile(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AzureFileVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureFile⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithConfigMap(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithConfigMap⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithVsphereVolume(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithVsphereVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithQuobyte(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithQuobyte⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithAzureDisk(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithAzureDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithPhotonPersistentDisk(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPhotonPersistentDisk⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithProjected(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ProjectedVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithProjected⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithPortworxVolume(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithPortworxVolume⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithScaleIO(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ScaleIOVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithScaleIO⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithStorageOS(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<StorageOSVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithStorageOS⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithCSI(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CSIVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithCSI⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithEphemeral(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<EphemeralVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithEphemeral⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeSourceApplyConfiguration> WithImage(this ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ImageVolumeSourceApplyConfiguration> Ꮡvalue) => v1_package.WithImage⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVolumeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeStatusApplyConfiguration> WithImage(this ж<VolumeStatusApplyConfiguration> Ꮡb, ж<ImageVolumeStatusApplyConfiguration> Ꮡvalue) => v1_package.WithImage⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛVsphereVirtualDiskVolumeSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithVolumePath(this ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithVolumePath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithFSType(this ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFSType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithStoragePolicyName(this ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStoragePolicyName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithStoragePolicyID(this ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithStoragePolicyID⁔(Ꮡb, valueʗp);
}
partial class v1ᴛWeightedPodAffinityTermApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WeightedPodAffinityTermApplyConfiguration> WithWeight(this ж<WeightedPodAffinityTermApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithWeight⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WeightedPodAffinityTermApplyConfiguration> WithPodAffinityTerm(this ж<WeightedPodAffinityTermApplyConfiguration> Ꮡb, ж<PodAffinityTermApplyConfiguration> Ꮡvalue) => v1_package.WithPodAffinityTerm⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛWindowsSecurityContextOptionsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WindowsSecurityContextOptionsApplyConfiguration> WithGMSACredentialSpecName(this ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGMSACredentialSpecName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WindowsSecurityContextOptionsApplyConfiguration> WithGMSACredentialSpec(this ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGMSACredentialSpec⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WindowsSecurityContextOptionsApplyConfiguration> WithRunAsUserName(this ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithRunAsUserName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WindowsSecurityContextOptionsApplyConfiguration> WithHostProcess(this ж<WindowsSecurityContextOptionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithHostProcess⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
