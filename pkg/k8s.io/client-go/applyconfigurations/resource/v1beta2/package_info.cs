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
using corev1 = go.k8s.io.api.core.v1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using resourcev1beta2 = go.k8s.io.api.resource.v1beta2_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.resource.v1beta2_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/allocateddevicestatus.go", "allocateddevicestatus.cs", "ACKKAYKssoKssoKssoKssoKssoKClJSssoKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/allocationresult.go", "allocationresult.cs", "AB1cgqyigqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/capacityrequestpolicy.go", "capacityrequestpolicy.cs", "AB2AAYKssoKssoKUrKKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/capacityrequestpolicyrange.go", "capacityrequestpolicyrange.cs", "AByAAYKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/capacityrequirements.go", "capacityrequirements.cs", "ABx0gq6igpSClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/celdeviceselector.go", "celdeviceselector.cs", "ABjIAYKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/counter.go", "counter.cs", "ABpIgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/counterset.go", "counterset.cs", "ABlagqyygq6igpSClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/device.go", "device.cs", "ACyKAoKssoKuooKUgpSuooKUgpSssoKClJSssoKsooKssoKssoKClJSssoKssoKUrLKClKyygq6igpSClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceallocationconfiguration.go", "deviceallocationconfiguration.cs", "AB5cgqyygqyygpSsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceallocationresult.go", "deviceallocationresult.cs", "ABxQgqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceattribute.go", "deviceattribute.cs", "ACNugqyygqyygqyygqyygqyygpSssoKUrLKClKyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicecapacity.go", "devicecapacity.cs", "ABtkgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceclaim.go", "deviceclaim.cs", "AB5QgqyygoKUlKyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceclaimconfiguration.go", "deviceclaimconfiguration.cs", "ABtMgqyygpSsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceclass.go", "deviceclass.cs", "ACdygoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceclassconfiguration.go", "deviceclassconfiguration.cs", "ABg+gqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceclassspec.go", "deviceclassspec.cs", "AB1ggqyygoKUlKyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceconfiguration.go", "deviceconfiguration.cs", "ABhEgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceconstraint.go", "deviceconstraint.cs", "AB6cAYKssoKUrLKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicecounterconsumption.go", "devicecounterconsumption.cs", "ABx0gqyygq6igpSClKyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicederivedattribute.go", "devicederivedattribute.cs", "AByaAYKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicerequest.go", "devicerequest.cs", "ABx+gqyygqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicerequestallocationresult.go", "devicerequestallocationresult.cs", "ACrYAYKssoKssoKssoKssoKssoKssoKClJSssoKUrLKClKyygq6igpSClKyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/deviceselector.go", "deviceselector.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicesubrequest.go", "devicesubrequest.cs", "ACWSAoKssoKssoKssoKClJSssoKssoKssoKClJSsooKssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetaint.go", "devicetaint.cs", "AB98gqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetaintrule.go", "devicetaintrule.cs", "AChkgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetaintrulespec.go", "devicetaintrulespec.cs", "ABlKgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetaintrulestatus.go", "devicetaintrulestatus.cs", "ABtugqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetaintselector.go", "devicetaintselector.cs", "ABpkgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/devicetoleration.go", "devicetoleration.cs", "AB90gqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/exactdevicerequest.go", "exactdevicerequest.cs", "ACWOAoKssoKssoKClJSssoKssoKssoKssoKClJSsooKssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/networkdevicedata.go", "networkdevicedata.cs", "ABxggqyygqyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/nodeallocatablemapping.go", "nodeallocatablemapping.cs", "AB6AAYKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/nodeallocatableoverhead.go", "nodeallocatableoverhead.cs", "ABtigqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/nodeallocatableresource.go", "nodeallocatableresource.cs", "ABlegqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/opaquedeviceconfiguration.go", "opaquedeviceconfiguration.cs", "ABtmgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaim.go", "resourceclaim.cs", "AChsgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaimconsumerreference.go", "resourceclaimconsumerreference.cs", "AB1cgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaimspec.go", "resourceclaimspec.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaimstatus.go", "resourceclaimstatus.cs", "AB1ygqyigqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaimtemplate.go", "resourceclaimtemplate.cs", "ACdmgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceclaimtemplatespec.go", "resourceclaimtemplatespec.cs", "AB9YgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourcepool.go", "resourcepool.cs", "ABpygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceslice.go", "resourceslice.cs", "ACeKAYKCgoKCAAIUooKCgpSUgoIAAhqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1beta2/resourceslicespec.go", "resourceslicespec.cs", "ACjgAYKssoKsooKssoKsooKssoKssoKClJSssoKssoKClJSssoKssoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.resource;

using static global::go.k8s.io.client_go.applyconfigurations.resource.v1beta2_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸbool = variadic<bool>;
using ꓸꓸꓸint64 = variadic<int64>;
using ꓸꓸꓸresourceꓸQuantity = variadic<global::go.k8s.io.apimachinery.pkg.api.resource_package.Quantity>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1beta2ꓸSkipNodeOperation = variadic<global::go.k8s.io.api.resource.v1beta2_package.SkipNodeOperation>;
using ꓸꓸꓸжAllocatedDeviceStatusApplyConfiguration = variadic<ж<v1beta2_package.AllocatedDeviceStatusApplyConfiguration>>;
using ꓸꓸꓸжCounterSetApplyConfiguration = variadic<ж<v1beta2_package.CounterSetApplyConfiguration>>;
using ꓸꓸꓸжDeviceAllocationConfigurationApplyConfiguration = variadic<ж<v1beta2_package.DeviceAllocationConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceApplyConfiguration = variadic<ж<v1beta2_package.DeviceApplyConfiguration>>;
using ꓸꓸꓸжDeviceClaimConfigurationApplyConfiguration = variadic<ж<v1beta2_package.DeviceClaimConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceClassConfigurationApplyConfiguration = variadic<ж<v1beta2_package.DeviceClassConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceConstraintApplyConfiguration = variadic<ж<v1beta2_package.DeviceConstraintApplyConfiguration>>;
using ꓸꓸꓸжDeviceCounterConsumptionApplyConfiguration = variadic<ж<v1beta2_package.DeviceCounterConsumptionApplyConfiguration>>;
using ꓸꓸꓸжDeviceDerivedAttributeApplyConfiguration = variadic<ж<v1beta2_package.DeviceDerivedAttributeApplyConfiguration>>;
using ꓸꓸꓸжDeviceRequestAllocationResultApplyConfiguration = variadic<ж<v1beta2_package.DeviceRequestAllocationResultApplyConfiguration>>;
using ꓸꓸꓸжDeviceRequestApplyConfiguration = variadic<ж<v1beta2_package.DeviceRequestApplyConfiguration>>;
using ꓸꓸꓸжDeviceSelectorApplyConfiguration = variadic<ж<v1beta2_package.DeviceSelectorApplyConfiguration>>;
using ꓸꓸꓸжDeviceSubRequestApplyConfiguration = variadic<ж<v1beta2_package.DeviceSubRequestApplyConfiguration>>;
using ꓸꓸꓸжDeviceTaintApplyConfiguration = variadic<ж<v1beta2_package.DeviceTaintApplyConfiguration>>;
using ꓸꓸꓸжDeviceTolerationApplyConfiguration = variadic<ж<v1beta2_package.DeviceTolerationApplyConfiguration>>;
using ꓸꓸꓸжResourceClaimConsumerReferenceApplyConfiguration = variadic<ж<v1beta2_package.ResourceClaimConsumerReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1beta2", ImportPath = "k8s.io/client-go/applyconfigurations/resource/v1beta2")]
public static partial class v1beta2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct AllocatedDeviceStatusApplyConfiguration {}
    public partial struct AllocationResultApplyConfiguration {}
    public partial struct CELDeviceSelectorApplyConfiguration {}
    public partial struct CapacityRequestPolicyApplyConfiguration {}
    public partial struct CapacityRequestPolicyRangeApplyConfiguration {}
    public partial struct CapacityRequirementsApplyConfiguration {}
    public partial struct CounterApplyConfiguration {}
    public partial struct CounterSetApplyConfiguration {}
    public partial struct DeviceAllocationConfigurationApplyConfiguration {}
    public partial struct DeviceAllocationResultApplyConfiguration {}
    public partial struct DeviceApplyConfiguration {}
    public partial struct DeviceAttributeApplyConfiguration {}
    public partial struct DeviceCapacityApplyConfiguration {}
    public partial struct DeviceClaimApplyConfiguration {}
    public partial struct DeviceClaimConfigurationApplyConfiguration {}
    public partial struct DeviceClassApplyConfiguration {}
    public partial struct DeviceClassConfigurationApplyConfiguration {}
    public partial struct DeviceClassSpecApplyConfiguration {}
    public partial struct DeviceConfigurationApplyConfiguration {}
    public partial struct DeviceConstraintApplyConfiguration {}
    public partial struct DeviceCounterConsumptionApplyConfiguration {}
    public partial struct DeviceDerivedAttributeApplyConfiguration {}
    public partial struct DeviceRequestAllocationResultApplyConfiguration {}
    public partial struct DeviceRequestApplyConfiguration {}
    public partial struct DeviceSelectorApplyConfiguration {}
    public partial struct DeviceSubRequestApplyConfiguration {}
    public partial struct DeviceTaintApplyConfiguration {}
    public partial struct DeviceTaintRuleApplyConfiguration {}
    public partial struct DeviceTaintRuleSpecApplyConfiguration {}
    public partial struct DeviceTaintRuleStatusApplyConfiguration {}
    public partial struct DeviceTaintSelectorApplyConfiguration {}
    public partial struct DeviceTolerationApplyConfiguration {}
    public partial struct ExactDeviceRequestApplyConfiguration {}
    public partial struct NetworkDeviceDataApplyConfiguration {}
    public partial struct NodeAllocatableMappingApplyConfiguration {}
    public partial struct NodeAllocatableOverheadApplyConfiguration {}
    public partial struct NodeAllocatableResourceApplyConfiguration {}
    public partial struct OpaqueDeviceConfigurationApplyConfiguration {}
    public partial struct ResourceClaimApplyConfiguration {}
    public partial struct ResourceClaimConsumerReferenceApplyConfiguration {}
    public partial struct ResourceClaimSpecApplyConfiguration {}
    public partial struct ResourceClaimStatusApplyConfiguration {}
    public partial struct ResourceClaimTemplateApplyConfiguration {}
    public partial struct ResourceClaimTemplateSpecApplyConfiguration {}
    public partial struct ResourcePoolApplyConfiguration {}
    public partial struct ResourceSliceApplyConfiguration {}
    public partial struct ResourceSliceSpecApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1beta2() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1beta2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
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
[GoMethodHost(typeof(v1beta2_package.AllocatedDeviceStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛAllocatedDeviceStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.AllocationResultApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛAllocationResultApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CELDeviceSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCELDeviceSelectorApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CapacityRequestPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequestPolicyApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CapacityRequestPolicyRangeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequestPolicyRangeApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CapacityRequirementsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequirementsApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CounterApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCounterApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.CounterSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCounterSetApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceAllocationConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAllocationConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceAllocationResultApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAllocationResultApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceAttributeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAttributeApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceCapacityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceCapacityApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClaimApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClaimConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClaimConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClassApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClassConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClassSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceConstraintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceConstraintApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceCounterConsumptionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceCounterConsumptionApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceDerivedAttributeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceDerivedAttributeApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceRequestAllocationResultApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceRequestAllocationResultApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceRequestApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceSelectorApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceSubRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceSubRequestApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintSelectorApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceTolerationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTolerationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ExactDeviceRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛExactDeviceRequestApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.NetworkDeviceDataApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNetworkDeviceDataApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableMappingApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableMappingApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableOverheadApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableOverheadApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableResourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableResourceApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.OpaqueDeviceConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛOpaqueDeviceConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimConsumerReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimConsumerReferenceApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimTemplateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimTemplateApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimTemplateSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimTemplateSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourcePoolApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourcePoolApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceSliceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceSliceApplyConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceSliceSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceSliceSpecApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛAllocatedDeviceStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithDriver(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithPool(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithDevice(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDevice⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithShareID(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithShareID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithConditions(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1beta2_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithData(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, runtime.RawExtension valueʗp) => v1beta2_package.WithData⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatusApplyConfiguration> WithNetworkData(this ж<AllocatedDeviceStatusApplyConfiguration> Ꮡb, ж<NetworkDeviceDataApplyConfiguration> Ꮡvalue) => v1beta2_package.WithNetworkData⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛAllocationResultApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocationResultApplyConfiguration> WithDevices(this ж<AllocationResultApplyConfiguration> Ꮡb, ж<DeviceAllocationResultApplyConfiguration> Ꮡvalue) => v1beta2_package.WithDevices⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocationResultApplyConfiguration> WithNodeSelector(this ж<AllocationResultApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.NodeSelectorApplyConfiguration> Ꮡvalue) => v1beta2_package.WithNodeSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocationResultApplyConfiguration> WithAllocationTimestamp(this ж<AllocationResultApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithAllocationTimestamp⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛCELDeviceSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CELDeviceSelectorApplyConfiguration> WithExpression(this ж<CELDeviceSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛCapacityRequestPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyApplyConfiguration> WithDefault(this ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithDefault⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyApplyConfiguration> WithValidValues(this ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸresourceꓸQuantity valuesʗp) => v1beta2_package.WithValidValues⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyApplyConfiguration> WithValidRange(this ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡvalue) => v1beta2_package.WithValidRange⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛCapacityRequestPolicyRangeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyRangeApplyConfiguration> WithMin(this ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithMin⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyRangeApplyConfiguration> WithMax(this ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithMax⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyRangeApplyConfiguration> WithStep(this ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithStep⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛCapacityRequirementsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequirementsApplyConfiguration> WithRequests(this ж<CapacityRequirementsApplyConfiguration> Ꮡb, map<resourcev1beta2.QualifiedName, resource.Quantity> entries) => v1beta2_package.WithRequests⁔(Ꮡb, entries);
}
partial class v1beta2ᴛCounterApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CounterApplyConfiguration> WithValue(this ж<CounterApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithValue⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛCounterSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CounterSetApplyConfiguration> WithName(this ж<CounterSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CounterSetApplyConfiguration> WithCounters(this ж<CounterSetApplyConfiguration> Ꮡb, map<@string, CounterApplyConfiguration> entries) => v1beta2_package.WithCounters⁔(Ꮡb, entries);
}
partial class v1beta2ᴛDeviceAllocationConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationConfigurationApplyConfiguration> WithSource(this ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, resourcev1beta2.AllocationConfigSource valueʗp) => v1beta2_package.WithSource⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationConfigurationApplyConfiguration> WithRequests(this ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithRequests⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationConfigurationApplyConfiguration> WithOpaque(this ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithOpaque⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceAllocationResultApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationResultApplyConfiguration> WithResults(this ж<DeviceAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceRequestAllocationResultApplyConfiguration valuesʗp) => v1beta2_package.WithResults⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationResultApplyConfiguration> WithConfig(this ж<DeviceAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceAllocationConfigurationApplyConfiguration valuesʗp) => v1beta2_package.WithConfig⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithName(this ж<DeviceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithAttributes(this ж<DeviceApplyConfiguration> Ꮡb, map<resourcev1beta2.QualifiedName, DeviceAttributeApplyConfiguration> entries) => v1beta2_package.WithAttributes⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithCapacity(this ж<DeviceApplyConfiguration> Ꮡb, map<resourcev1beta2.QualifiedName, DeviceCapacityApplyConfiguration> entries) => v1beta2_package.WithCapacity⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithConsumesCounters(this ж<DeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceCounterConsumptionApplyConfiguration valuesʗp) => v1beta2_package.WithConsumesCounters⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithNodeName(this ж<DeviceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithNodeSelector(this ж<DeviceApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.NodeSelectorApplyConfiguration> Ꮡvalue) => v1beta2_package.WithNodeSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithAllNodes(this ж<DeviceApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithAllNodes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithTaints(this ж<DeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTaintApplyConfiguration valuesʗp) => v1beta2_package.WithTaints⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithBindsToNode(this ж<DeviceApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithBindsToNode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithBindingConditions(this ж<DeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithBindingConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithBindingFailureConditions(this ж<DeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithBindingFailureConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithAllowMultipleAllocations(this ж<DeviceApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithAllowMultipleAllocations⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceApplyConfiguration> WithNodeAllocatableResources(this ж<DeviceApplyConfiguration> Ꮡb, map<corev1.ResourceName, NodeAllocatableResourceApplyConfiguration> entries) => v1beta2_package.WithNodeAllocatableResources⁔(Ꮡb, entries);
}
partial class v1beta2ᴛDeviceAttributeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithIntValue(this ж<DeviceAttributeApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithIntValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithBoolValue(this ж<DeviceAttributeApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithBoolValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithStringValue(this ж<DeviceAttributeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithStringValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithVersionValue(this ж<DeviceAttributeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithVersionValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithIntValues(this ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) => v1beta2_package.WithIntValues⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithBoolValues(this ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸbool valuesʗp) => v1beta2_package.WithBoolValues⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithStringValues(this ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithStringValues⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttributeApplyConfiguration> WithVersionValues(this ж<DeviceAttributeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithVersionValues⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceCapacityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCapacityApplyConfiguration> WithValue(this ж<DeviceCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCapacityApplyConfiguration> WithRequestPolicy(this ж<DeviceCapacityApplyConfiguration> Ꮡb, ж<CapacityRequestPolicyApplyConfiguration> Ꮡvalue) => v1beta2_package.WithRequestPolicy⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimApplyConfiguration> WithRequests(this ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceRequestApplyConfiguration valuesʗp) => v1beta2_package.WithRequests⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimApplyConfiguration> WithConstraints(this ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceConstraintApplyConfiguration valuesʗp) => v1beta2_package.WithConstraints⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimApplyConfiguration> WithConfig(this ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceClaimConfigurationApplyConfiguration valuesʗp) => v1beta2_package.WithConfig⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceClaimConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimConfigurationApplyConfiguration> WithRequests(this ж<DeviceClaimConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithRequests⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimConfigurationApplyConfiguration> WithOpaque(this ж<DeviceClaimConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithOpaque⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceClassApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeviceClassApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithKind(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithAPIVersion(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithName(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithGenerateName(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithNamespace(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithUID(this ж<DeviceClassApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithResourceVersion(this ж<DeviceClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithGeneration(this ж<DeviceClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithCreationTimestamp(this ж<DeviceClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithDeletionTimestamp(this ж<DeviceClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DeviceClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithLabels(this ж<DeviceClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithAnnotations(this ж<DeviceClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithOwnerReferences(this ж<DeviceClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithFinalizers(this ж<DeviceClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DeviceClassApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassApplyConfiguration> WithSpec(this ж<DeviceClassApplyConfiguration> Ꮡb, ж<DeviceClassSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeviceClassApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeviceClassApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DeviceClassApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DeviceClassApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛDeviceClassConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassConfigurationApplyConfiguration> WithOpaque(this ж<DeviceClassConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithOpaque⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceClassSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassSpecApplyConfiguration> WithSelectors(this ж<DeviceClassSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSelectorApplyConfiguration valuesʗp) => v1beta2_package.WithSelectors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassSpecApplyConfiguration> WithConfig(this ж<DeviceClassSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceClassConfigurationApplyConfiguration valuesʗp) => v1beta2_package.WithConfig⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassSpecApplyConfiguration> WithExtendedResourceName(this ж<DeviceClassSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithExtendedResourceName⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛDeviceConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConfigurationApplyConfiguration> WithOpaque(this ж<DeviceConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡvalue) => v1beta2_package.WithOpaque⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceConstraintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConstraintApplyConfiguration> WithRequests(this ж<DeviceConstraintApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithRequests⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConstraintApplyConfiguration> WithMatchAttribute(this ж<DeviceConstraintApplyConfiguration> Ꮡb, resourcev1beta2.FullyQualifiedName valueʗp) => v1beta2_package.WithMatchAttribute⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConstraintApplyConfiguration> WithDistinctAttribute(this ж<DeviceConstraintApplyConfiguration> Ꮡb, resourcev1beta2.FullyQualifiedName valueʗp) => v1beta2_package.WithDistinctAttribute⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛDeviceCounterConsumptionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCounterConsumptionApplyConfiguration> WithCounterSet(this ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithCounterSet⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCounterConsumptionApplyConfiguration> WithCounters(this ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, map<@string, CounterApplyConfiguration> entries) => v1beta2_package.WithCounters⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCounterConsumptionApplyConfiguration> WithCompatibilityGroups(this ж<DeviceCounterConsumptionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithCompatibilityGroups⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceDerivedAttributeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceDerivedAttributeApplyConfiguration> WithName(this ж<DeviceDerivedAttributeApplyConfiguration> Ꮡb, resourcev1beta2.FullyQualifiedName valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceDerivedAttributeApplyConfiguration> WithExpression(this ж<DeviceDerivedAttributeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithExpression⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛDeviceRequestAllocationResultApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithRequest(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithRequest⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithDriver(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithPool(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithDevice(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDevice⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithAdminAccess(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithAdminAccess⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithTolerations(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTolerationApplyConfiguration valuesʗp) => v1beta2_package.WithTolerations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithBindingConditions(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithBindingConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithBindingFailureConditions(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithBindingFailureConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithShareID(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithShareID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithConsumedCapacity(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, map<resourcev1beta2.QualifiedName, resource.Quantity> entries) => v1beta2_package.WithConsumedCapacity⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResultApplyConfiguration> WithSkipNodeOperations(this ж<DeviceRequestAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta2ꓸSkipNodeOperation valuesʗp) => v1beta2_package.WithSkipNodeOperations⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestApplyConfiguration> WithName(this ж<DeviceRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestApplyConfiguration> WithExactly(this ж<DeviceRequestApplyConfiguration> Ꮡb, ж<ExactDeviceRequestApplyConfiguration> Ꮡvalue) => v1beta2_package.WithExactly⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestApplyConfiguration> WithFirstAvailable(this ж<DeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSubRequestApplyConfiguration valuesʗp) => v1beta2_package.WithFirstAvailable⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSelectorApplyConfiguration> WithCEL(this ж<DeviceSelectorApplyConfiguration> Ꮡb, ж<CELDeviceSelectorApplyConfiguration> Ꮡvalue) => v1beta2_package.WithCEL⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceSubRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithName(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithDeviceClassName(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDeviceClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithSelectors(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSelectorApplyConfiguration valuesʗp) => v1beta2_package.WithSelectors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithAllocationMode(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, resourcev1beta2.DeviceAllocationMode valueʗp) => v1beta2_package.WithAllocationMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithCount(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithTolerations(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTolerationApplyConfiguration valuesʗp) => v1beta2_package.WithTolerations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithCapacity(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, ж<CapacityRequirementsApplyConfiguration> Ꮡvalue) => v1beta2_package.WithCapacity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequestApplyConfiguration> WithDerivedAttributes(this ж<DeviceSubRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceDerivedAttributeApplyConfiguration valuesʗp) => v1beta2_package.WithDerivedAttributes⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceTaintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithKey(this ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithValue(this ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithEffect(this ж<DeviceTaintApplyConfiguration> Ꮡb, resourcev1beta2.DeviceTaintEffect valueʗp) => v1beta2_package.WithEffect⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithTimeAdded(this ж<DeviceTaintApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1beta2_package.WithTimeAdded⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛDeviceTaintRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeviceTaintRuleApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithKind(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithAPIVersion(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithName(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithGenerateName(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithNamespace(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithUID(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithResourceVersion(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithGeneration(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithCreationTimestamp(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithDeletionTimestamp(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithLabels(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithAnnotations(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithOwnerReferences(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithFinalizers(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DeviceTaintRuleApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithSpec(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithStatus(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleStatusApplyConfiguration> Ꮡvalue) => v1beta2_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeviceTaintRuleApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeviceTaintRuleApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DeviceTaintRuleApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DeviceTaintRuleApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛDeviceTaintRuleSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpecApplyConfiguration> WithDeviceSelector(this ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintSelectorApplyConfiguration> Ꮡvalue) => v1beta2_package.WithDeviceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpecApplyConfiguration> WithTaint(this ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintApplyConfiguration> Ꮡvalue) => v1beta2_package.WithTaint⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛDeviceTaintRuleStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleStatusApplyConfiguration> WithConditions(this ж<DeviceTaintRuleStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1beta2_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛDeviceTaintSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithDriver(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithPool(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithDevice(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDevice⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛDeviceTolerationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTolerationApplyConfiguration> WithKey(this ж<DeviceTolerationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTolerationApplyConfiguration> WithOperator(this ж<DeviceTolerationApplyConfiguration> Ꮡb, resourcev1beta2.DeviceTolerationOperator valueʗp) => v1beta2_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTolerationApplyConfiguration> WithValue(this ж<DeviceTolerationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTolerationApplyConfiguration> WithEffect(this ж<DeviceTolerationApplyConfiguration> Ꮡb, resourcev1beta2.DeviceTaintEffect valueʗp) => v1beta2_package.WithEffect⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTolerationApplyConfiguration> WithTolerationSeconds(this ж<DeviceTolerationApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithTolerationSeconds⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛExactDeviceRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithDeviceClassName(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDeviceClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithSelectors(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSelectorApplyConfiguration valuesʗp) => v1beta2_package.WithSelectors⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithAllocationMode(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, resourcev1beta2.DeviceAllocationMode valueʗp) => v1beta2_package.WithAllocationMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithCount(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithAdminAccess(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithAdminAccess⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithTolerations(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTolerationApplyConfiguration valuesʗp) => v1beta2_package.WithTolerations⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithCapacity(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, ж<CapacityRequirementsApplyConfiguration> Ꮡvalue) => v1beta2_package.WithCapacity⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequestApplyConfiguration> WithDerivedAttributes(this ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceDerivedAttributeApplyConfiguration valuesʗp) => v1beta2_package.WithDerivedAttributes⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛNetworkDeviceDataApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkDeviceDataApplyConfiguration> WithInterfaceName(this ж<NetworkDeviceDataApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithInterfaceName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkDeviceDataApplyConfiguration> WithIPs(this ж<NetworkDeviceDataApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithIPs⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkDeviceDataApplyConfiguration> WithHardwareAddress(this ж<NetworkDeviceDataApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithHardwareAddress⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛNodeAllocatableMappingApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMappingApplyConfiguration> WithCapacityKey(this ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resourcev1beta2.QualifiedName valueʗp) => v1beta2_package.WithCapacityKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMappingApplyConfiguration> WithCapacityMultiplier(this ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithCapacityMultiplier⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMappingApplyConfiguration> WithDeviceMultiplier(this ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithDeviceMultiplier⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛNodeAllocatableOverheadApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverheadApplyConfiguration> WithPerPod(this ж<NodeAllocatableOverheadApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithPerPod⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverheadApplyConfiguration> WithPerContainer(this ж<NodeAllocatableOverheadApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta2_package.WithPerContainer⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛNodeAllocatableResourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceApplyConfiguration> WithMapping(this ж<NodeAllocatableResourceApplyConfiguration> Ꮡb, ж<NodeAllocatableMappingApplyConfiguration> Ꮡvalue) => v1beta2_package.WithMapping⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResourceApplyConfiguration> WithOverhead(this ж<NodeAllocatableResourceApplyConfiguration> Ꮡb, ж<NodeAllocatableOverheadApplyConfiguration> Ꮡvalue) => v1beta2_package.WithOverhead⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛOpaqueDeviceConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OpaqueDeviceConfigurationApplyConfiguration> WithDriver(this ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OpaqueDeviceConfigurationApplyConfiguration> WithParameters(this ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡb, runtime.RawExtension valueʗp) => v1beta2_package.WithParameters⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛResourceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ResourceClaimApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithKind(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithAPIVersion(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithName(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithGenerateName(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithNamespace(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithUID(this ж<ResourceClaimApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithResourceVersion(this ж<ResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithGeneration(this ж<ResourceClaimApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithCreationTimestamp(this ж<ResourceClaimApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithDeletionTimestamp(this ж<ResourceClaimApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourceClaimApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithLabels(this ж<ResourceClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithAnnotations(this ж<ResourceClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithOwnerReferences(this ж<ResourceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithFinalizers(this ж<ResourceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourceClaimApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithSpec(this ж<ResourceClaimApplyConfiguration> Ꮡb, ж<ResourceClaimSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimApplyConfiguration> WithStatus(this ж<ResourceClaimApplyConfiguration> Ꮡb, ж<ResourceClaimStatusApplyConfiguration> Ꮡvalue) => v1beta2_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ResourceClaimApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ResourceClaimApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourceClaimApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourceClaimApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛResourceClaimConsumerReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithAPIGroup(this ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithResource(this ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResource⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithName(this ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithUID(this ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛResourceClaimSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimSpecApplyConfiguration> WithDevices(this ж<ResourceClaimSpecApplyConfiguration> Ꮡb, ж<DeviceClaimApplyConfiguration> Ꮡvalue) => v1beta2_package.WithDevices⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta2ᴛResourceClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimStatusApplyConfiguration> WithAllocation(this ж<ResourceClaimStatusApplyConfiguration> Ꮡb, ж<AllocationResultApplyConfiguration> Ꮡvalue) => v1beta2_package.WithAllocation⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimStatusApplyConfiguration> WithReservedFor(this ж<ResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceClaimConsumerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithReservedFor⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimStatusApplyConfiguration> WithDevices(this ж<ResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжAllocatedDeviceStatusApplyConfiguration valuesʗp) => v1beta2_package.WithDevices⁔(Ꮡb, valuesʗp);
}
partial class v1beta2ᴛResourceClaimTemplateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithKind(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithAPIVersion(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithName(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithGenerateName(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithNamespace(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithUID(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithResourceVersion(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithGeneration(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithCreationTimestamp(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithDeletionTimestamp(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithLabels(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithAnnotations(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithOwnerReferences(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithFinalizers(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateApplyConfiguration> WithSpec(this ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourceClaimTemplateApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛResourceClaimTemplateSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithName(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithGenerateName(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithNamespace(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithUID(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithResourceVersion(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithGeneration(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithCreationTimestamp(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithDeletionTimestamp(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithLabels(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithAnnotations(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithOwnerReferences(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithFinalizers(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourceClaimTemplateSpecApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpecApplyConfiguration> WithSpec(this ж<ResourceClaimTemplateSpecApplyConfiguration> Ꮡb, ж<ResourceClaimSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourceClaimTemplateSpecApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourceClaimTemplateSpecApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛResourcePoolApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolApplyConfiguration> WithName(this ж<ResourcePoolApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolApplyConfiguration> WithGeneration(this ж<ResourcePoolApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolApplyConfiguration> WithResourceSliceCount(this ж<ResourcePoolApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithResourceSliceCount⁔(Ꮡb, valueʗp);
}
partial class v1beta2ᴛResourceSliceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ResourceSliceApplyConfiguration b) => v1beta2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithKind(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithAPIVersion(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithName(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithGenerateName(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithNamespace(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithUID(this ж<ResourceSliceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithResourceVersion(this ж<ResourceSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithGeneration(this ж<ResourceSliceApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithCreationTimestamp(this ж<ResourceSliceApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithDeletionTimestamp(this ж<ResourceSliceApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourceSliceApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithLabels(this ж<ResourceSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithAnnotations(this ж<ResourceSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithOwnerReferences(this ж<ResourceSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithFinalizers(this ж<ResourceSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourceSliceApplyConfiguration b) => v1beta2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceApplyConfiguration> WithSpec(this ж<ResourceSliceApplyConfiguration> Ꮡb, ж<ResourceSliceSpecApplyConfiguration> Ꮡvalue) => v1beta2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ResourceSliceApplyConfiguration b) => v1beta2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ResourceSliceApplyConfiguration b) => v1beta2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourceSliceApplyConfiguration b) => v1beta2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourceSliceApplyConfiguration b) => v1beta2_package.GetNamespace⁔(ref b);
}
partial class v1beta2ᴛResourceSliceSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithDriver(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithPool(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, ж<ResourcePoolApplyConfiguration> Ꮡvalue) => v1beta2_package.WithPool⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithNodeName(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta2_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithNodeSelector(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.NodeSelectorApplyConfiguration> Ꮡvalue) => v1beta2_package.WithNodeSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithAllNodes(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithAllNodes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithDevices(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceApplyConfiguration valuesʗp) => v1beta2_package.WithDevices⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithPerDeviceNodeSelection(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta2_package.WithPerDeviceNodeSelection⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithSharedCounters(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжCounterSetApplyConfiguration valuesʗp) => v1beta2_package.WithSharedCounters⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithPartitionTypeAttribute(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, resourcev1beta2.FullyQualifiedName valueʗp) => v1beta2_package.WithPartitionTypeAttribute⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpecApplyConfiguration> WithSkipNodeOperations(this ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta2ꓸSkipNodeOperation valuesʗp) => v1beta2_package.WithSkipNodeOperations⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
