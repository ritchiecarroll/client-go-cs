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
global using osꓸFileMode = go.io.fs_package.FileMode;
using btree = go.github.com.google.btree_package;
using io = go.io_package;
using os = go.os_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.peterbourgon.diskv_package;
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
[assembly: GoImplement<BTreeIndex, go.github.com.peterbourgon.diskv_package.Index>(Pointer = true)]
[assembly: GoImplement<btreeString, go.github.com.google.btree_package.Item>]
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<closingReader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<genericCompression, Compression>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Reader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Writer, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<go.compress.zlib_package.Writer, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<nopWriteCloser, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<nopWriteCloser, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<os_package.File, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<siphon, io_package.Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Diskv))]

// The go statements whose goroutine the converter proved cannot recurse, by the file, line and column of
// their goǃ call: go2cs-gen starts each on golib's bounded stack reservation rather than the Go-scale default.
[assembly: GoBoundedGoroutine("diskv.cs", 248, 13, 0)]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/peterbourgon/diskv@v2.0.1+incompatible/compression.go", "compression.cs", "AA8sgqiCkrLagqiCqoLCAAsUgqaC", "29-29:1;30-30:2;48-48:1;49-49:2")]
[assembly: GoPositionMap("github.com/peterbourgon/diskv@v2.0.1+incompatible/diskv.go", "diskv.cs", "ABY0goKCggAWWIKClIKUgpSCptyCtqyCAAIQooKmgpSqgoKClIKCpoKCgpSmgoKClKiCgqaCgqaCgoKCgoK4goKCpoKCgqaCgoKCuIKmgoKCuIKmlKyigqaCgoKmgpSCpoKCgoKEuIKClJKCgpSegoKClIIAAhqigpSAgoKCgpSmkoKCgrauopSCgpSCpoKCpoKClKaCgoKCuAAGEoKCgoKmAAkeggAHEoKUgqaCkoKUpqiigpSWgqiCgoKUgqiogq6igoKCgoKUqKKClIKmgoKClIKmrIKugoKClJSCopKUqoKigqaCpuamvILKgqiCqqKCgqiCpoKCqIKCgqaCgriCgqqCgoLGpKS2goKCgpSCuKqigqaUgoKmpoKmAAYSgg==", "292-296:1;482-485:1;492-508:1;600-600:1", "", "", "215:17")]
[assembly: GoPositionMap("github.com/peterbourgon/diskv@v2.0.1+incompatible/index.go", "index.cs", "ABY6ggAIGKKCgoKClqKCgoKUgpaigoKClIKcooKUgqaCpoKChIKmgoKClJSCpqqCgoKU", "89-89:1;94-97:2")]
// </GoSourcePositionMaps>

namespace go.github.com.peterbourgon;

using static go.github.com.peterbourgon.diskv_package;
using btree = go.github.com.google.btree_package;
using io = go.io_package;
using os = go.os_package;

[GoPackage("diskv", ImportPath = "github.com/peterbourgon/diskv")]
public static partial class diskv_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct btreeString {}
    internal partial struct closingReader {}
    internal partial struct genericCompression {}
    internal partial struct nopWriteCloser {}
    internal partial struct siphon {}
    public partial interface Compression {}
    public partial interface Index {}
    [GoBoxViews] public partial struct BTreeIndex {}
    [GoBoxViews] public partial struct Diskv {}
    public partial struct Options {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸflate() => builtin.initPackage(typeof(compress.flate_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸgzip() => builtin.initPackage(typeof(compress.gzip_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸzlib() => builtin.initPackage(typeof(compress.zlib_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸbtree() => builtin.initPackage(typeof(go.github.com.google.btree_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(go.io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyscall() => builtin.initPackage(typeof(syscall_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(diskv_package.BTreeIndex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛBTreeIndex;
[GoMethodHost(typeof(diskv_package.Diskv)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛDiskv;
[GoMethodHost(typeof(diskv_package.btreeString)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛbtreeString;
[GoMethodHost(typeof(diskv_package.closingReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛclosingReader;
[GoMethodHost(typeof(diskv_package.genericCompression)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛgenericCompression;
[GoMethodHost(typeof(diskv_package.nopWriteCloser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛnopWriteCloser;
[GoMethodHost(typeof(diskv_package.siphon)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskvᴛsiphon;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class diskvᴛBTreeIndex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Initialize(this ж<BTreeIndex> Ꮡi, LessFunction less, /*<-*/channel<@string> keys) => diskv_package.Initialize⁔(Ꮡi, less, keys);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this ж<BTreeIndex> Ꮡi, @string key) => diskv_package.Insert⁔(Ꮡi, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<BTreeIndex> Ꮡi, @string key) => diskv_package.Delete⁔(Ꮡi, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Keys(this ж<BTreeIndex> Ꮡi, @string from, nint n) => diskv_package.Keys⁔(Ꮡi, from, n);
}
partial class diskvᴛDiskv {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Write(this ж<Diskv> Ꮡd, @string key, slice<byte> val) => diskv_package.Write⁔(Ꮡd, key, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteStream(this ж<Diskv> Ꮡd, @string key, io.Reader r, bool sync) => diskv_package.WriteStream⁔(Ꮡd, key, r, sync);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<os.File>, error) createKeyFileWithLock(this ref Diskv d, @string key) => diskv_package.createKeyFileWithLock⁔(ref d, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error writeStreamWithLock(this ref Diskv d, @string key, io.Reader r, bool sync) => diskv_package.writeStreamWithLock⁔(ref d, key, r, sync);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Import(this ж<Diskv> Ꮡd, @string srcFilename, @string dstKey, bool move) => diskv_package.Import⁔(Ꮡd, srcFilename, dstKey, move);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Read(this ж<Diskv> Ꮡd, @string key) => diskv_package.Read⁔(Ꮡd, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (io.ReadCloser, error) ReadStream(this ж<Diskv> Ꮡd, @string key, bool direct) => diskv_package.ReadStream⁔(Ꮡd, key, direct);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (io.ReadCloser, error) readWithRLock(this ж<Diskv> Ꮡd, @string key) => diskv_package.readWithRLock⁔(Ꮡd, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Erase(this ж<Diskv> Ꮡd, @string key) => diskv_package.Erase⁔(Ꮡd, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error EraseAll(this ж<Diskv> Ꮡd) => diskv_package.EraseAll⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this ж<Diskv> Ꮡd, @string key) => diskv_package.Has⁔(Ꮡd, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<@string> Keys(this ref Diskv d, /*<-*/channel<EmptyStruct> cancel) => diskv_package.Keys⁔(ref d, cancel);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<@string> KeysPrefix(this ref Diskv d, @string prefix, /*<-*/channel<EmptyStruct> cancel) => diskv_package.KeysPrefix⁔(ref d, prefix, cancel);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string pathFor(this ref Diskv d, @string key) => diskv_package.pathFor⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error ensurePathWithLock(this ref Diskv d, @string key) => diskv_package.ensurePathWithLock⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string completeFilename(this ref Diskv d, @string key) => diskv_package.completeFilename⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error cacheWithLock(this ж<Diskv> Ꮡd, @string key, slice<byte> val) => diskv_package.cacheWithLock⁔(Ꮡd, key, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error cacheWithoutLock(this ж<Diskv> Ꮡd, @string key, slice<byte> val) => diskv_package.cacheWithoutLock⁔(Ꮡd, key, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void bustCacheWithLock(this ref Diskv d, @string key) => diskv_package.bustCacheWithLock⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void uncacheWithLock(this ref Diskv d, @string key, uint64 sz) => diskv_package.uncacheWithLock⁔(ref d, key, sz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error pruneDirsWithLock(this ref Diskv d, @string key) => diskv_package.pruneDirsWithLock⁔(ref d, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error ensureCacheSpaceWithLock(this ж<Diskv> Ꮡd, uint64 valueSize) => diskv_package.ensureCacheSpaceWithLock⁔(Ꮡd, valueSize);
}
partial class diskvᴛbtreeString {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Less(this btreeString s, btree.Item i) => diskv_package.Less⁔(s, i);
}
partial class diskvᴛclosingReader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this closingReader cr, slice<byte> p) => diskv_package.Read⁔(cr, p);
}
partial class diskvᴛgenericCompression {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (io.WriteCloser, error) Writer(this ref genericCompression g, io.Writer dst) => diskv_package.Writer⁔(ref g, dst);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (io.ReadCloser, error) Reader(this ref genericCompression g, io.Reader src) => diskv_package.Reader⁔(ref g, src);
}
partial class diskvᴛnopWriteCloser {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref nopWriteCloser wc, slice<byte> p) => diskv_package.Write⁔(ref wc, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ref nopWriteCloser wc) => diskv_package.Close⁔(ref wc);
}
partial class diskvᴛsiphon {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this ref siphon s, slice<byte> p) => diskv_package.Read⁔(ref s, p);
}
// </MethodForwarders>
