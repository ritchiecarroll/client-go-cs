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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.managedfields.@internal.testing_package;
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
[assembly: GoImplement<FakeObjectConvertor, go.k8s.io.apimachinery.pkg.runtime_package.ObjectConvertor>(Pointer = true)]
[assembly: GoImplement<FakeObjectCreater, go.k8s.io.apimachinery.pkg.runtime_package.ObjectCreater>(Pointer = true)]
[assembly: GoImplement<FakeObjectDefaulter, go.k8s.io.apimachinery.pkg.runtime_package.ObjectDefaulter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/apimachinery/pkg/util/managedfields")]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/internal/testing/testfieldmanager.go", "testfieldmanager.cs", "ACtIgoKCggAFEIKCpoKmgt4ACBSCqIKogqqCgoKUqoKCgpSogqqCgoKmqIIABhCClIKCigAGGoKU", "", "", "121=GroupVersion/1/2/4,GroupVersion/2/2/5;134=NewStripMetaManager/1/1/6,NewManagedFieldsUpdater/1/1/5,GroupVersion/1/2/7,NewBuildManagerInfoManager/1/1/4,NewProbabilisticSkipNonAppliedManager/1/1/3,GroupVersion/2/2/9,NewLastAppliedManager/1/1/2,NewLastAppliedUpdater/1/1/1;144=NewFieldManager/1/1/1,GroupVersion/1/1/2,String/1/1/2,DeepCopyObject/1/1/4")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util.managedfields.@internal;

using static global::go.k8s.io.apimachinery.pkg.util.managedfields.@internal.testing_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("testing", ImportPath = "k8s.io/apimachinery/pkg/util/managedfields/internal/testing")]
public static partial class testing_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct FakeObjectConvertor {}
    public partial struct FakeObjectCreater {}
    public partial struct FakeObjectDefaulter {}
    public partial struct TestFieldManagerImpl {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(global::go.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfieldsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(testing_package.FakeObjectConvertor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛFakeObjectConvertor;
[GoMethodHost(typeof(testing_package.FakeObjectCreater)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛFakeObjectCreater;
[GoMethodHost(typeof(testing_package.FakeObjectDefaulter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛFakeObjectDefaulter;
[GoMethodHost(typeof(testing_package.TestFieldManagerImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛTestFieldManagerImpl;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class testingᴛFakeObjectConvertor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Convert(this ref FakeObjectConvertor c, any @in, any @out, any context) => testing_package.Convert⁔(ref c, @in, @out, context);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) ConvertToVersion(this ref FakeObjectConvertor c, runtime.Object @in, runtime.GroupVersioner _) => testing_package.ConvertToVersion⁔(ref c, @in, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, @string, error) ConvertFieldLabel(this ref FakeObjectConvertor c, schema.GroupVersionKind _Δp1, @string _Δp2, @string _Δp3) => testing_package.ConvertFieldLabel⁔(ref c, _Δp1, _Δp2, _Δp3);
}
partial class testingᴛFakeObjectCreater {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) New(this ref FakeObjectCreater f, schema.GroupVersionKind gvk) => testing_package.New⁔(ref f, gvk);
}
partial class testingᴛFakeObjectDefaulter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Default(this ref FakeObjectDefaulter d, runtime.Object @in) => testing_package.Default⁔(ref d, @in);
}
partial class testingᴛTestFieldManagerImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string APIVersion(this ref TestFieldManagerImpl f) => testing_package.APIVersion⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Reset(this ref TestFieldManagerImpl f) => testing_package.Reset⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static runtime.Object Live(this ref TestFieldManagerImpl f) => testing_package.Live⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Apply(this ref TestFieldManagerImpl f, runtime.Object obj, @string manager, bool force) => testing_package.Apply⁔(ref f, obj, manager, force);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ref TestFieldManagerImpl f, runtime.Object obj, @string manager) => testing_package.Update⁔(ref f, obj, manager);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateNoErrors(this ref TestFieldManagerImpl f, runtime.Object obj, @string manager) => testing_package.UpdateNoErrors⁔(ref f, obj, manager);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<metav1.ManagedFieldsEntry> ManagedFields(this ref TestFieldManagerImpl f) => testing_package.ManagedFields⁔(ref f);
}
// </MethodForwarders>
