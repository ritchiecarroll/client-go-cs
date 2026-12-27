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
using static go.google.golang.org.protobuf.@internal.order_package;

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
[assembly: GoTypeAlias("VisitEntry", "System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.MapKey, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>")]
[assembly: GoTypeAlias("VisitField", "System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>")]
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

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("google.golang.org/protobuf")]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/order/order.go", "order.cs", "AA4imIKCmoKWgpaClqiehIKWgpYABRSYgpS0tKSk")]
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/order/range.go", "range.cs", "ABUoAAgagoKCqIKCkoKCuoKClJqCgqbuAAgagoKCqIKCkoKCuoKClJqCgqY=", "42-47:1;50-53:2;54-56:3;93-98:1;101-104:2;105-107:3", "", "", "", "40:47,41:9,83:48,84:9")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("order", ImportPath = "google.golang.org/protobuf/internal/order")]
public static partial class order_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct mapEntry {}
    internal partial struct messageField {}
    public partial interface EntryRanger {}
    public partial interface FieldRanger {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}
