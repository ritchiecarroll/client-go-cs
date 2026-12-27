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
using static go.k8s.io.apimachinery.pkg.api.validate_package;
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
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.util.validation.field_package.Error))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/dependentrequired.go", "dependentrequired.cs", "ABs+iIKUgoKmgpSClAAFFoiClIKCpoKUgpQ=", "", "", "43=Child/1/1/1,Sprintf/1/1/2,Required/1/1/1,WithOrigin/1/1/3;64=Child/1/1/1,Sprintf/1/1/2,Forbidden/1/1/1,WithOrigin/1/1/3")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/discriminator.go", "discriminator.cs", "AB9SiIKCgpSCgqaCpoKigoKUuIKm")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/each.go", "each.cs", "ACBkhIKClIKCAAEQgpSUAAIkhIKCgoSmgoKUgpSUqoKCgqasgoKGlIKmAAIYpIKigpKYgpSUqqSCooKCmIKWlAACEIKCgoKCgpSC3IKCgoyUAAIQgoKCgoSUgoKUgoKUgtyCgoKUAAIUsgACELKClIKUqqKCgqY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/enum.go", "enum.cs", "AB5AwoKUgoKUgoKClJSqooKCgoKUgpSUggAKHqKCgoKUgqY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/equality.go", "equality.cs", "ABw4ooKUgsg=", "", "", "36=NEQError/1/1/1,Invalid/1/1/1,WithOrigin/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/errors.go", "errors.cs", "AB04noKogoKUrKKCgqKCgpSClIKCpgADGIKCgoKUtLSCxsY=", "53-67:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/immutable.go", "immutable.cs", "ABpCgoKU", "", "", "31=Invalid/1/1/1,WithOrigin/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/item.go", "item.cs", "ABxeroKUgoKCgqaCpoKCgriCpgACKq6ClIKElIKCgqaCpoKClIKCuIKm")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/limits.go", "limits.cs", "ACBAwoIAAhCCggACEoKClKjCgqaCpqiCgpSogoKmgpSogoKUqIKClKjCgpSCpKjCgpSCpKjCgqYAARCCAAIUgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/monotonic.go", "monotonic.cs", "AB060oKmgqaCtg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/options.go", "options.cs", "ABs6toKClIKU")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/required.go", "required.cs", "ABo4ooKClKiCgpSogoKUqIKClKqigoKUqIKClKiCgpSogoKUrKKCgpSsgoKUrIKClKyCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/strfmt.go", "strfmt.cs", "ACNewoKUgoKUAAIawoKUgoKUAAIawoKUgoKUAAIcwoKUgoKUAAIYwoKUgoKUAAIQwoKUgoKUAAISwoKUgoKUrsKClIKClIKClILIgtiqwoKUgoKClIKygoKWlAACHMKClIKCgoKCloKogoKUAAIUwoKUgoKIlLSClIKUlIKUxgACFMKClIKCgoKUpoKCgpSClA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/subfield.go", "subfield.cs", "ABxMjoKCgoKUgpSC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/testing.go", "testing.cs", "ABo4ooKU", "", "", "33=Invalid/1/1/1,WithOrigin/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/union.go", "union.cs", "ACWIAaIABhYAAjwACAKC3IKCgoKCpoKCgoKCgpSClIK8gpQABxSCqoIABxaiqqLegoKClKbWgu6CgoKCgoKClIK6gqaUgqaCpg==", "70-73:1;74-77:2", "", "61=Errorf/1/1/2,InternalError/1/1/1;84=Sprintf/1/1/1;87=Sprintf/1/1/1;145=Errorf/1/1/2,InternalError/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/update.go", "update.cs", "ACdcxIKmgpSClILGgsyC6qiigqaUgpSCxoLMguqoxIKmgoKClIKUgsaCzILqqqSCppSCmLrYAAISooKmgqaUgpSCxoLGgoKC2IKCgvwAAhKigqaCppSClILGgsaCgoSUgtiCgoKUgvysooKmlIKUgsaCxqKC2KKC/A==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/api/validate/zeroorone.go", "zeroorone.cs", "ABxgogAFEII=", "51-54:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.api;

using static global::go.k8s.io.apimachinery.pkg.api.validate_package;

[GoPackage("validate", ImportPath = "k8s.io/apimachinery/pkg/api/validate")]
public static partial class validate_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct allDeclarativeEnforcedKeyType {}
    [GoValueClone("Value")] public partial struct DiscriminatedRule<Tfield, Tdisc> {}
    public partial struct EnumExclusion<T> {}
    public partial struct UnionMember {}
    public partial struct UnionMembership {}
    public partial struct UnionValidationOptions {}
    public partial struct UpdateConstraint {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸequality() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.equality_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸoperation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.operation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidateꓸcontent() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.validate.content_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(validate_package.UnionMembership)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class validateᴛUnionMembership;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class validateᴛUnionMembership {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> allFields(this UnionMembership u) => validate_package.allFields⁔(u);
}
// </MethodForwarders>
