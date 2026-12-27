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
using static go.k8s.io.api.resource.v1beta2_package;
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
[assembly: GoFieldAccess(typeof(ResourceClaimList))]
[assembly: GoFieldAccess(typeof(ResourceClaimSpec))]
[assembly: GoFieldAccess(typeof(ResourceClaimStatus))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplate))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplateList))]
[assembly: GoFieldAccess(typeof(ResourceClaimTemplateSpec))]
[assembly: GoFieldAccess(typeof(ResourceSlice))]
[assembly: GoFieldAccess(typeof(ResourceSliceList))]
[assembly: GoFieldAccess(typeof(ResourceSliceSpec))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/devicetaint.go", "devicetaint.cs", "ABYqloKCgpSUgpQ=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/generated.pb.go", "generated.pb.cs", "ACZSlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKUgpSClIKCgoKUgpSClIKCgoKClIKUgqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKUgpSCpoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKCgoKUgpSCgoKCgoKCgoKmprKCgoKClKaCgqaCgoKCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgpSCgoKCgoKClIKUgoKCgoKCgoKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgpSCgoKCgoKClIKUgoKCgoKCgoKCpoKCgpSUgpSCgoKCgoKmgoKCgoKCpoKCgpSUgpSCgoKCgpSClIKmgoKClJSClIKCgoKUgpSClIKCgoKClIKCgoKClIKUgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCpoKCgoKUlIKmgoKCgqaCgoKCgpSCgoKCgpSCgoKUlIKUgoKClKaygoKCgpSmgoKmooKCgoKCgoKClIKUgpSCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgoKmprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKUgqaCgoKCgpSClIKmpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgpSCgoKCgoKmpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKClIKCgoKCgoKUgpSCgoKCgoKCgoKmgoKCgoKUgoKCgoKCpoKCgoKCgqaCgoKCgpSClIKmgoKClJSClIKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgpSClIKUgoKCgoKUgpSCpoKCgoKCgoKCgoKCgoKUgpSCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKCgpSCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgpSClIKmgoKClJSClIKCgoKCgoKCgoKCgoKUgpSCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgoKClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgpSClIKCgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKUgpSClKaygoKCgpSmgoKmgoKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKCgqaCgoKCgpSCgoKCgpSClIKmgoKClJSClIKCgoKClIKUgqaCgoKUlIKUgoKCgpSClIKUgoKCgoKUgoKClIKUgoKCgoKCgqaCgoKCgoKUgpSygpSCgoKCgoKCgoKygqaCgpSCgpSCgpSmsoKUgoKCgoKClIKClKaygpSCgoKCprKClIKCgoKUgrKCpoKClKaygpSCgoKClIKClIKClKaygpSCgoKygoKCgqamooKUgoKCgqaygpSCgoKCgrKCgoKCpqaygpSCgoKCgrKCgoKCpoKygoKCgqaCsoKmgoKUgoKUgpSCsoKmgpSCgoKmgoKCpoKUgrKCgoKCpqaygpSCgoKCgoKCpoKCprKClIKCgrKCpoKygqamsoKUgoKClIKUgoKUgoKUgoKmgpSCgoKmgoKCpqaygpSCgoKCgoKUprKClIKCgrKCpoKygqaCsoKmprKClIKCgoKCpoKCpqKClIKCgoKCgqaigpSCgoKCprKClIKCgoKCsoKmprKClIKCgrKCpoKygqaCgpSmsoKUgoKCgpSmsoKUgoKCgoKmgoKUgoKUprKClIKCgoKCsoKCgoKmgoKCpqaygpSCgoKCgoKmsoKUgoKCgoKClIKygqamsoKUgoKCgoKCgoKCgoKUgrKCpoKCgqaCgoKmgoKUgrKCgoKCpoKCgqamsoKUgoKCgpSmsoKUgoKCgoKCgrKCpoKCgoKygqaCgpSCsoKmprKClIKCgoKCgoKCgoKUpqKClIKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKmsoKUgoKCsoKmprKClIKCgoKUgoKUgoKUprKClIKCgoKCgoKCgoKClKaygpSCgoKCgrKCpoKCgoKUgrKCpoKClIKygqamsoKUgoKCgoKCgqaCgqaygpSCgoKClIKClIKClKaygpSCgoKClIKClKaygpSCgoKClIKClKaygpSCgoKCgoKmooKUgoKCgoKCgoKmsoKUgoKCgoKCgoKCgqaygpSCgoKCgrKCpqaigpSCgoKCprKClIKCgoKUgrKCpoKygqamooKUgoKCgoKCprKClIKCgoKCsoKmpqKClIKCgoKCgqaygpSCgoKCgoKmooKUgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKCgoKClIKClIKUgrKCpoKUgrKCpoKClIKCgqamgpSClKKClIKClIIACRSUooKU3JSigpS4lKKClIKClILclKKClNyUooKUgoKUgoKClIK4lKKClLiUooKUgoKUgoKClILKlKKClIKylIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCAA8glKKClNyUooKUgrKUgoKylILKlKKClAAKFpSigpTKlKKClIKylIKCspSCgrKUgtyUooKUypSigpTKlIKClLiUooKUgrKUgsqUooKUgrKUgoKylILclKKClLiUooKU3JSigpSCgpSCgoKUgtyUooKUypSigpSCspSC3JSigpSCspSCgoKUgoKClIIADRyUooKUuJSigpSCspSCgrKUgoKylIIAChaUooKU3JSigpSCspSCypSigpTKlKKClIKClIK4lKKClNyUooKUAAcQlKKClIKylIKCspSCgrKUggAKFpSigpTclKKClNyUooKUypSigpTKlKKClMqUooKU3JSigpTulKKClIKylILKlIKClLiUooKUgrKUgoKylILclKKClMqUooKUgrKUgsqUooKUypSigpTclKKClMqUooKUgrKUgsqUooKUgrKUgoKylIIADBqUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgpSUgoKClIKUgpSmgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgpSUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgpSCgpSClIKCgoKmgoKUgoKCgpSClIKCgoKmpsaCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgpSCgpSClIKCgpSCgoKClIKUgoKCgqamxoKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClIKCgoKCgoKUgpSCgoKCpoKCgoKClIKUgoKCgqaCgpSCgpSClIKCgoKCgpSClIKCgoKmgpSCgpSClIKClJSCgoKUgpSClKaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "4764=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/5,Replace/1/2/5,String/1/1/6,Replace/2/2/6,valueToStringGenerated/1/1/7;4782=String/1/1/1,Replace/1/4/1,Replace/2/4/1,Sprintf/1/2/2,Replace/3/4/2,Sprintf/2/2/3,Replace/4/4/3;4796=Sprintf/1/1/1;4813=Sprintf/1/1/1,Replace/1/2/1,String/1/1/3,Replace/2/2/3;4827=Sprintf/1/3/1,Replace/1/3/1,Sprintf/2/3/2,Replace/2/3/2,Sprintf/3/3/3,Replace/3/3/3;4863=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;4885=Sprintf/1/1/1;4941=Sprintf/1/4/1,valueToStringGenerated/1/4/5,Sprintf/2/4/6,Replace/1/1/6,valueToStringGenerated/2/4/7,valueToStringGenerated/3/4/9,Sprintf/3/4/10,Sprintf/4/4/11,valueToStringGenerated/4/4/12;4965=Sprintf/1/2/1,Sprintf/2/2/2,String/1/1/3,Replace/1/2/3,Replace/2/2/3;5008=valueToStringGenerated/1/4/1,valueToStringGenerated/2/4/2,valueToStringGenerated/3/4/3,valueToStringGenerated/4/4/4,Sprintf/1/4/5,Sprintf/2/4/6,Sprintf/3/4/7,Sprintf/4/4/8;5027=Sprintf/1/1/1,Replace/1/3/1,Replace/2/3/1,String/1/1/2,Replace/3/3/2;5078=Sprintf/1/1/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2;5091=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5102=String/1/1/1,Replace/1/2/1,Replace/2/2/1;5122=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5151=valueToStringGenerated/1/1/3;5165=String/1/1/1,Replace/1/1/1;5177=Sprintf/1/1/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3;5201=Sprintf/1/2/1,Sprintf/2/2/3;5215=Sprintf/1/2/1,Sprintf/2/2/2;5236=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;5268=Sprintf/1/7/1,Sprintf/2/7/2,Sprintf/3/7/3,Sprintf/4/7/4,valueToStringGenerated/1/2/5,Sprintf/5/7/7,Sprintf/6/7/8,valueToStringGenerated/2/2/9,Sprintf/7/7/11;5290=String/1/1/1,Replace/1/1/1;5326=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/4,Sprintf/4/4/5,String/1/1/7,Replace/1/1/7;5345=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;5367=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5380=String/1/1/1,Replace/1/3/1,Sprintf/1/1/2,Replace/2/3/2,Replace/3/3/2;5410=valueToStringGenerated/1/3/1,valueToStringGenerated/2/3/2,valueToStringGenerated/3/3/3;5424=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4,valueToStringGenerated/1/1/5;5464=Sprintf/1/3/1,Sprintf/2/3/3,Sprintf/3/3/4,valueToStringGenerated/1/1/5,String/1/1/7,Replace/1/1/7;5483=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;5497=valueToStringGenerated/1/1/1,Sprintf/1/2/2,Replace/1/2/2,Sprintf/2/2/3,Replace/2/2/3;5511=Sprintf/1/2/1,Replace/1/2/1,Sprintf/2/2/2,Replace/2/2/2;5524=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;5537=Sprintf/1/2/1,Sprintf/2/2/2,Replace/1/2/2,Replace/2/2/2;5550=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;5564=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4;5587=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5598=String/1/1/1,Replace/1/2/1,Replace/2/2/1;5626=String/1/1/1,Replace/1/1/1;5640=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5661=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5674=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5687=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;5701=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;5722=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;5751=Sprintf/1/3/1,String/1/1/2,Replace/1/3/2,Replace/2/3/2,valueToStringGenerated/1/4/3,Sprintf/2/3/4,Replace/3/3/4,valueToStringGenerated/2/4/5,valueToStringGenerated/3/4/7,valueToStringGenerated/4/4/9,Sprintf/3/3/10")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/register.go", "register.cs", "ABw6poLOopiiAAscgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8AAoWgqbugqbKgqbugqbugqbKgqbKgqbcgqYAECKCptyCptyCpgALGIKm3IKm7oKmyoKm3IKmuIKm3IKm7oKmyoKm7oKm7oKm3IKm7oKmAA4egqbKgqYACxiCpgAHEIKm7oKm3IKm3IKmyoKm7oKmAAgSgqYACxiCpu6Cpu6CptyCptyCptyCpu6CpgAHEIKm3IKmyoKm7oKm3IKm3IKm3IKm7oKm3IKm3IKmAA0cgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "AB5CsoKCgoKUgoKCgqaCgoKUgoKClKiCgpSCgqiygoKCgoKUgoKUqIKClIKCqKKCqKKClIKCqLKCgoKClIKCgoKmgoKClKiCgpSCgqiygoKCgpSCgoKUgoKClKiCgpSCgqiygoKCgoK2qIKClIKCqKKCgqiigpSCgqiygoKCgrK2qIKClIKCqLKCgoKCsraCgoKytoKCgoKmgoKClIKCgpSCgoKUgoKCgqaCgoKUgoKClIKCgpSCgoKUgoKCsraogoKUgoKosoKCgoKUgqiCgpSCgqiygoKCgoKmgoKCgqaogoKUgoKosoKCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSCgoKUgoKClKiCgpSCgqiygoKCgoKUqIKClIKCqLKCgoKCgqaCgoKCpoKCgoKmqIKClIKCqLKCgoKClIKogoKUgoKosoKCgoKogoKUgoKogoKUqLKCgqiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgqaCgoKCpoKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCsraCgoKUqIKClIKCqKKCqKKClIKCqLKCgoKClIKCgoKmqIKClIKCqLKCgoKClIKCgoKmgoKClIKCgpSCgoKUgoKCgraCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKmgoKCgqaCgoKUgoKClKiCgpSCgqiygoKClKiCgpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgqiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKmgoKClIKCgoKmgoKClIKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKogoKUgoKosoKCgoKCqIKClIKCqIKClKiigqiigpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgqiCgpSCgqiygoKCgpSCgoKUgoKCgqaogoKUgoKosoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgqiCgpSCgqiigqiigpSCgqiygoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKUgoKClIKCgpSCgoKCpoKCgpSCgoKCpoKCgpSCgoKUqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/resource/v1beta2/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.resource;

using static global::go.k8s.io.api.resource.v1beta2_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1beta2", ImportPath = "k8s.io/api/resource/v1beta2")]
public static partial class v1beta2_package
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
    public partial struct DeviceDerivedAttribute {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation_package));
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
[GoMethodHost(typeof(v1beta2_package.AllocatedDeviceStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛAllocatedDeviceStatus;
[GoMethodHost(typeof(v1beta2_package.AllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛAllocationResult;
[GoMethodHost(typeof(v1beta2_package.CELDeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCELDeviceSelector;
[GoMethodHost(typeof(v1beta2_package.CapacityRequestPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequestPolicy;
[GoMethodHost(typeof(v1beta2_package.CapacityRequestPolicyRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequestPolicyRange;
[GoMethodHost(typeof(v1beta2_package.CapacityRequirements)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCapacityRequirements;
[GoMethodHost(typeof(v1beta2_package.Counter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCounter;
[GoMethodHost(typeof(v1beta2_package.CounterSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛCounterSet;
[GoMethodHost(typeof(v1beta2_package.Device)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDevice;
[GoMethodHost(typeof(v1beta2_package.DeviceAllocationConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAllocationConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceAllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAllocationResult;
[GoMethodHost(typeof(v1beta2_package.DeviceAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceAttribute;
[GoMethodHost(typeof(v1beta2_package.DeviceCapacity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceCapacity;
[GoMethodHost(typeof(v1beta2_package.DeviceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClaim;
[GoMethodHost(typeof(v1beta2_package.DeviceClaimConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClaimConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClass;
[GoMethodHost(typeof(v1beta2_package.DeviceClassConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassList;
[GoMethodHost(typeof(v1beta2_package.DeviceClassSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceClassSpec;
[GoMethodHost(typeof(v1beta2_package.DeviceConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceConfiguration;
[GoMethodHost(typeof(v1beta2_package.DeviceConstraint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceConstraint;
[GoMethodHost(typeof(v1beta2_package.DeviceCounterConsumption)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceCounterConsumption;
[GoMethodHost(typeof(v1beta2_package.DeviceDerivedAttribute)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceDerivedAttribute;
[GoMethodHost(typeof(v1beta2_package.DeviceRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceRequest;
[GoMethodHost(typeof(v1beta2_package.DeviceRequestAllocationResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceRequestAllocationResult;
[GoMethodHost(typeof(v1beta2_package.DeviceSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceSelector;
[GoMethodHost(typeof(v1beta2_package.DeviceSubRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceSubRequest;
[GoMethodHost(typeof(v1beta2_package.DeviceTaint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaint;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRule)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRule;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleList;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleSpec;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintRuleStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintRuleStatus;
[GoMethodHost(typeof(v1beta2_package.DeviceTaintSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceTaintSelector;
[GoMethodHost(typeof(v1beta2_package.DeviceToleration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛDeviceToleration;
[GoMethodHost(typeof(v1beta2_package.ExactDeviceRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛExactDeviceRequest;
[GoMethodHost(typeof(v1beta2_package.NetworkDeviceData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNetworkDeviceData;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableMapping)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableMapping;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableOverhead)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableOverhead;
[GoMethodHost(typeof(v1beta2_package.NodeAllocatableResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛNodeAllocatableResource;
[GoMethodHost(typeof(v1beta2_package.OpaqueDeviceConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛOpaqueDeviceConfiguration;
[GoMethodHost(typeof(v1beta2_package.ResourceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaim;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimConsumerReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimConsumerReference;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimList;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimSpec;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimStatus;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimTemplate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimTemplate;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimTemplateList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimTemplateList;
[GoMethodHost(typeof(v1beta2_package.ResourceClaimTemplateSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceClaimTemplateSpec;
[GoMethodHost(typeof(v1beta2_package.ResourcePool)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourcePool;
[GoMethodHost(typeof(v1beta2_package.ResourceSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceSlice;
[GoMethodHost(typeof(v1beta2_package.ResourceSliceList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceSliceList;
[GoMethodHost(typeof(v1beta2_package.ResourceSliceSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta2ᴛResourceSliceSpec;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta2ᴛAllocatedDeviceStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllocatedDeviceStatus m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllocatedDeviceStatus> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllocatedDeviceStatus> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllocatedDeviceStatus m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllocatedDeviceStatus> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllocatedDeviceStatus> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllocatedDeviceStatus m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllocatedDeviceStatus _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AllocatedDeviceStatus> Ꮡin, ж<AllocatedDeviceStatus> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocatedDeviceStatus> DeepCopy(this ж<AllocatedDeviceStatus> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllocatedDeviceStatus @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllocationResult m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllocationResult> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllocationResult> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllocationResult m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllocationResult> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllocationResult> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllocationResult m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllocationResult _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<AllocationResult> Ꮡin, ж<AllocationResult> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllocationResult> DeepCopy(this ж<AllocationResult> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllocationResult @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCELDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CELDeviceSelector m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CELDeviceSelector> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CELDeviceSelector> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CELDeviceSelector m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CELDeviceSelector> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CELDeviceSelector> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CELDeviceSelector m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CELDeviceSelector _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CELDeviceSelector @in, ж<CELDeviceSelector> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CELDeviceSelector> DeepCopy(this ж<CELDeviceSelector> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CELDeviceSelector @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCapacityRequestPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequestPolicy m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequestPolicy> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequestPolicy> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequestPolicy m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequestPolicy> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequestPolicy> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequestPolicy m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequestPolicy _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequestPolicy> Ꮡin, ж<CapacityRequestPolicy> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicy> DeepCopy(this ж<CapacityRequestPolicy> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequestPolicy @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCapacityRequestPolicyRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequestPolicyRange m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequestPolicyRange> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequestPolicyRange> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequestPolicyRange m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequestPolicyRange> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequestPolicyRange> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequestPolicyRange m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequestPolicyRange _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequestPolicyRange> Ꮡin, ж<CapacityRequestPolicyRange> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequestPolicyRange> DeepCopy(this ж<CapacityRequestPolicyRange> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequestPolicyRange @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCapacityRequirements {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CapacityRequirements m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CapacityRequirements> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CapacityRequirements> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CapacityRequirements m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CapacityRequirements> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CapacityRequirements> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CapacityRequirements m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CapacityRequirements _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CapacityRequirements> Ꮡin, ж<CapacityRequirements> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CapacityRequirements> DeepCopy(this ж<CapacityRequirements> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CapacityRequirements @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCounter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Counter m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Counter> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Counter> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Counter> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Counter> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Counter> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Counter m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Counter _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Counter @in, ж<Counter> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Counter> DeepCopy(this ж<Counter> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Counter @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛCounterSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CounterSet m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CounterSet> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CounterSet> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CounterSet m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CounterSet> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CounterSet> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CounterSet m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CounterSet _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CounterSet> Ꮡin, ж<CounterSet> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CounterSet> DeepCopy(this ж<CounterSet> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CounterSet @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDevice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Device m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Device> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Device> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Device m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Device> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Device> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Device m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Device _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Device> Ꮡin, ж<Device> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Device> DeepCopy(this ж<Device> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Device @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceAllocationConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAllocationConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAllocationConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAllocationConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAllocationConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAllocationConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAllocationConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAllocationConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAllocationConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAllocationConfiguration> Ꮡin, ж<DeviceAllocationConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationConfiguration> DeepCopy(this ж<DeviceAllocationConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAllocationConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAllocationResult m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAllocationResult> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAllocationResult> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAllocationResult m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAllocationResult> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAllocationResult> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAllocationResult m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAllocationResult _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAllocationResult> Ꮡin, ж<DeviceAllocationResult> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAllocationResult> DeepCopy(this ж<DeviceAllocationResult> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAllocationResult @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceAttribute m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceAttribute> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceAttribute> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceAttribute m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceAttribute> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceAttribute> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceAttribute m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceAttribute _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceAttribute> Ꮡin, ж<DeviceAttribute> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceAttribute> DeepCopy(this ж<DeviceAttribute> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceAttribute @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceCapacity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceCapacity m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceCapacity> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceCapacity> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceCapacity> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceCapacity> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceCapacity> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceCapacity m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceCapacity _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceCapacity> Ꮡin, ж<DeviceCapacity> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCapacity> DeepCopy(this ж<DeviceCapacity> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceCapacity @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClaim m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClaim> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClaim> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClaim m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClaim> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClaim> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClaim m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClaim _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClaim> Ꮡin, ж<DeviceClaim> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaim> DeepCopy(this ж<DeviceClaim> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClaim @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceClaimConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClaimConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClaimConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClaimConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClaimConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClaimConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClaimConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClaimConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClaimConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClaimConfiguration> Ꮡin, ж<DeviceClaimConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClaimConfiguration> DeepCopy(this ж<DeviceClaimConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClaimConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClass m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClass> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClass> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceClass> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClass> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClass> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClass m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClass _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClass> Ꮡin, ж<DeviceClass> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClass> DeepCopy(this ж<DeviceClass> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceClass> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClass @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceClass @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceClass @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceClass @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛDeviceClassConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassConfiguration> Ꮡin, ж<DeviceClassConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassConfiguration> DeepCopy(this ж<DeviceClassConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassList> Ꮡin, ж<DeviceClassList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassList> DeepCopy(this ж<DeviceClassList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceClassList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceClassList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceClassList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceClassList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛDeviceClassSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceClassSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceClassSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceClassSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceClassSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceClassSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceClassSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceClassSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceClassSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceClassSpec> Ꮡin, ж<DeviceClassSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceClassSpec> DeepCopy(this ж<DeviceClassSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceClassSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceConfiguration> Ꮡin, ж<DeviceConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConfiguration> DeepCopy(this ж<DeviceConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceConstraint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceConstraint m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceConstraint> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceConstraint> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceConstraint m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceConstraint> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceConstraint> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceConstraint m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceConstraint _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceConstraint> Ꮡin, ж<DeviceConstraint> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceConstraint> DeepCopy(this ж<DeviceConstraint> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceConstraint @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceCounterConsumption {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceCounterConsumption m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceCounterConsumption> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceCounterConsumption> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceCounterConsumption m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceCounterConsumption> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceCounterConsumption> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceCounterConsumption m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceCounterConsumption _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceCounterConsumption> Ꮡin, ж<DeviceCounterConsumption> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceCounterConsumption> DeepCopy(this ж<DeviceCounterConsumption> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceCounterConsumption @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceDerivedAttribute {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceDerivedAttribute m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceDerivedAttribute> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceDerivedAttribute> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceDerivedAttribute m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceDerivedAttribute> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceDerivedAttribute> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceDerivedAttribute m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceDerivedAttribute _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref DeviceDerivedAttribute @in, ж<DeviceDerivedAttribute> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceDerivedAttribute> DeepCopy(this ж<DeviceDerivedAttribute> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceDerivedAttribute @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceRequest m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceRequest> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceRequest> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceRequest m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceRequest> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceRequest> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceRequest m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceRequest _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceRequest> Ꮡin, ж<DeviceRequest> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequest> DeepCopy(this ж<DeviceRequest> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceRequest @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceRequestAllocationResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceRequestAllocationResult m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceRequestAllocationResult> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceRequestAllocationResult> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceRequestAllocationResult m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceRequestAllocationResult> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceRequestAllocationResult> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceRequestAllocationResult m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceRequestAllocationResult _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceRequestAllocationResult> Ꮡin, ж<DeviceRequestAllocationResult> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceRequestAllocationResult> DeepCopy(this ж<DeviceRequestAllocationResult> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceRequestAllocationResult @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceSelector m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceSelector> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceSelector> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceSelector m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceSelector> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceSelector> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceSelector m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceSelector _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceSelector> Ꮡin, ж<DeviceSelector> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSelector> DeepCopy(this ж<DeviceSelector> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceSelector @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceSubRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceSubRequest m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceSubRequest> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceSubRequest> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceSubRequest m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceSubRequest> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceSubRequest> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceSubRequest m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceSubRequest _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceSubRequest> Ꮡin, ж<DeviceSubRequest> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceSubRequest> DeepCopy(this ж<DeviceSubRequest> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceSubRequest @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceTaint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this DeviceTaint t) => v1beta2_package.String⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaint m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaint> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaint> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaint m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaint> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaint m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaint _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaint> Ꮡin, ж<DeviceTaint> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaint> DeepCopy(this ж<DeviceTaint> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaint @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceTaintRule {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRule m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRule> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeviceTaintRule> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRule> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRule> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRule m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRule _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRule> Ꮡin, ж<DeviceTaintRule> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRule> DeepCopy(this ж<DeviceTaintRule> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRule> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRule @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRule @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceTaintRule @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceTaintRule @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛDeviceTaintRuleList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleList> Ꮡin, ж<DeviceTaintRuleList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleList> DeepCopy(this ж<DeviceTaintRuleList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeviceTaintRuleList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeviceTaintRuleList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeviceTaintRuleList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeviceTaintRuleList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛDeviceTaintRuleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleSpec> Ꮡin, ж<DeviceTaintRuleSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpec> DeepCopy(this ж<DeviceTaintRuleSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceTaintRuleStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintRuleStatus m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintRuleStatus> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintRuleStatus> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintRuleStatus> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintRuleStatus> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintRuleStatus m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintRuleStatus _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintRuleStatus> Ꮡin, ж<DeviceTaintRuleStatus> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleStatus> DeepCopy(this ж<DeviceTaintRuleStatus> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintRuleStatus @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceTaintSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceTaintSelector m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceTaintSelector> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceTaintSelector> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceTaintSelector> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceTaintSelector> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceTaintSelector m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceTaintSelector _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceTaintSelector> Ꮡin, ж<DeviceTaintSelector> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelector> DeepCopy(this ж<DeviceTaintSelector> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceTaintSelector @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛDeviceToleration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeviceToleration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeviceToleration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeviceToleration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeviceToleration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeviceToleration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeviceToleration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeviceToleration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeviceToleration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeviceToleration> Ꮡin, ж<DeviceToleration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceToleration> DeepCopy(this ж<DeviceToleration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeviceToleration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛExactDeviceRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ExactDeviceRequest m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ExactDeviceRequest> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ExactDeviceRequest> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ExactDeviceRequest m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ExactDeviceRequest> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ExactDeviceRequest> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ExactDeviceRequest m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ExactDeviceRequest _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExactDeviceRequest> Ꮡin, ж<ExactDeviceRequest> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExactDeviceRequest> DeepCopy(this ж<ExactDeviceRequest> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ExactDeviceRequest @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛNetworkDeviceData {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NetworkDeviceData m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NetworkDeviceData> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NetworkDeviceData> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NetworkDeviceData m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NetworkDeviceData> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NetworkDeviceData> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NetworkDeviceData m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NetworkDeviceData _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NetworkDeviceData> Ꮡin, ж<NetworkDeviceData> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkDeviceData> DeepCopy(this ж<NetworkDeviceData> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NetworkDeviceData @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛNodeAllocatableMapping {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableMapping m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableMapping> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableMapping> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableMapping m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableMapping> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableMapping> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableMapping m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableMapping _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableMapping> Ꮡin, ж<NodeAllocatableMapping> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableMapping> DeepCopy(this ж<NodeAllocatableMapping> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableMapping @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛNodeAllocatableOverhead {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableOverhead m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableOverhead> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableOverhead> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableOverhead m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableOverhead> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableOverhead> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableOverhead m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableOverhead _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableOverhead> Ꮡin, ж<NodeAllocatableOverhead> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableOverhead> DeepCopy(this ж<NodeAllocatableOverhead> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableOverhead @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛNodeAllocatableResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref NodeAllocatableResource m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<NodeAllocatableResource> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<NodeAllocatableResource> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref NodeAllocatableResource m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<NodeAllocatableResource> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<NodeAllocatableResource> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref NodeAllocatableResource m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this NodeAllocatableResource _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<NodeAllocatableResource> Ꮡin, ж<NodeAllocatableResource> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NodeAllocatableResource> DeepCopy(this ж<NodeAllocatableResource> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this NodeAllocatableResource @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛOpaqueDeviceConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref OpaqueDeviceConfiguration m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<OpaqueDeviceConfiguration> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<OpaqueDeviceConfiguration> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref OpaqueDeviceConfiguration m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<OpaqueDeviceConfiguration> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<OpaqueDeviceConfiguration> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref OpaqueDeviceConfiguration m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this OpaqueDeviceConfiguration _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<OpaqueDeviceConfiguration> Ꮡin, ж<OpaqueDeviceConfiguration> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OpaqueDeviceConfiguration> DeepCopy(this ж<OpaqueDeviceConfiguration> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this OpaqueDeviceConfiguration @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaim m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaim> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaim> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaim> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaim> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaim> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaim m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaim _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaim> Ꮡin, ж<ResourceClaim> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaim> DeepCopy(this ж<ResourceClaim> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaim> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaim @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaim @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceClaim @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceClaim @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceClaimConsumerReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimConsumerReference m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimConsumerReference> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimConsumerReference> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimConsumerReference m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimConsumerReference> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimConsumerReference> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimConsumerReference m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimConsumerReference _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ResourceClaimConsumerReference @in, ж<ResourceClaimConsumerReference> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimConsumerReference> DeepCopy(this ж<ResourceClaimConsumerReference> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimConsumerReference @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourceClaimList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimList> Ꮡin, ж<ResourceClaimList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimList> DeepCopy(this ж<ResourceClaimList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceClaimList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceClaimList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceClaimSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimSpec> Ꮡin, ж<ResourceClaimSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimSpec> DeepCopy(this ж<ResourceClaimSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourceClaimStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimStatus m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimStatus> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimStatus> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimStatus m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimStatus> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimStatus> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimStatus m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimStatus _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimStatus> Ꮡin, ж<ResourceClaimStatus> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimStatus> DeepCopy(this ж<ResourceClaimStatus> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimStatus @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourceClaimTemplate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplate m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplate> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplate> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaimTemplate> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplate> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplate> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplate m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplate _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplate> Ꮡin, ж<ResourceClaimTemplate> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplate> DeepCopy(this ж<ResourceClaimTemplate> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimTemplate> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplate @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimTemplate @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceClaimTemplate @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceClaimTemplate @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceClaimTemplateList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplateList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplateList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplateList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceClaimTemplateList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplateList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplateList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplateList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplateList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplateList> Ꮡin, ж<ResourceClaimTemplateList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateList> DeepCopy(this ж<ResourceClaimTemplateList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceClaimTemplateList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplateList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceClaimTemplateList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceClaimTemplateList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceClaimTemplateList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceClaimTemplateSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceClaimTemplateSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceClaimTemplateSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceClaimTemplateSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceClaimTemplateSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceClaimTemplateSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceClaimTemplateSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceClaimTemplateSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceClaimTemplateSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceClaimTemplateSpec> Ꮡin, ж<ResourceClaimTemplateSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceClaimTemplateSpec> DeepCopy(this ж<ResourceClaimTemplateSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceClaimTemplateSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourcePool {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourcePool m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourcePool> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourcePool> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourcePool m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourcePool> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourcePool> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourcePool m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourcePool _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ResourcePool @in, ж<ResourcePool> Ꮡout) => v1beta2_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePool> DeepCopy(this ж<ResourcePool> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourcePool @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
partial class v1beta2ᴛResourceSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSlice m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSlice> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSlice> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ResourceSlice> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSlice> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSlice> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSlice m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSlice _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSlice> Ꮡin, ж<ResourceSlice> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSlice> DeepCopy(this ж<ResourceSlice> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceSlice> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSlice @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceSlice @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceSlice @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceSlice @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceSliceList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSliceList m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSliceList> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSliceList> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceSliceList m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSliceList> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSliceList> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSliceList m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSliceList _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSliceList> Ꮡin, ж<ResourceSliceList> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceList> DeepCopy(this ж<ResourceSliceList> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ResourceSliceList> Ꮡin) => v1beta2_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSliceList @in) => v1beta2_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ResourceSliceList @in) => v1beta2_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ResourceSliceList @in) => v1beta2_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ResourceSliceList @in) => v1beta2_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta2ᴛResourceSliceSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ResourceSliceSpec m) => v1beta2_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ResourceSliceSpec> Ꮡm) => v1beta2_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ResourceSliceSpec> Ꮡm, slice<byte> dAtA) => v1beta2_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ResourceSliceSpec m, slice<byte> dAtA) => v1beta2_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ResourceSliceSpec> Ꮡm) => v1beta2_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ResourceSliceSpec> Ꮡthis) => v1beta2_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ResourceSliceSpec m, slice<byte> dAtA) => v1beta2_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ResourceSliceSpec _) => v1beta2_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ResourceSliceSpec> Ꮡin, ж<ResourceSliceSpec> Ꮡout) => v1beta2_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceSliceSpec> DeepCopy(this ж<ResourceSliceSpec> Ꮡin) => v1beta2_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ResourceSliceSpec @in) => v1beta2_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
