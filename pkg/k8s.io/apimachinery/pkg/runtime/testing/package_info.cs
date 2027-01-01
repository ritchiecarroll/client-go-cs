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
using io = go.io_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime.testing_package;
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
[assembly: GoImplement<EmbeddedTest, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<EmbeddedTestExternal, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExtensionA, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExtensionB, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalComplex, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalExtensionType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalInternalSame, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalOptionalExtensionType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalSimple, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalTestType1, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ExternalTestType2, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<InternalComplex, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<InternalExtensionType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<InternalOptionalExtensionType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<InternalSimple, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MockCacheableObject, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<MockCacheableObject, go.k8s.io.apimachinery.pkg.runtime_package.CacheableObject>(Pointer = true)]
[assembly: GoImplement<MockCacheableObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<MyWeirdCustomEmbeddedVersionKindField, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<ObjectTest, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<ObjectTestExternal, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<TestType1, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<TestType2, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<UnknownType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<Unstructured, go.k8s.io.apimachinery.pkg.runtime_package.Unstructured>(Pointer = true)]
[assembly: GoImplement<UnversionedType, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<noncacheableTestObject, go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind>(Pointer = true)]
[assembly: GoImplement<noncacheableTestObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<testBuffer, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(EmbeddedTest))]
[assembly: GoFieldAccess(typeof(EmbeddedTestExternal))]
[assembly: GoFieldAccess(typeof(ExternalExtensionType))]
[assembly: GoFieldAccess(typeof(ExternalOptionalExtensionType))]
[assembly: GoFieldAccess(typeof(ExternalTestType1))]
[assembly: GoFieldAccess(typeof(InternalExtensionType))]
[assembly: GoFieldAccess(typeof(InternalOptionalExtensionType))]
[assembly: GoFieldAccess(typeof(ObjectTest))]
[assembly: GoFieldAccess(typeof(ObjectTestExternal))]
[assembly: GoFieldAccess(typeof(TestType1))]
[assembly: GoFieldAccess(typeof(Unstructured))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/testing/cacheable_object.go", "cacheable_object.cs", "ACJKgqiCqIKogqiCqIKmAAskgqiCqIKogqqCqKKCgpSClKiigpSCpoIACBSGgpQACgyClAAXPLKiAAcQgtyClIKCpoKClJI=", "187-218:1", "", "142=Errorf/1/1/26")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/testing/conversion.go", "conversion.cs", "ABgwsoKCgIKkgIKkprKCgoCCpICCpKaygoKCgoKCuJSmsoKCgoKCgriUpoKCgqaCgoKmsoKClKaygoKUprKCgpSmsoKClKaCgoKCgoKCgoKCgoKCgoKCgoKCgpSmlIKCgqaUgoKCgrimgoKCgoKCgoKCgoKCgoKCgoKCgoKUppSCgoKmlIKCgoK4poKCgqaCgoKmooCGpICGpICGpICGpICGpICGpICGpICGpICGpICGpICGpICGpICGpICGpA==", "229-231:1;234-236:2;239-241:3;244-246:4;249-251:5;254-256:6;259-261:7;264-266:8;269-271:9;274-276:10;279-281:11;284-286:12;289-291:13;294-296:14")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/testing/types.go", "types.cs", "ALkBogOCgpSCpoIABRSUlIKCgpSmgoKUgoKUgoKUgoKClIKmpoSmooKClKaCgpSmgqqCqoKmgqaigpSCgoKmgoKClIKClIKClKaCgpSi")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/testing/validation.go", "validation.cs", "ACFQoqiiprKCgpSEgpSCsoLCgoKClIKCgoKU7rKCgpSEgpSCsoLCgoKClIKCgoKUgoKCgqaCgoKCuA==", "62-76:1;94-123:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/testing/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABc6ooKCgpSClKiigpSCgqiCgpSosoKCgoKogoKUgoKogoKUqKKCgqiigpSCgqiCgpSoooKCqKKClIKCqIKClKiigoKoooKUgoKogoKUqLKCgoKogoKUgoKogoKUqKKCgoKoooKUgoKogoKUqLKCgoKogoKUgoKogoKUqKKCgqiigpSCgqiCgpSosoKCgoKCgqaCgoKCpoKCgpSCgoKUqIKClIKCqIKClKiigqiigpSCgqiCgpSoooKCqKKClIKCqIKClKiigoKClKiigpSCgqiCgpSoooKCgpSoooKUgoKogoKUqKKCgqiigpSCgqiCgpSosoKCgoKCgoLIqIKClIKCqIKClKiygoKCgoKCpqiCgpSCgqiCgpSosoKCgoKCgqaCgoKCpoKCgpSCgoKUqIKClIKCqIKClKiigqiigpSCgqiCgpSoooKCqKKClIKCqIKClKiigoKoooKUgoKogoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime;

using static global::go.k8s.io.apimachinery.pkg.runtime.testing_package;
using io = global::go.io_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("testing", ImportPath = "k8s.io/apimachinery/pkg/runtime/testing")]
public static partial class testing_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct CacheableObjectTest_testCases {}
    internal partial struct noncacheableTestObject {}
    internal partial struct testBuffer {}
    [GoBoxViews] public partial struct EmbeddedTest {}
    [GoBoxViews] public partial struct EmbeddedTestExternal {}
    public partial struct ExtensionA {}
    public partial struct ExtensionB {}
    public partial struct ExternalComplex {}
    [GoBoxViews] public partial struct ExternalExtensionType {}
    public partial struct ExternalInternalSame {}
    [GoBoxViews] public partial struct ExternalOptionalExtensionType {}
    public partial struct ExternalSimple {}
    [GoBoxViews] public partial struct ExternalTestType1 {}
    public partial struct ExternalTestType2 {}
    public partial struct InternalComplex {}
    [GoBoxViews] public partial struct InternalExtensionType {}
    [GoBoxViews] public partial struct InternalOptionalExtensionType {}
    public partial struct InternalSimple {}
    public partial struct MockCacheableObject {}
    public partial struct MyWeirdCustomEmbeddedVersionKindField {}
    [GoBoxViews] public partial struct ObjectTest {}
    [GoBoxViews] public partial struct ObjectTestExternal {}
    [GoBoxViews] public partial struct TestType1 {}
    public partial struct TestType2 {}
    public partial struct UnknownType {}
    [GoBoxViews] public partial struct Unstructured {}
    public partial struct UnversionedType {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸconversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.conversion_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸtesting() => builtin.initPackage(typeof(global::go.testing_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(testing_package.EmbeddedTest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛEmbeddedTest;
[GoMethodHost(typeof(testing_package.EmbeddedTestExternal)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛEmbeddedTestExternal;
[GoMethodHost(typeof(testing_package.ExtensionA)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExtensionA;
[GoMethodHost(typeof(testing_package.ExtensionB)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExtensionB;
[GoMethodHost(typeof(testing_package.ExternalComplex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalComplex;
[GoMethodHost(typeof(testing_package.ExternalExtensionType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalExtensionType;
[GoMethodHost(typeof(testing_package.ExternalInternalSame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalInternalSame;
[GoMethodHost(typeof(testing_package.ExternalOptionalExtensionType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalOptionalExtensionType;
[GoMethodHost(typeof(testing_package.ExternalSimple)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalSimple;
[GoMethodHost(typeof(testing_package.ExternalTestType1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalTestType1;
[GoMethodHost(typeof(testing_package.ExternalTestType2)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛExternalTestType2;
[GoMethodHost(typeof(testing_package.InternalComplex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛInternalComplex;
[GoMethodHost(typeof(testing_package.InternalExtensionType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛInternalExtensionType;
[GoMethodHost(typeof(testing_package.InternalOptionalExtensionType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛInternalOptionalExtensionType;
[GoMethodHost(typeof(testing_package.InternalSimple)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛInternalSimple;
[GoMethodHost(typeof(testing_package.MockCacheableObject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛMockCacheableObject;
[GoMethodHost(typeof(testing_package.MyWeirdCustomEmbeddedVersionKindField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛMyWeirdCustomEmbeddedVersionKindField;
[GoMethodHost(typeof(testing_package.ObjectTest)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛObjectTest;
[GoMethodHost(typeof(testing_package.ObjectTestExternal)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛObjectTestExternal;
[GoMethodHost(typeof(testing_package.TestType1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛTestType1;
[GoMethodHost(typeof(testing_package.TestType2)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛTestType2;
[GoMethodHost(typeof(testing_package.UnknownType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛUnknownType;
[GoMethodHost(typeof(testing_package.Unstructured)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛUnstructured;
[GoMethodHost(typeof(testing_package.UnversionedType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛUnversionedType;
[GoMethodHost(typeof(testing_package.noncacheableTestObject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛnoncacheableTestObject;
[GoMethodHost(typeof(testing_package.testBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class testingᴛtestBuffer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class testingᴛEmbeddedTest {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ref EmbeddedTest @in, ж<EmbeddedTest> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmbeddedTest> DeepCopy(this ж<EmbeddedTest> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<EmbeddedTest> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛEmbeddedTestExternal {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<EmbeddedTestExternal> Ꮡin, ж<EmbeddedTestExternal> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EmbeddedTestExternal> DeepCopy(this ж<EmbeddedTestExternal> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<EmbeddedTestExternal> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExtensionA {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExtensionA @in, ж<ExtensionA> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExtensionA> DeepCopy(this ж<ExtensionA> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExtensionA> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExtensionB {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExtensionB @in, ж<ExtensionB> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExtensionB> DeepCopy(this ж<ExtensionB> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExtensionB> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalComplex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExternalComplex @in, ж<ExternalComplex> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalComplex> DeepCopy(this ж<ExternalComplex> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalComplex> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalExtensionType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExternalExtensionType> Ꮡin, ж<ExternalExtensionType> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalExtensionType> DeepCopy(this ж<ExternalExtensionType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalExtensionType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalInternalSame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExternalInternalSame @in, ж<ExternalInternalSame> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalInternalSame> DeepCopy(this ж<ExternalInternalSame> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalInternalSame> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalOptionalExtensionType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExternalOptionalExtensionType> Ꮡin, ж<ExternalOptionalExtensionType> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalOptionalExtensionType> DeepCopy(this ж<ExternalOptionalExtensionType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalOptionalExtensionType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalSimple {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExternalSimple @in, ж<ExternalSimple> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalSimple> DeepCopy(this ж<ExternalSimple> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalSimple> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalTestType1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ExternalTestType1> Ꮡin, ж<ExternalTestType1> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalTestType1> DeepCopy(this ж<ExternalTestType1> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalTestType1> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛExternalTestType2 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ref ExternalTestType2 obj) => testing_package.GetObjectKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref ExternalTestType2 @in, ж<ExternalTestType2> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalTestType2> DeepCopy(this ж<ExternalTestType2> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ExternalTestType2> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛInternalComplex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref InternalComplex @in, ж<InternalComplex> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InternalComplex> DeepCopy(this ж<InternalComplex> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<InternalComplex> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛInternalExtensionType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ref InternalExtensionType @in, ж<InternalExtensionType> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InternalExtensionType> DeepCopy(this ж<InternalExtensionType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<InternalExtensionType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛInternalOptionalExtensionType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ref InternalOptionalExtensionType @in, ж<InternalOptionalExtensionType> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InternalOptionalExtensionType> DeepCopy(this ж<InternalOptionalExtensionType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<InternalOptionalExtensionType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛInternalSimple {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref InternalSimple @in, ж<InternalSimple> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<InternalSimple> DeepCopy(this ж<InternalSimple> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<InternalSimple> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛMockCacheableObject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ref MockCacheableObject m) => testing_package.DeepCopyObject⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<MockCacheableObject> Ꮡm) => testing_package.GetObjectKind⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref MockCacheableObject m) => testing_package.GroupVersionKind⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref MockCacheableObject m, schema.GroupVersionKind gvk) => testing_package.SetGroupVersionKind⁔(ref m, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Marshal(this ref MockCacheableObject _) => testing_package.Marshal⁔(ref _);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error CacheEncode(this ж<MockCacheableObject> Ꮡm, runtime.Identifier id, Func<runtime.Object, io.Writer, error> encode, io.Writer w) => testing_package.CacheEncode⁔(Ꮡm, id, encode, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object GetObject(this ж<MockCacheableObject> Ꮡm) => testing_package.GetObject⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<runtime.Identifier> interceptedCalls(this ref MockCacheableObject m) => testing_package.interceptedCalls⁔(ref m);
}
partial class testingᴛMyWeirdCustomEmbeddedVersionKindField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<MyWeirdCustomEmbeddedVersionKindField> Ꮡobj) => testing_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref MyWeirdCustomEmbeddedVersionKindField obj, schema.GroupVersionKind gvk) => testing_package.SetGroupVersionKind⁔(ref obj, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref MyWeirdCustomEmbeddedVersionKindField obj) => testing_package.GroupVersionKind⁔(ref obj);
}
partial class testingᴛObjectTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ObjectTest> Ꮡin, ж<ObjectTest> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectTest> DeepCopy(this ж<ObjectTest> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ObjectTest> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛObjectTestExternal {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<ObjectTestExternal> Ꮡin, ж<ObjectTestExternal> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectTestExternal> DeepCopy(this ж<ObjectTestExternal> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<ObjectTestExternal> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛTestType1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<TestType1> Ꮡin, ж<TestType1> Ꮡout) => testing_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TestType1> DeepCopy(this ж<TestType1> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<TestType1> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛTestType2 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ref TestType2 obj) => testing_package.GetObjectKind⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref TestType2 @in, ж<TestType2> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TestType2> DeepCopy(this ж<TestType2> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<TestType2> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛUnknownType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref UnknownType @in, ж<UnknownType> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UnknownType> DeepCopy(this ж<UnknownType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<UnknownType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛUnstructured {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.ObjectKind GetObjectKind(this ж<Unstructured> Ꮡobj) => testing_package.GetObjectKind⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsList(this ref Unstructured obj) => testing_package.IsList⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItem(this ref Unstructured obj, Func<runtime.Object, error> fn) => testing_package.EachListItem⁔(ref obj, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EachListItemWithAlloc(this ref Unstructured obj, Func<runtime.Object, error> fn) => testing_package.EachListItemWithAlloc⁔(ref obj, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Unstructured NewEmptyInstance(this ж<Unstructured> Ꮡobj) => testing_package.NewEmptyInstance⁔(Ꮡobj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, any> UnstructuredContent(this ref Unstructured obj) => testing_package.UnstructuredContent⁔(ref obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetUnstructuredContent(this ref Unstructured obj, map<@string, any> content) => testing_package.SetUnstructuredContent⁔(ref obj, content);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) MarshalJSON(this ref Unstructured u) => testing_package.MarshalJSON⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UnmarshalJSON(this ж<Unstructured> Ꮡu, slice<byte> b) => testing_package.UnmarshalJSON⁔(Ꮡu, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<Unstructured> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Unstructured> DeepCopy(this ж<Unstructured> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionKind GroupVersionKind(this ref Unstructured u) => testing_package.GroupVersionKind⁔(ref u);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this ref Unstructured u, schema.GroupVersionKind gvk) => testing_package.SetGroupVersionKind⁔(ref u, gvk);
}
partial class testingᴛUnversionedType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ref UnversionedType @in, ж<UnversionedType> Ꮡout) => testing_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UnversionedType> DeepCopy(this ж<UnversionedType> Ꮡin) => testing_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<UnversionedType> Ꮡin) => testing_package.DeepCopyObject⁔(Ꮡin);
}
partial class testingᴛnoncacheableTestObject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) MarshalJSON(this ref noncacheableTestObject _) => testing_package.MarshalJSON⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) Marshal(this ref noncacheableTestObject _) => testing_package.Marshal⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static runtime.Object DeepCopyObject(this ref noncacheableTestObject _) => testing_package.DeepCopyObject⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.ObjectKind GetObjectKind(this ж<noncacheableTestObject> Ꮡo) => testing_package.GetObjectKind⁔(Ꮡo);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.GroupVersionKind GroupVersionKind(this ref noncacheableTestObject o) => testing_package.GroupVersionKind⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetGroupVersionKind(this ref noncacheableTestObject o, schema.GroupVersionKind gvk) => testing_package.SetGroupVersionKind⁔(ref o, gvk);
}
partial class testingᴛtestBuffer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref testBuffer b, slice<byte> p) => testing_package.Write⁔(ref b, p);
}
// </MethodForwarders>
