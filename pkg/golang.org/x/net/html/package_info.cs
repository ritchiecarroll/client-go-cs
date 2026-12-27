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
using a = go.golang.org.x.net.html.atom_package;
using atom = go.golang.org.x.net.html.atom_package;
using iter = go.iter_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.net.html_package;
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
[assembly: GoImplement<bufio_package.Writer, writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Node))]
[assembly: GoFieldAccess(typeof(Tokenizer))]
[assembly: GoFieldAccess(typeof(parser))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/const.go", "const.cs", "AAgUAFSqAYKkpKTWpNY=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/doctype.go", "doctype.cs", "AAogspaCgpSEgpSClIamgoKCgoKUgoKUgoKCgoKUgpSCgpS4goKCgoKUtIKCgtqEpoS4qg==", "", "", "81=HasPrefix/2/2/1")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/entity.go", "entity.cs", "AAogANwQvCE=")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/escape.go", "escape.cs", "AA4iACJUiJSCpoKClIKCgoKCpoKCgoKCgoKCgoKCgoKUpoKClKaClKaCpoKmhIKEpqyCgoSClIKUpoKEhIKCgoKCgoKUgoLKroKCgqaCgoKCgoKCpoKEgoKogoKsgoKClJSCgqamqIKCgqYAAiyMgq6CgoKUtoKCpra2goKmgIKkpoKCpqiCgpSCgsqCgoKClIKUtrS0trS0tIKClJSCroKClIKCAAIQgoKCpg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/foreign.go", "foreign.cs", "AAoWgoKCyoKCgpSmgoLqgoKUpIKCgoL8pNamgoKUpKSoAC5gACZQuA==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/iter.go", "iter.cs", "AAoYopSCAAQSopSCAAQUopSCuICCgICAgICCgoCAlJCAgJI=", "15-18:1;28-31:1;42-44:1;48-52:1")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/node.go", "node.cs", "ABZEAAs8woKUgoKUlIKUlIKUlIKCrLKClIKClJSCgq6ygpSClIKUgpSClIKCqKKCgoKUgryC3ILOgoKCgqiCgpSqgoKCpqiCgoKmqIKCgqiCgoKUgoKCyqKCgoKmgoKU")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/nodetype_string.go", "nodetype_string.cs", "7oaCgoKCgoKCgsqUgoKClA==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/parse.go", "parse.cs", "ACZwgoKUqgAORqKCgpSsooKCgoKCpsiCxoLGgsbGlIKC6qqiqoKCgpSCgsaCgsaCgsYABhSCgoKsooKCgoKClJSCgqa0xqqigpSmgriCgoK8goKUtqqigoKCgoK4goKCgriCgqaElJSCpoKUlIKCpqqCgqaCuKaCgoKU3IIABRCCAAcSgoKYloKCgoKClIKUgpSClIKmgoLagpSogoKCzIKCgpSClIKCgoKUgpSCgoKCgoLMggAEGIKClKiCgoKCgqaatLS0tLS2gpS6tLS0gpTGgoKUtN6ilIKExrikgoKCgqSCgqiilqSChMaCgoLGlIKm1rikgqiilIKExpSCgoKk1pSCpta4pqaCqKKUgoSCgpTGlKSCgoKkgoKUgoSCpIKCgqSCpgACGoKCgriCgoKCgtaUgoKkgqSCmoKCgoKmgoKCpta4pqaCqKKWpJSkpqiE1sjWgoTGpIKClIKClKiilIKEgoKUxpSkgoKCpIKCpIKCptbIpta4pqaCgoSUqIKClIKClIKCgsyilIKApISClILogoKUgoKExpSClLSkgpSCgoKC2ISUgoKUgoKCpIK0goCkxLSChLSElIKCgsaCgoKUtLSCxpSCtIKCgpS0tILGlIK0grSCgpSCgrSCgoKCgqaCtIK0goKClLSCgoK0gpSCgoKkgoKCgrSElIKCgoKCgoKChMq0goK0goKUgpSCgoK0goKkgoKCtIKCgrSCtLSCgpSChLSEgoKUgoKCpIKEgpSCtIKEgpSCtIKUtIKUtIKClJSCgoKCgpTYguaUgsaCgpSkhJSCtIKChJSChJSUgoKChJSCxoKUtLS0tLSCxoKkpObsgoKUgsjqpgAAEoKCqISCgoKUgoKmgoKogoKCloSsgoKCgqaCgoKUgqiCloKChIKEhIKEgpqCioKUmIKCloKSkoSCloKUhKqClJS0uoKCloSUgpaCuoIAABCEgpSCzKKUtIKEgpSCpoKUgqS0goKoopSClIKC+JSCgoKCpIKCgqSCpIKCgqSCpIKClqSkgoKCgtqElILmlIKClqak1rimpKaCgKSoopSUhJSCgtaUgoKUpISUgoKm1qiilIKEgoKUxrimpJSkgoKCpNaUgoKUpqTWpIKUgoKoopSUgoKCpIKkgoKW1pSCgoKUpIKClqbWuKaoopSUgoKCgqSCgoKCltaUgoKCgpakgoKCgpakgoKCgpam2KiilJSEgoKW1pSElIKCpqSEloKUgtaoopSklKSCgoKkgoKCpIKCgqSCgoKkgoKC1pSm1oSagoKCgqaCgoKkqKKWpIKExoLGgoKUyIKUuKSCqKKU7IKUpJSCxpSktIKCtNaUgoKCggALDqiilOyClKSUgsaUpNaUggAICqiilqSChMaCxrikpIKoopTsgpSklIKCxpSk1timgsyilIKUgrTqgoKCgqSC+IKCgoKCppSCpLiCgpS0tIKCgoKGlIKCxoKClIKCgpSCptiogoKUqIKClIKClIKClIKmgpSClIKUqqKCyoKCqqKCgqaCgoKUuIS4ooKCqISChIKCgoKCppQAAiCCAAIQggAEFIKCuqIACRSCpoKUqLKCgoKaopSUAAcQgpSmgqbKgoKClJSCgoK4gqaCgqaCgoKCgpQ=", "1543-1543:1;1914-1920:1;1964-1970:1;2032-2038:1;2224-2228:1;2282-2284:1", "", "302=Compare/1/3/1,Compare/2/3/2,Compare/3/3/3;2477=NewTokenizer/1/1/1;2531=String/1/1/3", "", "1639:45,1640:9,2437:51,2438:9")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/render.go", "render.cs", "ABVagoKUgoKUqpSCgoKUpoSUpKSCgqbYgIKkgIKkgIKkpICCpICCpIKCgqS0xoKAgqSAgqSCgIKkgIK2goCCpICCyKSCpKiAgqSAgqSCgIKkgoCCpICCtoCCpICCpICCpICCtoKClIKUgIK4gIKkgvyCgoKCpoK4hqaCgsyAgqSAgqSmAAAUgqYAAhCCgoKUuKQABBSCgoaClJSAgqSAgqSAgqSq")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/html/token.go", "token.cs", "ABtMloKUpKSkpKSkpAANNIKClIKCgoKCgpSogpSkpKSkpKSkABmQAYIAAjaCqoKClAACEIKGgoKagoKCgpSUgoSCgoKCgoKCgoKCpoaCgoKClJSCgoKClKiCrIKCgqaogoKUgoKClMiC3qKCgoKClIKCgoKUgpSCgpSCgpSCxoSCroKCgoKUgoKmgoKUloKkgqqigpSUgoKClIKUlIKCgpSUtLSClIKClJSCgoKUgpSClIKCgpSClIKUgoKClJS0tJSCgoKUlLS0lIKCgpSUtLS0lIKCgpSClIKUgpSCgpSUgoKCgoKUgoKmgoKUlLSClIKCgpSUtLSUgoKClJS0tJSCgoKUlLS0tJSCgoKUgpSClIKCgpSClKqsgoKEuIKCgoKCgpSUgrSCgsaCgoKCgoKCgoKCgtiCuIKCgoKCgoKCgoKmpoKClIKCgqaogoKCgoKClIKCAAQQooKCgoKEgoKUpoKClIKClIKCloKqgoKCgoKGgoKUgpSEgqaCgoKUgqqCgoKCgoaCgpSClISCpoKCgoKCgpSUtIKClLTuooKCgpSCgoKUgqa0qoKCgpaCgpSUtLS0tLS0ggABIIKClK6CgoKEgoKUgoKClIKChIKCgpSCAAQQgoKCgoKClJSCpIKC3oKCgoKCgpSUhpSogoLcgoKCgpSCgpSGlIKClIKUgoKUlIKmgoKCgoKUgoLagoKCgoKUlIKkgoIACA6igoKCgoKUgoSClIKUlIKCgqaClIKCgoKUgqqCgpSClLS4toK8goKCgpSUgqSCgpSIgpSCgoKUlJSCgoKkgoKUgoKC1oKCgpSCAAIUgqqCgoKmgoKCpoKCgoKUlJSClJSogpqClIKCgoKClIKUpKyCgpSCgoK2rLKClIKCgoK2qoKClLSCgoKClIKUxqqCqoIAAhaCygAAGKS0xg==", "395-397:1;608-613:1", "", "", "", "294:59,295:9,536:60,537:9")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.net;

using static go.golang.org.x.net.html_package;
using a = go.golang.org.x.net.html.atom_package;
using atom = go.golang.org.x.net.html.atom_package;
using iter = go.iter_package;
using ꓸꓸꓸatomꓸAtom = variadic<go.golang.org.x.net.html.atom_package.Atom>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("html", ImportPath = "golang.org/x/net/html")]
public static partial class html_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface writer {}
    internal partial struct insertionModeStack {}
    internal partial struct nodeStack {}
    internal partial struct scope {}
    internal partial struct span {}
    public partial struct Attribute {}
    public partial struct Node {}
    public partial struct NodeType {}
    public partial struct Token {}
    public partial struct TokenType {}
    [GoValueClone("pendingAttr")] public partial struct Tokenizer {}
    [GoBoxViews] public partial struct parser {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhtmlꓸatom() => builtin.initPackage(typeof(go.golang.org.x.net.html.atom_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸiter() => builtin.initPackage(typeof(iter_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(html_package.Node)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛNode;
[GoMethodHost(typeof(html_package.NodeType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛNodeType;
[GoMethodHost(typeof(html_package.Token)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛToken;
[GoMethodHost(typeof(html_package.TokenType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛTokenType;
[GoMethodHost(typeof(html_package.Tokenizer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛTokenizer;
[GoMethodHost(typeof(html_package.insertionModeStack)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛinsertionModeStack;
[GoMethodHost(typeof(html_package.nodeStack)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛnodeStack;
[GoMethodHost(typeof(html_package.parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class htmlᴛparser;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class htmlᴛNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<ж<Node>> Ancestors(this ж<Node> Ꮡn) => html_package.Ancestors⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<ж<Node>> ChildNodes(this ж<Node> Ꮡn) => html_package.ChildNodes⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static iter.Seq<ж<Node>> Descendants(this ж<Node> Ꮡn) => html_package.Descendants⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool descendants(this ж<Node> Ꮡn, Func<ж<Node>, bool> yield) => html_package.descendants⁔(Ꮡn, yield);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void InsertBefore(this ж<Node> Ꮡn, ж<Node> ᏑnewChild, ж<Node> ᏑoldChild) => html_package.InsertBefore⁔(Ꮡn, ᏑnewChild, ᏑoldChild);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AppendChild(this ж<Node> Ꮡn, ж<Node> Ꮡc) => html_package.AppendChild⁔(Ꮡn, Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RemoveChild(this ж<Node> Ꮡn, ж<Node> Ꮡc) => html_package.RemoveChild⁔(Ꮡn, Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> clone(this ref Node n) => html_package.clone⁔(ref n);
}
partial class htmlᴛNodeType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this NodeType i) => html_package.String⁔(i);
}
partial class htmlᴛToken {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string tagString(this Token t) => html_package.tagString⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Token t) => html_package.String⁔(t);
}
partial class htmlᴛTokenType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this TokenType t) => html_package.String⁔(t);
}
partial class htmlᴛTokenizer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AllowCDATA(this ref Tokenizer z, bool allowCDATA) => html_package.AllowCDATA⁔(ref z, allowCDATA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void NextIsNotRawText(this ref Tokenizer z) => html_package.NextIsNotRawText⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Err(this ref Tokenizer z) => html_package.Err⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte readByte(this ref Tokenizer z) => html_package.readByte⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Buffered(this ref Tokenizer z) => html_package.Buffered⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void skipWhiteSpace(this ref Tokenizer z) => html_package.skipWhiteSpace⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readRawOrRCDATA(this ж<Tokenizer> Ꮡz) => html_package.readRawOrRCDATA⁔(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool readRawEndTag(this ref Tokenizer z) => html_package.readRawEndTag⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readScript(this ж<Tokenizer> Ꮡz) => html_package.readScript⁔(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readComment(this ж<Tokenizer> Ꮡz) => html_package.readComment⁔(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint calculateAbruptCommentDataEnd(this ref Tokenizer z) => html_package.calculateAbruptCommentDataEnd⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readUntilCloseAngle(this ref Tokenizer z) => html_package.readUntilCloseAngle⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TokenType readMarkupDeclaration(this ж<Tokenizer> Ꮡz) => html_package.readMarkupDeclaration⁔(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool readDoctype(this ref Tokenizer z) => html_package.readDoctype⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool readCDATA(this ref Tokenizer z) => html_package.readCDATA⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool startTagIn(this ref Tokenizer z, params ꓸꓸꓸstring ssʗp) => html_package.startTagIn⁔(ref z, ssʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TokenType readStartTag(this ref Tokenizer z) => html_package.readStartTag⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readTag(this ref Tokenizer z, bool saveAttr) => html_package.readTag⁔(ref z, saveAttr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readTagName(this ref Tokenizer z) => html_package.readTagName⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readTagAttrKey(this ref Tokenizer z) => html_package.readTagAttrKey⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void readTagAttrVal(this ref Tokenizer z) => html_package.readTagAttrVal⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TokenType Next(this ж<Tokenizer> Ꮡz) => html_package.Next⁔(Ꮡz);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Raw(this ref Tokenizer z) => html_package.Raw⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<byte> Text(this ref Tokenizer z) => html_package.Text⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> name, bool hasAttr) TagName(this ref Tokenizer z) => html_package.TagName⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> key, slice<byte> val, bool moreAttr) TagAttr(this ref Tokenizer z) => html_package.TagAttr⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Token Token(this ref Tokenizer z) => html_package.Token⁔(ref z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetMaxBuf(this ref Tokenizer z, nint n) => html_package.SetMaxBuf⁔(ref z, n);
}
partial class htmlᴛinsertionModeStack {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static insertionMode /*im*/ pop(this ref insertionModeStack s) => html_package.pop⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static insertionMode top(this ref insertionModeStack s) => html_package.top⁔(ref s);
}
partial class htmlᴛnodeStack {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> pop(this ref nodeStack s) => html_package.pop⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> top(this ref nodeStack s) => html_package.top⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint index(this ref nodeStack s, ж<Node> Ꮡn) => html_package.index⁔(ref s, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool contains(this ref nodeStack s, atom.Atom a) => html_package.contains⁔(ref s, a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void insert(this ref nodeStack s, nint i, ж<Node> Ꮡn) => html_package.insert⁔(ref s, i, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void remove(this ref nodeStack s, ж<Node> Ꮡn) => html_package.remove⁔(ref s, Ꮡn);
}
partial class htmlᴛparser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> top(this ref parser p) => html_package.top⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool popUntil(this ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) => html_package.popUntil⁔(ref p, s, matchTagsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint indexOfElementInScope(this ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) => html_package.indexOfElementInScope⁔(ref p, s, matchTagsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool elementInScope(this ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) => html_package.elementInScope⁔(ref p, s, matchTagsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearStackToContext(this ref parser p, scope s) => html_package.clearStackToContext⁔(ref p, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseGenericRawTextElement(this ref parser p) => html_package.parseGenericRawTextElement⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void generateImpliedEndTags(this ref parser p, params ꓸꓸꓸstring exceptionsʗp) => html_package.generateImpliedEndTags⁔(ref p, exceptionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addChild(this ref parser p, ж<Node> Ꮡn) => html_package.addChild⁔(ref p, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void insertOpenElement(this ref parser p, ж<Node> Ꮡn) => html_package.insertOpenElement⁔(ref p, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldFosterParent(this ref parser p) => html_package.shouldFosterParent⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void fosterParent(this ref parser p, ж<Node> Ꮡn) => html_package.fosterParent⁔(ref p, Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addText(this ref parser p, @string text) => html_package.addText⁔(ref p, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addElement(this ref parser p) => html_package.addElement⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addFormattingElement(this ref parser p) => html_package.addFormattingElement⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void clearActiveFormattingElements(this ref parser p) => html_package.clearActiveFormattingElements⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reconstructActiveFormattingElements(this ref parser p) => html_package.reconstructActiveFormattingElements⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void acknowledgeSelfClosingTag(this ref parser p) => html_package.acknowledgeSelfClosingTag⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setOriginalIM(this ref parser p) => html_package.setOriginalIM⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resetInsertionMode(this ref parser p) => html_package.resetInsertionMode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void inBodyEndTagFormatting(this ref parser p, a.Atom tagAtom, @string tagName) => html_package.inBodyEndTagFormatting⁔(ref p, tagAtom, tagName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void inBodyEndTagOther(this ref parser p, a.Atom tagAtom, @string tagName) => html_package.inBodyEndTagOther⁔(ref p, tagAtom, tagName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Node> adjustedCurrentNode(this ref parser p) => html_package.adjustedCurrentNode⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool inForeignContent(this ref parser p) => html_package.inForeignContent⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseImpliedToken(this ж<parser> Ꮡp, TokenType t, a.Atom dataAtom, @string data) => html_package.parseImpliedToken⁔(Ꮡp, t, dataAtom, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void parseCurrentToken(this ж<parser> Ꮡp) => html_package.parseCurrentToken⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ parse(this ж<parser> Ꮡp) => html_package.parse⁔(Ꮡp);
}
// </MethodForwarders>
