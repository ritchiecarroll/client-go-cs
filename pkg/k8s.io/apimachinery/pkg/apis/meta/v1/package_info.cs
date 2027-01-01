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
using rand = go.math.rand_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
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
[assembly: GoImplement<APIGroup, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<APIGroupList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<APIResourceList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<APIVersions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<CreateOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<DeleteOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<FieldsV1, go.encoding.json_package.Marshaler>]
[assembly: GoImplement<FieldsV1, go.encoding.json_package.Unmarshaler>(Pointer = true)]
[assembly: GoImplement<GetOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<InternalEvent, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<List, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ListMeta, Common>(Pointer = true)]
[assembly: GoImplement<ListMeta, ListInterface>(Pointer = true)]
[assembly: GoImplement<ListMeta, ListMetaAccessor>(Pointer = true)]
[assembly: GoImplement<ListMeta, ShardedListInterface>(Pointer = true)]
[assembly: GoImplement<ListOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MicroTime, go.sigs.k8s.io.randfill_package.SimpleSelfFiller>(Pointer = true)]
[assembly: GoImplement<ObjectMeta, Common>(Pointer = true)]
[assembly: GoImplement<ObjectMeta, ObjectMetaAccessor>(Pointer = true)]
[assembly: GoImplement<ObjectMeta, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Object>(Pointer = true)]
[assembly: GoImplement<PartialObjectMetadata, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PartialObjectMetadataList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<PatchOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Status, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Table, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<TableOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Time, go.sigs.k8s.io.randfill_package.SimpleSelfFiller>(Pointer = true)]
[assembly: GoImplement<TypeMeta, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<UpdateOptions, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<WatchEvent, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, FieldsV1Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(APIGroup))]
[assembly: GoFieldAccess(typeof(APIGroupList))]
[assembly: GoFieldAccess(typeof(APIResource))]
[assembly: GoFieldAccess(typeof(APIResourceList))]
[assembly: GoFieldAccess(typeof(APIVersions))]
[assembly: GoFieldAccess(typeof(ApplyOptions))]
[assembly: GoFieldAccess(typeof(Condition))]
[assembly: GoFieldAccess(typeof(CreateOptions))]
[assembly: GoFieldAccess(typeof(DeleteOptions))]
[assembly: GoFieldAccess(typeof(FieldSelectorRequirement))]
[assembly: GoFieldAccess(typeof(FieldsV1))]
[assembly: GoFieldAccess(typeof(GetOptions))]
[assembly: GoFieldAccess(typeof(LabelSelector))]
[assembly: GoFieldAccess(typeof(LabelSelectorRequirement))]
[assembly: GoFieldAccess(typeof(List))]
[assembly: GoFieldAccess(typeof(ListMeta))]
[assembly: GoFieldAccess(typeof(ListOptions))]
[assembly: GoFieldAccess(typeof(ManagedFieldsEntry))]
[assembly: GoFieldAccess(typeof(ObjectMeta))]
[assembly: GoFieldAccess(typeof(OwnerReference))]
[assembly: GoFieldAccess(typeof(PartialObjectMetadata))]
[assembly: GoFieldAccess(typeof(PartialObjectMetadataList))]
[assembly: GoFieldAccess(typeof(PatchOptions))]
[assembly: GoFieldAccess(typeof(Preconditions))]
[assembly: GoFieldAccess(typeof(RootPaths))]
[assembly: GoFieldAccess(typeof(Status))]
[assembly: GoFieldAccess(typeof(StatusDetails))]
[assembly: GoFieldAccess(typeof(Table))]
[assembly: GoFieldAccess(typeof(TableOptions))]
[assembly: GoFieldAccess(typeof(TableRow))]
[assembly: GoFieldAccess(typeof(UpdateOptions))]
[assembly: GoFieldAccess(typeof(WatchEvent))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.Unknown))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/controller_ref.go", "controller_ref.cs", "ABoygoKClLiCgoKUgoKClKiCgoKCpqiC", "", "", "60=GroupVersion/1/1/1,String/1/1/1,GetName/1/1/3,GetUID/1/1/4,To/1/2/5,To/2/2/6")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/conversion.go", "conversion.cs", "ACRCsoKClIKmsoKCprKCgpSCprKCgqaygoKUgqaygoKmsoKClIKmsoKCprKCgpSCpqKCgoKUgqaygoKUgqaigoKClIKoiKiygqiygqiygqaygoKUgqaygoKotIKotIKmsoKClIKmsoKCqLKCgpSmsoKUgoKUgoKUgqaygoKUgqaygoKUgqaygpSCprKClIKosoKmooKUgpSmooKCrLKCgoKClKaosoKClJSCgqiygpSosoKmgoCCtoKAgraCgpSClIKmqLKClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/deepcopy.go", "deepcopy.cs", "ABcuooKmlIKCgsiCgoK4gg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/duration.go", "duration.cs", "ABxAgoKCgqaCgpSCqIKogq6Y")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/fieldsv1.go", "fieldsv1.cs", "ABcwggALGIKClIKCprKCgoKClKaCgqaCgoKCgoKCgoKCgpSmooKUgoKClKaCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKmgrSCgoKUgpSClNiClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/fieldsv1_byte.go", "fieldsv1_byte.cs", "ABpcgqaCpqKClK6igpSoooKUqKKCuqKCuIKmsoKCgoI=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/generated.pb.go", "generated.pb.cs", "ACBMlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlJSUlMKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKUgpSCgoKCgoKClIKUgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgqaCgoKCgoKCgoKCgqaCgoKClIKUgpSCgoKCgoKClJSCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKCgoKCpqbCgoKCgpSmooKmgoKCgoKCgoKCgoKClJSCgoKCgoKCgqamsoKCgoKUpoKCpqKCgoKCgoKCgoKCgoKCgoKCgpSClIKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKCgoKCpqbCgoKCgpSmooKmgoKCgoKCgoKUlIKUgoKCgoKCpoKCgoKClIKCgpSUgpSCgoKClIKUgpSCgoKUpsKCgoKClKaigqaCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSCgoKCgoKCgoKCgoKCgoKCpqbCgoKCgpSmooKmgoKCgoKCgoKCgoKmgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKClIKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgpSUgpSCgoKCgoKClJSCgoKCgoKCgoKCgoKClIKCgoKCgoKUlIKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKUgpSClIKCgoKCgoKCgpSClIKUgoKCgoKCgoKCgoKCgoKCprKCgoKClKaCgqaigoKCgoKCgoKClIKUgoKCpoKCgoKCgqaCgoKCgpSClIKmgoKClIKCgoKCgoKCgoKCgoKCgoKmgoKClIKCgoKCgoKCgoKCgoKCgoKmgoKClIKCgoKUgpSClIKCgpSClIKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgpSUgpSCgoKUlIKUgoKCgoKCgoKCgoKCgoKCgoKCgoKmsoKCgoKUpoKCpoKCgoKCgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKClJSClIKCgoKCgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKUgoKCgoKUpsKCgoKClKaigqaCgoKCgoKCgoKCgqamwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKClIKUgpSCgoKCgoKCgoKCgoKCgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCgoKCgoKCgpSClIKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKCpsKCgoKClKaigqaCgoKCgoKCgoKCgoKCgoKCgoKCgoKmprKCgoKClKaCgqaCgoKCgoKCgoKCgqamwoKCgoKUpqKCpoKCgoKCgoKClIKUgoKCgoKCgqaCgoKCgoKUgpSygpSCgoKCgrKCpoKCgrKCpqaygpSCgoKygqamsoKUgoKCgoKCgoKClIKCgqaCgoKCgqaCgoKCgoKmsoKUgoKCgoKygqamsoKUgoKCgoKmgrKCpqaygpSCgoKCgqaCgoKmsoKUgoKCgoKCgoKCgoKCgqaygpSCgoKCgqaCgoKCprKClIKCgpSCgpSClIKClIKCgqaClKaygpSCgoKmsoKUgoKCgoKCgoKCpqaygpSCgoKCprKClIKCgoKCgqaygpSCgoKCgoKmsoKUgoKCgoKCprKClIKCgoKCgqaygpSCgoKCgoKCgqaygpSCgoKCgoKCgqaygpSCgoKCgoKCpoKygqamsoKUgoKCgoKCgoKCpqaygpSCgoKCgrKCpqaygpSCgoKCgoKCgoKUgoKUprKClIKCgoKCgoKCgoKUgoKCgoKCgpSCgqaygpSCgoKCgoKCgoKClIKCgoKUgoKmsoKUgoKCgoKCgoKCgoKCgoKCgoKCgpSClIKCgoKCpoKCgoKCpoKygqaCgoKmgrKCpqaygpSCgoKCgoKCgoKCgpSClKaigpSCgoKCprKClIKCgoKCsoKmpqKClIKCprKClIKCgoKCpoKUgoKCgqaygpSCgoKClIKClKaygpSCgoKCgqamsoKUgoKCgoKCprKClIKCgoKmsoKUgoKCgoKCgoKCgoKClIKmsoKUgoKCgoKCgoKmsoKUgoKCgoKCgoKCsoKmgoKCprKClIKCgoKmsoKUgoKCgqaygpSCgoKCgoKmsoKUgoKCgoKmgoKCgqaigpSCgoKCgqamsoKUgoKCgoKCpoKUgpSigpSCspSCgrKUgu6UooKUgrKUgriUooKUAAwalKKClIKylILKlKKClNyUooKUAAgSlKKClNyUooKUAAgSlKKClLiUooKU3JSigpS4lKKClMqUooKUgrKUgoKClIKCgpSCypSigpTclKKClIKClILKlKKClAAHEJSigpQADRyUooKUAAkUlKKClIKylIKCspSCgoKUgoKClIKCgpSCgoKUggARJJSigpQACBKUgoKUuJSigpSCspSCypSCgpSmlKKClO6UooKUypSigpS4lKKClMqUooKUuJSigpQACBKUooKU3JSigpSCspSCAAgSlKKClLiUooKUypSigpTKlKKClNyUooKUypSCgoKUgpSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIKCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoLYgoKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClIKCgoKCgoKUgpSCgoKCpoKCgoKClIKUgoKCgqaCgpSCgpSClIKCgoKCgpSClIKCgoKmgoKUgoKUgpSClIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqa0gpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCprSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaCgpSCgpSClIKUgoKClIKUgpSmgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCtIKUgoKClIKUgoKCgqaCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgoK0gpSCgoKUgpSCgoKCpoKClIKClIKUgoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKC2IKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKC2IKUgoKClIKUgoKCgtiCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "3434=Sprintf/1/1/1,String/1/1/3,Replace/1/2/3,Replace/2/2/3;3469=Sprintf/1/10/1,Sprintf/2/10/2,Sprintf/3/10/3,Sprintf/4/10/4,Replace/1/1/4,Sprintf/5/10/5,Sprintf/6/10/6,Sprintf/7/10/7,Sprintf/8/10/8,Sprintf/9/10/9,Sprintf/10/10/10;3498=Sprintf/1/1/1;3511=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3525=Sprintf/1/6/1,Sprintf/2/6/2,Sprintf/3/6/3,Sprintf/4/6/4,Replace/1/2/4,Replace/2/2/4,Sprintf/5/6/5,Sprintf/6/6/6;3542=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3556=valueToStringGenerated/1/4/1,String/1/1/2,Replace/1/1/2,valueToStringGenerated/2/4/3,valueToStringGenerated/3/4/4,Sprintf/1/1/5,valueToStringGenerated/4/4/6;3573=Sprintf/1/1/1;3585=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3599=Sprintf/1/1/1;3611=Sprintf/1/2/1,Sprintf/2/2/2;3655=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3674=String/1/1/1,Replace/1/2/1,Replace/2/2/1;3687=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3,valueToStringGenerated/1/1/4,String/1/1/5,Replace/1/1/5;3703=Sprintf/1/9/1,Sprintf/2/9/2,Sprintf/3/9/3,Sprintf/4/9/4,valueToStringGenerated/1/2/5,Sprintf/5/9/6,Sprintf/6/9/7,Sprintf/7/9/8,Sprintf/8/9/9,valueToStringGenerated/2/2/10,Sprintf/9/9/11;3725=Sprintf/1/7/1,Sprintf/2/7/2,Sprintf/3/7/3,Sprintf/4/7/4,Replace/1/2/4,Sprintf/5/7/5,Sprintf/6/7/6,Replace/2/2/6,Sprintf/7/7/7;3779=Sprintf/1/10/1,Sprintf/2/10/2,Sprintf/3/10/3,Sprintf/4/10/4,Sprintf/5/10/5,Sprintf/6/10/6,Sprintf/7/10/7,Sprintf/8/10/8,Replace/1/3/8,Replace/2/3/8,Sprintf/9/10/9,Replace/3/3/9,valueToStringGenerated/1/1/10,Sprintf/10/10/14;3805=Sprintf/1/4/1,Sprintf/2/4/2,Sprintf/3/4/3,Sprintf/4/4/4,valueToStringGenerated/1/2/5,valueToStringGenerated/2/2/6;3820=String/1/1/1,Replace/1/2/1,Replace/2/2/1;3840=String/1/1/1,Replace/1/2/1,Replace/2/2/1;3862=Sprintf/1/3/1,valueToStringGenerated/1/1/2,Sprintf/2/3/3,Sprintf/3/3/4;3877=valueToStringGenerated/1/2/1,valueToStringGenerated/2/2/2;3890=Sprintf/1/1/1;3902=Sprintf/1/2/1,Sprintf/2/2/2;3915=Sprintf/1/1/1;3927=String/1/2/1,Replace/1/3/1,Replace/2/3/1,Sprintf/1/4/2,Sprintf/2/4/3,Sprintf/3/4/4,String/2/2/5,Replace/3/3/5,Sprintf/4/4/6;3944=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;3966=Sprintf/1/5/1,Sprintf/2/5/2,Sprintf/3/5/3,Sprintf/4/5/5,Sprintf/5/5/6;3983=Sprintf/1/1/1;3995=Sprintf/1/2/1,Sprintf/2/2/2;4008=Sprintf/1/2/1,Sprintf/2/2/2;4021=Sprintf/1/3/1,Sprintf/2/3/2,Sprintf/3/3/3;4035=Sprintf/1/2/1,Sprintf/2/2/2,Replace/1/2/2,Replace/2/2/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/group_version.go", "group_version.cs", "ACBIooKUgpQACBqigpQABxiigpSClAAIGoIABxiCqoSCqIKUgpSogoKClKaCgoKUgoKUgqiCqII=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/helpers.go", "helpers.cs", "ACRIooKUgpSCgoKClJSCgqS0tLS0pIKClJSCgq6igpSCgpSCpIKWtKS2qoKCgqa4ooKkgoKUgoKUkrS0tLS2pKQACAyogoKmpoKmqIKCgqaCgpSmooKCgqaogoKoooKUqIKCqKKClKiCAAUUoqiCgoKogoKoooKogqyCgoKCgoKCAAISooKClIKCgpSUqIKClIKUpoKUooKClIKCgpSUppSCgpSClAAGQKKCgoKClIKUpKSC2A==", "", "", "173=Key/1/1/1,Values/1/1/3,List/1/1/3;254=OneTermEqualSelector/1/1/1,String/1/1/1;285=GetUID/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/labels.go", "labels.cs", "ABQqgoSolIKmlKiihJSClIKoog==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/meta.go", "meta.cs", "AGDiAZSCgoKCgoKCgoKUloKogqaUmIKCgoKCgoKCgoKCgoKCgoKUgoKUgpSClIKCgoKCgoKClIKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/micro_time.go", "micro_time.cs", "AB9QoqiCqoKogqiigpSosoKUqLKClIKUqLKClKiygpSClKqCqIKCgqaCgoKmgoKmgqaCgoKUgoKmgoKmgqiCgoKWgoKmgoKmgqiihKamooKUrpiWooSm")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/micro_time_fuzz.go", "micro_time_fuzz.cs", "ABo6soKaqA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/micro_time_proto.go", "micro_time_proto.cs", "ABY0ooKogt6igpSogoKClIKCqIKCqKKClKiigpSoooKU", "", "", "31=Unix/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/register.go", "register.cs", "AB9AmKjMgqiWlAACFKKCqoQABhKCqKLepoKUlg==", "", "", "57=WithKind/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/time.go", "time.cs", "AB1QoqiCqoKogqiigpSosoKUqLKClIKUqoKogoKogoKCpoKCgqaCgqaCpoKCgpSCgqaCgqaCqIKCgpaCgqaCgqaCqKKElIKEgoKmooKmqKKClIKCrpiWooSm")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/time_fuzz.go", "time_fuzz.cs", "ABo6soKaqA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/time_proto.go", "time_proto.cs", "ABtOooKUAAQUooKUqIKCgpSCgpyCqKKClKiigpSoooKU", "", "", "34=Unix/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/types.go", "types.cs", "AJgB/guiAIMBggiCAAw0gqiCqIKmgg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8AAcQgqbKgqYADRyCptyCptyCpu6CpgAJFIKm7oKmAAkUgqbugqbKgqbcgqbcgqbugqbcgqYACBKCpgAOHoKmAAoWgqYAEiaCpgAJFIKmyoKm3IKmuIKmAAcQgqbcgqbKgqbcgqbKgqYACRSCpu6CpgAJFIKm7oKmAAgSgqbKgqbugqYABxCCptyCpu6C")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/watch.go", "watch.cs", "ACBUsoKW9qSmgqaygoKChMqmgs6CgoKClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/zz_generated.conversion.go", "zz_generated.conversion.cs", "ACBKgqqigIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakgIakpqaAkpSkgJKCpqSAkoKmpKiCpqaAkoKmpoCSgqakgJKCpqSAkpSkgJKCpqSmppKCppSogqamgJKCpqSAkoKmpICSgqakgJKCpqSAkoKmpICSgqakgJKCpqSAkoKmpICSgqakgJKCpqSAkoKmpKiCpqaAkpSkgJKCpqSAkoKmpICSgqakqIKmpoCSgqakgJKCpqSogqamgJKUpICSgqakgJKCpqSogg==", "44-46:1;49-51:2;54-56:3;59-61:4;64-66:5;69-71:6;74-76:7;79-81:8;84-86:9;89-91:10;94-96:11;99-101:12;104-106:13;109-111:14;114-116:15;119-121:16;124-126:17;129-131:18;134-136:19;139-141:20;144-146:21;149-151:22;154-156:23;159-161:24;164-166:25;169-171:26;174-176:27;179-181:28;184-186:29;189-191:30;194-196:31;199-201:32;204-206:33;209-211:34;214-216:35;219-221:36;224-226:37;229-231:38;234-236:39;239-241:40;244-246:41;249-251:42;254-256:43;259-261:44;264-266:45;269-271:46;274-276:47")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABg8soKCgoKClIKCgoKUqIKClIKCqIKClKiygoKCgoKCpqiCgpSCgqiCgpSosoKCgoKUgoKClIKCgpSogoKUgoKosoKCgoKCgqaogoKUgoKogoKUqLKCgoKCgpSCgoKUqIKClIKCqIKClKiygoKCgoKUqIKClIKCqKKCgqiigpSCgqiygoKCgoKUqIKClIKCqIKClKiygoKCgoKUgoKClIKCgpSCgoKUgoKClIKCgpSogoKUgoKogoKUqKKCqKKClIKCqLKCgoKClKiCgpSCgqiigoKoooKUgoKogoKUqKKCqKKClIKCqKKCqKKClIKCqKKCqKKClIKCqKKCqKKClIKCqKKCqKKClIKCqKKCqKKClIKCqKKCgpSoooKUgoKosoKCgoKCpoKCgoKmqIKClIKCqLKCgoKClKiCgpSCgqiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSogoKUgoKosoKCgoKClIKCgpSogoKUgoKogoKUqLKCgoKUgoKUqIKClIKCqKKClIKCqLKCgoKClIKCgpSCgoKCpoKCgoKmgoKCgqaCgoKUgoKCgqaogoKUgoKosoKCgoKUgoKClKiCgpSCgqiygoKCqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqKKCqKKClIKCqLKCgoKCgpSCgoKUqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKClKiCgpSCgqiigqiigpSCgqiigqiigpSCgqiygoKCgoKClKiCgpSCgqiCgpSoooKoooKUgoKosoKCgoKUqIKClIKCqLKCgoKCgoKUgoKCgqaogoKUgoKogoKUqKKCqKKClIKCqKKCgqiigpSCgqiCgpSoooKCqKKCqKKClIKCqKKClIKCqKKCqKKClIKCqLKCgoKCgpSogoKUgoKogoKUqLKCgoKCuoKClIKCqLKCgqiCgpSCgqiCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/zz_generated.defaults.go", "zz_generated.defaults.cs", "ABY+gg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using static global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rand = global::go.math.rand_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;

[GoPackage("v1", ImportPath = "k8s.io/apimachinery/pkg/apis/meta/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Common {}
    public partial interface FieldsV1Reader {}
    public partial interface ListInterface {}
    public partial interface ListMetaAccessor {}
    public partial interface Object {}
    public partial interface ObjectMetaAccessor {}
    public partial interface ShardedListInterface {}
    public partial interface Type {}
    [GoBoxViews] public partial struct APIGroup {}
    [GoBoxViews] public partial struct APIGroupList {}
    [GoBoxViews] public partial struct APIResource {}
    [GoBoxViews] public partial struct APIResourceList {}
    [GoBoxViews] public partial struct APIVersions {}
    [GoBoxViews] public partial struct ApplyOptions {}
    public partial struct CauseType {}
    [GoBoxViews] public partial struct Condition {}
    public partial struct ConditionStatus {}
    [GoBoxViews] public partial struct CreateOptions {}
    [GoBoxViews] public partial struct DeleteOptions {}
    public partial struct DeletionPropagation {}
    public partial struct Duration {}
    public partial struct FieldSelectorOperator {}
    [GoBoxViews] public partial struct FieldSelectorRequirement {}
    [GoBoxViews] public partial struct FieldsV1 {}
    [GoBoxViews] public partial struct GetOptions {}
    public partial struct GroupKind {}
    public partial struct GroupResource {}
    public partial struct GroupVersion {}
    public partial struct GroupVersionForDiscovery {}
    public partial struct GroupVersionKind {}
    public partial struct GroupVersionResource {}
    public partial struct IncludeObjectPolicy {}
    public partial struct InternalEvent {}
    [GoBoxViews] public partial struct LabelSelector {}
    public partial struct LabelSelectorOperator {}
    [GoBoxViews] public partial struct LabelSelectorRequirement {}
    [GoBoxViews] public partial struct List {}
    [GoBoxViews] public partial struct ListMeta {}
    [GoBoxViews] public partial struct ListOptions {}
    [GoBoxViews] public partial struct ManagedFieldsEntry {}
    public partial struct ManagedFieldsOperationType {}
    public partial struct MicroTime {}
    [GoBoxViews] public partial struct ObjectMeta {}
    [GoBoxViews] public partial struct OwnerReference {}
    [GoBoxViews] public partial struct PartialObjectMetadata {}
    [GoBoxViews] public partial struct PartialObjectMetadataList {}
    public partial struct Patch {}
    [GoBoxViews] public partial struct PatchOptions {}
    [GoBoxViews] public partial struct Preconditions {}
    public partial struct ResourceVersionMatch {}
    [GoBoxViews] public partial struct RootPaths {}
    public partial struct RowConditionType {}
    public partial struct ServerAddressByClientCIDR {}
    public partial struct ShardInfo {}
    [GoBoxViews] public partial struct Status {}
    public partial struct StatusCause {}
    [GoBoxViews] public partial struct StatusDetails {}
    public partial struct StatusReason {}
    [GoBoxViews] public partial struct Table {}
    public partial struct TableColumnDefinition {}
    [GoBoxViews] public partial struct TableOptions {}
    [GoBoxViews] public partial struct TableRow {}
    public partial struct TableRowCondition {}
    public partial struct Time {}
    public partial struct Timestamp {}
    public partial struct TypeMeta {}
    [GoBoxViews] public partial struct UpdateOptions {}
    public partial struct Verbs {}
    [GoBoxViews] public partial struct WatchEvent {}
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
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcborꓸdirect() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸptr() => builtin.initPackage(typeof(global::go.k8s.io.utils.ptr_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸrandfill() => builtin.initPackage(typeof(sigs.k8s.io.randfill_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.APIGroup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAPIGroup;
[GoMethodHost(typeof(v1_package.APIGroupList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAPIGroupList;
[GoMethodHost(typeof(v1_package.APIResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAPIResource;
[GoMethodHost(typeof(v1_package.APIResourceList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAPIResourceList;
[GoMethodHost(typeof(v1_package.APIVersions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛAPIVersions;
[GoMethodHost(typeof(v1_package.ApplyOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛApplyOptions;
[GoMethodHost(typeof(v1_package.Condition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCondition;
[GoMethodHost(typeof(v1_package.CreateOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCreateOptions;
[GoMethodHost(typeof(v1_package.DeleteOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDeleteOptions;
[GoMethodHost(typeof(v1_package.Duration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛDuration;
[GoMethodHost(typeof(v1_package.FieldSelectorRequirement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFieldSelectorRequirement;
[GoMethodHost(typeof(v1_package.FieldsV1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛFieldsV1;
[GoMethodHost(typeof(v1_package.GetOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGetOptions;
[GoMethodHost(typeof(v1_package.GroupKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupKind;
[GoMethodHost(typeof(v1_package.GroupResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupResource;
[GoMethodHost(typeof(v1_package.GroupVersion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupVersion;
[GoMethodHost(typeof(v1_package.GroupVersionForDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupVersionForDiscovery;
[GoMethodHost(typeof(v1_package.GroupVersionKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupVersionKind;
[GoMethodHost(typeof(v1_package.GroupVersionResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛGroupVersionResource;
[GoMethodHost(typeof(v1_package.InternalEvent)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛInternalEvent;
[GoMethodHost(typeof(v1_package.LabelSelector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLabelSelector;
[GoMethodHost(typeof(v1_package.LabelSelectorRequirement)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛLabelSelectorRequirement;
[GoMethodHost(typeof(v1_package.List)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛList;
[GoMethodHost(typeof(v1_package.ListMeta)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛListMeta;
[GoMethodHost(typeof(v1_package.ListOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛListOptions;
[GoMethodHost(typeof(v1_package.ManagedFieldsEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛManagedFieldsEntry;
[GoMethodHost(typeof(v1_package.MicroTime)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛMicroTime;
[GoMethodHost(typeof(v1_package.ObjectMeta)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛObjectMeta;
[GoMethodHost(typeof(v1_package.OwnerReference)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛOwnerReference;
[GoMethodHost(typeof(v1_package.PartialObjectMetadata)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPartialObjectMetadata;
[GoMethodHost(typeof(v1_package.PartialObjectMetadataList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPartialObjectMetadataList;
[GoMethodHost(typeof(v1_package.Patch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPatch;
[GoMethodHost(typeof(v1_package.PatchOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPatchOptions;
[GoMethodHost(typeof(v1_package.Preconditions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPreconditions;
[GoMethodHost(typeof(v1_package.RootPaths)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛRootPaths;
[GoMethodHost(typeof(v1_package.ServerAddressByClientCIDR)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛServerAddressByClientCIDR;
[GoMethodHost(typeof(v1_package.ShardInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛShardInfo;
[GoMethodHost(typeof(v1_package.Status)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatus;
[GoMethodHost(typeof(v1_package.StatusCause)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatusCause;
[GoMethodHost(typeof(v1_package.StatusDetails)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛStatusDetails;
[GoMethodHost(typeof(v1_package.Table)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTable;
[GoMethodHost(typeof(v1_package.TableColumnDefinition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTableColumnDefinition;
[GoMethodHost(typeof(v1_package.TableOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTableOptions;
[GoMethodHost(typeof(v1_package.TableRow)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTableRow;
[GoMethodHost(typeof(v1_package.TableRowCondition)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTableRowCondition;
[GoMethodHost(typeof(v1_package.Time)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTime;
[GoMethodHost(typeof(v1_package.Timestamp)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTimestamp;
[GoMethodHost(typeof(v1_package.TypeMeta)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛTypeMeta;
[GoMethodHost(typeof(v1_package.UpdateOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛUpdateOptions;
[GoMethodHost(typeof(v1_package.Verbs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛVerbs;
[GoMethodHost(typeof(v1_package.WatchEvent)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛWatchEvent;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛAPIGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIGroup m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIGroup> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIGroup> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIGroup m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIGroup> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIGroup> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIGroup m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this APIGroup _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIGroup> Ꮡin, ж<APIGroup> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIGroup> DeepCopy(this ж<APIGroup> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIGroup> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIGroup @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛAPIGroupList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIGroupList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIGroupList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIGroupList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIGroupList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIGroupList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIGroupList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIGroupList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this APIGroupList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIGroupList> Ꮡin, ж<APIGroupList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIGroupList> DeepCopy(this ж<APIGroupList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIGroupList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIGroupList @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛAPIResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIResource m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIResource> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIResource> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIResource m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIResource> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIResource> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIResource m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this APIResource _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIResource> Ꮡin, ж<APIResource> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIResource> DeepCopy(this ж<APIResource> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIResource @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛAPIResourceList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIResourceList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIResourceList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIResourceList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIResourceList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIResourceList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIResourceList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIResourceList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this APIResourceList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIResourceList> Ꮡin, ж<APIResourceList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIResourceList> DeepCopy(this ж<APIResourceList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIResourceList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIResourceList @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛAPIVersions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIVersions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIVersions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIVersions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIVersions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIVersions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIVersions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this APIVersions apiVersions) => v1_package.String⁔(apiVersions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this APIVersions apiVersions) => v1_package.GoString⁔(apiVersions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this APIVersions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIVersions> Ꮡin, ж<APIVersions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIVersions> DeepCopy(this ж<APIVersions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIVersions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIVersions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛApplyOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ApplyOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ApplyOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ApplyOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ApplyOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ApplyOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ApplyOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ApplyOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PatchOptions ToPatchOptions(this ApplyOptions oʗp) => v1_package.ToPatchOptions⁔(oʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ApplyOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ApplyOptions> Ꮡin, ж<ApplyOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ApplyOptions> DeepCopy(this ж<ApplyOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ApplyOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Condition m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Condition> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Condition> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Condition> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Condition> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Condition> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Condition m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Condition _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Condition @in, ж<Condition> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Condition> DeepCopy(this ж<Condition> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Condition @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛCreateOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref CreateOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<CreateOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<CreateOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref CreateOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<CreateOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<CreateOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref CreateOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this CreateOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<CreateOptions> Ꮡin, ж<CreateOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CreateOptions> DeepCopy(this ж<CreateOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<CreateOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this CreateOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDeleteOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref DeleteOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<DeleteOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<DeleteOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref DeleteOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<DeleteOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<DeleteOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref DeleteOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this DeleteOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<DeleteOptions> Ꮡin, ж<DeleteOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeleteOptions> DeepCopy(this ж<DeleteOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<DeleteOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this DeleteOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛDuration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref Duration d, slice<byte> b) => v1_package.UnmarshalJSON⁔(ref d, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Duration d) => v1_package.MarshalJSON⁔(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any ToUnstructured(this Duration d) => v1_package.ToUnstructured⁔(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPISchemaType(this Duration _) => v1_package.OpenAPISchemaType⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPISchemaFormat(this Duration _) => v1_package.OpenAPISchemaFormat⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Duration m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Duration> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Duration> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Duration m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Duration> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Duration> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Duration m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Duration @in, ж<Duration> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Duration> DeepCopy(this ж<Duration> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Duration @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛFieldSelectorRequirement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FieldSelectorRequirement m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FieldSelectorRequirement> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FieldSelectorRequirement> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref FieldSelectorRequirement m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<FieldSelectorRequirement> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<FieldSelectorRequirement> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref FieldSelectorRequirement m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FieldSelectorRequirement _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FieldSelectorRequirement> Ꮡin, ж<FieldSelectorRequirement> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldSelectorRequirement> DeepCopy(this ж<FieldSelectorRequirement> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FieldSelectorRequirement @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛFieldsV1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this FieldsV1 _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<FieldsV1> DeepCopy(this ж<FieldsV1> Ꮡf) => v1_package.DeepCopy⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<FieldsV1> Ꮡf) => v1_package.Marshal⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<FieldsV1> Ꮡf, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡf, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<FieldsV1> Ꮡf, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡf, dAtA);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static nint /*n*/ Size(this ж<FieldsV1> Ꮡf) => v1_package.Size⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ж<FieldsV1> Ꮡf, slice<byte> dAtA) => v1_package.Unmarshal⁔(Ꮡf, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this FieldsV1 f) => v1_package.String⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this FieldsV1 f, FieldsV1 f2) => v1_package.Equal⁔(f, f2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldsV1Reader GetRawReader(this ж<FieldsV1> Ꮡf) => v1_package.GetRawReader⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> GetRawBytes(this ж<FieldsV1> Ꮡf) => v1_package.GetRawBytes⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetRawString(this ж<FieldsV1> Ꮡf) => v1_package.GetRawString⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRawBytes(this ж<FieldsV1> Ꮡf, slice<byte> b) => v1_package.SetRawBytes⁔(Ꮡf, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRawString(this ж<FieldsV1> Ꮡf, @string s) => v1_package.SetRawString⁔(Ꮡf, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<FieldsV1> Ꮡf, ж<FieldsV1> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡf, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref FieldsV1 m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this FieldsV1 fʗp) => v1_package.MarshalJSON⁔(fʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<FieldsV1> Ꮡf, slice<byte> b) => v1_package.UnmarshalJSON⁔(Ꮡf, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this FieldsV1 fʗp) => v1_package.MarshalCBOR⁔(fʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ж<FieldsV1> Ꮡf, slice<byte> b) => v1_package.UnmarshalCBOR⁔(Ꮡf, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint getContentType(this FieldsV1 fʗp) => v1_package.getContentType⁔(fʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this FieldsV1 @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGetOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GetOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GetOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GetOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GetOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GetOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GetOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GetOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this GetOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GetOptions @in, ж<GetOptions> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GetOptions> DeepCopy(this ж<GetOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<GetOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GetOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupKind m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupKind> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupKind> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupKind m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupKind> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupKind m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GroupKind> Ꮡgk) => v1_package.String⁔(Ꮡgk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupKind @in, ж<GroupKind> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupKind> DeepCopy(this ж<GroupKind> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupKind @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupResource m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupResource> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupResource> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupResource m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupResource> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupResource m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GroupResource> Ꮡgr) => v1_package.String⁔(Ꮡgr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupResource @in, ж<GroupResource> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupResource> DeepCopy(this ж<GroupResource> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupResource @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupVersion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupVersion m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupVersion> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupVersion> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupVersion m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupVersion> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupVersion m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupVersion gv) => v1_package.Empty⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupVersion gv) => v1_package.String⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this GroupVersion gv) => v1_package.MarshalJSON⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmarshal(this ref GroupVersion gv, slice<byte> value) => v1_package.unmarshal⁔(ref gv, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref GroupVersion gv, slice<byte> value) => v1_package.UnmarshalJSON⁔(ref gv, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalText(this ref GroupVersion gv, slice<byte> value) => v1_package.UnmarshalText⁔(ref gv, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupVersion @in, ж<GroupVersion> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupVersion> DeepCopy(this ж<GroupVersion> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupVersion @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupVersionForDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupVersionForDiscovery m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupVersionForDiscovery> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupVersionForDiscovery> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupVersionForDiscovery m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupVersionForDiscovery> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GroupVersionForDiscovery> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupVersionForDiscovery m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this GroupVersionForDiscovery _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupVersionForDiscovery @in, ж<GroupVersionForDiscovery> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupVersionForDiscovery> DeepCopy(this ж<GroupVersionForDiscovery> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupVersionForDiscovery @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupVersionKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupVersionKind m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupVersionKind> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupVersionKind> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupVersionKind m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupVersionKind> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupVersionKind m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupVersionKind gvk) => v1_package.String⁔(gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupVersionKind @in, ж<GroupVersionKind> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupVersionKind> DeepCopy(this ж<GroupVersionKind> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupVersionKind @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛGroupVersionResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref GroupVersionResource m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<GroupVersionResource> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<GroupVersionResource> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref GroupVersionResource m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<GroupVersionResource> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref GroupVersionResource m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<GroupVersionResource> Ꮡgvr) => v1_package.String⁔(Ꮡgvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref GroupVersionResource @in, ж<GroupVersionResource> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GroupVersionResource> DeepCopy(this ж<GroupVersionResource> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this GroupVersionResource @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛInternalEvent {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ref InternalEvent e) => v1_package.GetObjectKind⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<InternalEvent> Ꮡe) => v1_package.DeepCopyObject⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ref InternalEvent @in, ж<InternalEvent> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InternalEvent> DeepCopy(this ж<InternalEvent> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this InternalEvent @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛLabelSelector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LabelSelector m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LabelSelector> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LabelSelector> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref LabelSelector m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LabelSelector> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LabelSelector> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LabelSelector m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LabelSelector _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LabelSelector> Ꮡin, ж<LabelSelector> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelector> DeepCopy(this ж<LabelSelector> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LabelSelector @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛLabelSelectorRequirement {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref LabelSelectorRequirement m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<LabelSelectorRequirement> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<LabelSelectorRequirement> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref LabelSelectorRequirement m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<LabelSelectorRequirement> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<LabelSelectorRequirement> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref LabelSelectorRequirement m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this LabelSelectorRequirement _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<LabelSelectorRequirement> Ꮡin, ж<LabelSelectorRequirement> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<LabelSelectorRequirement> DeepCopy(this ж<LabelSelectorRequirement> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this LabelSelectorRequirement @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref List m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<List> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<List> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref List m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<List> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<List> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref List m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this List _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<List> Ꮡin, ж<List> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<List> DeepCopy(this ж<List> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<List> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this List @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛListMeta {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ListMeta m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ListMeta> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ListMeta> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ListMeta m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ListMeta> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ListMeta> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ListMeta m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetResourceVersion(this ref ListMeta meta) => v1_package.GetResourceVersion⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetResourceVersion(this ref ListMeta meta, @string version) => v1_package.SetResourceVersion⁔(ref meta, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSelfLink(this ref ListMeta meta) => v1_package.GetSelfLink⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSelfLink(this ref ListMeta meta, @string selfLink) => v1_package.SetSelfLink⁔(ref meta, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetContinue(this ref ListMeta meta) => v1_package.GetContinue⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetContinue(this ref ListMeta meta, @string c) => v1_package.SetContinue⁔(ref meta, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<int64> GetRemainingItemCount(this ref ListMeta meta) => v1_package.GetRemainingItemCount⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetRemainingItemCount(this ref ListMeta meta, ж<int64> Ꮡc) => v1_package.SetRemainingItemCount⁔(ref meta, Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShardInfo> GetShardInfo(this ref ListMeta meta) => v1_package.GetShardInfo⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetShardInfo(this ref ListMeta meta, ж<ShardInfo> Ꮡs) => v1_package.SetShardInfo⁔(ref meta, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ListInterface GetListMeta(this ж<ListMeta> Ꮡobj) => v1_package.GetListMeta⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ListMeta _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ListMeta> Ꮡin, ж<ListMeta> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ListMeta> DeepCopy(this ж<ListMeta> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ListMeta @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛListOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ListOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ListOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ListOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ListOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ListOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ListOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ListOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ListOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ListOptions> Ꮡin, ж<ListOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ListOptions> DeepCopy(this ж<ListOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ListOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ListOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛManagedFieldsEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ManagedFieldsEntry m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ManagedFieldsEntry> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ManagedFieldsEntry> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ManagedFieldsEntry m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ManagedFieldsEntry> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ManagedFieldsEntry> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ManagedFieldsEntry m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ManagedFieldsEntry _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ManagedFieldsEntry> Ꮡin, ж<ManagedFieldsEntry> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ManagedFieldsEntry> DeepCopy(this ж<ManagedFieldsEntry> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ManagedFieldsEntry @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛMicroTime {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref MicroTime m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref MicroTime t, ж<MicroTime> Ꮡout) => v1_package.DeepCopyInto⁔(ref t, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsZero(this ж<MicroTime> Ꮡt) => v1_package.IsZero⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Before(this ж<MicroTime> Ꮡt, ж<MicroTime> Ꮡu) => v1_package.Before⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this ж<MicroTime> Ꮡt, ж<MicroTime> Ꮡu) => v1_package.Equal⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool BeforeTime(this ж<MicroTime> Ꮡt, ж<Time> Ꮡu) => v1_package.BeforeTime⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool EqualTime(this ж<MicroTime> Ꮡt, ж<Time> Ꮡu) => v1_package.EqualTime⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref MicroTime t, slice<byte> b) => v1_package.UnmarshalJSON⁔(ref t, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ref MicroTime t, slice<byte> b) => v1_package.UnmarshalCBOR⁔(ref t, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalQueryParameter(this ref MicroTime t, @string str) => v1_package.UnmarshalQueryParameter⁔(ref t, str);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this MicroTime tʗp) => v1_package.MarshalJSON⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this MicroTime tʗp) => v1_package.MarshalCBOR⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPISchemaType(this MicroTime _) => v1_package.OpenAPISchemaType⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPISchemaFormat(this MicroTime _) => v1_package.OpenAPISchemaFormat⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) MarshalQueryParameter(this MicroTime tʗp) => v1_package.MarshalQueryParameter⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RandFill(this ж<MicroTime> Ꮡt, ж<rand.Rand> Ꮡr) => v1_package.RandFill⁔(Ꮡt, Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Timestamp> ProtoMicroTime(this ж<MicroTime> Ꮡm) => v1_package.ProtoMicroTime⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<MicroTime> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref MicroTime m, slice<byte> data) => v1_package.Unmarshal⁔(ref m, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> data, error err) Marshal(this ж<MicroTime> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<MicroTime> Ꮡm, slice<byte> data) => v1_package.MarshalTo⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<MicroTime> Ꮡm, slice<byte> data) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MicroTime> DeepCopy(this ж<MicroTime> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this MicroTime @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛObjectMeta {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ObjectMeta m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ObjectMeta> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ObjectMeta> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<ObjectMeta> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ObjectMeta> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ObjectMeta> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ObjectMeta m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Object GetObjectMeta(this ж<ObjectMeta> Ꮡobj) => v1_package.GetObjectMeta⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamespace(this ref ObjectMeta meta) => v1_package.GetNamespace⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetNamespace(this ref ObjectMeta meta, @string @namespace) => v1_package.SetNamespace⁔(ref meta, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName(this ref ObjectMeta meta) => v1_package.GetName⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetName(this ref ObjectMeta meta, @string name) => v1_package.SetName⁔(ref meta, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetGenerateName(this ref ObjectMeta meta) => v1_package.GetGenerateName⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGenerateName(this ref ObjectMeta meta, @string generateName) => v1_package.SetGenerateName⁔(ref meta, generateName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static types.UID GetUID(this ref ObjectMeta meta) => v1_package.GetUID⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUID(this ref ObjectMeta meta, types.UID uid) => v1_package.SetUID⁔(ref meta, uid);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetResourceVersion(this ref ObjectMeta meta) => v1_package.GetResourceVersion⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetResourceVersion(this ref ObjectMeta meta, @string version) => v1_package.SetResourceVersion⁔(ref meta, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 GetGeneration(this ref ObjectMeta meta) => v1_package.GetGeneration⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGeneration(this ref ObjectMeta meta, int64 generation) => v1_package.SetGeneration⁔(ref meta, generation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetSelfLink(this ref ObjectMeta meta) => v1_package.GetSelfLink⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetSelfLink(this ref ObjectMeta meta, @string selfLink) => v1_package.SetSelfLink⁔(ref meta, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Time GetCreationTimestamp(this ref ObjectMeta meta) => v1_package.GetCreationTimestamp⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCreationTimestamp(this ref ObjectMeta meta, Time creationTimestamp) => v1_package.SetCreationTimestamp⁔(ref meta, creationTimestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Time> GetDeletionTimestamp(this ref ObjectMeta meta) => v1_package.GetDeletionTimestamp⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDeletionTimestamp(this ref ObjectMeta meta, ж<Time> ᏑdeletionTimestamp) => v1_package.SetDeletionTimestamp⁔(ref meta, ᏑdeletionTimestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<int64> GetDeletionGracePeriodSeconds(this ref ObjectMeta meta) => v1_package.GetDeletionGracePeriodSeconds⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetDeletionGracePeriodSeconds(this ref ObjectMeta meta, ж<int64> ᏑdeletionGracePeriodSeconds) => v1_package.SetDeletionGracePeriodSeconds⁔(ref meta, ᏑdeletionGracePeriodSeconds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> GetLabels(this ref ObjectMeta meta) => v1_package.GetLabels⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetLabels(this ref ObjectMeta meta, map<@string, @string> labels) => v1_package.SetLabels⁔(ref meta, labels);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> GetAnnotations(this ref ObjectMeta meta) => v1_package.GetAnnotations⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetAnnotations(this ref ObjectMeta meta, map<@string, @string> annotations) => v1_package.SetAnnotations⁔(ref meta, annotations);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetFinalizers(this ref ObjectMeta meta) => v1_package.GetFinalizers⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetFinalizers(this ref ObjectMeta meta, slice<@string> finalizers) => v1_package.SetFinalizers⁔(ref meta, finalizers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<OwnerReference> GetOwnerReferences(this ref ObjectMeta meta) => v1_package.GetOwnerReferences⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetOwnerReferences(this ref ObjectMeta meta, slice<OwnerReference> references) => v1_package.SetOwnerReferences⁔(ref meta, references);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ManagedFieldsEntry> GetManagedFields(this ref ObjectMeta meta) => v1_package.GetManagedFields⁔(ref meta);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetManagedFields(this ref ObjectMeta meta, slice<ManagedFieldsEntry> managedFields) => v1_package.SetManagedFields⁔(ref meta, managedFields);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ObjectMeta _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ObjectMeta> Ꮡin, ж<ObjectMeta> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMeta> DeepCopy(this ж<ObjectMeta> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ObjectMeta @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛOwnerReference {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref OwnerReference m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<OwnerReference> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<OwnerReference> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref OwnerReference m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<OwnerReference> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<OwnerReference> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref OwnerReference m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this OwnerReference _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<OwnerReference> Ꮡin, ж<OwnerReference> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<OwnerReference> DeepCopy(this ж<OwnerReference> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this OwnerReference @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛPartialObjectMetadata {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PartialObjectMetadata m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PartialObjectMetadata> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PartialObjectMetadata> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<PartialObjectMetadata> Ꮡm, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PartialObjectMetadata> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PartialObjectMetadata> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PartialObjectMetadata m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PartialObjectMetadata _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PartialObjectMetadata> Ꮡin, ж<PartialObjectMetadata> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartialObjectMetadata> DeepCopy(this ж<PartialObjectMetadata> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PartialObjectMetadata> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PartialObjectMetadata @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛPartialObjectMetadataList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PartialObjectMetadataList m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PartialObjectMetadataList> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PartialObjectMetadataList> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PartialObjectMetadataList m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PartialObjectMetadataList> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PartialObjectMetadataList> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PartialObjectMetadataList m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PartialObjectMetadataList _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PartialObjectMetadataList> Ꮡin, ж<PartialObjectMetadataList> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartialObjectMetadataList> DeepCopy(this ж<PartialObjectMetadataList> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PartialObjectMetadataList> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PartialObjectMetadataList @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛPatch {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Patch m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Patch> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Patch> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Patch m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Patch> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Patch> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Patch m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Patch _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Patch @in, ж<Patch> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Patch> DeepCopy(this ж<Patch> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Patch @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛPatchOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref PatchOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<PatchOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<PatchOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref PatchOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<PatchOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<PatchOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref PatchOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this PatchOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<PatchOptions> Ꮡin, ж<PatchOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PatchOptions> DeepCopy(this ж<PatchOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<PatchOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this PatchOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛPreconditions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Preconditions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Preconditions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Preconditions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Preconditions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Preconditions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Preconditions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Preconditions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Preconditions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Preconditions> Ꮡin, ж<Preconditions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Preconditions> DeepCopy(this ж<Preconditions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Preconditions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛRootPaths {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RootPaths m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RootPaths> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RootPaths> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RootPaths m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RootPaths> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RootPaths> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RootPaths m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RootPaths _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RootPaths> Ꮡin, ж<RootPaths> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RootPaths> DeepCopy(this ж<RootPaths> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RootPaths @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛServerAddressByClientCIDR {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ServerAddressByClientCIDR m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ServerAddressByClientCIDR> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ServerAddressByClientCIDR> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ServerAddressByClientCIDR m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ServerAddressByClientCIDR> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ServerAddressByClientCIDR> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ServerAddressByClientCIDR m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ServerAddressByClientCIDR _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ServerAddressByClientCIDR @in, ж<ServerAddressByClientCIDR> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServerAddressByClientCIDR> DeepCopy(this ж<ServerAddressByClientCIDR> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ServerAddressByClientCIDR @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛShardInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref ShardInfo m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<ShardInfo> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<ShardInfo> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref ShardInfo m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<ShardInfo> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<ShardInfo> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref ShardInfo m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this ShardInfo _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ShardInfo @in, ж<ShardInfo> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShardInfo> DeepCopy(this ж<ShardInfo> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this ShardInfo @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛStatus {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Status m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Status> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Status> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Status m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Status> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Status> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Status m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Status _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Status> Ꮡin, ж<Status> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Status> DeepCopy(this ж<Status> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Status> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Status @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛStatusCause {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatusCause m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatusCause> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatusCause> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatusCause m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatusCause> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatusCause> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatusCause m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatusCause _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref StatusCause @in, ж<StatusCause> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatusCause> DeepCopy(this ж<StatusCause> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatusCause @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛStatusDetails {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref StatusDetails m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<StatusDetails> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<StatusDetails> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref StatusDetails m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<StatusDetails> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<StatusDetails> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref StatusDetails m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this StatusDetails _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<StatusDetails> Ꮡin, ж<StatusDetails> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StatusDetails> DeepCopy(this ж<StatusDetails> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this StatusDetails @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTable {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Table _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Table> Ꮡin, ж<Table> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Table> DeepCopy(this ж<Table> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Table> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Table @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTableColumnDefinition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TableColumnDefinition _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TableColumnDefinition @in, ж<TableColumnDefinition> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TableColumnDefinition> DeepCopy(this ж<TableColumnDefinition> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TableColumnDefinition @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTableOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TableOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TableOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TableOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TableOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TableOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TableOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TableOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TableOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TableOptions @in, ж<TableOptions> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TableOptions> DeepCopy(this ж<TableOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<TableOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TableOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTableRow {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TableRow> DeepCopy(this ж<TableRow> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TableRow _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<TableRow> Ꮡin, ж<TableRow> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TableRow @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTableRowCondition {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TableRowCondition _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TableRowCondition @in, ж<TableRowCondition> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TableRowCondition> DeepCopy(this ж<TableRowCondition> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TableRowCondition @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTime {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Time m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Time t, ж<Time> Ꮡout) => v1_package.DeepCopyInto⁔(ref t, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsZero(this ж<Time> Ꮡt) => v1_package.IsZero⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Before(this ж<Time> Ꮡt, ж<Time> Ꮡu) => v1_package.Before⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this ж<Time> Ꮡt, ж<Time> Ꮡu) => v1_package.Equal⁔(Ꮡt, Ꮡu);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Time Rfc3339Copy(this Time t) => v1_package.Rfc3339Copy⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ref Time t, slice<byte> b) => v1_package.UnmarshalJSON⁔(ref t, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalCBOR(this ref Time t, slice<byte> b) => v1_package.UnmarshalCBOR⁔(ref t, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalQueryParameter(this ref Time t, @string str) => v1_package.UnmarshalQueryParameter⁔(ref t, str);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this Time tʗp) => v1_package.MarshalJSON⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalCBOR(this Time tʗp) => v1_package.MarshalCBOR⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any ToUnstructured(this Time tʗp) => v1_package.ToUnstructured⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> OpenAPISchemaType(this Time _) => v1_package.OpenAPISchemaType⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPISchemaFormat(this Time _) => v1_package.OpenAPISchemaFormat⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, error) MarshalQueryParameter(this Time tʗp) => v1_package.MarshalQueryParameter⁔(tʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RandFill(this ж<Time> Ꮡt, ж<rand.Rand> Ꮡr) => v1_package.RandFill⁔(Ꮡt, Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Timestamp> ProtoTime(this ж<Time> Ꮡm) => v1_package.ProtoTime⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Time> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Time m, slice<byte> data) => v1_package.Unmarshal⁔(ref m, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> data, error err) Marshal(this ж<Time> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Time> Ꮡm, slice<byte> data) => v1_package.MarshalTo⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<Time> Ꮡm, slice<byte> data) => v1_package.MarshalToSizedBuffer⁔(Ꮡm, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Time> DeepCopy(this ж<Time> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Time @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTimestamp {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Timestamp m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Timestamp> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Timestamp> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Timestamp m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Timestamp> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Timestamp> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Timestamp m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref Timestamp @in, ж<Timestamp> Ꮡout) => v1_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Timestamp> DeepCopy(this ж<Timestamp> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Timestamp @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛTypeMeta {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref TypeMeta m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<TypeMeta> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<TypeMeta> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref TypeMeta m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<TypeMeta> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<TypeMeta> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref TypeMeta m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<TypeMeta> Ꮡobj) => v1_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref TypeMeta obj, schema.GroupVersionKind gvk) => v1_package.SetGroupVersionKind⁔(ref obj, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref TypeMeta obj) => v1_package.GroupVersionKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this TypeMeta _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this TypeMeta @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛUpdateOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref UpdateOptions m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<UpdateOptions> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<UpdateOptions> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref UpdateOptions m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<UpdateOptions> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<UpdateOptions> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref UpdateOptions m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this UpdateOptions _) => v1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<UpdateOptions> Ꮡin, ж<UpdateOptions> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UpdateOptions> DeepCopy(this ж<UpdateOptions> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<UpdateOptions> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this UpdateOptions @in) => v1_package.OpenAPIModelName⁔(@in);
}
partial class v1ᴛVerbs {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Verbs m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this Verbs m) => v1_package.Marshal⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this Verbs m, slice<byte> dAtA) => v1_package.MarshalTo⁔(m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this Verbs m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this Verbs m) => v1_package.Size⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Verbs m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Verbs vs) => v1_package.String⁔(vs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this Verbs @inʗp, ж<Verbs> Ꮡout) => v1_package.DeepCopyInto⁔(@inʗp, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Verbs DeepCopy(this Verbs @in) => v1_package.DeepCopy⁔(@in);
}
partial class v1ᴛWatchEvent {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref WatchEvent m) => v1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<WatchEvent> Ꮡm) => v1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<WatchEvent> Ꮡm, slice<byte> dAtA) => v1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref WatchEvent m, slice<byte> dAtA) => v1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<WatchEvent> Ꮡm) => v1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<WatchEvent> Ꮡthis) => v1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref WatchEvent m, slice<byte> dAtA) => v1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ref WatchEvent e) => v1_package.GetObjectKind⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<WatchEvent> Ꮡin, ж<WatchEvent> Ꮡout) => v1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WatchEvent> DeepCopy(this ж<WatchEvent> Ꮡin) => v1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<WatchEvent> Ꮡin) => v1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this WatchEvent @in) => v1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
