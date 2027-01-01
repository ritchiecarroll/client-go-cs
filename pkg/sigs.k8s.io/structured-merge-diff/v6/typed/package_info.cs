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
using schema = go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = go.sigs.k8s.io.structured_merge_diff.v6.value_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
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
[assembly: GoImplement<ValidationErrors, error>]
[assembly: GoImplement<compareWalker, atomHandler>(Pointer = true)]
[assembly: GoImplement<mergingWalker, atomHandler>(Pointer = true)]
[assembly: GoImplement<reconcileWithSchemaWalker, atomHandler>(Pointer = true)]
[assembly: GoImplement<removingWalker, atomHandler>(Pointer = true)]
[assembly: GoImplement<toFieldSetWalker, atomHandler>(Pointer = true)]
[assembly: GoImplement<validatingObjectWalker, atomHandler>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Parser))]
[assembly: GoFieldAccess(typeof(TypedValue))]
[assembly: GoFieldAccess(typeof(compareWalker))]
[assembly: GoFieldAccess(typeof(extractItemsOptions))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.typed_package.Comparison))]
[assembly: GoFieldAccess(typeof(mergingWalker))]
[assembly: GoFieldAccess(typeof(reconcileWithSchemaWalker))]
[assembly: GoFieldAccess(typeof(removingWalker))]
[assembly: GoFieldAccess(typeof(toFieldSetWalker))]
[assembly: GoFieldAccess(typeof(validatingObjectWalker))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/compare.go", "compare.cs", "ACFYgqiCgoKUgpSClKqygpSCgoKmooKUgoKCAA4ysoSUgoKmgpiCgoKUgoKmgoKCgqaqgoaUloKCgoKGuISCgoKolKaChJSCgpSUgoKCgoKCpqaCpoKClIKClKaigoKUgoKmgoKYloKCgoKCiKaCgpSCuoKCgoKCiJSCgpSCgsqCgoCCpIKAgraWqIKClIKClLiCgpSCgqaUgsqClLiClNimgoKCgpSCgoKCgoKIloKUgpSmooKCgpKCpoKClIKClKaygoKUgoKslIKCpoKmhJbCgoKUgoKCgpKCprKUkpKmprKCgpSCgpqUgoKmgqaE", "308-318:1;436-439:1", "374=sigs.k8s.io/structured-merge-diff/v6/fieldpath.PathElement.String;428=sigs.k8s.io/structured-merge-diff/v6/fieldpath.PathElement.String")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/helpers.go", "helpers.cs", "ACJIgoKUAAQQgoKUgoKUqIKClKqCgpSsgoKUgoKUgpSmogALFoKCgoKClKaCroLGgsaCxoLGpoKUpKSmgoKmqIKElIKUqIKClISUgpSmgoKClIKWgqaCgoSUgpSCgoKCgoKCgoIABRCCpoKCpqKClqqkpoLIgoKmgqg=", "", "", "86=Sprintf/1/1/1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/merge.go", "merge.cs", "ACl2goKCgoKCvLKElIKCpoKYgoKClIKCpoKUqqKGlJampIKCgqiUpoKElIKClJSCgoKCgoKmpoKmgoKUgoKUpqKCgpSCgpSCgpSUgoKClIKmgoKCgriCgoKmgoKCgoKEgoKCgoKClIKUgoKClJSEgqaCgoSCgoKClIKChKaEgoKCgoKCgpSEgoKCgtyCgqamgoKCgpSCgoKCgoKIlIKCgoKWlJSmwoKCgpKClIKmgoKUgoKUprKCgpSCgqyUgoKmgqaElsKCgpSCgoKCkoKUgqaylJKSlIKCpqaygoKUgoKalIKCpoKmhA==", "389-392:1", "321=sigs.k8s.io/structured-merge-diff/v6/fieldpath.PathElement.String;378=sigs.k8s.io/structured-merge-diff/v6/fieldpath.PathElement.String")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/parser.go", "parser.cs", "ACFIgoKCpoKCgpSmloKCgpSCgpSoooKUqqIAChqCgqqigoKClAACEqIAAhCigoKUqg==", "", "", "117=Type/1/1/21")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/reconcile_schema.go", "reconcile_schema.cs", "ABo2yKKCgoKCgoKCAA4qgoSUgoKUlIKCgoKmooKCgoKClKiCgpSmgoKUpoKYAAIUooKClIKUkpSCqIKCgpSClJSmsoKCgpSmoqaygoKCgoKSlJKClJSSlKbOgoKClIKUprKCgoKCgoKSppKClJSSpqbGggACEoKCgpSUgpSmooKCgqamooKUpqKCgoKmrIKmgoKUgg==", "162-169:1;170-175:2;176-178:3;201-210:1;211-216:2;217-219:3")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/remove.go", "remove.cs", "AB9Igu6CpoKCprKClIKEhIKUqoKClKaCgoKChIKGgoKCgpSCpoKUgpSmgpSmsoKUgoKWhIKUqoKClKaCgqaCsoKCgoKYgoK2lIKWgqaSlIKU", "144-170:1", "", "33=NewFreelistAllocator/1/1/4")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/tofieldset.go", "tofieldset.cs", "ABo2yIKCgoKCgoKmooKCgoIADCCChJSCgpSUgoKCpqaCpqKmgpSmtISCgoKCgpaCpriCgoKClIKClIKUprKCgpSCgqaCpoSWopKUgoCCpIKCkoKCgpSClKaygoKUgoKmgqaE", "152-169:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/typed.go", "typed.cs", "ACZYgoK+osqClAACFoLKAAgWgqiCqIKoooKClMaSgpSqgoKSgpQAAh6ipgAEFKKCgpSCpoKSgoKCgoKUpoKCgoLKgqaCgpSoooKowoKClIKCgoKigpSCgpSCiIK4uIKmooKmyLKClIKmgpKCgoKCgoKClKaCgoKCgoKCpoKCpriClA==", "45-47:1;167-176:1;214-231:1;258-269:1", "", "155=NewSet/1/3/1,NewSet/2/3/2,NewSet/3/3/3", "", "140:54,141:9,241:41,242:9")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/typed/validate.go", "validate.cs", "ABo2yIKCgoKCgoKUpqKCggALIIKElIKClJSCgqaGpqKmgoKUgpSkhMaCxoLGgsakpoKClKaygsKCgoKClIKCgpiUgpSUgoKSpJaigoKmgqaChJaykoKCgoKCspSChKKClKaigoKUgpSChA==", "174-189:1;186-186:1.1", "151=sigs.k8s.io/structured-merge-diff/v6/fieldpath.PathElement.String")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using static global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using ꓸꓸꓸExtractItemsOption = variadic<typed_package.ExtractItemsOption>;
using ꓸꓸꓸValidationOptions = variadic<typed_package.ValidationOptions>;

[GoPackage("typed", ImportPath = "sigs.k8s.io/structured-merge-diff/v6/typed")]
public static partial class typed_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface atomHandler {}
    internal partial struct compareWalker {}
    internal partial struct mergingWalker {}
    internal partial struct reconcileWithSchemaWalker {}
    internal partial struct removingWalker {}
    internal partial struct toFieldSetWalker {}
    internal partial struct validatingObjectWalker {}
    public partial struct Comparison {}
    public partial struct ParseableType {}
    [GoBoxViews] public partial struct Parser {}
    [GoBoxViews] public partial struct TypedValue {}
    public partial struct ValidationError {}
    public partial struct ValidationErrors {}
    public partial struct ValidationOptions {}
    public partial struct YAMLObject {}
    public partial struct extractItemsOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv2() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v2.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸfieldpath() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸschema() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸvalue() => builtin.initPackage(typeof(global::go.sigs.k8s.io.structured_merge_diff.v6.value_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(typed_package.Comparison)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛComparison;
[GoMethodHost(typeof(typed_package.ParseableType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛParseableType;
[GoMethodHost(typeof(typed_package.Parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛParser;
[GoMethodHost(typeof(typed_package.TypedValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛTypedValue;
[GoMethodHost(typeof(typed_package.ValidationError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛValidationError;
[GoMethodHost(typeof(typed_package.ValidationErrors)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛValidationErrors;
[GoMethodHost(typeof(typed_package.compareWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛcompareWalker;
[GoMethodHost(typeof(typed_package.mergingWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛmergingWalker;
[GoMethodHost(typeof(typed_package.reconcileWithSchemaWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛreconcileWithSchemaWalker;
[GoMethodHost(typeof(typed_package.removingWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛremovingWalker;
[GoMethodHost(typeof(typed_package.toFieldSetWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛtoFieldSetWalker;
[GoMethodHost(typeof(typed_package.validatingObjectWalker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class typedᴛvalidatingObjectWalker;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class typedᴛComparison {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSame(this ref Comparison c) => typed_package.IsSame⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Comparison c) => typed_package.String⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Comparison> ExcludeFields(this ж<Comparison> Ꮡc, ж<fieldpath.Set> Ꮡfields) => typed_package.ExcludeFields⁔(Ꮡc, Ꮡfields);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<Comparison> FilterFields(this ж<Comparison> Ꮡc, fieldpath.Filter filter) => typed_package.FilterFields⁔(Ꮡc, filter);
}
partial class typedᴛParseableType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsValid(this ParseableType p) => typed_package.IsValid⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<TypedValue>, error) FromYAML(this ParseableType p, YAMLObject @object, params ꓸꓸꓸValidationOptions optsʗp) => typed_package.FromYAML⁔(p, @object, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<TypedValue>, error) FromUnstructured(this ParseableType p, any @in, params ꓸꓸꓸValidationOptions optsʗp) => typed_package.FromUnstructured⁔(p, @in, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<TypedValue>, error) FromStructured(this ParseableType p, any @in, params ꓸꓸꓸValidationOptions optsʗp) => typed_package.FromStructured⁔(p, @in, optsʗp);
}
partial class typedᴛParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> /*names*/ TypeNames(this ref Parser p) => typed_package.TypeNames⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ParseableType Type(this ж<Parser> Ꮡp, @string nameʗp) => typed_package.Type⁔(Ꮡp, nameʗp);
}
partial class typedᴛTypedValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<toFieldSetWalker> toFieldSetWalker(this TypedValue tv) => typed_package.toFieldSetWalker⁔(tv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.TypeRef TypeRef(this TypedValue tv) => typed_package.TypeRef⁔(tv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static value.Value AsValue(this TypedValue tv) => typed_package.AsValue⁔(tv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<schema.Schema> Schema(this TypedValue tv) => typed_package.Schema⁔(tv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Validate(this TypedValue tv, params ꓸꓸꓸValidationOptions optsʗp) => typed_package.Validate⁔(tv, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<fieldpath.Set>, error) ToFieldSet(this TypedValue tv) => typed_package.ToFieldSet⁔(tv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<TypedValue>, error) Merge(this TypedValue tvʗp, ж<TypedValue> Ꮡpso) => typed_package.Merge⁔(tvʗp, Ꮡpso);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Comparison> c, error err) Compare(this TypedValue tv, ж<TypedValue> Ꮡrhs) => typed_package.Compare⁔(tv, Ꮡrhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedValue> RemoveItems(this TypedValue tvʗp, ж<fieldpath.Set> Ꮡitems) => typed_package.RemoveItems⁔(tvʗp, Ꮡitems);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedValue> ExtractItems(this TypedValue tvʗp, ж<fieldpath.Set> Ꮡitems, params ꓸꓸꓸExtractItemsOption optsʗp) => typed_package.ExtractItems⁔(tvʗp, Ꮡitems, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedValue> Empty(this TypedValue tvʗp) => typed_package.Empty⁔(tvʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<validatingObjectWalker> walker(this TypedValue tv) => typed_package.walker⁔(tv);
}
partial class typedᴛValidationError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ValidationError ve) => typed_package.Error⁔(ve);
}
partial class typedᴛValidationErrors {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ValidationErrors errs) => typed_package.Error⁔(errs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidationErrors WithPath(this ValidationErrors errs, @string p) => typed_package.WithPath⁔(errs, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidationErrors WithPrefix(this ValidationErrors errs, @string prefix) => typed_package.WithPrefix⁔(errs, prefix);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ValidationErrors WithLazyPrefix(this ValidationErrors errs, Func<@string> fn) => typed_package.WithLazyPrefix⁔(errs, fn);
}
partial class typedᴛcompareWalker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ compare(this ж<compareWalker> Ꮡw, Func<@string> prefixFn) => typed_package.compare⁔(Ꮡw, prefixFn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void doLeaf(this ref compareWalker w) => typed_package.doLeaf⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors doScalar(this ref compareWalker w, ж<schema.Scalar> Ꮡt) => typed_package.doScalar⁔(ref w, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<compareWalker> prepareDescent(this ref compareWalker w, fieldpath.PathElement pe, schema.TypeRef tr, ж<Comparison> Ꮡcmp) => typed_package.prepareDescent⁔(ref w, pe, tr, Ꮡcmp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishDescent(this ref compareWalker w, ж<compareWalker> Ꮡw2) => typed_package.finishDescent⁔(ref w, Ꮡw2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (value.Map, ValidationErrors) derefMap(this ref compareWalker w, @string prefix, value.Value v) => typed_package.derefMap⁔(ref w, prefix, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitListItems(this ref compareWalker w, ж<schema.List> Ꮡt, value.List lhs, value.List rhs) => typed_package.visitListItems⁔(ref w, Ꮡt, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<fieldpath.PathElement>, fieldpath.PathElementValueMap, ValidationErrors) indexListPathElements(this ref compareWalker w, ж<schema.List> Ꮡt, value.List list) => typed_package.indexListPathElements⁔(ref w, Ꮡt, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors compareListItem(this ref compareWalker w, ж<schema.List> Ꮡt, fieldpath.PathElement pe, value.Value lChild, value.Value rChild) => typed_package.compareListItem⁔(ref w, Ꮡt, pe, lChild, rChild);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (value.List, ValidationErrors) derefList(this ref compareWalker w, @string prefix, value.Value v) => typed_package.derefList⁔(ref w, prefix, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<compareWalker> Ꮡw, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡw, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItem(this ref compareWalker w, ж<schema.Map> Ꮡt, map<@string, any> @out, @string keyʗp, value.Value lhs, value.Value rhs) => typed_package.visitMapItem⁔(ref w, Ꮡt, @out, keyʗp, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItems(this ж<compareWalker> Ꮡw, ж<schema.Map> Ꮡt, value.Map lhs, value.Map rhs) => typed_package.visitMapItems⁔(Ꮡw, Ꮡt, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doMap(this ж<compareWalker> Ꮡw, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡw, Ꮡt);
}
partial class typedᴛmergingWalker {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ValidationErrors /*errs*/ merge(this ж<mergingWalker> Ꮡw, Func<@string> prefixFn) => typed_package.merge⁔(Ꮡw, prefixFn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void doLeaf(this ж<mergingWalker> Ꮡw) => typed_package.doLeaf⁔(Ꮡw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors doScalar(this ж<mergingWalker> Ꮡw, ж<schema.Scalar> Ꮡt) => typed_package.doScalar⁔(Ꮡw, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<mergingWalker> prepareDescent(this ref mergingWalker w, fieldpath.PathElement pe, schema.TypeRef tr) => typed_package.prepareDescent⁔(ref w, pe, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishDescent(this ref mergingWalker w, ж<mergingWalker> Ꮡw2) => typed_package.finishDescent⁔(ref w, Ꮡw2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (value.Map, ValidationErrors) derefMap(this ref mergingWalker w, @string prefix, value.Value v) => typed_package.derefMap⁔(ref w, prefix, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitListItems(this ref mergingWalker w, ж<schema.List> Ꮡt, value.List lhs, value.List rhs) => typed_package.visitListItems⁔(ref w, Ꮡt, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<fieldpath.PathElement>, fieldpath.PathElementValueMap, ValidationErrors) indexListPathElements(this ref mergingWalker w, ж<schema.List> Ꮡt, value.List list, bool allowDuplicates) => typed_package.indexListPathElements⁔(ref w, Ꮡt, list, allowDuplicates);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<any> @out, ValidationErrors errs) mergeListItem(this ref mergingWalker w, ж<schema.List> Ꮡt, fieldpath.PathElement pe, value.Value lChild, value.Value rChild) => typed_package.mergeListItem⁔(ref w, Ꮡt, pe, lChild, rChild);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (value.List, ValidationErrors) derefList(this ref mergingWalker w, @string prefix, value.Value v) => typed_package.derefList⁔(ref w, prefix, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<mergingWalker> Ꮡw, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡw, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItem(this ref mergingWalker w, ж<schema.Map> Ꮡt, map<@string, any> @out, @string keyʗp, value.Value lhs, value.Value rhs) => typed_package.visitMapItem⁔(ref w, Ꮡt, @out, keyʗp, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItems(this ж<mergingWalker> Ꮡw, ж<schema.Map> Ꮡt, value.Map lhs, value.Map rhs) => typed_package.visitMapItems⁔(Ꮡw, Ꮡt, lhs, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doMap(this ж<mergingWalker> Ꮡw, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡw, Ꮡt);
}
partial class typedᴛreconcileWithSchemaWalker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finished(this ж<reconcileWithSchemaWalker> Ꮡv) => typed_package.finished⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<reconcileWithSchemaWalker> prepareDescent(this ref reconcileWithSchemaWalker v, fieldpath.PathElement pe, schema.TypeRef tr) => typed_package.prepareDescent⁔(ref v, pe, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishDescent(this ref reconcileWithSchemaWalker v, ж<reconcileWithSchemaWalker> Ꮡv2) => typed_package.finishDescent⁔(ref v, Ꮡv2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ reconcile(this ж<reconcileWithSchemaWalker> Ꮡv) => typed_package.reconcile⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doScalar(this ref reconcileWithSchemaWalker v, ж<schema.Scalar> _) => typed_package.doScalar⁔(ref v, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitListItems(this ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.List> Ꮡt, ж<fieldpath.Set> Ꮡelement) => typed_package.visitListItems⁔(Ꮡv, Ꮡt, Ꮡelement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡv, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItems(this ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.Map> Ꮡt, ж<fieldpath.Set> Ꮡelement) => typed_package.visitMapItems⁔(Ꮡv, Ꮡt, Ꮡelement);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doMap(this ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡv, Ꮡt);
}
partial class typedᴛremovingWalker {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ValidationErrors doScalar(this ref removingWalker w, ж<schema.Scalar> Ꮡt) => typed_package.doScalar⁔(ref w, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<removingWalker> Ꮡw, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡw, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors doMap(this ж<removingWalker> Ꮡw, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡw, Ꮡt);
}
partial class typedᴛtoFieldSetWalker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finished(this ж<toFieldSetWalker> Ꮡv) => typed_package.finished⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<toFieldSetWalker> prepareDescent(this ref toFieldSetWalker v, fieldpath.PathElement pe, schema.TypeRef tr) => typed_package.prepareDescent⁔(ref v, pe, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishDescent(this ref toFieldSetWalker v, ж<toFieldSetWalker> Ꮡv2) => typed_package.finishDescent⁔(ref v, Ꮡv2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors toFieldSet(this ж<toFieldSetWalker> Ꮡv) => typed_package.toFieldSet⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors doScalar(this ref toFieldSetWalker v, ж<schema.Scalar> Ꮡt) => typed_package.doScalar⁔(ref v, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitListItems(this ref toFieldSetWalker v, ж<schema.List> Ꮡt, value.List list) => typed_package.visitListItems⁔(ref v, Ꮡt, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<toFieldSetWalker> Ꮡv, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡv, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItems(this ж<toFieldSetWalker> Ꮡv, ж<schema.Map> Ꮡt, value.Map m) => typed_package.visitMapItems⁔(Ꮡv, Ꮡt, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doMap(this ж<toFieldSetWalker> Ꮡv, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡv, Ꮡt);
}
partial class typedᴛvalidatingObjectWalker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finished(this ж<validatingObjectWalker> Ꮡv) => typed_package.finished⁔(Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<validatingObjectWalker> prepareDescent(this ref validatingObjectWalker v, schema.TypeRef tr) => typed_package.prepareDescent⁔(ref v, tr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishDescent(this ref validatingObjectWalker v, ж<validatingObjectWalker> Ꮡv2) => typed_package.finishDescent⁔(ref v, Ꮡv2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors validate(this ж<validatingObjectWalker> Ꮡv, Func<@string> prefixFn) => typed_package.validate⁔(Ꮡv, prefixFn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors doScalar(this ref validatingObjectWalker v, ж<schema.Scalar> Ꮡt) => typed_package.doScalar⁔(ref v, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitListItems(this ж<validatingObjectWalker> Ꮡv, ж<schema.List> Ꮡt, value.List list) => typed_package.visitListItems⁔(Ꮡv, Ꮡt, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doList(this ж<validatingObjectWalker> Ꮡv, ж<schema.List> Ꮡt) => typed_package.doList⁔(Ꮡv, Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ visitMapItems(this ж<validatingObjectWalker> Ꮡv, ж<schema.Map> Ꮡt, value.Map m) => typed_package.visitMapItems⁔(Ꮡv, Ꮡt, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ValidationErrors /*errs*/ doMap(this ж<validatingObjectWalker> Ꮡv, ж<schema.Map> Ꮡt) => typed_package.doMap⁔(Ꮡv, Ꮡt);
}
// </MethodForwarders>
