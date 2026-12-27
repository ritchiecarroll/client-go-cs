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
using static go.k8s.io.api.apps.v1beta1_package;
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
[assembly: GoImplement<ControllerRevision, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ControllerRevisionList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Deployment, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeploymentList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeploymentRollback, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Scale, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<StatefulSet, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<StatefulSetList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ControllerRevision))]
[assembly: GoFieldAccess(typeof(ControllerRevisionList))]
[assembly: GoFieldAccess(typeof(Deployment))]
[assembly: GoFieldAccess(typeof(DeploymentCondition))]
[assembly: GoFieldAccess(typeof(DeploymentList))]
[assembly: GoFieldAccess(typeof(DeploymentRollback))]
[assembly: GoFieldAccess(typeof(DeploymentSpec))]
[assembly: GoFieldAccess(typeof(DeploymentStatus))]
[assembly: GoFieldAccess(typeof(DeploymentStrategy))]
[assembly: GoFieldAccess(typeof(RollingUpdateDeployment))]
[assembly: GoFieldAccess(typeof(RollingUpdateStatefulSetStrategy))]
[assembly: GoFieldAccess(typeof(Scale))]
[assembly: GoFieldAccess(typeof(ScaleStatus))]
[assembly: GoFieldAccess(typeof(StatefulSet))]
[assembly: GoFieldAccess(typeof(StatefulSetCondition))]
[assembly: GoFieldAccess(typeof(StatefulSetList))]
[assembly: GoFieldAccess(typeof(StatefulSetSpec))]
[assembly: GoFieldAccess(typeof(StatefulSetStatus))]
[assembly: GoFieldAccess(typeof(StatefulSetUpdateStrategy))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/generated.pb.go", "generated.pb.cs", "ACNOlJSUlJSUlJSUlJSUlJSUlJSUlIKmlJSUsoKCgoKUpoKCpqKCgoKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCprKCgoKClKaCgqaigoKCgoKCgpSClIKCgoKClIKUgoKCgoKCgoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKUgoKCgoKCgoKCgoKCgoKCgqaCgoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgoKCgpSClIKUgoKUlIKCgoKClIKCgoKCgpSClIKCgoKClIKUgoKCgoKClIKUgpSCgoKUpsKCgoKClKaigqaCgoKCgoKCgpSCgoKUgoKCgoKCgoKUgpSCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUpsKCgoKClKaigqaCgoKCgoKCgoKUgpSClIKCgpSmsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgpSCgoKCgoKCgoKCgoKCgoKCpoKCgqaygoKCgpSmgoKmooKCgoKCgoKUgpSCgoKCgpSClIKCgoKClIKUgoKmsoKCgoKUpoKCpqKCgoKCgoKCgoKCgoKCgoKCgpSClIKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKmsoKCgoKUpoKCpqKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKCgoKClIKCgpSClIKCgoKCgoKCgoKCgoKCgoKClIKUgqaCgoKUgpSCgoKCgoKUgpSClIKCgpSmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKUgpSCpoKCgpSCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKClKbCgoKCgpSmooKmgoKCgoKCgoKClIKUgpSCgoKCgqaCgoKCgoKUgpSygpSCgoKCgoKCprKClIKCgoKCsoKmpqKClIKCgoKCgoKCprKClIKCgoKCgoKCgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKCgoKCgqaCgqaygpSCgoKUgoKUgoKCgoKClIKCgpSClKaygpSCgoKCgoKCgrKCpoKClIKUprKClIKCgoKCgpSmsoKUgoKCprKClIKCgoKUgoKUprKClIKCgpSCgpSmooKUgoKCgoKCgoKmsoKUgoKCprKClIKCgoKCgoKCpoKCpqKClIKCgoKCgoKCprKClIKCgoKCgoKCgoKCgqaygpSCgoKCgrKCpqaygpSCgoKmsoKUgoKCgoKCprKClIKCgpSCgpSCgoKygqaCgoKCgoKClIKCgpSCgpSmsoKUgoKClIKCgoKCgoKCgpSCsoKmgqaygpSCgoKCgoKUpoKUgpSigpTclKKClIKylILKlKKClNyUooKUAAgSlKKClIKylILKlKKClIKClIKCgpSC3JSigpQACxiUooKUgrKUggALGJSigpTKlKKClLiUooKUypSigpTKlKKClNyUooKUuJSigpSCgpSCgoKUgtyUooKU3JSigpQABxCUooKUgrKUgsqUooKUuJSigpTKlKKClIKClIIADRyUooKUgrKUggAMGpSigpTKlIKCgpSClIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKC2IKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCprSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqa0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgtiCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgtiClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKC2IKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgtiClIKCgpSClIKCgoLYgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgtiCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgpSCgpSClIKC2LSCgoKUgpSCgoKCpoKUtLSClLS0pIKUgqaogoI=", "", "", "1952=Sprintf/1/3/1,Replace/1/4/1,Replace/2/4/1,Sprintf/2/3/2,Replace/3/4/2,Replace/4/4/2,Sprintf/3/3/3;1974=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;1987=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2001=Sprintf/1/6/1,Sprintf/2/6/2,Sprintf/3/6/3,Sprintf/4/6/4,Sprintf/5/6/5,Replace/1/4/5,Replace/2/4/5,Sprintf/6/6/6,Replace/3/4/6,Replace/4/4/6;2026=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2049=Sprintf/1/1/1,String/1/1/3,Replace/1/2/3,Replace/2/2/3;2063=valueToStringGenerated/1/3/1,Sprintf/1/4/2,Replace/1/6/2,Sprintf/2/4/3,Replace/2/6/3,Replace/3/6/3,String/1/2/4,Replace/4/6/4,Replace/5/6/4,Sprintf/3/4/5,valueToStringGenerated/2/3/6,Sprintf/4/4/7,String/2/2/8,Replace/6/6/8,valueToStringGenerated/3/3/9;2091=Sprintf/1/6/1,Sprintf/2/6/2,Sprintf/3/6/3,Sprintf/4/6/4,Sprintf/5/6/5,Sprintf/6/6/7,valueToStringGenerated/1/2/8,valueToStringGenerated/2/2/9;2111=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2;2124=Sprintf/1/1/1;2136=Sprintf/1/2/1,Replace/1/2/1,Sprintf/2/2/2,Replace/2/2/2;2149=valueToStringGenerated/1/1/1,Sprintf/1/1/2,Replace/1/1/2;2162=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2176=Sprintf/1/1/1;2198=Sprintf/1/2/1,Sprintf/2/2/3;2212=Sprintf/1/1/1,Replace/1/6/1,Replace/2/6/1,String/1/2/2,Replace/3/6/2,Replace/4/6/2,String/2/2/3,Replace/5/6/3,Replace/6/6/3;2226=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Replace/1/2/3,Replace/2/2/3,Sprintf/4/5/4,Sprintf/5/5/5;2250=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;2263=Sprintf/1/1/1;2275=Sprintf/1/2/1,Sprintf/2/2/2;2293=valueToStringGenerated/1/2/1,Sprintf/1/5/2,Replace/1/7/2,Sprintf/2/5/3,Replace/2/7/3,Replace/3/7/3,Sprintf/3/5/5,Sprintf/4/5/6,String/1/3/7,Replace/4/7/7,Replace/5/7/7,valueToStringGenerated/2/2/8,Sprintf/5/5/9,String/2/3/10,Replace/6/7/10,String/3/3/11,Replace/7/7/11;2323=valueToStringGenerated/1/2/1,Sprintf/1/7/2,Sprintf/2/7/3,Sprintf/3/7/4,Sprintf/4/7/5,Sprintf/5/7/6,Sprintf/6/7/7,valueToStringGenerated/2/2/8,Sprintf/7/7/10;2344=Sprintf/1/1/1,String/1/1/2,Replace/1/1/2")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/register.go", "register.cs", "ABw6poLMkqKYogAIFII=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ87oKm3IKm7oKmAAkUgqbcgqbugqYADBqCpgAMGoKm3IKmyoKm3IKm3IKm7oKmyoKm7oKm3IKmAAgSgqa4gqbKgqbcgqYADh6CpgANHIKm3II=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABxAsoKCgoKogoKUgoKogoKUqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCqIKClIKCqIKClKiigoKCqKKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgqaCqIKClIKCqIKClKiygoKCgpSCgoKUgoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKCgqaCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiigqiigpSCgqiygoKCgpSCgoKUqIKClIKCqLKCgoKClIKCgpSogoKUgoKosoKCgoKCqIKClIKCqIKClKiigqiigpSCgqiygoKCgoKmqIKClIKCqLKCgoKCgqiCgpSCgqiCgpSoooKCqKKClIKCqLKCgoKCgoKCpqiCgpSCgqiCgpSoooKoooKUgoKoooKoooKUgoKosoKCgoKUgoKClIKCgoKCpoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKUgoKClIKCgoKmqIKClIKCqLKCgoKClKiCgpSCgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apps/v1beta1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABY8gqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqCqoKqgqqC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.apps;

using static global::go.k8s.io.api.apps.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/api/apps/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct ControllerRevision {}
    [GoBoxViews] public partial struct ControllerRevisionList {}
    [GoBoxViews] public partial struct Deployment {}
    [GoBoxViews] public partial struct DeploymentCondition {}
    public partial struct DeploymentConditionType {}
    [GoBoxViews] public partial struct DeploymentList {}
    [GoBoxViews] public partial struct DeploymentRollback {}
    [GoBoxViews] public partial struct DeploymentSpec {}
    [GoBoxViews] public partial struct DeploymentStatus {}
    [GoBoxViews] public partial struct DeploymentStrategy {}
    public partial struct DeploymentStrategyType {}
    public partial struct PersistentVolumeClaimRetentionPolicyType {}
    public partial struct PodManagementPolicyType {}
    public partial struct RollbackConfig {}
    [GoBoxViews] public partial struct RollingUpdateDeployment {}
    [GoBoxViews] public partial struct RollingUpdateStatefulSetStrategy {}
    [GoBoxViews] public partial struct Scale {}
    public partial struct ScaleSpec {}
    [GoBoxViews] public partial struct ScaleStatus {}
    [GoBoxViews] public partial struct StatefulSet {}
    [GoBoxViews] public partial struct StatefulSetCondition {}
    public partial struct StatefulSetConditionType {}
    [GoBoxViews] public partial struct StatefulSetList {}
    public partial struct StatefulSetOrdinals {}
    public partial struct StatefulSetPersistentVolumeClaimRetentionPolicy {}
    [GoBoxViews] public partial struct StatefulSetSpec {}
    [GoBoxViews] public partial struct StatefulSetStatus {}
    [GoBoxViews] public partial struct StatefulSetUpdateStrategy {}
    public partial struct StatefulSetUpdateStrategyType {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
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
[GoMethodHost(typeof(v1beta1_package.ControllerRevision)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛControllerRevision;
[GoMethodHost(typeof(v1beta1_package.ControllerRevisionList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛControllerRevisionList;
[GoMethodHost(typeof(v1beta1_package.Deployment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeployment;
[GoMethodHost(typeof(v1beta1_package.DeploymentCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentCondition;
[GoMethodHost(typeof(v1beta1_package.DeploymentList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentList;
[GoMethodHost(typeof(v1beta1_package.DeploymentRollback)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentRollback;
[GoMethodHost(typeof(v1beta1_package.DeploymentSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentSpec;
[GoMethodHost(typeof(v1beta1_package.DeploymentStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentStatus;
[GoMethodHost(typeof(v1beta1_package.DeploymentStrategy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentStrategy;
[GoMethodHost(typeof(v1beta1_package.RollbackConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollbackConfig;
[GoMethodHost(typeof(v1beta1_package.RollingUpdateDeployment)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollingUpdateDeployment;
[GoMethodHost(typeof(v1beta1_package.RollingUpdateStatefulSetStrategy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollingUpdateStatefulSetStrategy;
[GoMethodHost(typeof(v1beta1_package.Scale)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛScale;
[GoMethodHost(typeof(v1beta1_package.ScaleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛScaleSpec;
[GoMethodHost(typeof(v1beta1_package.ScaleStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛScaleStatus;
[GoMethodHost(typeof(v1beta1_package.StatefulSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSet;
[GoMethodHost(typeof(v1beta1_package.StatefulSetCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetCondition;
[GoMethodHost(typeof(v1beta1_package.StatefulSetList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetList;
[GoMethodHost(typeof(v1beta1_package.StatefulSetOrdinals)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetOrdinals;
[GoMethodHost(typeof(v1beta1_package.StatefulSetPersistentVolumeClaimRetentionPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetPersistentVolumeClaimRetentionPolicy;
[GoMethodHost(typeof(v1beta1_package.StatefulSetSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetSpec;
[GoMethodHost(typeof(v1beta1_package.StatefulSetStatus)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetStatus;
[GoMethodHost(typeof(v1beta1_package.StatefulSetUpdateStrategy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStatefulSetUpdateStrategy;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛControllerRevision {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ControllerRevision m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ControllerRevision> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ControllerRevision> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ControllerRevision> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ControllerRevision> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ControllerRevision> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ControllerRevision m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ControllerRevision _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ControllerRevision> Ꮡin, ж<ControllerRevision> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevision> DeepCopy(this ж<ControllerRevision> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ControllerRevision> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ControllerRevision @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ControllerRevision @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ControllerRevision @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref ControllerRevision @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ControllerRevision @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛControllerRevisionList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ControllerRevisionList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ControllerRevisionList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ControllerRevisionList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ControllerRevisionList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ControllerRevisionList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ControllerRevisionList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ControllerRevisionList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ControllerRevisionList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ControllerRevisionList> Ꮡin, ж<ControllerRevisionList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ControllerRevisionList> DeepCopy(this ж<ControllerRevisionList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ControllerRevisionList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ControllerRevisionList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref ControllerRevisionList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref ControllerRevisionList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref ControllerRevisionList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref ControllerRevisionList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛDeployment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Deployment m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Deployment> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Deployment> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Deployment> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Deployment> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Deployment> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Deployment m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Deployment _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Deployment> Ꮡin, ж<Deployment> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Deployment> DeepCopy(this ж<Deployment> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Deployment> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Deployment @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref Deployment @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref Deployment @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref Deployment @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref Deployment @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛDeploymentCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentCondition m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentCondition> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeploymentCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentCondition> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentCondition> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentCondition m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentCondition _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref DeploymentCondition @in, ж<DeploymentCondition> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentCondition> DeepCopy(this ж<DeploymentCondition> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentCondition @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛDeploymentList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeploymentList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeploymentList> Ꮡin, ж<DeploymentList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentList> DeepCopy(this ж<DeploymentList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeploymentList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeploymentList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeploymentList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref DeploymentList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeploymentList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛDeploymentRollback {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentRollback m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentRollback> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentRollback> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeploymentRollback m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentRollback> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentRollback> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentRollback m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentRollback _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeploymentRollback> Ꮡin, ж<DeploymentRollback> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentRollback> DeepCopy(this ж<DeploymentRollback> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeploymentRollback> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentRollback @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref DeploymentRollback @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref DeploymentRollback @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref DeploymentRollback @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref DeploymentRollback @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛDeploymentSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<DeploymentSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeploymentSpec> Ꮡin, ж<DeploymentSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpec> DeepCopy(this ж<DeploymentSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛDeploymentStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeploymentStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeploymentStatus> Ꮡin, ж<DeploymentStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatus> DeepCopy(this ж<DeploymentStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛDeploymentStrategy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeploymentStrategy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeploymentStrategy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeploymentStrategy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeploymentStrategy m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeploymentStrategy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeploymentStrategy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeploymentStrategy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeploymentStrategy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeploymentStrategy> Ꮡin, ж<DeploymentStrategy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStrategy> DeepCopy(this ж<DeploymentStrategy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeploymentStrategy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛRollbackConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RollbackConfig m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RollbackConfig> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RollbackConfig> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RollbackConfig m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RollbackConfig> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RollbackConfig> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RollbackConfig m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RollbackConfig _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref RollbackConfig @in, ж<RollbackConfig> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollbackConfig> DeepCopy(this ж<RollbackConfig> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RollbackConfig @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛRollingUpdateDeployment {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RollingUpdateDeployment m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RollingUpdateDeployment> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RollingUpdateDeployment> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RollingUpdateDeployment m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RollingUpdateDeployment> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RollingUpdateDeployment> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RollingUpdateDeployment m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RollingUpdateDeployment _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RollingUpdateDeployment> Ꮡin, ж<RollingUpdateDeployment> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDeployment> DeepCopy(this ж<RollingUpdateDeployment> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RollingUpdateDeployment @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛRollingUpdateStatefulSetStrategy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RollingUpdateStatefulSetStrategy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RollingUpdateStatefulSetStrategy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RollingUpdateStatefulSetStrategy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RollingUpdateStatefulSetStrategy m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RollingUpdateStatefulSetStrategy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RollingUpdateStatefulSetStrategy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RollingUpdateStatefulSetStrategy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RollingUpdateStatefulSetStrategy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RollingUpdateStatefulSetStrategy> Ꮡin, ж<RollingUpdateStatefulSetStrategy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateStatefulSetStrategy> DeepCopy(this ж<RollingUpdateStatefulSetStrategy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RollingUpdateStatefulSetStrategy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛScale {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Scale m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Scale> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Scale> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Scale> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Scale> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Scale> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Scale m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Scale _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Scale> Ꮡin, ж<Scale> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Scale> DeepCopy(this ж<Scale> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Scale> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Scale @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref Scale @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref Scale @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref Scale @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref Scale @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛScaleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ScaleSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ScaleSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ScaleSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ScaleSpec m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ScaleSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ScaleSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ScaleSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ScaleSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ScaleSpec @in, ж<ScaleSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleSpec> DeepCopy(this ж<ScaleSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ScaleSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛScaleStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ScaleStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ScaleStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ScaleStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ScaleStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ScaleStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ScaleStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ScaleStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ScaleStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ScaleStatus> Ꮡin, ж<ScaleStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleStatus> DeepCopy(this ж<ScaleStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ScaleStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSet m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSet> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSet> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<StatefulSet> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSet> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSet> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSet m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSet _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatefulSet> Ꮡin, ж<StatefulSet> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSet> DeepCopy(this ж<StatefulSet> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<StatefulSet> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSet @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref StatefulSet @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref StatefulSet @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref StatefulSet @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref StatefulSet @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛStatefulSetCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetCondition m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetCondition> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<StatefulSetCondition> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetCondition> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetCondition> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetCondition m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetCondition _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref StatefulSetCondition @in, ж<StatefulSetCondition> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetCondition> DeepCopy(this ж<StatefulSetCondition> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetCondition @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSetList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetList m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetList> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetList> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatefulSetList m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetList> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetList> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetList m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetList _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatefulSetList> Ꮡin, ж<StatefulSetList> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetList> DeepCopy(this ж<StatefulSetList> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<StatefulSetList> Ꮡin) => v1beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetList @in) => v1beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref StatefulSetList @in) => v1beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref StatefulSetList @in) => v1beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind APILifecycleReplacement(this ref StatefulSetList @in) => v1beta1_package.APILifecycleReplacement⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref StatefulSetList @in) => v1beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v1beta1ᴛStatefulSetOrdinals {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetOrdinals m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetOrdinals> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetOrdinals> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatefulSetOrdinals m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetOrdinals> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetOrdinals> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetOrdinals m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetOrdinals _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref StatefulSetOrdinals @in, ж<StatefulSetOrdinals> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetOrdinals> DeepCopy(this ж<StatefulSetOrdinals> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetOrdinals @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSetPersistentVolumeClaimRetentionPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetPersistentVolumeClaimRetentionPolicy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatefulSetPersistentVolumeClaimRetentionPolicy m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetPersistentVolumeClaimRetentionPolicy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetPersistentVolumeClaimRetentionPolicy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref StatefulSetPersistentVolumeClaimRetentionPolicy @in, ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetPersistentVolumeClaimRetentionPolicy> DeepCopy(this ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetPersistentVolumeClaimRetentionPolicy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSetSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetSpec m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetSpec> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<StatefulSetSpec> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetSpec> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetSpec> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetSpec m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetSpec _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatefulSetSpec> Ꮡin, ж<StatefulSetSpec> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetSpec> DeepCopy(this ж<StatefulSetSpec> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetSpec @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSetStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetStatus m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetStatus> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetStatus> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatefulSetStatus m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetStatus> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetStatus> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetStatus m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetStatus _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatefulSetStatus> Ꮡin, ж<StatefulSetStatus> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetStatus> DeepCopy(this ж<StatefulSetStatus> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetStatus @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
partial class v1beta1ᴛStatefulSetUpdateStrategy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatefulSetUpdateStrategy m) => v1beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatefulSetUpdateStrategy> Ꮡm) => v1beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatefulSetUpdateStrategy> Ꮡm, slice<byte> dAtA) => v1beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatefulSetUpdateStrategy m, slice<byte> dAtA) => v1beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatefulSetUpdateStrategy> Ꮡm) => v1beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatefulSetUpdateStrategy> Ꮡthis) => v1beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatefulSetUpdateStrategy m, slice<byte> dAtA) => v1beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatefulSetUpdateStrategy _) => v1beta1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatefulSetUpdateStrategy> Ꮡin, ж<StatefulSetUpdateStrategy> Ꮡout) => v1beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatefulSetUpdateStrategy> DeepCopy(this ж<StatefulSetUpdateStrategy> Ꮡin) => v1beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatefulSetUpdateStrategy @in) => v1beta1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
