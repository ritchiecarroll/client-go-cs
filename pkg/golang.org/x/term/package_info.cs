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
using static go.golang.org.x.term_package;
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
[assembly: GoImplement<passwordReader, io_package.Reader>]
[assembly: GoImplement<pasteIndicatorError, error>]
[assembly: GoImplement<stRingBuffer, History>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Terminal))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.sys.unix_package.Termios))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.sys.unix_package.Winsize))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/term@v0.45.0/term.go", "term.cs", "AAwygqyCqoKqgqyCrII=")]
[assembly: GoPositionMap("golang.org/x/term@v0.45.0/term_unix.go", "term_unix.cs", "ABAigoKmgoKCppiCgoKCgoKCgqamgoKCpqaCpqKCgpTMgqaCgoKmgoKCgoKmlA==", "", "", "", "87:23")]
[assembly: GoPositionMap("golang.org/x/term@v0.45.0/terminal.go", "terminal.cs", "ABY2ACjQAYIAI06CgpqCgqaClKSkpKSkpKSkpKTIgoKUgqaClKSkpKSkyIKmgpSkyIKmgq6CgriogqaUgoKqgoKmgoKUgoKmgoKmgoKmgoKmgoKmgpqCgoKCgqaCgoKCgqaCgoKCgqaCgoKCgqamgoLKgoKCgoKUlIKmgoKCgpSUAAAWuIKCpoKUgpSCgoKCgpSCvIKCpoKCgpSUgoKClKaqgoKCgpSUgoKUlKiCgpSClILGtNioooKCgpSoooKCgpjCgoKmlIKUtpK2krSClIK0gpSCtIKUgrSClIK0goKUgpSCgrSUpIKCtIKCgoL4goKCgoKCgoK2uIKClIK6goLGtoKUgoKUgoKUgoKCyIKCgoK0goKUgoKUgoKmgpSClLSqgoKCgpSCgoKClIKmgoKCgoKUgoK6soKCgoKmgoKCgpSUgoKUgrimooKUhqqCgpSCgoKmgpSUgqaCgqaUgpSCnqKClIKCgoKCkqaUgoSYooKUpsaCgoKmlIKCgoKCgoKUgoKCpoKUgoKClJSCgpSCloKUlIKClJSCgoKCgpSClKqClIKClIKmuqKClIKUhIKCgoSCgpaClIKCgqaigpSCpoKUmKgAAhqClIIAAxK2goLagq6ugoKUAAoegoKCgqaCgoK4gq6CgpSCgpQAAhCCgpSCgoKUgsaCyILItJSCgpQ=", "779-781:1", "", "", "", "737:60,738:9")]
// </GoSourcePositionMaps>

namespace go.golang.org.x;

using static go.golang.org.x.term_package;

[GoPackage("term", ImportPath = "golang.org/x/term")]
public static partial class term_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct passwordReader {}
    internal partial struct stRingBuffer {}
    internal partial struct state {}
    public partial interface History {}
    public partial struct EscapeCodes {}
    [GoBoxViews] public partial struct State {}
    [GoBoxViews] [GoValueClone("inBuf")] public partial struct Terminal {}
    public partial struct pasteIndicatorError {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸsysꓸunix() => builtin.initPackage(typeof(go.golang.org.x.sys.unix_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(term_package.Terminal)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class termᴛTerminal;
[GoMethodHost(typeof(term_package.passwordReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class termᴛpasswordReader;
[GoMethodHost(typeof(term_package.pasteIndicatorError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class termᴛpasteIndicatorError;
[GoMethodHost(typeof(term_package.stRingBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class termᴛstRingBuffer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class termᴛTerminal {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void queue(this ref Terminal t, slice<rune> data) => term_package.queue⁔(ref t, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void moveCursorToPos(this ref Terminal t, nint pos) => term_package.moveCursorToPos⁔(ref t, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void move(this ref Terminal t, nint up, nint down, nint left, nint right) => term_package.move⁔(ref t, up, down, left, right);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearLineToRight(this ref Terminal t) => term_package.clearLineToRight⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setLine(this ref Terminal t, slice<rune> newLine, nint newPos) => term_package.setLine⁔(ref t, newLine, newPos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void advanceCursor(this ref Terminal t, nint places) => term_package.advanceCursor⁔(ref t, places);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void eraseNPreviousChars(this ref Terminal t, nint n) => term_package.eraseNPreviousChars⁔(ref t, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint countToLeftWord(this ref Terminal t) => term_package.countToLeftWord⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint countToRightWord(this ref Terminal t) => term_package.countToRightWord⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, bool) historyAt(this ж<Terminal> Ꮡt, nint idx) => term_package.historyAt⁔(Ꮡt, idx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void historyAdd(this ж<Terminal> Ꮡt, @string entry) => term_package.historyAdd⁔(Ꮡt, entry);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string line, bool ok) handleKey(this ж<Terminal> Ꮡt, rune key) => term_package.handleKey⁔(Ꮡt, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addKeyToLine(this ref Terminal t, rune key) => term_package.addKeyToLine⁔(ref t, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeLine(this ref Terminal t, slice<rune> line) => term_package.writeLine⁔(ref t, line);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Write(this ж<Terminal> Ꮡt, slice<byte> buf) => term_package.Write⁔(Ꮡt, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string line, error err) ReadPassword(this ж<Terminal> Ꮡt, @string prompt) => term_package.ReadPassword⁔(Ꮡt, prompt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string line, error err) ReadLine(this ж<Terminal> Ꮡt) => term_package.ReadLine⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string line, error err) readLine(this ж<Terminal> Ꮡt) => term_package.readLine⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPrompt(this ж<Terminal> Ꮡt, @string prompt) => term_package.SetPrompt⁔(Ꮡt, prompt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearAndRepaintLinePlusNPrevious(this ref Terminal t, nint numPrevLines) => term_package.clearAndRepaintLinePlusNPrevious⁔(ref t, numPrevLines);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetSize(this ж<Terminal> Ꮡt, nint width, nint height) => term_package.SetSize⁔(Ꮡt, width, height);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetBracketedPasteMode(this ref Terminal t, bool on) => term_package.SetBracketedPasteMode⁔(ref t, on);
}
partial class termᴛpasswordReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this passwordReader r, slice<byte> buf) => term_package.Read⁔(r, buf);
}
partial class termᴛpasteIndicatorError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this pasteIndicatorError _) => term_package.Error⁔(_);
}
partial class termᴛstRingBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Add(this ref stRingBuffer s, @string a) => term_package.Add⁔(ref s, a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref stRingBuffer s) => term_package.Len⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string At(this ref stRingBuffer s, nint n) => term_package.At⁔(ref s, n);
}
// </MethodForwarders>
