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
using context = go.context_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
using Δrest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.gentype_package;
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
[assembly: GoImplement<go.k8s.io.client_go.testing_package.CreateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.DeleteCollectionActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.ListActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.WatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Client<,>))]
[assembly: GoFieldAccess(typeof(FakeClient<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/gentype/fake.go", "fake.cs", "AFaaAaaouILetoLeyIIABhCClJSClKaCgpSCgpSmgoKUgoKUqKKClIKmgoSUgoKCooKElIKmgqiCgrqygpSClKiygpSClKiygqaClKiCpKiCpKiygpSClKjigqSCgpSCgqSCpIKUqOKCpIKClIKCpIK2gpSmgqaCpoI=", "", "", "131=NewGetActionWithOptions/1/1/1,Invokes/1/1/1;165=NewListActionWithOptions/1/1/1,Invokes/1/1/1;195=NewWatchActionWithOptions/1/1/1,InvokesWatch/1/1/1;204=NewCreateActionWithOptions/1/1/1,Invokes/1/1/1;217=NewUpdateActionWithOptions/1/1/1,Invokes/1/1/1;230=NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;240=NewDeleteActionWithOptions/1/1/1,Invoke/1/1/1,Invokes/1/1/1;247=NewDeleteCollectionActionWithOptions/1/1/1,Invoke/1/1/1,Invokes/1/1/1;258=NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;287=ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;317=ToPatchOptions/1/1/1,NewPatchSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/gentype/type.go", "type.cs", "AGasAaKAusjugpSo2ILe2ILe6IIABhCiqKKowoIAABCo0oKCgpQAABCowoKClIIAAhTSggAAEKjSggAAEqjSggAAFKjCAAIW4oKClAACGNKCAAAUqNKCgqSCgraCgqYAABCo0oKklIK2goKmggAAEg==", "87-87:1", "", "188=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,VersionedParams/1/1/5,Do/1/1/6,Into/1/1/7;203=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,VersionedParams/1/1/4,Timeout/1/1/5,Do/1/1/6,Into/1/1/7;217=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,VersionedParams/1/1/4,Timeout/1/1/5,Watch/1/1/6;227=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,VersionedParams/1/1/4,Body/1/1/5,Do/1/1/6,Into/1/1/7;238=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,GetName/1/1/4,Name/1/1/4,VersionedParams/1/1/5,Body/1/1/6,Do/1/1/7,Into/1/1/8;249=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,GetName/1/1/4,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;258=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,Body/1/1/5,Do/1/1/6,Error/1/1/7;272=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,VersionedParams/1/1/4,Timeout/1/1/5,Body/1/1/6,Do/1/1/7,Error/1/1/8;282=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;308=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,GetName/1/1/4,Name/1/1/4,VersionedParams/1/1/5,Do/1/1/6,Into/1/1/7;335=UseProtobufAsDefaultIfPreferred/1/1/1,NamespaceIfScoped/1/1/2,Resource/1/1/3,GetName/1/1/4,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.gentype_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("gentype", ImportPath = "k8s.io/client-go/gentype")]
public static partial class gentype_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoTypeArgs("T", "C")] internal partial struct alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> {}
    [GoTypeArgs("T", "C")] internal partial struct alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> {}
    internal partial struct alsoFakeLister<T, L> {}
    [GoTypeArgs("T", "L")] internal partial struct alsoLister<T, L, TΔobjectWithMeta, LΔObject> {}
    public partial interface namedObject {}
    public partial interface objectWithMeta {}
    [GoTypeArgs("T")] public partial struct Client<T, TΔobjectWithMeta> {}
    [GoTypeArgs("T", "C")] public partial struct ClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject> {}
    [GoTypeArgs("T", "L")] public partial struct ClientWithList<T, L, TΔobjectWithMeta, LΔObject> {}
    [GoTypeArgs("T", "L", "C")] public partial struct ClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject> {}
    public partial struct FakeClient<T> {}
    [GoTypeArgs("T", "C")] public partial struct FakeClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject> {}
    public partial struct FakeClientWithList<T, L> {}
    [GoTypeArgs("T", "L", "C")] public partial struct FakeClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject> {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸapply() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.apply_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>

    // A generic declaration under a non-self method-set constraint can take a SHAPE WITNESS: its type
    // parameter stays the Go type itself, and a method call through it goes through a witness struct.
    // Each constraint's witness interface, its generic witness for a type that implements it in C#, and
    // one witness per (pointer, constraint) pair are declared once here, so every use names the same type.

    // <ShapeWitnesses>
    public interface namedObjectΔshape<T> { static abstract ж<@string> GetName(T self); }
    public interface objectWithMetaΔshape<T> : runtimeꓸObjectΔshape<T> { static abstract map<@string, @string> GetAnnotations(T self); static abstract global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time GetCreationTimestamp(T self); static abstract ж<int64> GetDeletionGracePeriodSeconds(T self); static abstract ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> GetDeletionTimestamp(T self); static abstract slice<@string> GetFinalizers(T self); static abstract @string GetGenerateName(T self); static abstract int64 GetGeneration(T self); static abstract map<@string, @string> GetLabels(T self); static abstract slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> GetManagedFields(T self); static abstract @string GetName(T self); static abstract @string GetNamespace(T self); static abstract slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> GetOwnerReferences(T self); static abstract @string GetResourceVersion(T self); static abstract @string GetSelfLink(T self); static abstract global::go.k8s.io.apimachinery.pkg.types_package.UID GetUID(T self); static abstract void SetAnnotations(T self, map<@string, @string> annotations); static abstract void SetCreationTimestamp(T self, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time timestamp); static abstract void SetDeletionGracePeriodSeconds(T self, ж<int64> p0); static abstract void SetDeletionTimestamp(T self, ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> timestamp); static abstract void SetFinalizers(T self, slice<@string> finalizers); static abstract void SetGenerateName(T self, @string name); static abstract void SetGeneration(T self, int64 generation); static abstract void SetLabels(T self, map<@string, @string> labels); static abstract void SetManagedFields(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> managedFields); static abstract void SetName(T self, @string name); static abstract void SetNamespace(T self, @string @namespace); static abstract void SetOwnerReferences(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> p0); static abstract void SetResourceVersion(T self, @string version); static abstract void SetSelfLink(T self, @string selfLink); static abstract void SetUID(T self, global::go.k8s.io.apimachinery.pkg.types_package.UID uid); }
    public interface runtimeꓸObjectΔshape<T> { static abstract global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self); static abstract global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self); }
    public readonly partial struct namedObjectΔshapeDyn<T> : namedObjectΔshape<T> { static global::System.Func<T, ж<@string>> ᴛGetName; public static ж<@string> GetName(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetName, typeof(T), "GetName")(self); }
    public readonly partial struct namedObjectΔshapeOf<T> : namedObjectΔshape<T> where T : namedObject { public static ж<@string> GetName(T self) => self.GetName(); }
    public readonly partial struct objectWithMetaΔshapeDyn<T> : objectWithMetaΔshape<T> { static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.runtime_package.Object> ᴛDeepCopyObject; public static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛDeepCopyObject, typeof(T), "DeepCopyObject")(self); static global::System.Func<T, map<@string, @string>> ᴛGetAnnotations; public static map<@string, @string> GetAnnotations(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetAnnotations, typeof(T), "GetAnnotations")(self); static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> ᴛGetCreationTimestamp; public static global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time GetCreationTimestamp(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetCreationTimestamp, typeof(T), "GetCreationTimestamp")(self); static global::System.Func<T, ж<int64>> ᴛGetDeletionGracePeriodSeconds; public static ж<int64> GetDeletionGracePeriodSeconds(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetDeletionGracePeriodSeconds, typeof(T), "GetDeletionGracePeriodSeconds")(self); static global::System.Func<T, ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time>> ᴛGetDeletionTimestamp; public static ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> GetDeletionTimestamp(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetDeletionTimestamp, typeof(T), "GetDeletionTimestamp")(self); static global::System.Func<T, slice<@string>> ᴛGetFinalizers; public static slice<@string> GetFinalizers(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetFinalizers, typeof(T), "GetFinalizers")(self); static global::System.Func<T, @string> ᴛGetGenerateName; public static @string GetGenerateName(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetGenerateName, typeof(T), "GetGenerateName")(self); static global::System.Func<T, int64> ᴛGetGeneration; public static int64 GetGeneration(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetGeneration, typeof(T), "GetGeneration")(self); static global::System.Func<T, map<@string, @string>> ᴛGetLabels; public static map<@string, @string> GetLabels(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetLabels, typeof(T), "GetLabels")(self); static global::System.Func<T, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry>> ᴛGetManagedFields; public static slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> GetManagedFields(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetManagedFields, typeof(T), "GetManagedFields")(self); static global::System.Func<T, @string> ᴛGetName; public static @string GetName(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetName, typeof(T), "GetName")(self); static global::System.Func<T, @string> ᴛGetNamespace; public static @string GetNamespace(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetNamespace, typeof(T), "GetNamespace")(self); static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind> ᴛGetObjectKind; public static global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetObjectKind, typeof(T), "GetObjectKind")(self); static global::System.Func<T, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference>> ᴛGetOwnerReferences; public static slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> GetOwnerReferences(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetOwnerReferences, typeof(T), "GetOwnerReferences")(self); static global::System.Func<T, @string> ᴛGetResourceVersion; public static @string GetResourceVersion(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetResourceVersion, typeof(T), "GetResourceVersion")(self); static global::System.Func<T, @string> ᴛGetSelfLink; public static @string GetSelfLink(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetSelfLink, typeof(T), "GetSelfLink")(self); static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.types_package.UID> ᴛGetUID; public static global::go.k8s.io.apimachinery.pkg.types_package.UID GetUID(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetUID, typeof(T), "GetUID")(self); static global::System.Action<T, map<@string, @string>> ᴛSetAnnotations; public static void SetAnnotations(T self, map<@string, @string> annotations) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetAnnotations, typeof(T), "SetAnnotations")(self, annotations); static global::System.Action<T, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> ᴛSetCreationTimestamp; public static void SetCreationTimestamp(T self, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time timestamp) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetCreationTimestamp, typeof(T), "SetCreationTimestamp")(self, timestamp); static global::System.Action<T, ж<int64>> ᴛSetDeletionGracePeriodSeconds; public static void SetDeletionGracePeriodSeconds(T self, ж<int64> p0) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetDeletionGracePeriodSeconds, typeof(T), "SetDeletionGracePeriodSeconds")(self, p0); static global::System.Action<T, ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time>> ᴛSetDeletionTimestamp; public static void SetDeletionTimestamp(T self, ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> timestamp) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetDeletionTimestamp, typeof(T), "SetDeletionTimestamp")(self, timestamp); static global::System.Action<T, slice<@string>> ᴛSetFinalizers; public static void SetFinalizers(T self, slice<@string> finalizers) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetFinalizers, typeof(T), "SetFinalizers")(self, finalizers); static global::System.Action<T, @string> ᴛSetGenerateName; public static void SetGenerateName(T self, @string name) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetGenerateName, typeof(T), "SetGenerateName")(self, name); static global::System.Action<T, int64> ᴛSetGeneration; public static void SetGeneration(T self, int64 generation) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetGeneration, typeof(T), "SetGeneration")(self, generation); static global::System.Action<T, map<@string, @string>> ᴛSetLabels; public static void SetLabels(T self, map<@string, @string> labels) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetLabels, typeof(T), "SetLabels")(self, labels); static global::System.Action<T, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry>> ᴛSetManagedFields; public static void SetManagedFields(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> managedFields) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetManagedFields, typeof(T), "SetManagedFields")(self, managedFields); static global::System.Action<T, @string> ᴛSetName; public static void SetName(T self, @string name) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetName, typeof(T), "SetName")(self, name); static global::System.Action<T, @string> ᴛSetNamespace; public static void SetNamespace(T self, @string @namespace) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetNamespace, typeof(T), "SetNamespace")(self, @namespace); static global::System.Action<T, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference>> ᴛSetOwnerReferences; public static void SetOwnerReferences(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> p0) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetOwnerReferences, typeof(T), "SetOwnerReferences")(self, p0); static global::System.Action<T, @string> ᴛSetResourceVersion; public static void SetResourceVersion(T self, @string version) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetResourceVersion, typeof(T), "SetResourceVersion")(self, version); static global::System.Action<T, @string> ᴛSetSelfLink; public static void SetSelfLink(T self, @string selfLink) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetSelfLink, typeof(T), "SetSelfLink")(self, selfLink); static global::System.Action<T, global::go.k8s.io.apimachinery.pkg.types_package.UID> ᴛSetUID; public static void SetUID(T self, global::go.k8s.io.apimachinery.pkg.types_package.UID uid) => global::go.golib.GoShapeWitness.Bind(ref ᴛSetUID, typeof(T), "SetUID")(self, uid); }
    public readonly partial struct objectWithMetaΔshapeOf<T> : objectWithMetaΔshape<T> where T : objectWithMeta { public static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self) => self.DeepCopyObject(); public static map<@string, @string> GetAnnotations(T self) => self.GetAnnotations(); public static global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time GetCreationTimestamp(T self) => self.GetCreationTimestamp(); public static ж<int64> GetDeletionGracePeriodSeconds(T self) => self.GetDeletionGracePeriodSeconds(); public static ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> GetDeletionTimestamp(T self) => self.GetDeletionTimestamp(); public static slice<@string> GetFinalizers(T self) => self.GetFinalizers(); public static @string GetGenerateName(T self) => self.GetGenerateName(); public static int64 GetGeneration(T self) => self.GetGeneration(); public static map<@string, @string> GetLabels(T self) => self.GetLabels(); public static slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> GetManagedFields(T self) => self.GetManagedFields(); public static @string GetName(T self) => self.GetName(); public static @string GetNamespace(T self) => self.GetNamespace(); public static global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self) => self.GetObjectKind(); public static slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> GetOwnerReferences(T self) => self.GetOwnerReferences(); public static @string GetResourceVersion(T self) => self.GetResourceVersion(); public static @string GetSelfLink(T self) => self.GetSelfLink(); public static global::go.k8s.io.apimachinery.pkg.types_package.UID GetUID(T self) => self.GetUID(); public static void SetAnnotations(T self, map<@string, @string> annotations) => self.SetAnnotations(annotations); public static void SetCreationTimestamp(T self, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time timestamp) => self.SetCreationTimestamp(timestamp); public static void SetDeletionGracePeriodSeconds(T self, ж<int64> p0) => self.SetDeletionGracePeriodSeconds(p0); public static void SetDeletionTimestamp(T self, ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time> timestamp) => self.SetDeletionTimestamp(timestamp); public static void SetFinalizers(T self, slice<@string> finalizers) => self.SetFinalizers(finalizers); public static void SetGenerateName(T self, @string name) => self.SetGenerateName(name); public static void SetGeneration(T self, int64 generation) => self.SetGeneration(generation); public static void SetLabels(T self, map<@string, @string> labels) => self.SetLabels(labels); public static void SetManagedFields(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry> managedFields) => self.SetManagedFields(managedFields); public static void SetName(T self, @string name) => self.SetName(name); public static void SetNamespace(T self, @string @namespace) => self.SetNamespace(@namespace); public static void SetOwnerReferences(T self, slice<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference> p0) => self.SetOwnerReferences(p0); public static void SetResourceVersion(T self, @string version) => self.SetResourceVersion(version); public static void SetSelfLink(T self, @string selfLink) => self.SetSelfLink(selfLink); public static void SetUID(T self, global::go.k8s.io.apimachinery.pkg.types_package.UID uid) => self.SetUID(uid); }
    public readonly partial struct runtimeꓸObjectΔshapeDyn<T> : runtimeꓸObjectΔshape<T> { static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.runtime_package.Object> ᴛDeepCopyObject; public static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛDeepCopyObject, typeof(T), "DeepCopyObject")(self); static global::System.Func<T, global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind> ᴛGetObjectKind; public static global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetObjectKind, typeof(T), "GetObjectKind")(self); }
    public readonly partial struct runtimeꓸObjectΔshapeOf<T> : runtimeꓸObjectΔshape<T> where T : global::go.k8s.io.apimachinery.pkg.runtime_package.Object { public static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self) => self.DeepCopyObject(); public static global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self) => self.GetObjectKind(); }
    // </ShapeWitnesses>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(gentype_package.Client<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛClient;
[GoMethodHost(typeof(gentype_package.FakeClient<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛFakeClient;
[GoMethodHost(typeof(gentype_package.alsoApplier<,,,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛalsoApplier;
[GoMethodHost(typeof(gentype_package.alsoFakeApplier<,,,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛalsoFakeApplier;
[GoMethodHost(typeof(gentype_package.alsoFakeLister<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛalsoFakeLister;
[GoMethodHost(typeof(gentype_package.alsoLister<,,,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class gentypeᴛalsoLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class gentypeᴛClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Δrest.Interface GetClient<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.GetClient⁔<T, TΔobjectWithMeta>(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamespace<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.GetNamespace⁔<T, TΔobjectWithMeta>(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) Get<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, metav1.GetOptions optionsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Get⁔<T, TΔobjectWithMeta>(ref c, ctx, name, optionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (watch.Interface, error) Watch<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, metav1.ListOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Watch⁔<T, TΔobjectWithMeta>(ref c, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) Create<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.CreateOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Create⁔<T, TΔobjectWithMeta>(ref c, ctx, obj, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) Update<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.UpdateOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Update⁔<T, TΔobjectWithMeta>(ref c, ctx, obj, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) UpdateStatus<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.UpdateOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.UpdateStatus⁔<T, TΔobjectWithMeta>(ref c, ctx, obj, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Delete<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Delete⁔<T, TΔobjectWithMeta>(ref c, ctx, name, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) Patch<T, TΔobjectWithMeta>(this ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> => gentype_package.Patch⁔<T, TΔobjectWithMeta>(ref c, ctx, name, pt, data, optsʗp, subresourcesʗp);
}
partial class gentypeᴛFakeClient {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T, error) Get<T>(this ref FakeClient<T> c, context.Context ctx, @string name, metav1.GetOptions options) => gentype_package.Get⁔<T>(ref c, ctx, name, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (watch.Interface, error) Watch<T>(this ref FakeClient<T> c, context.Context ctx, metav1.ListOptions opts) => gentype_package.Watch⁔<T>(ref c, ctx, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T result, error err) Create<T>(this ref FakeClient<T> c, context.Context ctx, T resource, metav1.CreateOptions opts) => gentype_package.Create⁔<T>(ref c, ctx, resource, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T result, error err) Update<T>(this ref FakeClient<T> c, context.Context ctx, T resource, metav1.UpdateOptions opts) => gentype_package.Update⁔<T>(ref c, ctx, resource, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T result, error err) UpdateStatus<T>(this ref FakeClient<T> c, context.Context ctx, T resource, metav1.UpdateOptions opts) => gentype_package.UpdateStatus⁔<T>(ref c, ctx, resource, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Delete<T>(this ref FakeClient<T> c, context.Context ctx, @string name, metav1.DeleteOptions opts) => gentype_package.Delete⁔<T>(ref c, ctx, name, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (T result, error err) Patch<T>(this ref FakeClient<T> c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) => gentype_package.Patch⁔<T>(ref c, ctx, name, pt, data, opts, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Namespace<T>(this ref FakeClient<T> c) => gentype_package.Namespace⁔<T>(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind Kind<T>(this ref FakeClient<T> c) => gentype_package.Kind⁔<T>(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionResource Resource<T>(this ref FakeClient<T> c) => gentype_package.Resource⁔<T>(ref c);
}
partial class gentypeᴛalsoApplier {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (T, error) Apply<T, C, TΔobjectWithMeta, CΔnamedObject>(this ref alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C obj, metav1.ApplyOptions opts) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where CΔnamedObject : struct, namedObjectΔshape<C> => gentype_package.Apply⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(ref a, ctx, obj, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (T, error) ApplyStatus<T, C, TΔobjectWithMeta, CΔnamedObject>(this ref alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C obj, metav1.ApplyOptions opts) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where CΔnamedObject : struct, namedObjectΔshape<C> => gentype_package.ApplyStatus⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(ref a, ctx, obj, opts);
}
partial class gentypeᴛalsoFakeApplier {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (T result, error err) Apply<T, C, TΔobjectWithMeta, CΔnamedObject>(this ref alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C configuration, metav1.ApplyOptions opts) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where CΔnamedObject : struct, namedObjectΔshape<C> => gentype_package.Apply⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(ref a, ctx, configuration, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (T result, error err) ApplyStatus<T, C, TΔobjectWithMeta, CΔnamedObject>(this ref alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C configuration, metav1.ApplyOptions opts) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where CΔnamedObject : struct, namedObjectΔshape<C> => gentype_package.ApplyStatus⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(ref a, ctx, configuration, opts);
}
partial class gentypeᴛalsoFakeLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (L result, error err) List<T, L>(this ref alsoFakeLister<T, L> l, context.Context ctx, metav1.ListOptions opts) => gentype_package.List⁔<T, L>(ref l, ctx, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error DeleteCollection<T, L>(this ref alsoFakeLister<T, L> l, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts) => gentype_package.DeleteCollection⁔<T, L>(ref l, ctx, opts, listOpts);
}
partial class gentypeᴛalsoLister {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (L, error) List<T, L, TΔobjectWithMeta, LΔObject>(this ref alsoLister<T, L, TΔobjectWithMeta, LΔObject> l, context.Context ctx, metav1.ListOptions optsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where LΔObject : struct, runtimeꓸObjectΔshape<L> => gentype_package.List⁔<T, L, TΔobjectWithMeta, LΔObject>(ref l, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error DeleteCollection<T, L, TΔobjectWithMeta, LΔObject>(this ref alsoLister<T, L, TΔobjectWithMeta, LΔObject> l, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptsʗp) where TΔobjectWithMeta : struct, objectWithMetaΔshape<T> where LΔObject : struct, runtimeꓸObjectΔshape<L> => gentype_package.DeleteCollection⁔<T, L, TΔobjectWithMeta, LΔObject>(ref l, ctx, optsʗp, listOptsʗp);
}
// </MethodForwarders>
