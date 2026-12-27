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
using static go.k8s.io.api.scheduling.v1alpha3_package;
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
[assembly: GoImplement<CompositePodGroup, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CompositePodGroupList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PodGroup, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PodGroupList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Workload, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<WorkloadList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CompositeDisruptionMode))]
[assembly: GoFieldAccess(typeof(CompositeGangSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(CompositePodGroup))]
[assembly: GoFieldAccess(typeof(CompositePodGroupList))]
[assembly: GoFieldAccess(typeof(CompositePodGroupSchedulingConstraints))]
[assembly: GoFieldAccess(typeof(CompositePodGroupSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(CompositePodGroupSpec))]
[assembly: GoFieldAccess(typeof(CompositePodGroupStatus))]
[assembly: GoFieldAccess(typeof(CompositePodGroupTemplate))]
[assembly: GoFieldAccess(typeof(DisruptionMode))]
[assembly: GoFieldAccess(typeof(GangSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(PodGroup))]
[assembly: GoFieldAccess(typeof(PodGroupList))]
[assembly: GoFieldAccess(typeof(PodGroupResourceClaim))]
[assembly: GoFieldAccess(typeof(PodGroupResourceClaimStatus))]
[assembly: GoFieldAccess(typeof(PodGroupSchedulingConstraints))]
[assembly: GoFieldAccess(typeof(PodGroupSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(PodGroupSpec))]
[assembly: GoFieldAccess(typeof(PodGroupStatus))]
[assembly: GoFieldAccess(typeof(PodGroupTemplate))]
[assembly: GoFieldAccess(typeof(TopologyConstraint))]
[assembly: GoFieldAccess(typeof(TypedLocalObjectReference))]
[assembly: GoFieldAccess(typeof(Workload))]
[assembly: GoFieldAccess(typeof(WorkloadCompositePodGroupDisruptionMode))]
[assembly: GoFieldAccess(typeof(WorkloadCompositePodGroupGangSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(WorkloadCompositePodGroupSchedulingConstraints))]
[assembly: GoFieldAccess(typeof(WorkloadCompositePodGroupSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(WorkloadList))]
[assembly: GoFieldAccess(typeof(WorkloadPodGroupDisruptionMode))]
[assembly: GoFieldAccess(typeof(WorkloadPodGroupGangSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(WorkloadPodGroupResourceClaim))]
[assembly: GoFieldAccess(typeof(WorkloadPodGroupSchedulingConstraints))]
[assembly: GoFieldAccess(typeof(WorkloadPodGroupSchedulingPolicy))]
[assembly: GoFieldAccess(typeof(WorkloadReference))]
[assembly: GoFieldAccess(typeof(WorkloadSpec))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Condition))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/generated.pb.go", "generated.pb.cs", "ABxElJSUlJSUlJSCppSUlJSUlJSUlJSUlJSUlJSUlJSUgqaCpoKmgqaCpoKmgqaUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgqbCgoKCgpSmooKmgoKCgoKmwoKCgoKUpqKCpoKCgoKCpsKCgoKClKaigqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgoKClIKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKClIKUgoKCgoKClIKUgpSCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpoKCgoKClIKCgpSCgoKCgoKCgoKUgpSClIKCgoKUgpSClIKCgpSClIKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgpSCgoKCgoKCgoKUgpSClIKCgoKClIKUgqaCgoKClIKUgpSCgoKUgpSCgoKCgoKUgpSClIKCgoKClKbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKCgpSCgoKUgoKCgoKCgoKClIKUgpSCgoKCgpSClIKmgoKCgpSClIKUgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKmwoKCgoKUpqKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgqbCgoKCgpSmooKmgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSmwoKCgoKUpqKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKmwoKCgoKUpqKCpoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgoKUgpSClKbCgoKCgpSmooKmgoKCgoKCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKClIKCgoKClIKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgpSClIKmgoKCgpSClIKUpoKCgoKCgpSClKKClIKCpqKClIKCpqKClIKCpqKClIKCprKClIKCgoKUgoKUprKClIKCgqaigpSCgoKCgoKCgqaygpSCgoKCgrKCpqaygpSCgoKygqamsoKUgoKCgpSCgpSmsoKUgoKCgpSCgpSCgoKClIKClIKCgpSCgpSmsoKUgoKCsoKmprKClIKCgoKCgoKClIKClIKCgpSCgpSCsoKmgrKCpqaygpSCgoKClIKClKaygpSCgoKmooKUgoKCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKCgoKClIKClKaygpSCgoKCgoKUprKClIKCgrKCpqaygpSCgoKClIKClKaygpSCgoKClIKClIKCgoKUgrKCpoKClIKCgpSCgpSmsoKUgoKCsoKmgrKCpqaygpSCgoKCgoKCgpSCsoKmgoKUgoKClIKClKaigpSCgqaigpSCgqaygpSCgoKCprKClIKCgoKCgoKCpqKClIKCgoKCgqaigpSCgqaigpSCgqaygpSCgoKClIKClKaygpSCgoKUprKClIKCgrKCpqaygpSCgoKClIKClKaigpSCgqaygpSCgoKCgrKCpqaigpSCgqaigpSCgqaygpSCgoKClIKClKaygpSCgoKUprKClIKCgoKCgpSCgpSmsoKUgoKCsoKmprKClIKCgoKUgoKUpqKClIKCprKClIKCgoKCgqaygpSCgoKClIKygqaCsoKmpoKUgpSCgpSmlIKClKaUgoKUppSCgpSmlKKClMqUooKUuJSigpTclKKClIKylILKlKKClIKylIK4lKKClMqUooKUAAoWlKKClIKClIK4lKKClIKylIKCspSCAAsYlKKClMqUooKUuJSigpTclKKClIKylILKlKKClNyUooKUypSigpSCspSCuJSigpTKlKKClIKylIIACxiUooKUgoKUgoKylILKlKKClIKylIIAChaUgoKUppSCgpSmlKKClLiUooKU3JSigpTKlIKClKaUgoKUppSigpTKlKKClLiUooKUgrKUgriUooKUypSCgpSmlKKClIKylILKlIKClKaUgoKUppSigpTKlKKClLiUooKU3JSigpSCspSCuJSigpTKlIKClKaUooKUypSigpSCspSCgrKUgtyUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgtiCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaClIKClIKUgoLYtIKCgpSClIKCgoKmgpS0tIKUtLSkgpSCpqiCgg==", "", "", "3369=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3382=Sprintf/1/1/1;3394=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;3416=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3449=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3462=valueToStringGenerated/1/3/1,String/1/4/2,Replace/1/5/2,String/2/4/3,Replace/2/5/3,Replace/3/5/3,String/3/4/4,Replace/4/5/4,String/4/4/5,Replace/5/5/5,Sprintf/1/1/6,valueToStringGenerated/2/3/7,valueToStringGenerated/3/3/8;3514=Sprintf/1/2/1,String/1/3/2,Replace/1/4/2,Replace/2/4/2,String/2/3/3,Replace/3/4/3,String/3/3/4,Replace/4/4/4,Sprintf/2/2/5,valueToStringGenerated/1/2/6,valueToStringGenerated/2/2/7;3534=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3547=Sprintf/1/1/1;3559=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;3581=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3594=Sprintf/1/1/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3;3608=Sprintf/1/1/1,valueToStringGenerated/1/1/2;3641=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3662=valueToStringGenerated/1/3/1,String/1/4/2,Replace/1/5/2,String/2/4/3,Replace/2/5/3,Replace/3/5/3,String/3/4/4,Replace/4/5/4,String/4/4/6,Replace/5/5/6,Sprintf/1/1/7,valueToStringGenerated/2/3/8,valueToStringGenerated/3/3/9;3716=Sprintf/1/2/1,String/1/3/2,Replace/1/4/2,Replace/2/4/2,String/2/3/3,Replace/3/4/3,String/3/3/5,Replace/4/4/5,Sprintf/2/2/6,valueToStringGenerated/1/2/7,valueToStringGenerated/2/2/8;3753=Sprintf/1/1/1;3765=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3779=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;3810=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3823=valueToStringGenerated/1/1/1;3855=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3885=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;3916=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3929=valueToStringGenerated/1/1/1;3941=Sprintf/1/1/1,valueToStringGenerated/1/2/2,valueToStringGenerated/2/2/3;3975=String/1/2/1,Replace/1/2/1,String/2/2/2,Replace/2/2/2;3997=Sprintf/1/2/1,Sprintf/2/2/2;4026=String/1/1/1,Replace/1/1/1")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/register.go", "register.cs", "ABw6poLMkqKYogAHEoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8uIKmuIKmuIKmuIKm3IKmyoKm7oKm3IKmyoKm3IKmAAsYgqbKgqYADBqCptyCpsqCpu6CptyCpu6CptyCpsqCptyCpgAMGoKm3IKmAAsYgqa4gqa4gqbKgqbugqbcgqa4gqa4gqbcgqbKgqbKgqbcgqa4gqbcgqa4gqa4gqbcgqbKgqbugqbKgqbcgqa4gqbcgqbugg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABg8ooKoooKUgoKoooKoooKUgoKoooKoooKUgoKoooKoooKUgoKosoKCgoKUgoKClKiCgpSCgqiigqiigpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgoKUgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgqaogoKUgoKosoKCgoKClIKCgpSCgoKUgoKClIKCgoKmgoKCgqaogoKUgoKosoKCgoKUgoKClKiCgpSCgqiigqiigpSCgqiygoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClKiCgpSCgqiygoKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgoKUgoKCgqaCgoKUgoKClIKCgpSogoKUgoKosoKCgoKCpoKCgoKmqIKClIKCqLKCgoKCgpSCgoKCpoKCgpSCgoKUgoKClKiCgpSCgqiigqiigpSCgqiigqiigpSCgqiigqiigpSCgqiigqiigpSCgqiygoKCgqiCgpSCgqiCgpSoooKoooKUgoKoooKoooKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCgpSogoKUgoKosoKCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKoooKoooKUgoKosoKCgoKCgoKmqIKClIKCqIKClKiigqiigpSCgqiigqiigpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgpSCgoKUqIKClIKCqKKCqKKClIKCqKKCqKKClIKCqLKCgoKClIKCgoKmgoKCgqaogoKUgoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/scheduling/v1alpha3/zz_generated.validations.go", "zz_generated.validations.cs", "ACFKmLiAlIKUpoKUlLaCqoKCqIKClIKUlJimgqqCgqiCgpSClJSYpqqogqqCgqiCgIKCpIKUgIKklJimqqyCqoKCqIKUmKaCqoKCqIKUmKaCqoKCqIKUmKaquIKqgoKogoCCgqSAgqSCloCCpJSYpraYuICUgpSmgpSUtoKqgoKogoCCgqSAgqSClJSYpoKqgoKogoCCpICCgqSCloKUmKaquIKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgoKkgpaClJimgqqCgqiCgoKUgpaClJimgqqCgqiCgIKCpICCpIKWgpSYpoKqgoKogoCCgqaAgoKkgpaClJimgqqCgqiCgIKCpICCpIKUgIKklJimgqqCgqiCgIKCpICCpIKUgIKklJimgqqCgqiCgIKCpICCpICCpICCgqSCloKUmKaquIKqgoKogoCCpIKWgJSmgJSklJimqriCqoKCqIKAgoKkgpSAgqSUmKaCqoKCqIKUmKaCqoKCqIKAgoKkgIKkgpaClJimgqqCgqiCgIKCpICCpIKWgpSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSAgqSAgoKkgpaClJimgqqCgqiCgIKCpICCpICUgqSCloCUpoCUpJSYpoKqgoKogoCCgqSAgqSAlIKkgpaAlKaAlKSUmKa2mLiAlIKUpoKUlLaCqoKCqIKClIKUlJimgqqCgqiCgpSClJSYpqqogqqCgqiCgIKCpIKUgIKklJimqqyCqoKCqIKUmKaCqoKCqIKUmKaCqoKCqIKUmKa2mLiAlIKUpoKUlLaCqoKCqIKAgoKkgpSAgqSUmKaCqoKCqIKAgqSClICCpJSYpoKqgoKogoCCpIKUgIKklJimqryCqoKCqIKAgqSClICCpJSYpqq4gqqCgqiCgIKCpICCpIKWgIKklJimtpi4gJSClKaClJS2gqqCgqiCgIKCpICCpIKUlJimgqqCgqiCgIKkgIKCpIKWgpSYpqq4gJSClKaClJS2gqqCgqiCgIKCpICCpICCpICCgqSClICCpJSYpoKqgoKogoCCgqSAgqSCloKUmKaCqoKCqIKUmKaCqoKCqIKAgoKkgIKkgIKkgIKCpIKWgpSYpoKqgoKogoCCgqSAgoKkgIKkgpaAlKaAlKSUmKaCqoKCqIKAgoKmgIKCpIKWgpSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSAgqSAgoKkgpaClJimqriCqoKCqIKAgqSCloCUpoCUpJSYpoKqgoKogoCCgqSAgqSCloCUpoCUpJSYpqq4gqqCgqiCgIKCpIKUgIKklJimgqqCgqiClJimgqqCgqiCgIKCpICCpICCpICCgqSCloKUmKaCqoKCqIKAgoKkgIKCpICCpIKWgJSmgJSklJimgqqCgqiCgIKCpICCpIKWgpSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSClICCpJSYpoKqgoKogoCCgqSAgqSAgqSAgoKkgpaClJimtpiogqaqqIKqgoKogoCCgqSClICCpJSYpqqogqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKAgoKkgpSAgqSUmKaCqoKCqIKAgoKkgpSAgqSUmKaqrIKqgoKogpSYpoKqgoKogpSYpraYuICUgpSmgpSUtoKqgoKogoKUgpSUmKaCqoKCqIKClIKUlJimqriCqoKCqIKAgqSClICCpJSYpqq4gqqCgqiCgIKCpICCpIKWgIKklJimtpi4gJSClKaClJS2gqqCgqiCgpSClJSYpoKqgoKogoKUgpaClJimtpi4gJSClKaClJS2gqqCgqiCgpSClJSYpoKqgoKogoKUgpSUmKaquIKqgoKogoCCpIKUgIKklJimtpi4gJSClKaClJS2gqqCgqiCgIKCpIKUgIKklJimgqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKAgqSClICCpJSYpqq4gqqCgqiCgIKCpICCpIKWgIKklJimtpi4gJSClKaClJS2gqqCgqiCgpSClJSYpoKqgoKogoKUgpaClJimqqiCqoKCqIKAgoKkgpSAgqSUmKaCqoKCqIKAgoKkgpSAgqSUmKa2mLiAlIKUpoKUlLaCqoKCqIKAgoKkgIKkgpaClJimgqqCgqiCgIKCpICCpICUgqSCloCUpoCUpJSYpoKqgoKogoCCgqSAgqSAgqSAgoKkgJSCpIKWgJSmgJSklJim", "46-51:1;52-57:2;62-81:3;83-85:4;90-109:5;111-113:6;127-150:1;152-154:2;170-183:1;185-187:2;192-205:3;207-209:4;214-227:5;229-231:6;245-272:1;274-276:2;292-297:1;298-303:2;308-331:3;333-335:4;340-365:5;367-369:6;383-409:1;411-413:2;418-444:3;446-448:4;453-475:5;477-479:6;484-509:7;511-513:8;518-545:9;547-549:10;554-580:11;582-584:12;589-615:13;617-619:14;624-656:15;658-660:16;674-703:1;694-694:1.1;699-699:1.2;705-707:2;721-744:1;746-748:2;753-766:3;768-770:4;775-800:5;802-804:6;809-834:7;836-838:8;843-869:9;871-873:10;878-904:11;906-908:12;913-945:13;947-949:14;954-992:15;974-974:15.1;983-983:15.2;988-988:15.3;994-996:16;1001-1039:17;1021-1021:17.1;1030-1030:17.2;1035-1035:17.3;1041-1043:18;1059-1064:1;1065-1070:2;1075-1094:3;1096-1098:4;1103-1122:5;1124-1126:6;1140-1163:1;1165-1167:2;1183-1196:1;1198-1200:2;1205-1218:3;1220-1222:4;1227-1240:5;1242-1244:6;1260-1265:1;1266-1271:2;1276-1299:3;1301-1303:4;1308-1330:5;1332-1334:6;1339-1361:7;1363-1365:8;1381-1403:1;1405-1407:2;1421-1448:1;1450-1452:2;1468-1473:1;1474-1479:2;1484-1507:3;1509-1511:4;1516-1541:5;1543-1545:6;1559-1564:1;1565-1570:2;1575-1608:3;1610-1612:4;1617-1642:5;1644-1646:6;1651-1664:7;1666-1668:8;1673-1705:9;1707-1709:10;1714-1751:11;1742-1742:11.1;1747-1747:11.2;1753-1755:12;1760-1787:13;1789-1791:14;1796-1822:15;1824-1826:16;1831-1857:17;1859-1861:18;1866-1898:19;1900-1902:20;1916-1945:1;1936-1936:1.1;1941-1941:1.2;1947-1949:2;1954-1987:3;1978-1978:3.1;1983-1983:3.2;1989-1991:4;2005-2028:1;2030-2032:2;2037-2050:3;2052-2054:4;2059-2091:5;2093-2095:6;2100-2137:7;2128-2128:7.1;2133-2133:7.2;2139-2141:8;2146-2171:9;2173-2175:10;2180-2206:11;2208-2210:12;2215-2241:13;2243-2245:14;2250-2282:15;2284-2286:16;2315-2338:1;2340-2342:2;2356-2378:1;2380-2382:2;2387-2410:3;2412-2414:4;2419-2442:5;2444-2446:6;2462-2475:1;2477-2479:2;2484-2497:3;2499-2501:4;2517-2522:1;2523-2528:2;2533-2552:3;2554-2556:4;2561-2580:5;2582-2584:6;2598-2620:1;2622-2624:2;2638-2665:1;2667-2669:2;2685-2690:1;2691-2696:2;2701-2720:3;2722-2724:4;2729-2750:5;2752-2754:6;2770-2775:1;2776-2781:2;2786-2805:3;2807-2809:4;2814-2833:5;2835-2837:6;2851-2873:1;2875-2877:2;2893-2898:1;2899-2904:2;2909-2932:3;2934-2936:4;2941-2963:5;2965-2967:6;2972-2994:7;2996-2998:8;3012-3039:1;3041-3043:2;3059-3064:1;3065-3070:2;3075-3094:3;3096-3098:4;3103-3124:5;3126-3128:6;3142-3165:1;3167-3169:2;3174-3197:3;3199-3201:4;3217-3222:1;3223-3228:2;3233-3258:3;3260-3262:4;3267-3305:5;3287-3287:5.1;3296-3296:5.2;3301-3301:5.3;3307-3309:6;3314-3359:7;3341-3341:7.1;3350-3350:7.2;3355-3355:7.3;3361-3363:8", "", "639=MarkAlpha/1/1/1;913=MarkShortCircuit/1/1/1;963=MarkShortCircuit/1/1/1;1457=MarkAlpha/1/1/12;1836=MarkAlpha/1/1/1;3106=MarkShortCircuit/1/1/1;3167=MarkShortCircuit/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.scheduling;

using static global::go.k8s.io.api.scheduling.v1alpha3_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1alpha3", ImportPath = "k8s.io/api/scheduling/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct AllCompositeDisruptionMode {}
    public partial struct AllDisruptionMode {}
    public partial struct BasicSchedulingPolicy {}
    public partial struct CompositeBasicSchedulingPolicy {}
    [GoBoxViews] public partial struct CompositeDisruptionMode {}
    [GoBoxViews] public partial struct CompositeGangSchedulingPolicy {}
    [GoBoxViews] public partial struct CompositePodGroup {}
    [GoBoxViews] public partial struct CompositePodGroupList {}
    [GoBoxViews] public partial struct CompositePodGroupSchedulingConstraints {}
    [GoBoxViews] public partial struct CompositePodGroupSchedulingPolicy {}
    [GoBoxViews] public partial struct CompositePodGroupSpec {}
    [GoBoxViews] public partial struct CompositePodGroupStatus {}
    [GoBoxViews] public partial struct CompositePodGroupTemplate {}
    [GoBoxViews] public partial struct DisruptionMode {}
    [GoBoxViews] public partial struct GangSchedulingPolicy {}
    [GoBoxViews] public partial struct PodGroup {}
    [GoBoxViews] public partial struct PodGroupList {}
    [GoBoxViews] public partial struct PodGroupResourceClaim {}
    [GoBoxViews] public partial struct PodGroupResourceClaimStatus {}
    [GoBoxViews] public partial struct PodGroupSchedulingConstraints {}
    [GoBoxViews] public partial struct PodGroupSchedulingPolicy {}
    [GoBoxViews] public partial struct PodGroupSpec {}
    [GoBoxViews] public partial struct PodGroupStatus {}
    [GoBoxViews] public partial struct PodGroupTemplate {}
    public partial struct PreemptionPolicy {}
    public partial struct SingleCompositeDisruptionMode {}
    public partial struct SingleDisruptionMode {}
    [GoBoxViews] public partial struct TopologyConstraint {}
    [GoBoxViews] public partial struct TypedLocalObjectReference {}
    [GoBoxViews] public partial struct Workload {}
    public partial struct WorkloadCompositePodGroupAllDisruptionMode {}
    public partial struct WorkloadCompositePodGroupBasicSchedulingPolicy {}
    [GoBoxViews] public partial struct WorkloadCompositePodGroupDisruptionMode {}
    [GoBoxViews] public partial struct WorkloadCompositePodGroupGangSchedulingPolicy {}
    [GoBoxViews] public partial struct WorkloadCompositePodGroupSchedulingConstraints {}
    [GoBoxViews] public partial struct WorkloadCompositePodGroupSchedulingPolicy {}
    public partial struct WorkloadCompositePodGroupSingleDisruptionMode {}
    [GoBoxViews] public partial struct WorkloadList {}
    public partial struct WorkloadPodGroupAllDisruptionMode {}
    public partial struct WorkloadPodGroupBasicSchedulingPolicy {}
    [GoBoxViews] public partial struct WorkloadPodGroupDisruptionMode {}
    [GoBoxViews] public partial struct WorkloadPodGroupGangSchedulingPolicy {}
    [GoBoxViews] public partial struct WorkloadPodGroupResourceClaim {}
    [GoBoxViews] public partial struct WorkloadPodGroupSchedulingConstraints {}
    [GoBoxViews] public partial struct WorkloadPodGroupSchedulingPolicy {}
    public partial struct WorkloadPodGroupSingleDisruptionMode {}
    [GoBoxViews] public partial struct WorkloadReference {}
    [GoBoxViews] public partial struct WorkloadSpec {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidate() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.validate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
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
[GoMethodHost(typeof(v1alpha3_package.AllCompositeDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛAllCompositeDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.AllDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛAllDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.BasicSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛBasicSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.CompositeBasicSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositeBasicSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.CompositeDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositeDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.CompositeGangSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositeGangSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroup;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupList;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSchedulingConstraints)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSchedulingConstraints;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSpec;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupStatus;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupTemplate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupTemplate;
[GoMethodHost(typeof(v1alpha3_package.DisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.GangSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛGangSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.PodGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroup;
[GoMethodHost(typeof(v1alpha3_package.PodGroupList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupList;
[GoMethodHost(typeof(v1alpha3_package.PodGroupResourceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupResourceClaim;
[GoMethodHost(typeof(v1alpha3_package.PodGroupResourceClaimStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupResourceClaimStatus;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSchedulingConstraints)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSchedulingConstraints;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSpec;
[GoMethodHost(typeof(v1alpha3_package.PodGroupStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupStatus;
[GoMethodHost(typeof(v1alpha3_package.PodGroupTemplate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupTemplate;
[GoMethodHost(typeof(v1alpha3_package.SingleCompositeDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛSingleCompositeDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.SingleDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛSingleDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.TopologyConstraint)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛTopologyConstraint;
[GoMethodHost(typeof(v1alpha3_package.TypedLocalObjectReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛTypedLocalObjectReference;
[GoMethodHost(typeof(v1alpha3_package.Workload)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkload;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupAllDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupAllDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupBasicSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupBasicSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupGangSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupGangSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupSchedulingConstraints)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupSchedulingConstraints;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadCompositePodGroupSingleDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadCompositePodGroupSingleDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadList;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupAllDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupAllDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupBasicSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupBasicSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupGangSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupGangSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupResourceClaim)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupResourceClaim;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupSchedulingConstraints)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupSchedulingConstraints;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupSchedulingPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupSchedulingPolicy;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupSingleDisruptionMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupSingleDisruptionMode;
[GoMethodHost(typeof(v1alpha3_package.WorkloadReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadReference;
[GoMethodHost(typeof(v1alpha3_package.WorkloadSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadSpec;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛAllCompositeDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllCompositeDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllCompositeDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllCompositeDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllCompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllCompositeDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllCompositeDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllCompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllCompositeDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref AllCompositeDisruptionMode @in, ж<AllCompositeDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllCompositeDisruptionMode> DeepCopy(this ж<AllCompositeDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllCompositeDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛAllDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref AllDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<AllDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<AllDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref AllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<AllDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<AllDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref AllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this AllDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref AllDisruptionMode @in, ж<AllDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<AllDisruptionMode> DeepCopy(this ж<AllDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this AllDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛBasicSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref BasicSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<BasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<BasicSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref BasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<BasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<BasicSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref BasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this BasicSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref BasicSchedulingPolicy @in, ж<BasicSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<BasicSchedulingPolicy> DeepCopy(this ж<BasicSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this BasicSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositeBasicSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositeBasicSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositeBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositeBasicSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositeBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositeBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositeBasicSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositeBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositeBasicSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CompositeBasicSchedulingPolicy @in, ж<CompositeBasicSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeBasicSchedulingPolicy> DeepCopy(this ж<CompositeBasicSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositeBasicSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositeDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositeDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositeDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositeDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositeDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositeDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositeDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositeDisruptionMode> Ꮡin, ж<CompositeDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeDisruptionMode> DeepCopy(this ж<CompositeDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositeDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositeGangSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositeGangSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositeGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositeGangSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositeGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositeGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositeGangSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositeGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositeGangSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref CompositeGangSchedulingPolicy @in, ж<CompositeGangSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeGangSchedulingPolicy> DeepCopy(this ж<CompositeGangSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositeGangSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroup m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroup> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroup> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CompositePodGroup> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroup> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroup> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroup m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroup _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroup> Ꮡin, ж<CompositePodGroup> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroup> DeepCopy(this ж<CompositePodGroup> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CompositePodGroup> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroup @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupList m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupList> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupList> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupList m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupList> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupList> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupList m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupList _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupList> Ꮡin, ж<CompositePodGroupList> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupList> DeepCopy(this ж<CompositePodGroupList> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CompositePodGroupList> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupList @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupSchedulingConstraints {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupSchedulingConstraints m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupSchedulingConstraints> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupSchedulingConstraints> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupSchedulingConstraints _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupSchedulingConstraints> Ꮡin, ж<CompositePodGroupSchedulingConstraints> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSchedulingConstraints> DeepCopy(this ж<CompositePodGroupSchedulingConstraints> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupSchedulingConstraints @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupSchedulingPolicy> Ꮡin, ж<CompositePodGroupSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSchedulingPolicy> DeepCopy(this ж<CompositePodGroupSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupSpec m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupSpec> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupSpec> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupSpec m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupSpec> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupSpec> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupSpec m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupSpec _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupSpec> Ꮡin, ж<CompositePodGroupSpec> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpec> DeepCopy(this ж<CompositePodGroupSpec> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupSpec @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupStatus> Ꮡin, ж<CompositePodGroupStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupStatus> DeepCopy(this ж<CompositePodGroupStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛCompositePodGroupTemplate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CompositePodGroupTemplate m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CompositePodGroupTemplate> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CompositePodGroupTemplate> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CompositePodGroupTemplate m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CompositePodGroupTemplate> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CompositePodGroupTemplate> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CompositePodGroupTemplate m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CompositePodGroupTemplate _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CompositePodGroupTemplate> Ꮡin, ж<CompositePodGroupTemplate> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplate> DeepCopy(this ж<CompositePodGroupTemplate> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CompositePodGroupTemplate @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DisruptionMode> Ꮡin, ж<DisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DisruptionMode> DeepCopy(this ж<DisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛGangSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GangSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GangSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GangSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GangSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GangSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this GangSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GangSchedulingPolicy @in, ж<GangSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GangSchedulingPolicy> DeepCopy(this ж<GangSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GangSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroup m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroup> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroup> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<PodGroup> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroup> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroup> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroup m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroup _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroup> Ꮡin, ж<PodGroup> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroup> DeepCopy(this ж<PodGroup> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PodGroup> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroup @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupList m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupList> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupList> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupList m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupList> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupList> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupList m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupList _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupList> Ꮡin, ж<PodGroupList> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupList> DeepCopy(this ж<PodGroupList> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PodGroupList> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupList @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupResourceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupResourceClaim m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupResourceClaim> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupResourceClaim> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupResourceClaim m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupResourceClaim> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupResourceClaim> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupResourceClaim m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupResourceClaim _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupResourceClaim> Ꮡin, ж<PodGroupResourceClaim> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaim> DeepCopy(this ж<PodGroupResourceClaim> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupResourceClaim @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupResourceClaimStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupResourceClaimStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupResourceClaimStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupResourceClaimStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupResourceClaimStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupResourceClaimStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupResourceClaimStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupResourceClaimStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupResourceClaimStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupResourceClaimStatus> Ꮡin, ж<PodGroupResourceClaimStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimStatus> DeepCopy(this ж<PodGroupResourceClaimStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupResourceClaimStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupSchedulingConstraints {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupSchedulingConstraints m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupSchedulingConstraints> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupSchedulingConstraints> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupSchedulingConstraints _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupSchedulingConstraints> Ꮡin, ж<PodGroupSchedulingConstraints> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSchedulingConstraints> DeepCopy(this ж<PodGroupSchedulingConstraints> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupSchedulingConstraints @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupSchedulingPolicy> Ꮡin, ж<PodGroupSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSchedulingPolicy> DeepCopy(this ж<PodGroupSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupSpec m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupSpec> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupSpec> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupSpec m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupSpec> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupSpec> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupSpec m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupSpec _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupSpec> Ꮡin, ж<PodGroupSpec> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpec> DeepCopy(this ж<PodGroupSpec> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupSpec @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupStatus m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupStatus> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupStatus> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupStatus m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupStatus> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupStatus> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupStatus m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupStatus _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupStatus> Ꮡin, ж<PodGroupStatus> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupStatus> DeepCopy(this ж<PodGroupStatus> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupStatus @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛPodGroupTemplate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PodGroupTemplate m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PodGroupTemplate> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PodGroupTemplate> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PodGroupTemplate m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PodGroupTemplate> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PodGroupTemplate> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PodGroupTemplate m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PodGroupTemplate _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PodGroupTemplate> Ꮡin, ж<PodGroupTemplate> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplate> DeepCopy(this ж<PodGroupTemplate> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PodGroupTemplate @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛSingleCompositeDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SingleCompositeDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SingleCompositeDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SingleCompositeDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SingleCompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SingleCompositeDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SingleCompositeDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SingleCompositeDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SingleCompositeDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref SingleCompositeDisruptionMode @in, ж<SingleCompositeDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SingleCompositeDisruptionMode> DeepCopy(this ж<SingleCompositeDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SingleCompositeDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛSingleDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref SingleDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<SingleDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<SingleDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref SingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<SingleDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<SingleDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref SingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this SingleDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref SingleDisruptionMode @in, ж<SingleDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SingleDisruptionMode> DeepCopy(this ж<SingleDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this SingleDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛTopologyConstraint {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TopologyConstraint m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TopologyConstraint> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TopologyConstraint> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TopologyConstraint m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TopologyConstraint> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TopologyConstraint> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TopologyConstraint m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TopologyConstraint _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TopologyConstraint @in, ж<TopologyConstraint> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologyConstraint> DeepCopy(this ж<TopologyConstraint> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TopologyConstraint @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛTypedLocalObjectReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TypedLocalObjectReference m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TypedLocalObjectReference> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TypedLocalObjectReference> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TypedLocalObjectReference m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TypedLocalObjectReference> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TypedLocalObjectReference> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TypedLocalObjectReference m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TypedLocalObjectReference _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TypedLocalObjectReference @in, ж<TypedLocalObjectReference> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReference> DeepCopy(this ж<TypedLocalObjectReference> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TypedLocalObjectReference @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkload {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Workload m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Workload> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Workload> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Workload> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Workload> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Workload> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Workload m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Workload _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Workload> Ꮡin, ж<Workload> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Workload> DeepCopy(this ж<Workload> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Workload> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Workload @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupAllDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupAllDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupAllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupAllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupAllDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadCompositePodGroupAllDisruptionMode @in, ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupAllDisruptionMode> DeepCopy(this ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupAllDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupBasicSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupBasicSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupBasicSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadCompositePodGroupBasicSchedulingPolicy @in, ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupBasicSchedulingPolicy> DeepCopy(this ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupBasicSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡin, ж<WorkloadCompositePodGroupDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupDisruptionMode> DeepCopy(this ж<WorkloadCompositePodGroupDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupGangSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupGangSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupGangSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡin, ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupGangSchedulingPolicy> DeepCopy(this ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupGangSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupSchedulingConstraints {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupSchedulingConstraints m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupSchedulingConstraints _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡin, ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupSchedulingConstraints> DeepCopy(this ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupSchedulingConstraints @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡin, ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupSchedulingPolicy> DeepCopy(this ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadCompositePodGroupSingleDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadCompositePodGroupSingleDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadCompositePodGroupSingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadCompositePodGroupSingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadCompositePodGroupSingleDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadCompositePodGroupSingleDisruptionMode @in, ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadCompositePodGroupSingleDisruptionMode> DeepCopy(this ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadCompositePodGroupSingleDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadList m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadList> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadList> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadList m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadList> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadList> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadList m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadList _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadList> Ꮡin, ж<WorkloadList> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadList> DeepCopy(this ж<WorkloadList> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<WorkloadList> Ꮡin) => v1alpha3_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadList @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupAllDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupAllDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupAllDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupAllDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupAllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupAllDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupAllDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupAllDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupAllDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadPodGroupAllDisruptionMode @in, ж<WorkloadPodGroupAllDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupAllDisruptionMode> DeepCopy(this ж<WorkloadPodGroupAllDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupAllDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupBasicSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupBasicSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupBasicSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupBasicSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadPodGroupBasicSchedulingPolicy @in, ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupBasicSchedulingPolicy> DeepCopy(this ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupBasicSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadPodGroupDisruptionMode> Ꮡin, ж<WorkloadPodGroupDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupDisruptionMode> DeepCopy(this ж<WorkloadPodGroupDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupGangSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupGangSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupGangSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupGangSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡin, ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupGangSchedulingPolicy> DeepCopy(this ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupGangSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupResourceClaim {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupResourceClaim m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupResourceClaim> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupResourceClaim> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupResourceClaim m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupResourceClaim> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupResourceClaim> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupResourceClaim m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupResourceClaim _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadPodGroupResourceClaim> Ꮡin, ж<WorkloadPodGroupResourceClaim> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupResourceClaim> DeepCopy(this ж<WorkloadPodGroupResourceClaim> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupResourceClaim @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupSchedulingConstraints {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupSchedulingConstraints m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupSchedulingConstraints m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupSchedulingConstraints _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡin, ж<WorkloadPodGroupSchedulingConstraints> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSchedulingConstraints> DeepCopy(this ж<WorkloadPodGroupSchedulingConstraints> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupSchedulingConstraints @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupSchedulingPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupSchedulingPolicy m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupSchedulingPolicy m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupSchedulingPolicy _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡin, ж<WorkloadPodGroupSchedulingPolicy> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSchedulingPolicy> DeepCopy(this ж<WorkloadPodGroupSchedulingPolicy> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupSchedulingPolicy @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadPodGroupSingleDisruptionMode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadPodGroupSingleDisruptionMode m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadPodGroupSingleDisruptionMode> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadPodGroupSingleDisruptionMode> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadPodGroupSingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadPodGroupSingleDisruptionMode> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadPodGroupSingleDisruptionMode> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadPodGroupSingleDisruptionMode m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadPodGroupSingleDisruptionMode _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadPodGroupSingleDisruptionMode @in, ж<WorkloadPodGroupSingleDisruptionMode> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSingleDisruptionMode> DeepCopy(this ж<WorkloadPodGroupSingleDisruptionMode> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadPodGroupSingleDisruptionMode @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadReference m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadReference> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadReference> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadReference m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadReference> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadReference> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadReference m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadReference _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref WorkloadReference @in, ж<WorkloadReference> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadReference> DeepCopy(this ж<WorkloadReference> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadReference @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha3ᴛWorkloadSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WorkloadSpec m) => v1alpha3_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WorkloadSpec> Ꮡm) => v1alpha3_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WorkloadSpec> Ꮡm, slice<byte> dAtA) => v1alpha3_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WorkloadSpec m, slice<byte> dAtA) => v1alpha3_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WorkloadSpec> Ꮡm) => v1alpha3_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WorkloadSpec> Ꮡthis) => v1alpha3_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WorkloadSpec m, slice<byte> dAtA) => v1alpha3_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this WorkloadSpec _) => v1alpha3_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WorkloadSpec> Ꮡin, ж<WorkloadSpec> Ꮡout) => v1alpha3_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadSpec> DeepCopy(this ж<WorkloadSpec> Ꮡin) => v1alpha3_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WorkloadSpec @in) => v1alpha3_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
