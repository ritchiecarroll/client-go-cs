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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.resource.v1_package;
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
[assembly: GoImplement<DeviceClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeviceClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeviceTaint, fmt_package.Stringer>]
[assembly: GoImplement<DeviceTaintRule, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeviceTaintRuleList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceClaim, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceClaimList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceClaimTemplate, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceClaimTemplateList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceSlice, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ResourceSliceList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(AllocatedDeviceStatus))]
[assembly: GoFieldAccess(typeof(AllocationResult))]
[assembly: GoFieldAccess(typeof(CapacityRequestPolicy))]
[assembly: GoFieldAccess(typeof(CapacityRequestPolicyRange))]
[assembly: GoFieldAccess(typeof(CapacityRequirements))]
[assembly: GoFieldAccess(typeof(CounterSet))]
[assembly: GoFieldAccess(typeof(Device))]
[assembly: GoFieldAccess(typeof(DeviceAllocationConfiguration))]
[assembly: GoFieldAccess(typeof(DeviceAllocationResult))]
[assembly: GoFieldAccess(typeof(DeviceAttribute))]
[assembly: GoFieldAccess(typeof(DeviceCapacity))]
[assembly: GoFieldAccess(typeof(DeviceClaim))]
[assembly: GoFieldAccess(typeof(DeviceClaimConfiguration))]
[assembly: GoFieldAccess(typeof(DeviceClass))]
[assembly: GoFieldAccess(typeof(DeviceClassConfiguration))]
[assembly: GoFieldAccess(typeof(DeviceClassList))]
[assembly: GoFieldAccess(typeof(DeviceClassSpec))]
[assembly: GoFieldAccess(typeof(DeviceConfiguration))]
[assembly: GoFieldAccess(typeof(DeviceConstraint))]
[assembly: GoFieldAccess(typeof(DeviceCounterConsumption))]
[assembly: GoFieldAccess(typeof(DeviceDerivedAttribute))]
[assembly: GoFieldAccess(typeof(DeviceRequest))]
[assembly: GoFieldAccess(typeof(DeviceRequestAllocationResult))]
[assembly: GoFieldAccess(typeof(DeviceSelector))]
[assembly: GoFieldAccess(typeof(DeviceSubRequest))]
[assembly: GoFieldAccess(typeof(DeviceTaint))]
[assembly: GoFieldAccess(typeof(DeviceTaintRule))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleList))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleSpec))]
[assembly: GoFieldAccess(typeof(DeviceTaintRuleStatus))]
[assembly: GoFieldAccess(typeof(DeviceTaintSelector))]
[assembly: GoFieldAccess(typeof(DeviceToleration))]
[assembly: GoFieldAccess(typeof(ExactDeviceRequest))]
[assembly: GoFieldAccess(typeof(NetworkDeviceData))]
[assembly: GoFieldAccess(typeof(NodeAllocatableMapping))]
[assembly: GoFieldAccess(typeof(NodeAllocatableOverhead))]
[assembly: GoFieldAccess(typeof(NodeAllocatableResource))]
[assembly: GoFieldAccess(typeof(OpaqueDeviceConfiguration))]
[assembly: GoFieldAccess(typeof(ResourceClaim))]
[assembly: GoFieldAccess(typeof(ResourceClaimConsumerReference))]
[assembly: GoFieldAccess(typeof(ResourceClaimList))]
[assembly: GoFieldAccess(typeof(ResourceClaimSpec))]
[assembly: GoFieldAccess(typeof(ResourceClaimStatus))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplate))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplateList))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplateSpec))]
[assembly: GoFieldAccess(typeof(ResourceSlice))]
[assembly: GoFieldAccess(typeof(ResourceSliceList))]
[assembly: GoFieldAccess(typeof(ResourceSliceSpec))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Condition))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/devicetaint.go", "devicetaint.cs", "ABYqloKCgpSUgpQ=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/generated.pb.go", "generated.pb.cs", "ACZSlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKUgpSClIKCgoKUgpSClIKCgoKClIKUgqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKUgpSCpoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKCgoKUgpSCgoKCgoKCgoKmprKCgoKClKaCgqaCgoKCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgpSCgoKCgoKClIKUgoKCgoKCgoKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgpSCgoKCgoKClIKUgoKCgoKCgoKCpoKCgpSUgpSCgoKCgoKmgoKCgoKCpoKCgpSUgpSCgoKCgpSClIKmgoKClJSClIKCgoKUgpSClIKCgoKClIKCgoKClIKUgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCpoKCgoKUlIKmgoKCgqaCgoKCgpSCgoKCgpSCgoKUlIKUgoKClKaygoKCgpSmgoKmooKCgoKCgoKClIKUgpSCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgoKmprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKUgqaCgoKCgpSClIKmpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgpSCgoKCgoKmpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKClIKCgoKCgoKUgpSCgoKCgoKCgoKmgoKCgoKUgoKCgoKCpoKCgoKCgqaCgoKCgpSClIKmgoKClJSClIKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgpSClIKUgoKCgoKUgpSCpoKCgoKCgoKCgoKCgoKUgpSCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgpSCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgpSClIKmgoKClJSClIKCgoKCgoKCgoKCgoKUgpSCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgpSClIKCgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKUgpSClKaygoKCgpSmgoKmgoKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgoKCgpSCgoKCgpSClIKmgoKClJSClIKCgoKClIKUgqaCgoKUlIKUgoKCgpSClIKUgoKCgoKUgoKClIKUgoKCgoKCgqaCgoKCgoKUgpSygpSCgoKCgoKCgoKygqaCgpSCgpSCgpSmsoKUgoKCgoKClIKClKaygpSCgoKCprKClIKCgoKUgrKCpoKClKaygpSCgoKClIKClIKClKaygpSCgoKygoKCgqamooKUgoKCgqaygpSCgoKCgrKCgoKCpqaygpSCgoKCgrKCgoKCpoKygoKCgqaCsoKmgoKUgoKUgpSCsoKmgpSCgoKmgoKCpoKUgrKCgoKCpqaygpSCgoKCgoKCpoKCprKClIKCgrKCpoKygqamsoKUgoKClIKUgoKUgoKUgoKmgpSCgoKmgoKCpqaygpSCgoKCgoKUprKClIKCgrKCpoKygqaCsoKmprKClIKCgoKCpoKCpqKClIKCgoKCgqaigpSCgoKCprKClIKCgoKCsoKmprKClIKCgrKCpoKygqaCgpSmsoKUgoKCgpSmsoKUgoKCgoKmgoKUgoKUprKClIKCgoKCsoKCgoKmgoKCpqaygpSCgoKCgoKmsoKUgoKCgoKClIKygqamsoKUgoKCgoKCgoKCgoKUgrKCpoKCgqaCgoKmgoKUgrKCgoKCpoKCgqamsoKUgoKCgpSmsoKUgoKCgoKCgrKCpoKCgoKygqaCgpSCsoKmprKClIKCgoKCgoKCgoKUpqKClIKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKmsoKUgoKCsoKmprKClIKCgoKUgoKUgoKUprKClIKCgoKCgoKCgoKClKaygpSCgoKCgrKCpoKCgoKUgrKCpoKClIKygqamsoKUgoKCgoKCgqaCgqaygpSCgoKClIKClIKClKaygpSCgoKClIKClKaygpSCgoKClIKClKaygpSCgoKCgoKmooKUgoKCgoKCgoKmsoKUgoKCgoKCgoKCgqaygpSCgoKCgrKCpqaigpSCgoKCprKClIKCgoKUgrKCpoKygqamooKUgoKCgoKCprKClIKCgoKCsoKmpqKClIKCgoKCgqaygpSCgoKCgoKmooKUgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKCgoKClIKClIKUgrKCpoKUgrKCpoKClIKCgqamgpSClKKClIKClIIACRSUooKU3JSigpS4lKKClIKClILclKKClNyUooKUgoKUgoKClIK4lKKClLiUooKUgoKUgoKClILKlKKClIKylIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCAA8glKKClNyUooKUgrKUgoKylILKlKKClAAKFpSigpTKlKKClIKylIKCspSCgrKUgtyUooKUypSigpTKlIKClLiUooKUgrKUgsqUooKUgrKUgoKylILclKKClLiUooKU3JSigpSCgpSCgoKUgtyUooKUypSigpSCspSC3JSigpSCspSCgoKUgoKClIIADRyUooKUuJSigpSCspSCgrKUgoKylIIAChaUooKU3JSigpSCspSCypSigpTKlKKClIKClIK4lKKClNyUooKUAAcQlKKClIKylIKCspSCgrKUggAKFpSigpTclKKClNyUooKUypSigpTKlKKClMqUooKU3JSigpTulKKClIKylILKlIKClLiUooKUgrKUgoKylILclKKClMqUooKUgrKUgsqUooKUypSigpTclKKClMqUooKUgrKUgsqUooKUgrKUgoKylIIADBqUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgpSUgoKClIKUgpSmgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgpSUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgpSCgpSClIKCgoKmgoKUgoKCgpSClIKCgoKmpsaCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgpSCgpSClIKCgpSCgoKClIKUgoKCgqamxoKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClIKCgoKCgoKUgpSCgoKCpoKCgoKClIKUgoKCgqaCgpSCgpSClIKCgoKCgpSClIKCgoKmgpSCgpSClIKClJSCgoKUgpSClKaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "4764=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/5,Replace/1/2/5,String/1/1/6,Replace/2/2/6,valueToStringGenerated/1/1/7;4782=String/1/1/1,Replace/1/4/1,Replace/2/4/1,Sprintf/1/2/2,Replace/3/4/2,Sprintf/2/2/3,Replace/4/4/3;4796=Sprintf/1/1/1;4813=Sprintf/1/1/1,Replace/1/2/1,String/1/1/3,Replace/2/2/3;4827=Sprintf/1/3/1,Replace/1/3/1,Sprintf/2/3/2,Replace/2/3/2,Sprintf/3/3/3,Replace/3/3/3;4863=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;4885=Sprintf/1/1/1;4941=Sprintf/1/4/1,valueToStringGenerated/1/4/5,Sprintf/2/4/6,Replace/1/1/6,valueToStringGenerated/2/4/7,valueToStringGenerated/3/4/9,Sprintf/3/4/10,Sprintf/4/4/11,valueToStringGenerated/4/4/12;4965=Sprintf/1/2/1,Sprintf/2/2/2,String/1/1/3,Replace/1/2/3,Replace/2/2/3;5008=valueToStringGenerated/1/4/1,valueToStringGenerated/2/4/2,valueToStringGenerated/3/4/3,valueToStringGenerated/4/4/4,Sprintf/1/4/5,Sprintf/2/4/6,Sprintf/3/4/7,Sprintf/4/4/8;5027=Sprintf/1/1/1,Replace/1/3/1,Replace/2/3/1,String/1/1/2,Replace/3/3/2;5078=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2;5091=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5102=String/1/1/1,Replace/1/2/1,Replace/2/2/1;5122=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5151=valueToStringGenerated/1/1/3;5165=String/1/1/1,Replace/1/1/1;5177=Sprintf/1/1/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3;5201=Sprintf/1/2/1,Sprintf/2/2/3;5215=Sprintf/1/2/1,Sprintf/2/2/2;5236=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;5268=Sprintf/1/7/1,Sprintf/2/7/2,Sprintf/3/7/3,Sprintf/4/7/4,valueToStringGenerated/1/2/5,Sprintf/5/7/7,Sprintf/6/7/8,valueToStringGenerated/2/2/9,Sprintf/7/7/11;5290=String/1/1/1,Replace/1/1/1;5326=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/4,Sprintf/4/4/5,String/1/1/7,Replace/1/1/7;5345=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;5367=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5380=String/1/1/1,Replace/1/3/1,Sprintf/1/1/2,Replace/2/3/2,Replace/3/3/2;5410=valueToStringGenerated/1/3/1,valueToStringGenerated/2/3/2,valueToStringGenerated/3/3/3;5424=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4,valueToStringGenerated/1/1/5;5464=Sprintf/1/3/1,Sprintf/2/3/3,Sprintf/3/3/4,valueToStringGenerated/1/1/5,String/1/1/7,Replace/1/1/7;5483=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;5497=valueToStringGenerated/1/1/1,Sprintf/1/2/2,Replace/1/2/2,Sprintf/2/2/3,Replace/2/2/3;5511=Sprintf/1/2/1,Replace/1/2/1,Sprintf/2/2/2,Replace/2/2/2;5524=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;5537=Sprintf/1/2/1,Sprintf/2/2/2,Replace/1/2/2,Replace/2/2/2;5550=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;5564=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4;5587=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5598=String/1/1/1,Replace/1/2/1,Replace/2/2/1;5626=String/1/1/1,Replace/1/1/1;5640=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5661=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5674=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5687=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;5701=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5722=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5751=Sprintf/1/3/1,String/1/1/2,Replace/1/3/2,Replace/2/3/2,valueToStringGenerated/1/4/3,Sprintf/2/3/4,Replace/3/3/4,valueToStringGenerated/2/4/5,valueToStringGenerated/3/4/7,valueToStringGenerated/4/4/9,Sprintf/3/3/10")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/register.go", "register.cs", "ABw6poLOopiiAAscgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8AAoWgqbugqbKgqbugqbugqbKgqbKgqbcgqYAECKCptyCptyCpgALGIKm3IKm7oKmyoKm3IKmuIKm3IKm7oKmyoKm7oKm7oKm3IKm7oKmAA4egqbKgqYACxiCpgAHEIKm7oKm3IKm3IKmyoKm7oKmAAgSgqYACxiCpu6Cpu6CptyCptyCptyCpu6CpgAHEIKm3IKmyoKm7oKm3IKm3IKm3IKm7oKm3IKm3IKmAA0cgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "AB5CsoKCgoKUgoKCgqaCgoKUgoKClKiCgpSCgqiygoKCgoKUgoKUqIKClIKCqKKCqKKClIKCqLKCgoKClIKCgoKmgoKClKiCgpSCgqiygoKCgpSCgoKUgoKClKiCgpSCgqiygoKCgoK2qIKClIKCqKKCgqiigpSCgqiygoKCgrK2qIKClIKCqLKCgoKCsraCgoKytoKCgoKmgoKClIKCgpSCgoKUgoKCgqaCgoKUgoKClIKCgpSCgoKUgoKCsraogoKUgoKosoKCgoKUgqiCgpSCgqiygoKCgoKmgoKCgqaogoKUgoKosoKCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClKiCgpSCgqiygoKCgoKUqIKClIKCqLKCgoKCgqaCgoKCpoKCgoKmqIKClIKCqLKCgoKClIKogoKUgoKosoKCgoKogoKUgoKogoKUqLKCgqiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgqaCgoKCpoKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCsraCgoKUqIKClIKCqKKCqKKClIKCqLKCgoKClIKCgoKmqIKClIKCqLKCgoKClIKCgoKmgoKClIKCgpSCgoKUgoKCgraCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKmgoKCgqaCgoKUgoKClKiCgpSCgqiygoKClKiCgpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgqiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKmgoKClIKCgoKmgoKClIKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKogoKUgoKosoKCgoKCqIKClIKCqIKClKiigqiigpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgqiCgpSCgqiygoKCgpSCgoKUgoKCgqaogoKUgoKosoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgqiCgpSCgqiigqiigpSCgqiygoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKUgoKClIKCgpSCgoKCpoKCgpSCgoKCpoKCgpSCgoKUqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgqqCqoKqgqqCqoKqgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1/zz_generated.validations.go", "zz_generated.validations.cs", "ACNUAAMQgqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKAgqSCloCUpoCUpJSYqoKqgoKogoKUgpaClJimtpiogqaqqIKqgoKogpSYqqq4gqqCgqiCgIKCpIKUgIKklJimgqqCgqiCgIKCpIKUgIKklJimqryCqoKCqIKAgqSCloCCpJSYqoKqgoKogoCCpICCgqSCloCYpoCYpJSYroKqgoKogoCCpIKWgIKklJiqgqqCgqiCgIKkgIKCpIKUlJimgqqCgqiCgIKkgIKCpIKUlJiqgqqCgqiCgIKkgpaAgqSUmKaquIKqgoKogoKClIKWgpSYpoKqgoKogoCCpICCgqSCloCCpJSYpoKqgoKogpSYpraYqIKmqriCqoKCqIKAgqSAgoKkgpaAgqSUmKaCqoKCqIKAgqSAgoKkgpaAgqSUmKa2mLiAlIKUpoKUpoKUpoKUpoKUpoKUpoKUpoKUlLaCqoKCqIKClIKUlJimgqqCgqiCgpSClJSYpoKqgoKogoKUgpSUmKaCqoKCqIKClIKUlJimgqqCgqiCgpSClJSYpoKqgoKogoKUgpSUmKaCqoKCqIKAgqSClICYpJSYpoKqgoKogoKUgpSUmKaquIKqgoKogoCCpICCgqSCloCUpoCUpJSYpoKqgoKogoCCpICCgqSCloCCpJSYpoKqgoKogoCCpICCgqSCloCCpJSYpqq4gqqCgqiCgIKkgIKCpIKWgIKklJimgqqCgqiClJimqqiCqoKCqIKUmKaquIKqgoKogoCCpICCgqSClJSYpoKqgoKogoCCpICCgqSCloCCpJSYpoKqgoKogoCCpIKUgIKklJimqriCqoKCqIKClIKWgpSYpqq4gqqCgqiCgIKkgIKCpIKWgIKklJimgqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKAgqSClICCpJSYpqq4gqqCgqiCgIKCpIKUgIKklJimgqqCgqiCgIKCpIKUgIKklJimgqqCgqiCgIKCpICCpIKUgIKmgIKklJimqqiCqoKCqIKAgoKkgpSAgqSUmKaCqoKCqIKCgpSClJSYpqq8gqqCgqiCgpSCloKUmKaCqoKCqIKAgqSAgoKkgpaAlKaAlKSUmKaqvIKqgoKogoCCgqSClICCpICCpJSYpoKqgoKogoCCgqSClICCpJSYrIKqgoKogoCCpIKWgIKklJimgqqCgqiCgIKkgIKCpIKUlJimgqqCgqiCgIKkgIKCpIKUlJimgqqCgqiCgIKkgpSAgqSUmKqCqoKCqIKAgqSCloCCpoCCpJSYpqq8gqqCgqiCgIKCpIKUgIKklJimgqqCgqiCgIKkgIKCpIKUlJimgqqCgqiCgpSCloKUmKqCqoKCqIKAgqSCloCCpJSYqoKqgoKogoCCgqSAgqSCloCCpJSYpqqugqqCgqiCgoKUgpaClJiotpiogqaqrIKqgoKogpSYpqq4gqqCgqiCgIKkgpaAlKaAlKSUmKaqqIKqgoKogoCCpIKUgIKklJimgqqCgqiEgoKUgpaClJiqgqqCgqiCgpSCloKUmKi2mKiCpqq8gqqCgqiCgIKkgIKCpIKUlJimgqqCgqiCgpSCloKUmKyCqoKCqIKAgqSCloCCpJSYqoKqgoKogoCCgqSAgqSCloCCpJSYpqq4gqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKAgqSAgoKkgpaAgqSUmKaCqoKCqIKAgqSClICCpJSYpraYuICUgpSmgpSUpICUgpSmgpSUpICUgpSmgpSUtoKqgoKogoKUgpSUmKaCqoKCqIKClIKUlJimgqqCgqiCgpSClJSYpqq4gqqCgqiCgpSClJSYpoKqgoKogoKUgpSUmKaquIKqgoKogoKUgpaClJimgqqCgqiCgpSCloKUmKaqqIKqgoKogoCCgqSClICCpICCpJSYqKqogqqCgqiClJimqriCqoKCqIKAgqSAgoKkgpaClJimgqqCgqiCgIKkgIKCpIKWgJSklJimgqqCgqiCgIKkgpaAmKaAmKSUmKaqrIKqgoKogpSYpqoAAxSCqoKCqIKAgqSCloCCpJSYqoKqgoKogoCCpICCgqSCloCUpoCUpJSYpoKqgoKogoCCgqSAgqSAgqSClICCpJSYpoKqgoKogoCCpIKWgIKmgIKklJimtpiogqY=", "51-73:1;75-77:2;82-111:3;102-102:3.1;107-107:3.2;113-115:4;122-143:5;145-147:6;176-189:1;191-193:2;209-232:1;234-236:2;241-264:3;266-268:4;284-307:1;309-311:2;318-355:3;342-344:3.1;349-351:3.2;357-359:4;368-391:5;393-395:6;402-425:7;427-429:8;434-457:9;459-461:10;468-491:11;493-495:12;509-531:1;533-535:2;540-567:3;569-571:4;576-589:5;591-593:6;594-594:7;622-649:1;651-653:2;658-685:3;687-689:4;705-710:1;711-716:2;717-722:3;723-728:4;729-734:5;735-740:6;741-746:7;747-752:8;757-776:9;778-780:10;785-804:11;806-808:12;813-832:13;834-836:14;841-860:15;862-864:16;869-888:17;890-892:18;897-916:19;918-920:20;925-950:21;944-946:21.1;952-954:22;959-978:23;980-982:24;996-1029:1;1020-1020:1.1;1025-1025:1.2;1031-1033:2;1038-1065:3;1067-1069:4;1074-1101:5;1103-1105:6;1119-1146:1;1148-1150:2;1155-1168:3;1170-1172:4;1173-1173:5;1186-1199:1;1201-1203:2;1204-1204:3;1217-1240:1;1242-1244:2;1249-1276:3;1278-1280:4;1285-1307:5;1309-1311:6;1325-1346:1;1348-1350:2;1364-1391:1;1393-1395:2;1400-1422:3;1424-1426:4;1431-1453:5;1455-1457:6;1471-1494:1;1496-1498:2;1503-1526:3;1528-1530:4;1535-1565:5;1567-1569:6;1583-1606:1;1608-1610:2;1615-1635:3;1637-1639:4;1655-1676:1;1678-1680:2;1685-1718:3;1709-1709:3.1;1714-1714:3.2;1720-1722:4;1738-1764:1;1766-1768:2;1773-1796:3;1798-1800:4;1808-1831:5;1833-1835:6;1840-1863:7;1865-1867:8;1872-1895:9;1897-1899:10;1904-1926:11;1928-1930:12;1937-1964:13;1966-1968:14;1984-2007:1;2009-2011:2;2016-2039:3;2041-2043:4;2048-2069:5;2071-2073:6;2080-2103:7;2105-2107:8;2114-2141:9;2143-2145:10;2162-2184:1;2186-2188:2;2220-2233:1;2235-2237:2;2251-2280:1;2271-2271:1.1;2276-2276:1.2;2282-2284:2;2298-2320:1;2322-2324:2;2329-2352:3;2354-2356:4;2363-2384:5;2386-2388:6;2420-2443:1;2445-2447:2;2452-2473:3;2475-2477:4;2485-2508:5;2510-2512:6;2519-2546:7;2548-2550:8;2564-2586:1;2588-2590:2;2595-2622:3;2624-2626:4;2631-2653:5;2655-2657:6;2673-2678:1;2679-2684:2;2688-2693:3;2694-2699:4;2703-2708:5;2709-2714:6;2719-2738:7;2740-2742:8;2747-2766:9;2768-2770:10;2775-2794:11;2796-2798:12;2812-2831:1;2833-2835:2;2840-2859:3;2861-2863:4;2877-2898:1;2900-2902:2;2907-2928:3;2930-2932:4;2946-2972:1;2974-2976:2;2991-3004:1;3006-3008:2;3022-3047:1;3049-3051:2;3056-3084:3;3080-3080:3.1;3086-3088:4;3093-3126:5;3113-3115:5.1;3120-3122:5.2;3128-3130:6;3146-3159:1;3161-3163:2;3183-3206:1;3208-3210:2;3217-3250:3;3241-3241:3.1;3246-3246:3.2;3252-3254:4;3259-3288:5;3290-3292:6;3297-3324:7;3326-3328:8", "", "89=MarkAlpha/1/1/1;298=MarkBeta/1/1/3;626=MarkBeta/1/1/48;836=MarkAlpha/1/1/3;903=MarkBeta/1/1/1;1541=MarkBeta/1/1/1;2042=MarkAlpha/1/1/1;2400=MarkAlpha/1/1/12;2434=MarkAlpha/1/1/12;2757=MarkBeta/1/1/1;2788=MarkBeta/1/1/3;2891=MarkBeta/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.resource;

using static global::go.k8s.io.api.resource.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1", ImportPath = "k8s.io/api/resource/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct AllocatedDeviceStatus {}
    public partial struct AllocationConfigSource {}
    [GoBoxViews] public partial struct AllocationResult {}
    public partial struct CELDeviceSelector {}
    [GoBoxViews] public partial struct CapacityRequestPolicy {}
    [GoBoxViews] public partial struct CapacityRequestPolicyRange {}
    [GoBoxViews] public partial struct CapacityRequirements {}
    [GoBoxViews] public partial struct Counter {}
    [GoBoxViews] public partial struct CounterSet {}
    [GoBoxViews] public partial struct Device {}
    [GoBoxViews] public partial struct DeviceAllocationConfiguration {}
    public partial struct DeviceAllocationMode {}
    [GoBoxViews] public partial struct DeviceAllocationResult {}
    [GoBoxViews] public partial struct DeviceAttribute {}
    [GoBoxViews] public partial struct DeviceCapacity {}
    [GoBoxViews] public partial struct DeviceClaim {}
    [GoBoxViews] public partial struct DeviceClaimConfiguration {}
    [GoBoxViews] public partial struct DeviceClass {}
    [GoBoxViews] public partial struct DeviceClassConfiguration {}
    [GoBoxViews] public partial struct DeviceClassList {}
    [GoBoxViews] public partial struct DeviceClassSpec {}
    [GoBoxViews] public partial struct DeviceConfiguration {}
    [GoBoxViews] public partial struct DeviceConstraint {}
    [GoBoxViews] public partial struct DeviceCounterConsumption {}
    [GoBoxViews] public partial struct DeviceDerivedAttribute {}
    [GoBoxViews] public partial struct DeviceRequest {}
    [GoBoxViews] public partial struct DeviceRequestAllocationResult {}
    [GoBoxViews] public partial struct DeviceSelector {}
    [GoBoxViews] public partial struct DeviceSubRequest {}
    [GoBoxViews] public partial struct DeviceTaint {}
    public partial struct DeviceTaintEffect {}
    [GoBoxViews] public partial struct DeviceTaintRule {}
    [GoBoxViews] public partial struct DeviceTaintRuleList {}
    [GoBoxViews] public partial struct DeviceTaintRuleSpec {}
    [GoBoxViews] public partial struct DeviceTaintRuleStatus {}
    [GoBoxViews] public partial struct DeviceTaintSelector {}
    [GoBoxViews] public partial struct DeviceToleration {}
    public partial struct DeviceTolerationOperator {}
    [GoBoxViews] public partial struct ExactDeviceRequest {}
    public partial struct FullyQualifiedName {}
    [GoBoxViews] public partial struct NetworkDeviceData {}
    [GoBoxViews] public partial struct NodeAllocatableMapping {}
    [GoBoxViews] public partial struct NodeAllocatableOverhead {}
    [GoBoxViews] public partial struct NodeAllocatableResource {}
    [GoBoxViews] public partial struct OpaqueDeviceConfiguration {}
    public partial struct QualifiedName {}
    [GoBoxViews] public partial struct ResourceClaim {}
    public partial struct ResourceClaimConsumerReference {}
    [GoBoxViews] public partial struct ResourceClaimList {}
    [GoBoxViews] public partial struct ResourceClaimSpec {}
    [GoBoxViews] public partial struct ResourceClaimStatus {}
    [GoBoxViews] public partial struct ResourceClaimTemplate {}
    [GoBoxViews] public partial struct ResourceClaimTemplateList {}
    [GoBoxViews] public partial struct ResourceClaimTemplateSpec {}
    public partial struct ResourcePool {}
    [GoBoxViews] public partial struct ResourceSlice {}
    [GoBoxViews] public partial struct ResourceSliceList {}
    [GoBoxViews] public partial struct ResourceSliceSpec {}
    public partial struct SkipNodeOperation {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸequality() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.equality_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸoperation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.operation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidate() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.validate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.AllocatedDeviceStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAllocatedDeviceStatus;
[GoMethodHost(typeof(v1_package.AllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAllocationResult;
[GoMethodHost(typeof(v1_package.CELDeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCELDeviceSelector;
[GoMethodHost(typeof(v1_package.CapacityRequestPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCapacityRequestPolicy;
[GoMethodHost(typeof(v1_package.CapacityRequestPolicyRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCapacityRequestPolicyRange;
[GoMethodHost(typeof(v1_package.CapacityRequirements)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCapacityRequirements;
[GoMethodHost(typeof(v1_package.Counter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCounter;
[GoMethodHost(typeof(v1_package.CounterSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCounterSet;
[GoMethodHost(typeof(v1_package.Device)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDevice;
[GoMethodHost(typeof(v1_package.DeviceAllocationConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceAllocationConfiguration;
[GoMethodHost(typeof(v1_package.DeviceAllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceAllocationResult;
[GoMethodHost(typeof(v1_package.DeviceAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceAttribute;
[GoMethodHost(typeof(v1_package.DeviceCapacity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceCapacity;
[GoMethodHost(typeof(v1_package.DeviceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClaim;
[GoMethodHost(typeof(v1_package.DeviceClaimConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClaimConfiguration;
[GoMethodHost(typeof(v1_package.DeviceClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClass;
[GoMethodHost(typeof(v1_package.DeviceClassConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClassConfiguration;
[GoMethodHost(typeof(v1_package.DeviceClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClassList;
[GoMethodHost(typeof(v1_package.DeviceClassSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceClassSpec;
[GoMethodHost(typeof(v1_package.DeviceConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceConfiguration;
[GoMethodHost(typeof(v1_package.DeviceConstraint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceConstraint;
[GoMethodHost(typeof(v1_package.DeviceCounterConsumption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceCounterConsumption;
[GoMethodHost(typeof(v1_package.DeviceDerivedAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceDerivedAttribute;
[GoMethodHost(typeof(v1_package.DeviceRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceRequest;
[GoMethodHost(typeof(v1_package.DeviceRequestAllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceRequestAllocationResult;
[GoMethodHost(typeof(v1_package.DeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceSelector;
[GoMethodHost(typeof(v1_package.DeviceSubRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceSubRequest;
[GoMethodHost(typeof(v1_package.DeviceTaint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaint;
[GoMethodHost(typeof(v1_package.DeviceTaintRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaintRule;
[GoMethodHost(typeof(v1_package.DeviceTaintRuleList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaintRuleList;
[GoMethodHost(typeof(v1_package.DeviceTaintRuleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaintRuleSpec;
[GoMethodHost(typeof(v1_package.DeviceTaintRuleStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaintRuleStatus;
[GoMethodHost(typeof(v1_package.DeviceTaintSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceTaintSelector;
[GoMethodHost(typeof(v1_package.DeviceToleration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeviceToleration;
[GoMethodHost(typeof(v1_package.ExactDeviceRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛExactDeviceRequest;
[GoMethodHost(typeof(v1_package.NetworkDeviceData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNetworkDeviceData;
[GoMethodHost(typeof(v1_package.NodeAllocatableMapping)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableMapping;
[GoMethodHost(typeof(v1_package.NodeAllocatableOverhead)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableOverhead;
[GoMethodHost(typeof(v1_package.NodeAllocatableResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛNodeAllocatableResource;
[GoMethodHost(typeof(v1_package.OpaqueDeviceConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛOpaqueDeviceConfiguration;
[GoMethodHost(typeof(v1_package.ResourceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaim;
[GoMethodHost(typeof(v1_package.ResourceClaimConsumerReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimConsumerReference;
[GoMethodHost(typeof(v1_package.ResourceClaimList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimList;
[GoMethodHost(typeof(v1_package.ResourceClaimSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimSpec;
[GoMethodHost(typeof(v1_package.ResourceClaimStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimStatus;
[GoMethodHost(typeof(v1_package.ResourceClaimTemplate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimTemplate;
[GoMethodHost(typeof(v1_package.ResourceClaimTemplateList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimTemplateList;
[GoMethodHost(typeof(v1_package.ResourceClaimTemplateSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceClaimTemplateSpec;
[GoMethodHost(typeof(v1_package.ResourcePool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourcePool;
[GoMethodHost(typeof(v1_package.ResourceSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceSlice;
[GoMethodHost(typeof(v1_package.ResourceSliceList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceSliceList;
[GoMethodHost(typeof(v1_package.ResourceSliceSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛResourceSliceSpec;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛAllocatedDeviceStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllocatedDeviceStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllocatedDeviceStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllocatedDeviceStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllocatedDeviceStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllocatedDeviceStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllocatedDeviceStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllocatedDeviceStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllocatedDeviceStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AllocatedDeviceStatus> Ꮡin, ж<AllocatedDeviceStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatus> DeepCopy(this ж<AllocatedDeviceStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllocatedDeviceStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllocationResult m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllocationResult> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllocationResult> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllocationResult m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllocationResult> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllocationResult> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllocationResult m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllocationResult _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AllocationResult> Ꮡin, ж<AllocationResult> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocationResult> DeepCopy(this ж<AllocationResult> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllocationResult @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCELDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CELDeviceSelector m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CELDeviceSelector> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CELDeviceSelector> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CELDeviceSelector m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CELDeviceSelector> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CELDeviceSelector> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CELDeviceSelector m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CELDeviceSelector _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CELDeviceSelector @in, ж<CELDeviceSelector> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CELDeviceSelector> DeepCopy(this ж<CELDeviceSelector> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CELDeviceSelector @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCapacityRequestPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequestPolicy m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequestPolicy> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequestPolicy> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequestPolicy m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequestPolicy> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequestPolicy> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequestPolicy m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequestPolicy _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequestPolicy> Ꮡin, ж<CapacityRequestPolicy> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicy> DeepCopy(this ж<CapacityRequestPolicy> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequestPolicy @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCapacityRequestPolicyRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequestPolicyRange m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequestPolicyRange> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequestPolicyRange> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequestPolicyRange m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequestPolicyRange> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequestPolicyRange> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequestPolicyRange m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequestPolicyRange _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequestPolicyRange> Ꮡin, ж<CapacityRequestPolicyRange> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyRange> DeepCopy(this ж<CapacityRequestPolicyRange> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequestPolicyRange @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCapacityRequirements {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequirements m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequirements> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequirements> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequirements m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequirements> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequirements> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequirements m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequirements _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequirements> Ꮡin, ж<CapacityRequirements> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequirements> DeepCopy(this ж<CapacityRequirements> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequirements @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCounter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Counter m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Counter> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Counter> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Counter> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Counter> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Counter> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Counter m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Counter _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Counter @in, ж<Counter> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Counter> DeepCopy(this ж<Counter> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Counter @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCounterSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CounterSet m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CounterSet> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CounterSet> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CounterSet m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CounterSet> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CounterSet> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CounterSet m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CounterSet _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CounterSet> Ꮡin, ж<CounterSet> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CounterSet> DeepCopy(this ж<CounterSet> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CounterSet @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDevice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Device m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Device> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Device> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Device m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Device> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Device> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Device m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Device _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Device> Ꮡin, ж<Device> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Device> DeepCopy(this ж<Device> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Device @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceAllocationConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAllocationConfiguration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAllocationConfiguration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAllocationConfiguration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAllocationConfiguration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAllocationConfiguration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAllocationConfiguration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAllocationConfiguration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAllocationConfiguration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAllocationConfiguration> Ꮡin, ж<DeviceAllocationConfiguration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationConfiguration> DeepCopy(this ж<DeviceAllocationConfiguration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAllocationConfiguration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAllocationResult m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAllocationResult> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAllocationResult> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAllocationResult m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAllocationResult> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAllocationResult> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAllocationResult m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAllocationResult _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAllocationResult> Ꮡin, ж<DeviceAllocationResult> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationResult> DeepCopy(this ж<DeviceAllocationResult> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAllocationResult @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAttribute m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAttribute> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAttribute> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAttribute m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAttribute> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAttribute> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAttribute m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAttribute _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAttribute> Ꮡin, ж<DeviceAttribute> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttribute> DeepCopy(this ж<DeviceAttribute> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAttribute @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceCapacity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceCapacity m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceCapacity> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceCapacity> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceCapacity> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceCapacity> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceCapacity> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceCapacity m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceCapacity _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceCapacity> Ꮡin, ж<DeviceCapacity> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCapacity> DeepCopy(this ж<DeviceCapacity> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceCapacity @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClaim m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClaim> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClaim> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClaim m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClaim> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClaim> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClaim m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClaim _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClaim> Ꮡin, ж<DeviceClaim> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaim> DeepCopy(this ж<DeviceClaim> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClaim @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceClaimConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClaimConfiguration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClaimConfiguration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClaimConfiguration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClaimConfiguration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClaimConfiguration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClaimConfiguration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClaimConfiguration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClaimConfiguration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClaimConfiguration> Ꮡin, ж<DeviceClaimConfiguration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimConfiguration> DeepCopy(this ж<DeviceClaimConfiguration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClaimConfiguration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClass m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClass> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClass> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceClass> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClass> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClass> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClass m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClass _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClass> Ꮡin, ж<DeviceClass> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClass> DeepCopy(this ж<DeviceClass> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceClass> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClass @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceClass @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛDeviceClassConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassConfiguration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassConfiguration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassConfiguration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassConfiguration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassConfiguration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassConfiguration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassConfiguration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassConfiguration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassConfiguration> Ꮡin, ж<DeviceClassConfiguration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassConfiguration> DeepCopy(this ж<DeviceClassConfiguration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassConfiguration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassList> Ꮡin, ж<DeviceClassList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassList> DeepCopy(this ж<DeviceClassList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceClassList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceClassList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛDeviceClassSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassSpec> Ꮡin, ж<DeviceClassSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassSpec> DeepCopy(this ж<DeviceClassSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceConfiguration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceConfiguration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceConfiguration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceConfiguration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceConfiguration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceConfiguration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceConfiguration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceConfiguration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceConfiguration> Ꮡin, ж<DeviceConfiguration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConfiguration> DeepCopy(this ж<DeviceConfiguration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceConfiguration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceConstraint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceConstraint m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceConstraint> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceConstraint> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceConstraint m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceConstraint> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceConstraint> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceConstraint m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceConstraint _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceConstraint> Ꮡin, ж<DeviceConstraint> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConstraint> DeepCopy(this ж<DeviceConstraint> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceConstraint @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceCounterConsumption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceCounterConsumption m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceCounterConsumption> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceCounterConsumption> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceCounterConsumption m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceCounterConsumption> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceCounterConsumption> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceCounterConsumption m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceCounterConsumption _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceCounterConsumption> Ꮡin, ж<DeviceCounterConsumption> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCounterConsumption> DeepCopy(this ж<DeviceCounterConsumption> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceCounterConsumption @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceDerivedAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceDerivedAttribute m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceDerivedAttribute> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceDerivedAttribute> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceDerivedAttribute m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceDerivedAttribute> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceDerivedAttribute> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceDerivedAttribute m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceDerivedAttribute _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref DeviceDerivedAttribute @in, ж<DeviceDerivedAttribute> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceDerivedAttribute> DeepCopy(this ж<DeviceDerivedAttribute> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceDerivedAttribute @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceRequest m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceRequest> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceRequest> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceRequest m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceRequest> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceRequest> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceRequest m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceRequest _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceRequest> Ꮡin, ж<DeviceRequest> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequest> DeepCopy(this ж<DeviceRequest> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceRequest @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceRequestAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceRequestAllocationResult m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceRequestAllocationResult> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceRequestAllocationResult> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceRequestAllocationResult m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceRequestAllocationResult> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceRequestAllocationResult> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceRequestAllocationResult m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceRequestAllocationResult _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceRequestAllocationResult> Ꮡin, ж<DeviceRequestAllocationResult> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResult> DeepCopy(this ж<DeviceRequestAllocationResult> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceRequestAllocationResult @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceSelector m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceSelector> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceSelector> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceSelector m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceSelector> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceSelector> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceSelector m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceSelector _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceSelector> Ꮡin, ж<DeviceSelector> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSelector> DeepCopy(this ж<DeviceSelector> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceSelector @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceSubRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceSubRequest m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceSubRequest> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceSubRequest> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceSubRequest m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceSubRequest> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceSubRequest> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceSubRequest m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceSubRequest _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceSubRequest> Ꮡin, ж<DeviceSubRequest> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequest> DeepCopy(this ж<DeviceSubRequest> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceSubRequest @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceTaint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this DeviceTaint t) => v1_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaint m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaint> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaint> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaint m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaint> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaint m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaint _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaint> Ꮡin, ж<DeviceTaint> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaint> DeepCopy(this ж<DeviceTaint> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaint @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceTaintRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRule m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRule> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRule> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRule> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRule m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRule _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRule> Ꮡin, ж<DeviceTaintRule> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRule> DeepCopy(this ж<DeviceTaintRule> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRule> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRule @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRule @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛDeviceTaintRuleList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleList> Ꮡin, ж<DeviceTaintRuleList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleList> DeepCopy(this ж<DeviceTaintRuleList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRuleList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRuleList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛDeviceTaintRuleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleSpec> Ꮡin, ж<DeviceTaintRuleSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpec> DeepCopy(this ж<DeviceTaintRuleSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceTaintRuleStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleStatus> Ꮡin, ж<DeviceTaintRuleStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleStatus> DeepCopy(this ж<DeviceTaintRuleStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceTaintSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintSelector m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintSelector> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintSelector> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintSelector> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintSelector> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintSelector _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintSelector> Ꮡin, ж<DeviceTaintSelector> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelector> DeepCopy(this ж<DeviceTaintSelector> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintSelector @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeviceToleration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceToleration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceToleration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceToleration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceToleration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceToleration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceToleration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceToleration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceToleration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceToleration> Ꮡin, ж<DeviceToleration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceToleration> DeepCopy(this ж<DeviceToleration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceToleration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛExactDeviceRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExactDeviceRequest m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExactDeviceRequest> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExactDeviceRequest> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExactDeviceRequest m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExactDeviceRequest> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExactDeviceRequest> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExactDeviceRequest m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExactDeviceRequest _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExactDeviceRequest> Ꮡin, ж<ExactDeviceRequest> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequest> DeepCopy(this ж<ExactDeviceRequest> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExactDeviceRequest @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNetworkDeviceData {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkDeviceData m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkDeviceData> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkDeviceData> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkDeviceData m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkDeviceData> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkDeviceData> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkDeviceData m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkDeviceData _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkDeviceData> Ꮡin, ж<NetworkDeviceData> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkDeviceData> DeepCopy(this ж<NetworkDeviceData> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkDeviceData @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNodeAllocatableMapping {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableMapping m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableMapping> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableMapping> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableMapping m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableMapping> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableMapping> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableMapping m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableMapping _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableMapping> Ꮡin, ж<NodeAllocatableMapping> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMapping> DeepCopy(this ж<NodeAllocatableMapping> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableMapping @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNodeAllocatableOverhead {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableOverhead m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableOverhead> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableOverhead> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableOverhead m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableOverhead> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableOverhead> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableOverhead m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableOverhead _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableOverhead> Ꮡin, ж<NodeAllocatableOverhead> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverhead> DeepCopy(this ж<NodeAllocatableOverhead> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableOverhead @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛNodeAllocatableResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableResource m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableResource> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableResource> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableResource m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableResource> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableResource> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableResource m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableResource _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableResource> Ꮡin, ж<NodeAllocatableResource> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResource> DeepCopy(this ж<NodeAllocatableResource> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableResource @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛOpaqueDeviceConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref OpaqueDeviceConfiguration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<OpaqueDeviceConfiguration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<OpaqueDeviceConfiguration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref OpaqueDeviceConfiguration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<OpaqueDeviceConfiguration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<OpaqueDeviceConfiguration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref OpaqueDeviceConfiguration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this OpaqueDeviceConfiguration _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<OpaqueDeviceConfiguration> Ꮡin, ж<OpaqueDeviceConfiguration> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OpaqueDeviceConfiguration> DeepCopy(this ж<OpaqueDeviceConfiguration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this OpaqueDeviceConfiguration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaim m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaim> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaim> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaim> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaim> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaim> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaim m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaim _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaim> Ꮡin, ж<ResourceClaim> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaim> DeepCopy(this ж<ResourceClaim> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaim> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaim @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaim @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceClaimConsumerReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimConsumerReference m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimConsumerReference> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimConsumerReference> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimConsumerReference m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimConsumerReference> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimConsumerReference> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimConsumerReference m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimConsumerReference _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ResourceClaimConsumerReference @in, ж<ResourceClaimConsumerReference> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReference> DeepCopy(this ж<ResourceClaimConsumerReference> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimConsumerReference @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceClaimList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimList> Ꮡin, ж<ResourceClaimList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimList> DeepCopy(this ж<ResourceClaimList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceClaimSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimSpec> Ꮡin, ж<ResourceClaimSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimSpec> DeepCopy(this ж<ResourceClaimSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceClaimStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimStatus m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimStatus> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimStatus> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimStatus m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimStatus> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimStatus> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimStatus m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimStatus _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimStatus> Ꮡin, ж<ResourceClaimStatus> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimStatus> DeepCopy(this ж<ResourceClaimStatus> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimStatus @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceClaimTemplate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplate m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplate> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplate> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaimTemplate> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplate> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplate> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplate m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplate _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplate> Ꮡin, ж<ResourceClaimTemplate> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplate> DeepCopy(this ж<ResourceClaimTemplate> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimTemplate> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplate @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimTemplate @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceClaimTemplateList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplateList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplateList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplateList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimTemplateList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplateList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplateList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplateList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplateList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplateList> Ꮡin, ж<ResourceClaimTemplateList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateList> DeepCopy(this ж<ResourceClaimTemplateList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimTemplateList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplateList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimTemplateList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceClaimTemplateSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplateSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplateSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplateSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaimTemplateSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplateSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplateSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplateSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplateSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplateSpec> Ꮡin, ж<ResourceClaimTemplateSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpec> DeepCopy(this ж<ResourceClaimTemplateSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplateSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourcePool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePool m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePool> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePool> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePool m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePool> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePool> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePool m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePool _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ResourcePool @in, ж<ResourcePool> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePool> DeepCopy(this ж<ResourcePool> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePool @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛResourceSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSlice m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSlice> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSlice> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceSlice> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSlice> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSlice> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSlice m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSlice _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSlice> Ꮡin, ж<ResourceSlice> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSlice> DeepCopy(this ж<ResourceSlice> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceSlice> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSlice @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceSlice @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceSliceList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSliceList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSliceList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSliceList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceSliceList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSliceList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSliceList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSliceList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSliceList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSliceList> Ꮡin, ж<ResourceSliceList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceList> DeepCopy(this ж<ResourceSliceList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceSliceList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSliceList @in) => v1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceSliceList @in) => v1_package.APILifecycleIntroduced⁔(ref @in);
}
partial class v1ᴛResourceSliceSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSliceSpec m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSliceSpec> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSliceSpec> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceSliceSpec m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSliceSpec> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSliceSpec> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSliceSpec m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSliceSpec _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSliceSpec> Ꮡin, ж<ResourceSliceSpec> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpec> DeepCopy(this ж<ResourceSliceSpec> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSliceSpec @in) => v1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
