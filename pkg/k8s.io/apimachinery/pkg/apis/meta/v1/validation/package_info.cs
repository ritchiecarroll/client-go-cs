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
using static go.k8s.io.apimachinery.pkg.apis.meta.v1.validation_package;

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
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Condition))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ManagedFieldsEntry))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.OwnerReference))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/validation/validation.go", "validation.cs", "AC1gooKUgoKCuKqigoKUkoKUqoKCpILGgsaCxoKCgoK4qIKCgpSogoKCgoKmAAYWgpSCpqSCxoLGgsimooSClIiUgoKmooKSgoKmooKSgoKmooKUhMaCxpKCgt6CiIKWgoK4ppaCgoKUppaCgoKUzqKC1rQACByigoKCpoKCgqSCgpTmgoKUtIKUlIKmpoKUgoKClKamqM6iloKUuIKCgsaCpoKmgpSClIK4gqbcmIKClKqigoKmgpaClIKUgqaugoKU")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/apis/meta/v1/validation/zz_generated.validations.go", "zz_generated.validations.cs", "ACBOqIKqgoKogoKClIKUlJimgqqCgqiCgoKUgpaClJimgqqCgqiCgIKkgpSAgqSUmKaCqoKCqoKUlJimgqqCgqiCgIKCpIKUgIKklJiotpiogqaqrIKqgoKogoKClIKWgpSYAAIQtpiogqaqAAMSgqqCgqiCgIKkgIKCpIKUlJiqgqqCgqiCgIKkgpSAgqSUmKaCqoKCqIKCgpSClJSYpoKqgoKogoCCpICCgqSClJSYpoKqgoKogoCCpICCgqSClJSYrIKqgoKogoCCpIKWgIKklJiqgqqCgqiCgIKkgpaAgqSUmKaqqIKqgoKogoKClIKUlJimgqqCgqiCgoKUgpSUmKaCqoKCqIKCgpSClJSYpoKqgoKogoKClIKUlJiq", "44-64:1;66-68:2;73-95:3;97-99:4;104-126:5;128-130:6;135-151:7;153-155:8;160-183:9;185-187:10;219-241:1;243-245:2;284-307:1;309-311:2;318-340:3;342-344:4;349-369:5;371-373:6;378-401:7;403-405:8;410-433:9;435-437:10;445-468:11;470-472:12;479-502:13;504-506:14;520-540:1;542-544:2;549-569:3;571-573:4;578-598:5;600-602:6;607-627:7;629-631:8")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

[GoPackage("validation", ImportPath = "k8s.io/apimachinery/pkg/apis/meta/v1/validation")]
public static partial class validation_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct FieldSelectorValidationOptions {}
    public partial struct LabelSelectorValidationOptions {}
    public partial struct ManagedFieldsValidationOption {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸequality() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.equality_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸoperation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.operation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸvalidate() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.validate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidation() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸvalidationꓸfield() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.validation.field_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸptr() => builtin.initPackage(typeof(global::go.k8s.io.utils.ptr_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    // </ImportInitializers>
}
