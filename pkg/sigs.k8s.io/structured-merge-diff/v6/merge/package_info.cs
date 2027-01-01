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
using typed = go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.structured_merge_diff.v6.merge_package;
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
[assembly: GoImplement<Conflict, error>]
[assembly: GoImplement<Conflicts, error>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.typed_package.Comparison))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/merge/conflict.go", "conflict.cs", "AB9IloKogoKUzJaCgqaCgqaCgqiUgoKCgqaogoKUgoKmqIKCgpSogpSCgv4=", "112-117:1", "", "101=Copy/1/1/2")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/merge/update.go", "update.cs", "ACRiggAOLoKCgoKCppSClIK4yoKClIKCgpKCgoKUlJKCgoKUlIKCpoK02IKCpoLIgqaCpoKmgoK4AAIQgoKCgpSCgpSClJSClIKClJSCprqClKyCgoKClIKClIKCgqaClIKClJSClIKCgpSCgpSClK6CgpSCgoKClKaCgoKClIKClLqygoKCgpTIgIKCgpSkgoKCpqrCgoKCgpSUgoKClJSCgpSCgpSCgqyCkoKClJSCgpSCgpSCgoKCAAISgoKCkoKUgpSCgpSClKY=", "", "", "67=ExcludeFields/1/1/1;71=FilterFields/1/1/1")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using static global::go.sigs.k8s.io.structured_merge_diff.v6.merge_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using typed = global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;

[GoPackage("merge", ImportPath = "sigs.k8s.io/structured-merge-diff/v6/merge")]
public static partial class merge_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Converter {}
    public partial struct Conflict {}
    public partial struct Conflicts {}
    public partial struct Updater {}
    public partial struct UpdaterBuilder {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸfieldpath() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸtyped() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸvalue() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.value_package));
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
[GoMethodHost(typeof(merge_package.Conflict)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mergeᴛConflict;
[GoMethodHost(typeof(merge_package.Conflicts)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mergeᴛConflicts;
[GoMethodHost(typeof(merge_package.Updater)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mergeᴛUpdater;
[GoMethodHost(typeof(merge_package.UpdaterBuilder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mergeᴛUpdaterBuilder;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class mergeᴛConflict {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this Conflict c) => merge_package.Error⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this Conflict c, Conflict c2) => merge_package.ΔEquals⁔(c, c2);
}
partial class mergeᴛConflicts {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this Conflicts conflicts) => merge_package.Error⁔(conflicts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this Conflicts c, Conflicts c2) => merge_package.ΔEquals⁔(c, c2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<fieldpath.Set> ToSet(this Conflicts c) => merge_package.ToSet⁔(c);
}
partial class mergeᴛUpdater {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (fieldpath.ManagedFields, ж<typed.Comparison>, error) update(this ref Updater s, ж<typed.TypedValue> ᏑoldObject, ж<typed.TypedValue> ᏑnewObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string workflow, bool force) => merge_package.update⁔(ref s, ᏑoldObject, ᏑnewObject, version, managers, workflow, force);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<typed.TypedValue>, fieldpath.ManagedFields, error) Update(this ref Updater s, ж<typed.TypedValue> ᏑliveObject, ж<typed.TypedValue> ᏑnewObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string manager) => merge_package.Update⁔(ref s, ᏑliveObject, ᏑnewObject, version, managers, manager);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<typed.TypedValue>, fieldpath.ManagedFields, error) Apply(this ref Updater s, ж<typed.TypedValue> ᏑliveObject, ж<typed.TypedValue> ᏑconfigObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string manager, bool force) => merge_package.Apply⁔(ref s, ᏑliveObject, ᏑconfigObject, version, managers, manager, force);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<typed.TypedValue>, error) prune(this ref Updater s, ж<typed.TypedValue> Ꮡmerged, fieldpath.ManagedFields managers, @string applyingManager, fieldpath.VersionedSet lastSet) => merge_package.prune⁔(ref s, Ꮡmerged, managers, applyingManager, lastSet);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<typed.TypedValue>, error) addBackOwnedItems(this ref Updater s, ж<typed.TypedValue> Ꮡmerged, ж<typed.TypedValue> Ꮡpruned, fieldpath.APIVersion prunedVersion, fieldpath.ManagedFields managedFields, @string applyingManager) => merge_package.addBackOwnedItems⁔(ref s, Ꮡmerged, Ꮡpruned, prunedVersion, managedFields, applyingManager);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<typed.TypedValue>, ж<typed.TypedValue>, error) addBackOwnedItemsForVersion(this ref Updater s, ж<typed.TypedValue> Ꮡmerged, ж<typed.TypedValue> Ꮡpruned, fieldpath.APIVersion version, ж<fieldpath.Set> Ꮡmanaged) => merge_package.addBackOwnedItemsForVersion⁔(ref s, Ꮡmerged, Ꮡpruned, version, Ꮡmanaged);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<typed.TypedValue>, error) addBackDanglingItems(this ref Updater s, ж<typed.TypedValue> Ꮡmerged, ж<typed.TypedValue> Ꮡpruned, fieldpath.VersionedSet lastSet) => merge_package.addBackDanglingItems⁔(ref s, Ꮡmerged, Ꮡpruned, lastSet);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (fieldpath.ManagedFields, error) reconcileManagedFieldsWithSchemaChanges(this ref Updater s, ж<typed.TypedValue> ᏑliveObject, fieldpath.ManagedFields managers) => merge_package.reconcileManagedFieldsWithSchemaChanges⁔(ref s, ᏑliveObject, managers);
}
partial class mergeᴛUpdaterBuilder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Updater> BuildUpdater(this ref UpdaterBuilder u) => merge_package.BuildUpdater⁔(ref u);
}
// </MethodForwarders>
