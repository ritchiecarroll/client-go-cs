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
using fieldpath = go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using typed = go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;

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
[assembly: GoImplement<Managed, ManagedInterface>]
[assembly: GoImplement<ManagedInterface, Managed>]
[assembly: GoImplement<buildManagerInfoManager, Manager>(Pointer = true)]
[assembly: GoImplement<capManagersManager, Manager>(Pointer = true)]
[assembly: GoImplement<deducedTypeConverter, TypeConverter>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion, go.k8s.io.apimachinery.pkg.runtime_package.GroupVersioner>]
[assembly: GoImplement<lastAppliedManager, Manager>(Pointer = true)]
[assembly: GoImplement<lastAppliedUpdater, Manager>(Pointer = true)]
[assembly: GoImplement<managedFieldsUpdater, Manager>(Pointer = true)]
[assembly: GoImplement<managedStruct, ManagedInterface>(Pointer = true)]
[assembly: GoImplement<noCorrespondingTypeErr, error>(Pointer = true)]
[assembly: GoImplement<schemeTypeConverter, TypeConverter>(Pointer = true)]
[assembly: GoImplement<schemeTypeConverter, TypeConverter>]
[assembly: GoImplement<skipNonAppliedManager, Manager>(Pointer = true)]
[assembly: GoImplement<stripMetaManager, Manager>(Pointer = true)]
[assembly: GoImplement<structuredMergeManager, Manager>(Pointer = true)]
[assembly: GoImplement<typeConverter, TypeConverter>(Pointer = true)]
[assembly: GoImplement<versionCheckManager, Manager>(Pointer = true)]
[assembly: GoImplement<versionConverter, go.sigs.k8s.io.structured_merge_diff.v6.merge_package.Converter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/apimachinery/pkg/util/managedfields")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Schema))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Schema))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.typed_package.Comparison))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/atmostevery.go", "atmostevery.cs", "AB1Egs6igoKClIKqgoKUgg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/buildmanagerinfo.go", "buildmanagerinfo.cs", "ACJCmIIABhCCgoKUqIKCgpSmgtyClA==", "", "", "62=String/1/1/3")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/capmanagers.go", "capmanagers.cs", "ACNEmIIABhCCgoKUgpSogqqEgoKCpoKokqKClIKUgpSogoKCgoKYyoKqhIKCgqaCgpaUuA==", "78-90:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/conflict.go", "conflict.cs", "ACJCgoKC3KaCgqaCgqaCgqiUgoKCgqamgoKClIKClIKClLQ=", "", "", "38=printManager/1/1/2,Sprintf/1/1/2,String/1/1/3")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/fieldmanager.go", "fieldmanager.cs", "ACxSAAYWgqiCAAomgoKCqoK6goKmgqyCgqSmgoKUrLaCgoKmlIKmgqasgoIAABCAgoCCpKbGlKyCgqaCpqq0goKogoKmkoKClKaCpg==", "157-161:1", "", "57=NewStripMetaManager/1/1/8,NewManagedFieldsUpdater/1/1/7,GroupVersion/1/2/9,NewBuildManagerInfoManager/1/1/6,NewCapManagersManager/1/1/5,NewProbabilisticSkipNonAppliedManager/1/1/4,GroupVersion/2/2/12,NewLastAppliedManager/1/1/3,NewLastAppliedUpdater/1/1/2,NewVersionCheckManager/1/1/1;136=GetObjectKind/1/1/1,GroupVersionKind/1/1/1,GetNamespace/1/1/1,GetName/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/fields.go", "fields.cs", "AB02goKClKjCgqjCgoI=", "", "", "30=Invoke/1/1/6")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/lastapplied.go", "lastapplied.cs", "AB9GgoKClIKClIKClII=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/lastappliedmanager.go", "lastappliedmanager.cs", "AC1MmIIABxKCrIKGgqiClIKClJiCgpSCgqamgpKCqIKClJKCpoKCpoKCpoKCgqaCpoKCpoKCpoKCrpqogoKClKaCgoKCpg==", "", "", "140=Difference/1/3/1,Difference/2/3/2,Difference/3/3/3")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/lastappliedupdater.go", "lastappliedupdater.cs", "ACI+mILMgqiCgoIAAhCCgoKUgoKmpoKSgpSCgpSCpoKEkoKogoKUgoKU")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/managedfields.go", "managedfields.cs", "ACxYloKogqiCqIIABRKCgoKUqIKCgqaCgpSUqoKCgpSy1qSClNikpIKClJKClJSospaWlpiCqIKCpqaigoKUkoKUqqKClIKCgoKClIKUlKaCkpSCpoKClIKUgqaCpoKUpqayloKCqIKClIKSgpSU", "195-221:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/managedfieldsupdater.go", "managedfieldsupdater.cs", "ACA+noLMgoKCgqqClIKUpqaogoKClIKUgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/pathelement.go", "pathelement.cs", "ACVggoKClKTIkoKUyJKClMiCgoKUgoKCgpSCgqbKysqClKSCgoKClIKCgpSUgoKUpIKClKSk")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/runtimetypeconverter.go", "runtimetypeconverter.cs", "ACU+mIKmooKCgpSClLS4goKUtA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/skipnonapplied.go", "skipnonapplied.cs", "AClEloKqggAHEoKCgqiIgpKmpqiCgoKCgpSClIKCpg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/stripmeta.go", "stripmeta.cs", "AB9CloIAESiCgoKUgqiCgoKUgqiCgoKClIKClA==", "", "", "35=MakePathOrDie/1/12/3,MakePathOrDie/2/12/4,MakePathOrDie/3/12/5,MakePathOrDie/4/12/6,MakePathOrDie/5/12/7,MakePathOrDie/6/12/8,MakePathOrDie/7/12/9,MakePathOrDie/8/12/10,MakePathOrDie/9/12/11,MakePathOrDie/10/12/12,MakePathOrDie/11/12/13,MakePathOrDie/12/12/14,NewSet/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/structuredmerge.go", "structuredmerge.cs", "ACxSmIKClAAMIIIADBqCgoKCgqaogoKClIKClIKClIKClJaCgpSUqISCzoKClIKmgoKogoKmgoKmgoKClJSCpoKCpoKClJSCgpSmgqaC", "", "", "51=newVersionConverter/1/1/7;65=newCRDVersionConverter/1/1/7;119=Sprintf/1/1/2,NewBadRequest/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/typeconverter.go", "typeconverter.cs", "AC5WlIKCgqaClKaigoKClJS0uIIABRSCqKKUxLyCpoKClLS8goKClIKClIKClKaIgoKCgqaCgoK4+IKWgoKogoKmgpiCgoKUgoKUgoKWgoKClIKClIKCpqbu")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/versioncheck.go", "versioncheck.cs", "ACFAmIKohKiCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/versionconverter.go", "versionconverter.cs", "ACRKloIAChqCAAcUgoKCqIKogoKUlpKCqIKCqKiC7oKmgqaCgpSC", "44-49:1;58-60:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using static global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using typed = global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
using ꓸꓸꓸtypedꓸValidationOptions = variadic<sigs.k8s.io.structured_merge_diff.v6.typed_package.ValidationOptions>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("internal", ImportPath = "k8s.io/apimachinery/pkg/util/managedfields/internal")]
public static partial class internal_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct buildManagerInfoManager {}
    internal partial struct capManagersManager {}
    internal partial struct deducedTypeConverter {}
    internal partial struct lastAppliedManager {}
    internal partial struct lastAppliedUpdater {}
    internal partial struct managedFieldsUpdater {}
    internal partial struct managedStruct {}
    internal partial struct noCorrespondingTypeErr {}
    internal partial struct schemeTypeConverter {}
    internal partial struct skipNonAppliedManager {}
    internal partial struct stripMetaManager {}
    internal partial struct structuredMergeManager {}
    internal partial struct typeConverter {}
    internal partial struct versionCheckManager {}
    internal partial struct versionConverter {}
    public partial interface Managed {}
    public partial interface ManagedInterface {}
    public partial interface Manager {}
    public partial interface TypeConverter {}
    public partial struct AtMostEvery {}
    public partial struct FieldManager {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(global::go.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸschemaconv() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.schemaconv_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸfieldpath() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.fieldpath_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸmerge() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.merge_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸschema() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸtyped() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.typed_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸvalue() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.value_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(internal_package.AtMostEvery)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛAtMostEvery;
[GoMethodHost(typeof(internal_package.FieldManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛFieldManager;
[GoMethodHost(typeof(internal_package.buildManagerInfoManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛbuildManagerInfoManager;
[GoMethodHost(typeof(internal_package.capManagersManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛcapManagersManager;
[GoMethodHost(typeof(internal_package.deducedTypeConverter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛdeducedTypeConverter;
[GoMethodHost(typeof(internal_package.lastAppliedManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛlastAppliedManager;
[GoMethodHost(typeof(internal_package.lastAppliedUpdater)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛlastAppliedUpdater;
[GoMethodHost(typeof(internal_package.managedFieldsUpdater)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛmanagedFieldsUpdater;
[GoMethodHost(typeof(internal_package.managedStruct)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛmanagedStruct;
[GoMethodHost(typeof(internal_package.noCorrespondingTypeErr)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛnoCorrespondingTypeErr;
[GoMethodHost(typeof(internal_package.schemeTypeConverter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛschemeTypeConverter;
[GoMethodHost(typeof(internal_package.skipNonAppliedManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛskipNonAppliedManager;
[GoMethodHost(typeof(internal_package.stripMetaManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛstripMetaManager;
[GoMethodHost(typeof(internal_package.structuredMergeManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛstructuredMergeManager;
[GoMethodHost(typeof(internal_package.typeConverter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛtypeConverter;
[GoMethodHost(typeof(internal_package.versionCheckManager)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛversionCheckManager;
[GoMethodHost(typeof(internal_package.versionConverter)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class internalᴛversionConverter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class internalᴛAtMostEvery {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool updateLastCall(this ж<AtMostEvery> Ꮡs) => internal_package.updateLastCall⁔(Ꮡs);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Do(this ж<AtMostEvery> Ꮡs, Action fn) => internal_package.Do⁔(Ꮡs, fn);
}
partial class internalᴛFieldManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (runtime.Object @object, error err) Update(this ref FieldManager f, runtime.Object liveObj, runtime.Object newObj, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static runtime.Object UpdateNoErrors(this ref FieldManager f, runtime.Object liveObj, runtime.Object newObj, @string manager) => internal_package.UpdateNoErrors⁔(ref f, liveObj, newObj, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (runtime.Object @object, error err) Apply(this ref FieldManager f, runtime.Object liveObj, runtime.Object appliedObj, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, manager, force);
}
partial class internalᴛbuildManagerInfoManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref buildManagerInfoManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref buildManagerInfoManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, manager, force);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (@string, error) buildManagerInfo(this ref buildManagerInfoManager f, @string prefix, metav1.ManagedFieldsOperationType operation) => internal_package.buildManagerInfo⁔(ref f, prefix, operation);
}
partial class internalᴛcapManagersManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref capManagersManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref capManagersManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, fieldManager, force);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (Managed newManaged, error err) capUpdateManagers(this ref capManagersManager f, Managed managed) => internal_package.capUpdateManagers⁔(ref f, managed);
}
partial class internalᴛdeducedTypeConverter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<typed.TypedValue>, error) ObjectToTyped(this deducedTypeConverter _, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) => internal_package.ObjectToTyped⁔(_, obj, optsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (runtime.Object, error) TypedToObject(this deducedTypeConverter _, ж<typed.TypedValue> Ꮡvalue) => internal_package.TypedToObject⁔(_, Ꮡvalue);
}
partial class internalᴛlastAppliedManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref lastAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref lastAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, newObj, managed, manager, force);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<fieldpath.Set>, error) allowedConflictsFromLastApplied(this ref lastAppliedManager f, runtime.Object liveObj) => internal_package.allowedConflictsFromLastApplied⁔(ref f, liveObj);
}
partial class internalᴛlastAppliedUpdater {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref lastAppliedUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref lastAppliedUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, newObj, managed, manager, force);
}
partial class internalᴛmanagedFieldsUpdater {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref managedFieldsUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref managedFieldsUpdater f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, fieldManager, force);
}
partial class internalᴛmanagedStruct {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static fieldpath.ManagedFields Fields(this ref managedStruct m) => internal_package.Fields⁔(ref m);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static map<@string, ж<metav1.Time>> Times(this ref managedStruct m) => internal_package.Times⁔(ref m);
}
partial class internalᴛnoCorrespondingTypeErr {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static @string Error(this ref noCorrespondingTypeErr k) => internal_package.Error⁔(ref k);
}
partial class internalᴛschemeTypeConverter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<typed.TypedValue>, error) ObjectToTyped(this schemeTypeConverter tc, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) => internal_package.ObjectToTyped⁔(tc, obj, optsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (runtime.Object, error) TypedToObject(this schemeTypeConverter tc, ж<typed.TypedValue> Ꮡvalue) => internal_package.TypedToObject⁔(tc, Ꮡvalue);
}
partial class internalᴛskipNonAppliedManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref skipNonAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref skipNonAppliedManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, fieldManager, force);
}
partial class internalᴛstripMetaManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref stripMetaManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref stripMetaManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, manager, force);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void stripFields(this ref stripMetaManager f, fieldpath.ManagedFields managed, @string manager) => internal_package.stripFields⁔(ref f, managed, manager);
}
partial class internalᴛstructuredMergeManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref structuredMergeManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref structuredMergeManager f, runtime.Object liveObj, runtime.Object patchObj, Managed managed, @string manager, bool force) => internal_package.Apply⁔(ref f, liveObj, patchObj, managed, manager, force);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) toVersioned(this ref structuredMergeManager f, runtime.Object obj) => internal_package.toVersioned⁔(ref f, obj);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, error) toUnversioned(this ref structuredMergeManager f, runtime.Object obj) => internal_package.toUnversioned⁔(ref f, obj);
}
partial class internalᴛtypeConverter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (ж<typed.TypedValue>, error) ObjectToTyped(this ref typeConverter c, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) => internal_package.ObjectToTyped⁔(ref c, obj, optsʗp);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static (runtime.Object, error) TypedToObject(this ref typeConverter c, ж<typed.TypedValue> Ꮡvalue) => internal_package.TypedToObject⁔(ref c, Ꮡvalue);
}
partial class internalᴛversionCheckManager {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Update(this ref versionCheckManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) => internal_package.Update⁔(ref f, liveObj, newObj, managed, manager);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Object, Managed, error) Apply(this ref versionCheckManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) => internal_package.Apply⁔(ref f, liveObj, appliedObj, managed, fieldManager, force);
}
partial class internalᴛversionConverter {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.NoInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<typed.TypedValue>, error) Convert(this ref versionConverter v, ж<typed.TypedValue> Ꮡobject, fieldpath.APIVersion version) => internal_package.Convert⁔(ref v, Ꮡobject, version);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] internal static bool IsMissingVersionError(this ref versionConverter v, error err) => internal_package.IsMissingVersionError⁔(ref v, err);
}
// </MethodForwarders>
