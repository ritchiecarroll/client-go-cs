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
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
// </ImportedTypeAliases>

using go;
using static go.google.golang.org.protobuf.reflect.protoregistry_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b476f5061636b61676550617468282920737472696e677d", "goPackage_type")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Types, ExtensionTypeResolver>(Pointer = true)]
[assembly: GoImplement<Types, MessageTypeResolver>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(packageDescriptor))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("google.golang.org/protobuf@v1.36.12-0.20260120151049-f2248ac996af/reflect/protoregistry/registry.go", "registry.cs", "ABhegoKCgoKUpLSCpKQACA6YnAALRKKCgpSCppSCgIKCgoKCyILmgoKClLaCgoKSgoKCgriCpoKCppKCgqSCggACEIKClIKCgpS0tLS0pIKCggADIqKClIKClIKCgoKUgsaCxoKUgsaCxoKUgraUgpSmgoKCgpSCgqaClIKUgqaCgpSUyqKClJSuooKUgoKUgpSkpMyigpSCgpSsooKUgoKUgoKCuJaigpSCgpSCgpSqooKUgoKUgoKUgoKmmIKCgoKCgqaCgpSCgpSCggANXoIADy6mlIKCpoKUgqymlIKCpoKUgqyslIKCpoKCgoKCgriAgqSClIKUgoKmooKCgoKCgqaClIKuooKUgoKUgoKUlK6igpSCgpSCgpSUrqaClIKClIKCpoKClJQAAhKigpSCgpSCgIIAAxKCgoKCgoLulK6igpSCgpSClKiigpSCgpSqooKUgoKUgoKCuJaigpSCgpSqooKUgoKUgoKCuJaigpSCgpSqooKUgoKUgoKCuJiigpSCgpSqooKUgoKUgoKmlIKUpKSkyIKCgoKU5oKUtLSkgIKkgIKk", "149-158:1;170-172:2")]
// </GoSourcePositionMaps>

namespace go.google.golang.org.protobuf.reflect;

using static go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

[GoPackage("protoregistry", ImportPath = "google.golang.org/protobuf/reflect/protoregistry")]
public static partial class protoregistry_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface goPackage_type {}
    internal partial struct extensionsByMessage {}
    internal partial struct extensionsByNumber {}
    internal partial struct nameSuffix {}
    internal partial struct packageDescriptor {}
    internal partial struct typesByName {}
    public partial interface ExtensionTypeResolver {}
    public partial interface MessageTypeResolver {}
    public partial struct Files {}
    public partial struct Types {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸencodingꓸmessageset() => builtin.initPackage(typeof(go.google.golang.org.protobuf.@internal.encoding.messageset_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸinternalꓸerrors() => builtin.initPackage(typeof(go.google.golang.org.protobuf.@internal.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸreflectꓸprotoreflect() => builtin.initPackage(typeof(go.google.golang.org.protobuf.reflect.protoreflect_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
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
[GoMethodHost(typeof(protoregistry_package.Files)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoregistryᴛFiles;
[GoMethodHost(typeof(protoregistry_package.Types)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoregistryᴛTypes;
[GoMethodHost(typeof(protoregistry_package.nameSuffix)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class protoregistryᴛnameSuffix;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class protoregistryᴛFiles {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterFile(this ж<Files> Ꮡr, protoreflect.FileDescriptor @file) => protoregistry_package.RegisterFile⁔(Ꮡr, @file);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkGenProtoConflict(this ж<Files> Ꮡr, @string path) => protoregistry_package.checkGenProtoConflict⁔(Ꮡr, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.Descriptor, error) FindDescriptorByName(this ж<Files> Ꮡr, protoreflect.FullName name) => protoregistry_package.FindDescriptorByName⁔(Ꮡr, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.FileDescriptor, error) FindFileByPath(this ж<Files> Ꮡr, @string path) => protoregistry_package.FindFileByPath⁔(Ꮡr, path);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumFiles(this ж<Files> Ꮡr) => protoregistry_package.NumFiles⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeFiles(this ж<Files> Ꮡr, Func<protoreflect.FileDescriptor, bool> f) => protoregistry_package.RangeFiles⁔(Ꮡr, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumFilesByPackage(this ж<Files> Ꮡr, protoreflect.FullName name) => protoregistry_package.NumFilesByPackage⁔(Ꮡr, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeFilesByPackage(this ж<Files> Ꮡr, protoreflect.FullName name, Func<protoreflect.FileDescriptor, bool> f) => protoregistry_package.RangeFilesByPackage⁔(Ꮡr, name, f);
}
partial class protoregistryᴛTypes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterMessage(this ж<Types> Ꮡr, protoreflect.MessageType mt) => protoregistry_package.RegisterMessage⁔(Ꮡr, mt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterEnum(this ж<Types> Ꮡr, protoreflect.EnumType et) => protoregistry_package.RegisterEnum⁔(Ꮡr, et);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterExtension(this ж<Types> Ꮡr, protoreflect.ExtensionType xt) => protoregistry_package.RegisterExtension⁔(Ꮡr, xt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error register(this ж<Types> Ꮡr, @string kind, protoreflect.Descriptor desc, any typ) => protoregistry_package.register⁔(Ꮡr, kind, desc, typ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.EnumType, error) FindEnumByName(this ж<Types> Ꮡr, protoreflect.FullName @enum) => protoregistry_package.FindEnumByName⁔(Ꮡr, @enum);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.MessageType, error) FindMessageByName(this ж<Types> Ꮡr, protoreflect.FullName message) => protoregistry_package.FindMessageByName⁔(Ꮡr, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.MessageType, error) FindMessageByURL(this ж<Types> Ꮡr, @string url) => protoregistry_package.FindMessageByURL⁔(Ꮡr, url);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.ExtensionType, error) FindExtensionByName(this ж<Types> Ꮡr, protoreflect.FullName field) => protoregistry_package.FindExtensionByName⁔(Ꮡr, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (protoreflect.ExtensionType, error) FindExtensionByNumber(this ж<Types> Ꮡr, protoreflect.FullName message, protowire.Number field) => protoregistry_package.FindExtensionByNumber⁔(Ꮡr, message, field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumEnums(this ж<Types> Ꮡr) => protoregistry_package.NumEnums⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeEnums(this ж<Types> Ꮡr, Func<protoreflect.EnumType, bool> f) => protoregistry_package.RangeEnums⁔(Ꮡr, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumMessages(this ж<Types> Ꮡr) => protoregistry_package.NumMessages⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeMessages(this ж<Types> Ꮡr, Func<protoreflect.MessageType, bool> f) => protoregistry_package.RangeMessages⁔(Ꮡr, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumExtensions(this ж<Types> Ꮡr) => protoregistry_package.NumExtensions⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeExtensions(this ж<Types> Ꮡr, Func<protoreflect.ExtensionType, bool> f) => protoregistry_package.RangeExtensions⁔(Ꮡr, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumExtensionsByMessage(this ж<Types> Ꮡr, protoreflect.FullName message) => protoregistry_package.NumExtensionsByMessage⁔(Ꮡr, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RangeExtensionsByMessage(this ж<Types> Ꮡr, protoreflect.FullName message, Func<protoreflect.ExtensionType, bool> f) => protoregistry_package.RangeExtensionsByMessage⁔(Ꮡr, message, f);
}
partial class protoregistryᴛnameSuffix {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static protoreflect.Name /*name*/ Pop(this ref nameSuffix s) => protoregistry_package.Pop⁔(ref s);
}
// </MethodForwarders>
