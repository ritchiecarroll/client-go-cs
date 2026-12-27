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
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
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
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(List))]
[assembly: GoFieldAccess(typeof(Map))]
[assembly: GoFieldAccess(typeof(Schema))]
[assembly: GoFieldAccess(typeof(StructField))]
[assembly: GoFieldAccess(typeof(TypeDef))]
[assembly: GoFieldAccess(typeof(TypeRef))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/schema/elements.go", "elements.cs", "AE26AoKCgoKUlIIAAhCygqiCgoKUgoaCkgAbuAGCgoKClJSCpoKUgoKCppSmAAIQpIKmgpSCpoKYgoSUgoKCtIKCtKS2qKYAAhCygqiUgoaCkg==", "158-164:1;190-192:1;284-290:1;382-384:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/schema/equals.go", "equals.cs", "ABYssoKmgpSCgqausoKUgpSCgqiClIKUqLKClIKUqLKClIKUgpSClJSkpKSosoKUgpSClIKUgoKmgpSCgqaosoKUgpSCgqaClIKUgoKmqLKClIKUgpSosoKUgpSClKiygpSClIKUgpSCgqY=")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using static go.sigs.k8s.io.structured_merge_diff.v6.schema_package;

[GoPackage("schema", ImportPath = "sigs.k8s.io/structured-merge-diff/v6/schema")]
public static partial class schema_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct Atom {}
    public partial struct ElementRelationship {}
    [GoBoxViews] public partial struct List {}
    [GoBoxViews] public partial struct Map {}
    public partial struct Scalar {}
    [GoBoxViews] public partial struct Schema {}
    [GoBoxViews] public partial struct StructField {}
    [GoBoxViews] public partial struct TypeDef {}
    [GoBoxViews] public partial struct TypeRef {}
    public partial struct TypeSpecifier {}
    public partial struct Union {}
    public partial struct UnionField {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(schema_package.Atom)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛAtom;
[GoMethodHost(typeof(schema_package.List)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛList;
[GoMethodHost(typeof(schema_package.Map)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛMap;
[GoMethodHost(typeof(schema_package.Schema)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛSchema;
[GoMethodHost(typeof(schema_package.StructField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛStructField;
[GoMethodHost(typeof(schema_package.TypeDef)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛTypeDef;
[GoMethodHost(typeof(schema_package.TypeRef)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛTypeRef;
[GoMethodHost(typeof(schema_package.Union)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛUnion;
[GoMethodHost(typeof(schema_package.UnionField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛUnionField;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class schemaᴛAtom {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<Atom> Ꮡa, ж<Atom> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<List> Ꮡa, ж<List> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (StructField, bool) FindField(this ж<Map> Ꮡm, @string name) => schema_package.FindField⁔(Ꮡm, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CopyInto(this ж<Map> Ꮡm, ж<Map> Ꮡdst) => schema_package.CopyInto⁔(Ꮡm, Ꮡdst);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<Map> Ꮡa, ж<Map> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛSchema {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (TypeDef, bool) FindNamedType(this ж<Schema> Ꮡs, @string name) => schema_package.FindNamedType⁔(Ꮡs, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Atom, bool) resolveNoOverrides(this ж<Schema> Ꮡs, TypeRef tr) => schema_package.resolveNoOverrides⁔(Ꮡs, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Atom, bool) Resolve(this ж<Schema> Ꮡs, TypeRef tr) => schema_package.Resolve⁔(Ꮡs, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CopyInto(this ж<Schema> Ꮡs, ж<Schema> Ꮡdst) => schema_package.CopyInto⁔(Ꮡs, Ꮡdst);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<Schema> Ꮡa, ж<Schema> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛStructField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<StructField> Ꮡa, ж<StructField> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛTypeDef {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<TypeDef> Ꮡa, ж<TypeDef> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛTypeRef {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<TypeRef> Ꮡa, ж<TypeRef> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛUnion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<Union> Ꮡa, ж<Union> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
partial class schemaᴛUnionField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this ж<UnionField> Ꮡa, ж<UnionField> Ꮡb) => schema_package.ΔEquals⁔(Ꮡa, Ꮡb);
}
// </MethodForwarders>
