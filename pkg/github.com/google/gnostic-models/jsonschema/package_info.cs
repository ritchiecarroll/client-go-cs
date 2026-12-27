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
using yaml = go.go.yaml.@in.yaml.v3.yaml_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.google.gnostic_models.jsonschema_package;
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
[assembly: GoFieldAccess(typeof(NamedSchema))]
[assembly: GoFieldAccess(typeof(NamedSchemaOrStringArray))]
[assembly: GoFieldAccess(typeof(Schema))]
[assembly: GoFieldAccess(typeof(SchemaNumber))]
[assembly: GoFieldAccess(typeof(SchemaOrBoolean))]
[assembly: GoFieldAccess(typeof(SchemaOrSchemaArray))]
[assembly: GoFieldAccess(typeof(SchemaOrStringArray))]
[assembly: GoFieldAccess(typeof(StringOrStringArray))]
[assembly: GoFieldAccess(typeof(go.go.yaml.@in.yaml.v3.yaml_package.Node))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/base.go", "base.cs", "ABUugg==")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/display.go", "display.cs", "ABU4goKUgpSogqiCgoKUgpSClIKUgpSClIKUgpSClIKUgoKCgpSCpoKCgoKCgpSCpoKUgpSClIKUgpSClIKCgoKUgqaCgoKCgoKmgoKCgoKCpoKCgoKCgoKClIKCgoLegoKCgpS4gpSCgoKCpoKCgoKmgoKCgqaCgpSCgoKCgoKmgpSClIKClIKUgpQ=")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/models.go", "models.cs", "AD+wAaKCgqiigoIABxSCgoKoooKCAAcWooKCqKKCggAMJIKCgqiigoIADCSCAAcYooKUgoKmqIKogqiCqII=")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/operations.go", "operations.cs", "ABc6ggACSqLOpIKCgriCgoKUgriCgoK4goKCpoKCgriCgoKCgsqCgqaCgqaCgqaCpoKCgrioooKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIK6goSCgoKCgsqugoKCgoKkgoKCgoSEhJaCggAGFKKCgoKClIKCloKCgqSCgoLYgoKC2NiClKiClIKClMyClIKCzKKoguyCgg==", "286-305:1;356-363:1;369-374:1", "", "341=stringptr/1/1/2,NewNamedSchema/1/1/1")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/reader.go", "reader.cs", "ABpAooKClIKCgpSqooKClIKCgpSsopSklIKClJS0trS0tLS2tLS2tLS0tLa0tLS0tLS2trS0tLS0trS2trS02oKClJSmgqYAAhSilKS0qKKClKSSgqSSgqTmtKiilKSCgqSSpOa0qKKUpJKk5rSoopSCgoKCgpSktKiilIKClIK0xqSCgoKktKiilIKClIK0xqSCpLSoopSCpIKClLTGpLSoopSCgqSCgpS0xoKCpLSoooKUgpSktJK05vi0qKKClIKCgpSCgpS0xoKCgrT4tKiigpSStLS0")]
[assembly: GoPositionMap("github.com/google/gnostic-models@v0.7.0/jsonschema/writer.go", "writer.cs", "ABcyooKChIKEgpS0tLS0gpSmgqaigoKCgpS0tLSClJSCpqKCgoKCgpSUgqiigoKUgoKClKaCgoKClLiCgoKClLiCgoKUpoKCgpSmgoKCgpS4goKCgpS4goKCgpS4goKCgpS4goKCpKaCgoKkpoKCopSmgtyC3ILugu6C7oLugoKCpoKCgoKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSWgpSCqIKC", "", "", "249=Sprintf/1/1/3;257=Sprintf/1/1/3;265=Sprintf/1/1/3")]
// </GoSourcePositionMaps>

namespace go.github.com.google.gnostic_models;

using static global::go.github.com.google.gnostic_models.jsonschema_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

[GoPackage("jsonschema", ImportPath = "github.com/google/gnostic-models/jsonschema")]
public static partial class jsonschema_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct NamedSchema {}
    public partial struct NamedSchemaOrStringArray {}
    public partial struct Schema {}
    public partial struct SchemaEnumValue {}
    public partial struct SchemaNumber {}
    public partial struct SchemaOrBoolean {}
    public partial struct SchemaOrSchemaArray {}
    public partial struct SchemaOrStringArray {}
    public partial struct StringOrStringArray {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv3() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v3.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(jsonschema_package.Schema)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchema;
[GoMethodHost(typeof(jsonschema_package.SchemaEnumValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchemaEnumValue;
[GoMethodHost(typeof(jsonschema_package.SchemaNumber)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchemaNumber;
[GoMethodHost(typeof(jsonschema_package.SchemaOrBoolean)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchemaOrBoolean;
[GoMethodHost(typeof(jsonschema_package.SchemaOrSchemaArray)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchemaOrSchemaArray;
[GoMethodHost(typeof(jsonschema_package.SchemaOrStringArray)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛSchemaOrStringArray;
[GoMethodHost(typeof(jsonschema_package.StringOrStringArray)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonschemaᴛStringOrStringArray;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonschemaᴛSchema {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Schema schema) => jsonschema_package.String⁔(ref schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string describeSchema(this ref Schema schema, @string indent) => jsonschema_package.describeSchema⁔(ref schema, indent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Schema> PropertyWithName(this ref Schema s, @string name) => jsonschema_package.PropertyWithName⁔(ref s, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Schema> PatternPropertyWithName(this ref Schema s, @string name) => jsonschema_package.PatternPropertyWithName⁔(ref s, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Schema> DefinitionWithName(this ref Schema s, @string name) => jsonschema_package.DefinitionWithName⁔(ref s, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddProperty(this ref Schema s, @string name, ж<Schema> Ꮡproperty) => jsonschema_package.AddProperty⁔(ref s, name, Ꮡproperty);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEmpty(this ref Schema schema) => jsonschema_package.IsEmpty⁔(ref schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsEqual(this ref Schema schema, ж<Schema> Ꮡschema2) => jsonschema_package.IsEqual⁔(ref schema, Ꮡschema2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void applyToSchemas(this ж<Schema> Ꮡschema, SchemaOperation operation, @string context) => jsonschema_package.applyToSchemas⁔(Ꮡschema, operation, context);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CopyProperties(this ref Schema schema, ж<Schema> Ꮡsource) => jsonschema_package.CopyProperties⁔(ref schema, Ꮡsource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool TypeIs(this ref Schema schema, @string typeName) => jsonschema_package.TypeIs⁔(ref schema, typeName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResolveRefs(this ж<Schema> Ꮡschema) => jsonschema_package.ResolveRefs⁔(Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Schema> result, error err) resolveJSONPointer(this ref Schema schema, @string @ref) => jsonschema_package.resolveJSONPointer⁔(ref schema, @ref);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResolveAllOfs(this ж<Schema> Ꮡschema) => jsonschema_package.ResolveAllOfs⁔(Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResolveAnyOfs(this ж<Schema> Ꮡschema) => jsonschema_package.ResolveAnyOfs⁔(Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CopyOfficialSchemaProperty(this ref Schema schema, @string name) => jsonschema_package.CopyOfficialSchemaProperty⁔(ref schema, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void CopyOfficialSchemaProperties(this ref Schema schema, slice<@string> names) => jsonschema_package.CopyOfficialSchemaProperties⁔(ref schema, names);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<@string> stringValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.stringValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<SchemaNumber> numberValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.numberValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<int64> intValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.intValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<bool> boolValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.boolValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<ж<NamedSchema>>> mapOfSchemasValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.mapOfSchemasValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<ж<Schema>>> arrayOfSchemasValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.arrayOfSchemasValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<SchemaOrSchemaArray> schemaOrSchemaArrayValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.schemaOrSchemaArrayValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<@string>> arrayOfStringsValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.arrayOfStringsValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<StringOrStringArray> stringOrStringArrayValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.stringOrStringArrayValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<SchemaEnumValue>> arrayOfEnumValuesValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.arrayOfEnumValuesValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<slice<ж<NamedSchemaOrStringArray>>> mapOfSchemasOrStringArraysValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.mapOfSchemasOrStringArraysValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<SchemaOrBoolean> schemaOrBooleanValue(this ref Schema schema, ж<yaml.Node> Ꮡv) => jsonschema_package.schemaOrBooleanValue⁔(ref schema, Ꮡv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref Schema schema) => jsonschema_package.nodeValue⁔(ref schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string JSONString(this ref Schema schema) => jsonschema_package.JSONString⁔(ref schema);
}
partial class jsonschemaᴛSchemaEnumValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref SchemaEnumValue @object) => jsonschema_package.nodeValue⁔(ref @object);
}
partial class jsonschemaᴛSchemaNumber {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref SchemaNumber @object) => jsonschema_package.nodeValue⁔(ref @object);
}
partial class jsonschemaᴛSchemaOrBoolean {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref SchemaOrBoolean @object) => jsonschema_package.nodeValue⁔(ref @object);
}
partial class jsonschemaᴛSchemaOrSchemaArray {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref SchemaOrSchemaArray @object) => jsonschema_package.nodeValue⁔(ref @object);
}
partial class jsonschemaᴛSchemaOrStringArray {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref SchemaOrStringArray @object) => jsonschema_package.nodeValue⁔(ref @object);
}
partial class jsonschemaᴛStringOrStringArray {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Description(this ref StringOrStringArray s) => jsonschema_package.Description⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<yaml.Node> nodeValue(this ref StringOrStringArray @object) => jsonschema_package.nodeValue⁔(ref @object);
}
// </MethodForwarders>
