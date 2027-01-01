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
using proto = go.k8s.io.kube_openapi.pkg.util.proto_package;
using schema = go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using spec = go.k8s.io.kube_openapi.pkg.validation.spec_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.schemaconv_package;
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
[assembly: GoImplement<convert, go.k8s.io.kube_openapi.pkg.util.proto_package.SchemaVisitor>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(convert))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Schema))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrArray))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrBool))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Atom))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Map))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Schema))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.TypeRef))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/schemaconv/openapi.go", "openapi.cs", "AB1MgsqEgqaYgqaClIKCpqaCpoKmtIKUgta4goKqnO7IyKSC7KKWgqackoKmgu7MloKCgpTcsoKyAAYSgoaCzoKEhIa8uJKCpu6ykoKUgoKCgsqCgpSCgqjM", "186-214:1;233-256:1", "", "91=ptr/1/1/1,parseList/1/1/2,parseObject/1/1/3;98=parseObject/1/1/1;103=parseList/1/1/1;112=ptr/1/1/1;171=makeOpenAPIRef/1/1/2;178=Invoke/1/1/28;220=Invoke/1/1/23")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/schemaconv/proto_models.go", "proto_models.cs", "ABw8gqqCuIKUgoKClKaCpoKmgoKCgrqSlKSCqIKogoKClISmpqKCgqaCgoKCgv6CgoKYlILKsoK4opKCpoLuopKCpoLcooKClLiCpg==", "", "", "105=GetDefault/1/1/3;145=makeRef/1/1/1;162=makeRef/1/1/1")]
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/schemaconv/smd.go", "smd.cs", "ACVQggAHEJSipqLKgriElKaCgtoAFSoAEiaCgoKCgpSCgoKUgoKCgpSUgoKUuoKCgoKUlIKClLimgriCkoKUpoKCgpaCgoKClJaCgoKCgoKUzIKUuKailIKUtqSUpqCoopS0tJS2tLS05rS2poKClKSklIKmgoKmpKSClIKUgqaYpKTKqIKChKaUpKQ=", "", "", "58=Sprintf/1/1/1;82=ptr/1/1/3;104=ptr/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg;

using static global::go.k8s.io.kube_openapi.pkg.schemaconv_package;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("schemaconv", ImportPath = "k8s.io/kube-openapi/pkg/schemaconv")]
public static partial class schemaconv_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct convert {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸutilꓸproto() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.util.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸschema() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.schema_package));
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
[GoMethodHost(typeof(schemaconv_package.convert)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaconvᴛconvert;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class schemaconvᴛconvert {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void visitSpec(this ж<convert> Ꮡc, ж<spec.Schema> Ꮡm) => schemaconv_package.visitSpec⁔(Ꮡc, Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.Atom parseSchema(this ж<convert> Ꮡc, ж<spec.Schema> Ꮡm) => schemaconv_package.parseSchema⁔(Ꮡc, Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.TypeRef makeOpenAPIRef(this ref convert c, ж<spec.Schema> ᏑspecSchema) => schemaconv_package.makeOpenAPIRef⁔(ref c, ᏑspecSchema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<schema.Map> parseObject(this ж<convert> Ꮡc, ж<spec.Schema> Ꮡs) => schemaconv_package.parseObject⁔(Ꮡc, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<schema.List> parseList(this ж<convert> Ꮡc, ж<spec.Schema> Ꮡs) => schemaconv_package.parseList⁔(Ꮡc, Ꮡs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static schema.TypeRef makeRef(this ref convert c, proto.Schema model, bool preserveUnknownFields) => schemaconv_package.makeRef⁔(ref c, model, preserveUnknownFields);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitKind(this ref convert c, ж<proto.Kind> Ꮡk) => schemaconv_package.VisitKind⁔(ref c, Ꮡk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitArray(this ref convert c, ж<proto.Array> Ꮡa) => schemaconv_package.VisitArray⁔(ref c, Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitMap(this ref convert c, ж<proto.Map> Ꮡm) => schemaconv_package.VisitMap⁔(ref c, Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitPrimitive(this ref convert c, ж<proto.Primitive> Ꮡp) => schemaconv_package.VisitPrimitive⁔(ref c, Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitArbitrary(this ref convert c, ж<proto.Arbitrary> Ꮡa) => schemaconv_package.VisitArbitrary⁔(ref c, Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void VisitReference(this ref convert c, proto.Reference _) => schemaconv_package.VisitReference⁔(ref c, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<convert> push(this ref convert c, @string name, ж<schema.Atom> Ꮡa) => schemaconv_package.push⁔(ref c, name, Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<schema.Atom> top(this ref convert c) => schemaconv_package.top⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pop(this ref convert c, ж<convert> Ꮡc2) => schemaconv_package.pop⁔(ref c, Ꮡc2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reportError(this ref convert c, @string format, params ꓸꓸꓸany argsʗp) => schemaconv_package.reportError⁔(ref c, format, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void insertTypeDef(this ref convert c, @string name, schema.Atom atom) => schemaconv_package.insertTypeDef⁔(ref c, name, atom);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addCommonTypes(this ref convert c) => schemaconv_package.addCommonTypes⁔(ref c);
}
// </MethodForwarders>
