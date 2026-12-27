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
using static go.k8s.io.apimachinery.pkg.runtime.schema_package;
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
[assembly: GoImplement<emptyObjectKind, ObjectKind>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/schema/group_version.go", "group_version.cs", "ABc6goKCgqYAAhCCgoKCpgAHFIKmgqaCgpSmgoKCpqqCgpQACBaCpoKmgqaCAAcUgqaCpoKClAAIGIKmgqaCpoIABxSCqoKClKiCAAIQgoKCpoKCpqqGgqaUpIKkyoKoggAEFIKCgpSqgoKCgoKUlIKUgpSqgoKCgriqgoKUroKClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/schema/interfaces.go", "interfaces.cs", "ABlA2pY=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime;

using static go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("schema", ImportPath = "k8s.io/apimachinery/pkg/runtime/schema")]
public static partial class schema_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface ObjectKind {}
    public partial struct GroupKind {}
    public partial struct GroupResource {}
    public partial struct GroupVersion {}
    public partial struct GroupVersionKind {}
    public partial struct GroupVersionResource {}
    public partial struct GroupVersions {}
    public partial struct emptyObjectKind {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(schema_package.GroupKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupKind;
[GoMethodHost(typeof(schema_package.GroupResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupResource;
[GoMethodHost(typeof(schema_package.GroupVersion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupVersion;
[GoMethodHost(typeof(schema_package.GroupVersionKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupVersionKind;
[GoMethodHost(typeof(schema_package.GroupVersionResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupVersionResource;
[GoMethodHost(typeof(schema_package.GroupVersions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛGroupVersions;
[GoMethodHost(typeof(schema_package.emptyObjectKind)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class schemaᴛemptyObjectKind;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class schemaᴛGroupKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupKind gk) => schema_package.Empty⁔(gk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersionKind WithVersion(this GroupKind gk, @string version) => schema_package.WithVersion⁔(gk, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupKind gk) => schema_package.String⁔(gk);
}
partial class schemaᴛGroupResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersionResource WithVersion(this GroupResource gr, @string version) => schema_package.WithVersion⁔(gr, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupResource gr) => schema_package.Empty⁔(gr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupResource gr) => schema_package.String⁔(gr);
}
partial class schemaᴛGroupVersion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupVersion gv) => schema_package.Empty⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupVersion gv) => schema_package.String⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Identifier(this GroupVersion gv) => schema_package.Identifier⁔(gv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (GroupVersionKind target, bool ok) KindForGroupVersionKinds(this GroupVersion gv, slice<GroupVersionKind> kinds) => schema_package.KindForGroupVersionKinds⁔(gv, kinds);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersionKind WithKind(this GroupVersion gv, @string kind) => schema_package.WithKind⁔(gv, kind);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersionResource WithResource(this GroupVersion gv, @string resource) => schema_package.WithResource⁔(gv, resource);
}
partial class schemaᴛGroupVersionKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupVersionKind gvk) => schema_package.Empty⁔(gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupKind GroupKind(this GroupVersionKind gvk) => schema_package.GroupKind⁔(gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersion GroupVersion(this GroupVersionKind gvk) => schema_package.GroupVersion⁔(gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupVersionKind gvk) => schema_package.String⁔(gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string, @string) ToAPIVersionAndKind(this GroupVersionKind gvk) => schema_package.ToAPIVersionAndKind⁔(gvk);
}
partial class schemaᴛGroupVersionResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this GroupVersionResource gvr) => schema_package.Empty⁔(gvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupResource GroupResource(this GroupVersionResource gvr) => schema_package.GroupResource⁔(gvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersion GroupVersion(this GroupVersionResource gvr) => schema_package.GroupVersion⁔(gvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this GroupVersionResource gvr) => schema_package.String⁔(gvr);
}
partial class schemaᴛGroupVersions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Identifier(this GroupVersions gvs) => schema_package.Identifier⁔(gvs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (GroupVersionKind, bool) KindForGroupVersionKinds(this GroupVersions gvs, slice<GroupVersionKind> kinds) => schema_package.KindForGroupVersionKinds⁔(gvs, kinds);
}
partial class schemaᴛemptyObjectKind {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetGroupVersionKind(this emptyObjectKind _, GroupVersionKind gvk) => schema_package.SetGroupVersionKind⁔(_, gvk);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static GroupVersionKind GroupVersionKind(this emptyObjectKind _) => schema_package.GroupVersionKind⁔(_);
}
// </MethodForwarders>
