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
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.@internal.descfmt_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b476f547970652829207265666c6563742e547970657d", "formatDescOpt_type")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<fmt_package.State, io_package.Writer>]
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
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/internal/descfmt/stringer.go", "stringer.cs", "ABsygpSCkoKClLS0tLS0tLSmgpSClKSClKSCgoKUpqSCgoKUpqSCgoKC3JS0goKCgpQACBKCpoLmgoKUkoKmgriCgtzclLTqtJQAFCqCpILmgpS0tPiCxoLGgsb4goKClILIAAsWAA4cAAgQtrb+gqYACBqigpSmooK4goKUgpSCgoKCuoKUtLS0tLSClIKogoKU9LS0tMSkpqKWgqKkqIKCorSUooKCsoKmgqaIgpS4goKUgpQ=", "372-377:1", "", "110=Path/1/1/1,Package/1/1/2;166=Path/1/1/1,Package/1/1/2,IsPlaceholder/1/1/3;172=FullName/1/1/1,IsPlaceholder/1/1/2;184=Syntax/1/1/1,FullName/1/1/2;197=Number/1/1/1,Cardinality/1/1/2,Kind/1/1/3,HasJSONName/1/1/4,JSONName/1/1/5,HasPresence/1/1/6,IsExtension/1/1/7,IsPacked/1/1/8,IsWeak/1/1/9,IsList/1/1/10,IsMap/1/1/11,MapKey/1/1/12,MapValue/1/1/13,HasDefault/1/1/14,Default/1/1/15,ContainingOneof/1/1/16,ContainingMessage/1/1/17,Message/1/1/18,Enum/1/1/19;286=Path/1/1/1,Package/1/1/2,Imports/1/1/3,Messages/1/1/4,Enums/1/1/5,Extensions/1/1/6,Services/1/1/7;298=IsMapEntry/1/1/1,Fields/1/1/2,Oneofs/1/1/3,ReservedNames/1/1/4,ReservedRanges/1/1/5,RequiredNumbers/1/1/6,ExtensionRanges/1/1/7,Messages/1/1/8,Enums/1/1/9,Extensions/1/1/10;313=Values/1/1/1,ReservedNames/1/1/2,ReservedRanges/1/1/3,IsClosed/1/1/4;330=Input/1/1/1,Output/1/1/2,IsStreamingClient/1/1/3,IsStreamingServer/1/1/4")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.@internal;

using static go.google.golang.org.protobuf.@internal.descfmt_package;
using reflect = go.reflect_package;
using ꓸꓸꓸattrAndName = variadic<descfmt_package.attrAndName>;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("descfmt", ImportPath = "google.golang.org/protobuf/internal/descfmt")]
public static partial class descfmt_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface formatDescOpt_type {}
    internal partial struct attrAndName {}
    internal partial struct records {}
    public partial interface list {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸdetrand() => builtin.initPackage(typeof(go.google.golang.org.protobuf.@internal.detrand_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸpragma() => builtin.initPackage(typeof(go.google.golang.org.protobuf.@internal.pragma_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(descfmt_package.records)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class descfmtᴛrecords;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class descfmtᴛrecords {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void AppendRecs(this ref records rs, @string fieldName, /*[2]*/ array<@string> newRecs) => descfmt_package.AppendRecs⁔(ref rs, fieldName, newRecs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Append(this ref records rs, reflect.Value v, params ꓸꓸꓸattrAndName resultsʗp) => descfmt_package.Append⁔(ref rs, v, resultsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void appendAttribute(this ref records rs, reflect.Value val, @string name, any attrVal) => descfmt_package.appendAttribute⁔(ref rs, val, name, attrVal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Join(this ж<records> Ꮡrs) => descfmt_package.Join⁔(Ꮡrs);
}
// </MethodForwarders>
