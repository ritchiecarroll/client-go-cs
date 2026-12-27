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
global using protoreflectꓸExtensionDescriptor = go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor;
using filedesc = go.google.golang.org.protobuf.@internal.filedesc_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.@internal.filetype_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b5265676973746572456e756d28676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e456e756d5479706529206572726f723b205265676973746572457874656e73696f6e28676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e457874656e73696f6e5479706529206572726f723b2052656769737465724d65737361676528676f6f676c652e676f6c616e672e6f72672f70726f746f6275662f7265666c6563742f70726f746f7265666c6563742e4d6573736167655479706529206572726f727d", "Builder_TypeRegistry")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<go.google.golang.org.protobuf.@internal.filedesc_package.Builder_FileRegistry, fileRegistry>]
[assembly: GoImplement<go.google.golang.org.protobuf.@internal.impl_package.EnumInfo, go.google.golang.org.protobuf.reflect.protoreflect_package.EnumType>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Files, go.google.golang.org.protobuf.@internal.filedesc_package.Builder_FileRegistry>(Pointer = true)]
[assembly: GoImplement<go.google.golang.org.protobuf.reflect.protoregistry_package.Types, Builder_TypeRegistry>(Pointer = true)]
[assembly: GoImplement<resolverByIndex, fileRegistry>(Promoted = true)]
[assembly: GoImplement<resolverByIndex, go.google.golang.org.protobuf.@internal.filedesc_package.Builder_FileRegistry>(Pointer = true)]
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
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/filetype/build.go", "build.cs", "ACbyAaaClN6CpoKWgoKUgoK6gsyCgpSCgoKmgpaCvIKCpLS0tLS0tLS0/oKUgoaCgpSCgrSCgrS0gqaWgrimAAQqggAOIIKClLiCgpQ=", "", "", "64=TypeOf/1/1/1;176=TypeOf/1/15/1,TypeOf/2/15/2,TypeOf/3/15/3,TypeOf/4/15/4,TypeOf/5/15/5,TypeOf/6/15/6,TypeOf/7/15/7,TypeOf/8/15/8,TypeOf/9/15/9,TypeOf/10/15/10,TypeOf/11/15/11,TypeOf/12/15/12,TypeOf/13/15/13,TypeOf/14/15/14,TypeOf/15/15/15")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal;

using static global::go.google.golang.org.protobuf.@internal.filetype_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("filetype", ImportPath = "google.golang.org/protobuf/internal/filetype")]
public static partial class filetype_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface fileRegistry {}
    internal partial struct depIdxs {}
    internal partial struct resolverByIndex {}
    public partial interface Builder_TypeRegistry {}
    public partial struct Builder {}
    public partial struct Out {}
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
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸdescopts() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.descopts_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸfiledesc() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.filedesc_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸimpl() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.@internal.impl_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoregistry() => builtin.initPackage(typeof(global::go.google.golang.org.protobuf.reflect.protoregistry_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(filetype_package.Builder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class filetypeᴛBuilder;
[GoMethodHost(typeof(filetype_package.depIdxs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class filetypeᴛdepIdxs;
[GoMethodHost(typeof(filetype_package.resolverByIndex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class filetypeᴛresolverByIndex;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class filetypeᴛBuilder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Out /*out*/ Build(this Builder tb) => filetype_package.Build⁔(tb);
}
partial class filetypeᴛdepIdxs {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int32 Get(this depIdxs x, int32 i, int32 j) => filetype_package.Get⁔(x, i, j);
}
partial class filetypeᴛresolverByIndex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.EnumDescriptor FindEnumByIndex(this ref resolverByIndex r, int32 i, int32 j, slice<filedesc.Enum> es, slice<filedesc.Message> ms) => filetype_package.FindEnumByIndex⁔(ref r, i, j, es, ms);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.MessageDescriptor FindMessageByIndex(this ref resolverByIndex r, int32 i, int32 j, slice<filedesc.Enum> es, slice<filedesc.Message> ms) => filetype_package.FindMessageByIndex⁔(ref r, i, j, es, ms);
}
// </MethodForwarders>
