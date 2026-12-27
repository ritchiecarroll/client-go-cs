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
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.storage.v1beta1_package;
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
[assembly: GoImplement<CSIDriver, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSIDriverList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSINode, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSINodeList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSIStorageCapacity, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CSIStorageCapacityList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<StorageClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<StorageClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttachment, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttachmentList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttributesClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<VolumeAttributesClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CSIDriver))]
[assembly: GoFieldAccess(typeof(CSIDriverList))]
[assembly: GoFieldAccess(typeof(CSIDriverSpec))]
[assembly: GoFieldAccess(typeof(CSINode))]
[assembly: GoFieldAccess(typeof(CSINodeDriver))]
[assembly: GoFieldAccess(typeof(CSINodeList))]
[assembly: GoFieldAccess(typeof(CSINodeSpec))]
[assembly: GoFieldAccess(typeof(CSINodeStatus))]
[assembly: GoFieldAccess(typeof(CSIStorageCapacity))]
[assembly: GoFieldAccess(typeof(CSIStorageCapacityList))]
[assembly: GoFieldAccess(typeof(StorageClass))]
[assembly: GoFieldAccess(typeof(StorageClassList))]
[assembly: GoFieldAccess(typeof(StorageHealth))]
[assembly: GoFieldAccess(typeof(StorageHealthCondition))]
[assembly: GoFieldAccess(typeof(TokenRequest))]
[assembly: GoFieldAccess(typeof(VolumeAttachment))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentList))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentSource))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentSpec))]
[assembly: GoFieldAccess(typeof(VolumeAttachmentStatus))]
[assembly: GoFieldAccess(typeof(VolumeAttributesClass))]
[assembly: GoFieldAccess(typeof(VolumeAttributesClassList))]
[assembly: GoFieldAccess(typeof(VolumeError))]
[assembly: GoFieldAccess(typeof(VolumeNodeResources))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/generated.pb.go", "generated.pb.cs", "ACJMlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClJSClIKCgpSUgpSCgoKUgoKClJSClIKCgpSUgpSCgoKCgpSClIKmgoKCgoKUgoKClJSClIKCgoKCgqaCgoKUlIKUgoKClJSClKaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKCpoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpqaygoKCgpSmgoKmooKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKCgoKCgoKUgpSClIKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqaygoKCgpSmgoKmooKCgoKCgoKCgpSClIKmgoKCgoKUgoKClJSClIKCgoKCgqaCgoKCgpSCgoKUgoKCgoKCgoKCgoKCgoKCgqaCgoKCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKCgpSCgoKCgpSCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKCgoKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKCgoKClIKUgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKClIKUgpSCgoKUgoKCgoKCgoKCgoKCgoKCgqaCgpSUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKCgoKCgoKCgoKCgoKCgoKmgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKCgoKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClKaCgoKCgoKUgpSigpSCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKClIKUgoKCpoKUgoKUgrKCpoKUgpSClIKUgpSmooKUgoKCgoKCgoKmsoKUgoKCgoKCgoKCpoKClKaygpSCgoKCgrKCpqaygpSCgoKygqamsoKUgoKCsoKmprKClIKCgoKCgpSCgoKClIKClKaygpSCgoKCgrKCpqaygpSCgoKCgoKCgoKCgqaCgpSCgoKmgpSCgpSCsoKmprKClIKCgoKCsoKmprKClIKCgoKCsoKmprKClIKCgoKCgoKCgoKUgoKUgoKmsoKUgoKCgoKUpqKClIKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKUgoKUprKClIKCgoKCgoKCprKClIKCgoKCgoKCpoKClIKClKaygpSCgoKCgoKCgoKCgqamsoKUgoKCgoKygqamsoKUgoKCgoKCgpSmsoKUgoKClKaClIKUooKUypSigpSCspSCypSigpSCspSCAA0clKKClNyUooKU7pSigpSCspSCypSigpSCspSCuJSigpSCspSCuJSigpQABxCUooKUgrKUgsqUooKUgoKUgoKClIKCgpSCAAoWlKKClIKylILKlKKClIKylILKlKKClAAIEpSigpTKlKKClNyUooKUgrKUgsqUooKUypSigpTclKKClIKClIKCgpSC7pSigpSCgpSCgoKUgtyUooKUgrKUgsqUooKU3JSigpS4lIKCgpSClIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClIKCgoKCgoKUgpSCgoKCpoKCgoKClIKUgoKCgqaCgpSCgpSClIKCgoKCgpSClIKCgoKmgoKUgoKUgpSClIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSCgoKCgoKClIKUgoKCgqaCgoKCgpSClIKCgoKmgoKUgoKUgpSCgoKCgoKUgpSCgoKCpoKClIKClIKUgpSCgoKUgpSClKaCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "2127=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;2148=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2169=valueToStringGenerated/1/9/1,valueToStringGenerated/2/9/2,Sprintf/1/1/3,valueToStringGenerated/3/9/4,valueToStringGenerated/4/9/5,valueToStringGenerated/5/9/7,valueToStringGenerated/6/9/8,valueToStringGenerated/7/9/9,valueToStringGenerated/8/9/10,valueToStringGenerated/9/9/11;2191=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2205=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3,String/1/1/4,Replace/1/1/4;2228=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2281=Sprintf/1/5/1,Replace/1/5/1,Replace/2/5/1,Sprintf/2/5/2,Replace/3/5/2,Sprintf/3/5/3,Sprintf/4/5/4,Replace/4/5/4,Sprintf/5/5/5,Replace/5/5/5;2305=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2333=Sprintf/1/3/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/3/2,valueToStringGenerated/1/3/4,Sprintf/3/3/5,valueToStringGenerated/2/3/6,valueToStringGenerated/3/3/7;2360=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2381=Sprintf/1/1/1;2394=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,valueToStringGenerated/1/2/4,valueToStringGenerated/2/2/5,Sprintf/4/4/6,Replace/1/2/6,Replace/2/2/6;2411=Sprintf/1/1/1,valueToStringGenerated/1/1/2;2424=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2446=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2459=valueToStringGenerated/1/1/1,Sprintf/1/1/2,Replace/1/1/2;2472=Sprintf/1/2/1,String/1/1/2,Replace/1/2/2,Replace/2/2/2,Sprintf/2/2/3;2496=Sprintf/1/1/1,String/1/2/3,Replace/1/2/3,String/2/2/4,Replace/2/2/4;2521=Sprintf/1/2/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/2/2;2543=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2556=Sprintf/1/2/1,Replace/1/2/1,Replace/2/2/1,Sprintf/2/2/2,valueToStringGenerated/1/1/3;2570=valueToStringGenerated/1/1/1")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/register.go", "register.cs", "ABw6poLMkqKYogASKII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ83IKm3IKmAA4egqbugqYABxCCptyCpsqCpsqCpgAIEoKm3IKmAAsYgqbcgqbcgqYACRSCptyCpu6CptyCptyCpu6CpgAHEIKm7oKm3IKm7oKmyoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABw+soKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClIKCgpSCgoKUgoKClIKCgoKmgoKClIKCgpSCgoKUgoKClIKCgpSogoKUgoKosoKCgoKCqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCpqiCgpSCgqiygoKCgoKmqIKClIKCqLKCgoKCgoKUgoKClIKCgpSogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgoKmgoKClIKCgpSCgoKUgoKClIKCgoKmqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgqaogoKUgoKosoKCgoKUgoKClIKogoKUgoKosoKCgoKUqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgqiCgpSCgqiygoKCgoKmgoKClIKCgpSogoKUgoKosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgpSogoKUgoKosoKCgoKUqIKClIKC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/storage/v1beta1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABY8gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.storage;

using static global::go.k8s.io.api.storage.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/api/storage/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct CSIDriver {}
    [GoBoxViews] public partial struct CSIDriverList {}
    [GoBoxViews] public partial struct CSIDriverSpec {}
    [GoBoxViews] public partial struct CSINode {}
    [GoBoxViews] public partial struct CSINodeDriver {}
    [GoBoxViews] public partial struct CSINodeList {}
    [GoBoxViews] public partial struct CSINodeSpec {}
    [GoBoxViews] public partial struct CSINodeStatus {}
    [GoBoxViews] public partial struct CSIStorageCapacity {}
    [GoBoxViews] public partial struct CSIStorageCapacityList {}
    public partial struct FSGroupPolicy {}
    [GoBoxViews] public partial struct StorageClass {}
    [GoBoxViews] public partial struct StorageClassList {}
    [GoBoxViews] public partial struct StorageHealth {}
    [GoBoxViews] public partial struct StorageHealthCondition {}
    public partial struct StorageHealthStatusType {}
    [GoBoxViews] public partial struct TokenRequest {}
    [GoBoxViews] public partial struct VolumeAttachment {}
    [GoBoxViews] public partial struct VolumeAttachmentList {}
    [GoBoxViews] public partial struct VolumeAttachmentSource {}
    [GoBoxViews] public partial struct VolumeAttachmentSpec {}
    [GoBoxViews] public partial struct VolumeAttachmentStatus {}
    [GoBoxViews] public partial struct VolumeAttributesClass {}
    [GoBoxViews] public partial struct VolumeAttributesClassList {}
    public partial struct VolumeBindingMode {}
    [GoBoxViews] public partial struct VolumeError {}
    public partial struct VolumeLifecycleMode {}
    [GoBoxViews] public partial struct VolumeNodeResources {}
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
[GoMethodHost(typeof(v1beta1_package.CSIDriver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIDriver;
[GoMethodHost(typeof(v1beta1_package.CSIDriverList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIDriverList;
[GoMethodHost(typeof(v1beta1_package.CSIDriverSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIDriverSpec;
[GoMethodHost(typeof(v1beta1_package.CSINode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINode;
[GoMethodHost(typeof(v1beta1_package.CSINodeDriver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeDriver;
[GoMethodHost(typeof(v1beta1_package.CSINodeList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeList;
[GoMethodHost(typeof(v1beta1_package.CSINodeSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeSpec;
[GoMethodHost(typeof(v1beta1_package.CSINodeStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeStatus;
[GoMethodHost(typeof(v1beta1_package.CSIStorageCapacity)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIStorageCapacity;
[GoMethodHost(typeof(v1beta1_package.CSIStorageCapacityList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIStorageCapacityList;
[GoMethodHost(typeof(v1beta1_package.StorageClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageClass;
[GoMethodHost(typeof(v1beta1_package.StorageClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageClassList;
[GoMethodHost(typeof(v1beta1_package.StorageHealth)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageHealth;
[GoMethodHost(typeof(v1beta1_package.StorageHealthCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageHealthCondition;
[GoMethodHost(typeof(v1beta1_package.TokenRequest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛTokenRequest;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachment;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentList;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentSource;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentSpec;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentStatus;
[GoMethodHost(typeof(v1beta1_package.VolumeAttributesClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttributesClass;
[GoMethodHost(typeof(v1beta1_package.VolumeAttributesClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttributesClassList;
[GoMethodHost(typeof(v1beta1_package.VolumeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeError;
[GoMethodHost(typeof(v1beta1_package.VolumeNodeResources)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeNodeResources;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛCSIDriver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIDriver m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIDriver> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIDriver> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CSIDriver> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIDriver> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIDriver> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIDriver m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIDriver _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIDriver> Ꮡin, ж<CSIDriver> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriver> DeepCopy(this ж<CSIDriver> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIDriver> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIDriver @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIDriver @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIDriver @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIDriver @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIDriver @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛCSIDriverList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIDriverList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIDriverList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIDriverList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSIDriverList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIDriverList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIDriverList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIDriverList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIDriverList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIDriverList> Ꮡin, ж<CSIDriverList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverList> DeepCopy(this ж<CSIDriverList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIDriverList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIDriverList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIDriverList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIDriverList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIDriverList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIDriverList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛCSIDriverSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIDriverSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIDriverSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIDriverSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSIDriverSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIDriverSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIDriverSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIDriverSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIDriverSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIDriverSpec> Ꮡin, ж<CSIDriverSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpec> DeepCopy(this ж<CSIDriverSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIDriverSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛCSINode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSINode m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSINode> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSINode> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CSINode> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSINode> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSINode> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSINode m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSINode _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSINode> Ꮡin, ж<CSINode> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINode> DeepCopy(this ж<CSINode> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSINode> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSINode @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSINode @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSINode @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSINode @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSINode @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛCSINodeDriver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSINodeDriver m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSINodeDriver> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSINodeDriver> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSINodeDriver m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSINodeDriver> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSINodeDriver> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSINodeDriver m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSINodeDriver _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSINodeDriver> Ꮡin, ж<CSINodeDriver> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeDriver> DeepCopy(this ж<CSINodeDriver> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSINodeDriver @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛCSINodeList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSINodeList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSINodeList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSINodeList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSINodeList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSINodeList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSINodeList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSINodeList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSINodeList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSINodeList> Ꮡin, ж<CSINodeList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeList> DeepCopy(this ж<CSINodeList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSINodeList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSINodeList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSINodeList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSINodeList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSINodeList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSINodeList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛCSINodeSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSINodeSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSINodeSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSINodeSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSINodeSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSINodeSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSINodeSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSINodeSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSINodeSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSINodeSpec> Ꮡin, ж<CSINodeSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeSpec> DeepCopy(this ж<CSINodeSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSINodeSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛCSINodeStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSINodeStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSINodeStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSINodeStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSINodeStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSINodeStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSINodeStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSINodeStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSINodeStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSINodeStatus> Ꮡin, ж<CSINodeStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeStatus> DeepCopy(this ж<CSINodeStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSINodeStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛCSIStorageCapacity {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIStorageCapacity m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIStorageCapacity> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIStorageCapacity> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIStorageCapacity> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIStorageCapacity m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIStorageCapacity _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIStorageCapacity> Ꮡin, ж<CSIStorageCapacity> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacity> DeepCopy(this ж<CSIStorageCapacity> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIStorageCapacity> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIStorageCapacity @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIStorageCapacity @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIStorageCapacity @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIStorageCapacity @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIStorageCapacity @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛCSIStorageCapacityList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CSIStorageCapacityList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CSIStorageCapacityList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CSIStorageCapacityList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CSIStorageCapacityList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CSIStorageCapacityList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CSIStorageCapacityList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CSIStorageCapacityList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CSIStorageCapacityList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CSIStorageCapacityList> Ꮡin, ж<CSIStorageCapacityList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityList> DeepCopy(this ж<CSIStorageCapacityList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CSIStorageCapacityList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CSIStorageCapacityList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref CSIStorageCapacityList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref CSIStorageCapacityList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref CSIStorageCapacityList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref CSIStorageCapacityList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛStorageClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StorageClass m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StorageClass> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StorageClass> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<StorageClass> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StorageClass> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StorageClass> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StorageClass m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StorageClass _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StorageClass> Ꮡin, ж<StorageClass> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClass> DeepCopy(this ж<StorageClass> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<StorageClass> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StorageClass @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref StorageClass @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref StorageClass @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref StorageClass @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref StorageClass @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛStorageClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StorageClassList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StorageClassList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StorageClassList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StorageClassList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StorageClassList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StorageClassList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StorageClassList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StorageClassList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StorageClassList> Ꮡin, ж<StorageClassList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassList> DeepCopy(this ж<StorageClassList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<StorageClassList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StorageClassList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref StorageClassList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref StorageClassList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref StorageClassList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref StorageClassList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛStorageHealth {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StorageHealth m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StorageHealth> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StorageHealth> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StorageHealth m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StorageHealth> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StorageHealth> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StorageHealth m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StorageHealth _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StorageHealth> Ꮡin, ж<StorageHealth> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealth> DeepCopy(this ж<StorageHealth> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StorageHealth @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStorageHealthCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StorageHealthCondition m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StorageHealthCondition> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StorageHealthCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<StorageHealthCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StorageHealthCondition> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StorageHealthCondition> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StorageHealthCondition m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StorageHealthCondition _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StorageHealthCondition> Ꮡin, ж<StorageHealthCondition> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthCondition> DeepCopy(this ж<StorageHealthCondition> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StorageHealthCondition @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛTokenRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TokenRequest m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TokenRequest> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TokenRequest> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TokenRequest m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TokenRequest> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TokenRequest> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TokenRequest m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TokenRequest _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<TokenRequest> Ꮡin, ж<TokenRequest> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TokenRequest> DeepCopy(this ж<TokenRequest> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TokenRequest @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVolumeAttachment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachment m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachment> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachment> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachment> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachment m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachment _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachment> Ꮡin, ж<VolumeAttachment> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachment> DeepCopy(this ж<VolumeAttachment> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttachment> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachment @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttachment @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttachment @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttachment @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttachment @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛVolumeAttachmentList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentList> Ꮡin, ж<VolumeAttachmentList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentList> DeepCopy(this ж<VolumeAttachmentList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttachmentList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttachmentList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttachmentList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttachmentList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttachmentList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛVolumeAttachmentSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentSource m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentSource> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentSource> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentSource m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentSource> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentSource> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentSource m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentSource _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentSource> Ꮡin, ж<VolumeAttachmentSource> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSource> DeepCopy(this ж<VolumeAttachmentSource> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentSource @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVolumeAttachmentSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentSpec> Ꮡin, ж<VolumeAttachmentSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpec> DeepCopy(this ж<VolumeAttachmentSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVolumeAttachmentStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttachmentStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttachmentStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttachmentStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttachmentStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttachmentStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttachmentStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttachmentStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttachmentStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttachmentStatus> Ꮡin, ж<VolumeAttachmentStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatus> DeepCopy(this ж<VolumeAttachmentStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttachmentStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVolumeAttributesClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttributesClass m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttributesClass> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttributesClass> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttributesClass> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttributesClass m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttributesClass _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttributesClass> Ꮡin, ж<VolumeAttributesClass> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClass> DeepCopy(this ж<VolumeAttributesClass> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttributesClass> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttributesClass @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttributesClass @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttributesClass @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttributesClass @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttributesClass @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛVolumeAttributesClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeAttributesClassList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeAttributesClassList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeAttributesClassList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeAttributesClassList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeAttributesClassList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeAttributesClassList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeAttributesClassList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeAttributesClassList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeAttributesClassList> Ꮡin, ж<VolumeAttributesClassList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassList> DeepCopy(this ж<VolumeAttributesClassList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<VolumeAttributesClassList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeAttributesClassList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref VolumeAttributesClassList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref VolumeAttributesClassList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref VolumeAttributesClassList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref VolumeAttributesClassList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛVolumeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeError m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeError> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeError> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<VolumeError> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeError> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeError> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeError m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeError _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeError> Ꮡin, ж<VolumeError> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeError> DeepCopy(this ж<VolumeError> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeError @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛVolumeNodeResources {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref VolumeNodeResources m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<VolumeNodeResources> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<VolumeNodeResources> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref VolumeNodeResources m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<VolumeNodeResources> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<VolumeNodeResources> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref VolumeNodeResources m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this VolumeNodeResources _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<VolumeNodeResources> Ꮡin, ж<VolumeNodeResources> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeNodeResources> DeepCopy(this ж<VolumeNodeResources> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this VolumeNodeResources @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
