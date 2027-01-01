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
using io = go.io_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.util.jsonpath_package;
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
[assembly: GoImplement<ArrayNode, Node>(Pointer = true)]
[assembly: GoImplement<BoolNode, Node>(Pointer = true)]
[assembly: GoImplement<FieldNode, Node>(Pointer = true)]
[assembly: GoImplement<FilterNode, Node>(Pointer = true)]
[assembly: GoImplement<FloatNode, Node>(Pointer = true)]
[assembly: GoImplement<IdentifierNode, Node>(Pointer = true)]
[assembly: GoImplement<IntNode, Node>(Pointer = true)]
[assembly: GoImplement<ListNode, Node>(Pointer = true)]
[assembly: GoImplement<NodeType, Node>(Pointer = true)]
[assembly: GoImplement<NodeType, Node>]
[assembly: GoImplement<RecursiveNode, Node>(Pointer = true)]
[assembly: GoImplement<TextNode, Node>(Pointer = true)]
[assembly: GoImplement<UnionNode, Node>(Pointer = true)]
[assembly: GoImplement<WildcardNode, Node>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ListNode))]
[assembly: GoFieldAccess(typeof(Parser))]
[assembly: GoFieldAccess(typeof(TextNode))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/jsonpath/jsonpath.go", "jsonpath.cs", "AClYggAHFKKCqIKCgqiCgoKUgoKmpoKCpoKCgoKCgoKogoKCloKCgoKCgoKClKqCgoKmloKCgqaUlKiCqIKGgoKUlIKCgoKCgpQADQy0lIKClMa0gpSClIK4qoKUpKSkpKSkpKSkpKS0uqKCgpSoooKClKiigoKUqKKCgoKCgqaoooKkgrSClMakqKKChIKClIKUgoKUgpSCpoKUgoKClIKUgqamlIKCgpSUgqaoooKCgoKUlKaigoKCgoKCgpSClIKCpoKEgoKUgrioooSClIKCkoKmgoKClIKChIKUpIKmgoKUlKiCgoKCgqaCgoKUgoKUgoK4qIKCgoKCgqaCgoKUgoKUgoKmgoKCgpSmqKKCopSClIKCloKClKaCpoKUtKSUgoKUlLSklIKktLS0tLS0pIKUgriogoKClIKUgoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/jsonpath/node.go", "node.cs", "ABgygqaCAA8kABo0gqaCpoIABxKCpoIABxKCpoIABxKC3IIADSCi3IIACRaCAAcQggAHEoKmggAHEoKmggAGEIKmggAGEIKmggAHEoKmggAHEoKmgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/jsonpath/parser.go", "parser.cs", "ACtcgoKcgoKCgpSmgsyChIKUgqaigoKCqIKCgqiCgoKUgoKCqIKCgqiCprKCgoKUlIKogpSosoKCgoKCpqLKgoK4pKS0tKSkpIKkgqSkqKKCgqiygoKCgoKmlIKCgqaUpqiygpSCgoKClKiygoKUgoKCgqaCgoKClIKCgpSosoKClKTmgoKCqIKCgoKCgpSUgqiCgoKClIKUqIKClIKCgoKClIKUgoKCgriCgoKUgriCqLKCgoKClIKCgpSkhIKCloLKgviClIKCgoKCgoKUpIKClIKClJSosoKClKaC+IKCgpSCqLKClIKClJSogoKCgoKClKiCgpSUpKiCqIKogqiCqIKCgpSCgpSUgqiCpoKCgoKClIKClIKmpoKCgqY=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.util;

using static go.k8s.io.client_go.util.jsonpath_package;
using io = go.io_package;
using reflect = go.reflect_package;

[GoPackage("jsonpath", ImportPath = "k8s.io/client-go/util/jsonpath")]
public static partial class jsonpath_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Node {}
    [GoValueClone("Params")] public partial struct ArrayNode {}
    public partial struct BoolNode {}
    public partial struct FieldNode {}
    public partial struct FilterNode {}
    public partial struct FloatNode {}
    public partial struct IdentifierNode {}
    public partial struct IntNode {}
    public partial struct JSONPath {}
    public partial struct ListNode {}
    public partial struct NodeType {}
    public partial struct ParamsEntry {}
    public partial struct Parser {}
    public partial struct RecursiveNode {}
    public partial struct TextNode {}
    public partial struct UnionNode {}
    public partial struct WildcardNode {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸthird_partyꓸforkedꓸgolangꓸtemplate() => builtin.initPackage(typeof(go.k8s.io.client_go.third_party.forked.golang.template_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(jsonpath_package.ArrayNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛArrayNode;
[GoMethodHost(typeof(jsonpath_package.BoolNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛBoolNode;
[GoMethodHost(typeof(jsonpath_package.FieldNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛFieldNode;
[GoMethodHost(typeof(jsonpath_package.FilterNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛFilterNode;
[GoMethodHost(typeof(jsonpath_package.FloatNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛFloatNode;
[GoMethodHost(typeof(jsonpath_package.IdentifierNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛIdentifierNode;
[GoMethodHost(typeof(jsonpath_package.IntNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛIntNode;
[GoMethodHost(typeof(jsonpath_package.JSONPath)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛJSONPath;
[GoMethodHost(typeof(jsonpath_package.ListNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛListNode;
[GoMethodHost(typeof(jsonpath_package.NodeType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛNodeType;
[GoMethodHost(typeof(jsonpath_package.Parser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛParser;
[GoMethodHost(typeof(jsonpath_package.RecursiveNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛRecursiveNode;
[GoMethodHost(typeof(jsonpath_package.TextNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛTextNode;
[GoMethodHost(typeof(jsonpath_package.UnionNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛUnionNode;
[GoMethodHost(typeof(jsonpath_package.WildcardNode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class jsonpathᴛWildcardNode;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class jsonpathᴛArrayNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref ArrayNode a) => jsonpath_package.String⁔(ref a);
}
partial class jsonpathᴛBoolNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref BoolNode b) => jsonpath_package.String⁔(ref b);
}
partial class jsonpathᴛFieldNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref FieldNode f) => jsonpath_package.String⁔(ref f);
}
partial class jsonpathᴛFilterNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref FilterNode f) => jsonpath_package.String⁔(ref f);
}
partial class jsonpathᴛFloatNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref FloatNode i) => jsonpath_package.String⁔(ref i);
}
partial class jsonpathᴛIdentifierNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref IdentifierNode f) => jsonpath_package.String⁔(ref f);
}
partial class jsonpathᴛIntNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref IntNode i) => jsonpath_package.String⁔(ref i);
}
partial class jsonpathᴛJSONPath {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JSONPath> AllowMissingKeys(this ж<JSONPath> Ꮡj, bool allow) => jsonpath_package.AllowMissingKeys⁔(Ꮡj, allow);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Parse(this ref JSONPath j, @string text) => jsonpath_package.Parse⁔(ref j, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Execute(this ref JSONPath j, io.Writer wr, any data) => jsonpath_package.Execute⁔(ref j, wr, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<slice<reflect.Value>>, error) FindResults(this ref JSONPath j, any data) => jsonpath_package.FindResults⁔(ref j, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void EnableJSONOutput(this ref JSONPath j, bool v) => jsonpath_package.EnableJSONOutput⁔(ref j, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error PrintResults(this ref JSONPath j, io.Writer wr, slice<reflect.Value> results) => jsonpath_package.PrintResults⁔(ref j, wr, results);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) walk(this ref JSONPath j, slice<reflect.Value> value, Node node) => jsonpath_package.walk⁔(ref j, value, node);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalInt(this ref JSONPath j, slice<reflect.Value> input, ж<IntNode> Ꮡnode) => jsonpath_package.evalInt⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalFloat(this ref JSONPath j, slice<reflect.Value> input, ж<FloatNode> Ꮡnode) => jsonpath_package.evalFloat⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalBool(this ref JSONPath j, slice<reflect.Value> input, ж<BoolNode> Ꮡnode) => jsonpath_package.evalBool⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalList(this ref JSONPath j, slice<reflect.Value> value, ж<ListNode> Ꮡnode) => jsonpath_package.evalList⁔(ref j, value, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalIdentifier(this ref JSONPath j, slice<reflect.Value> input, ж<IdentifierNode> Ꮡnode) => jsonpath_package.evalIdentifier⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalArray(this ref JSONPath j, slice<reflect.Value> input, ж<ArrayNode> Ꮡnode) => jsonpath_package.evalArray⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalUnion(this ref JSONPath j, slice<reflect.Value> input, ж<UnionNode> Ꮡnode) => jsonpath_package.evalUnion⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (reflect.Value, error) findFieldInValue(this ref JSONPath j, ж<reflect.Value> Ꮡvalue, ж<FieldNode> Ꮡnode) => jsonpath_package.findFieldInValue⁔(ref j, Ꮡvalue, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalField(this ref JSONPath j, slice<reflect.Value> input, ж<FieldNode> Ꮡnode) => jsonpath_package.evalField⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalWildcard(this ref JSONPath j, slice<reflect.Value> input, ж<WildcardNode> Ꮡnode) => jsonpath_package.evalWildcard⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalRecursive(this ref JSONPath j, slice<reflect.Value> input, ж<RecursiveNode> Ꮡnode) => jsonpath_package.evalRecursive⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<reflect.Value>, error) evalFilter(this ref JSONPath j, slice<reflect.Value> input, ж<FilterNode> Ꮡnode) => jsonpath_package.evalFilter⁔(ref j, input, Ꮡnode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) evalToText(this ref JSONPath j, reflect.Value v) => jsonpath_package.evalToText⁔(ref j, v);
}
partial class jsonpathᴛListNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void append(this ref ListNode l, Node n) => jsonpath_package.append⁔(ref l, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref ListNode l) => jsonpath_package.String⁔(ref l);
}
partial class jsonpathᴛNodeType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NodeType Type(this NodeType t) => jsonpath_package.Type⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this NodeType t) => jsonpath_package.String⁔(t);
}
partial class jsonpathᴛParser {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Parse(this ж<Parser> Ꮡp, @string text) => jsonpath_package.Parse⁔(Ꮡp, text);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string consumeText(this ref Parser p) => jsonpath_package.consumeText⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune next(this ref Parser p) => jsonpath_package.next⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rune peek(this ref Parser p) => jsonpath_package.peek⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void backup(this ref Parser p) => jsonpath_package.backup⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseText(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseText⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseLeftDelim(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseLeftDelim⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseInsideAction(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseInsideAction⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseRightDelim(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseRightDelim⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseIdentifier(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseIdentifier⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error parseRecursive(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseRecursive⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseNumber(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseNumber⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseArray(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseArray⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseFilter(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseFilter⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseQuote(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur, rune end) => jsonpath_package.parseQuote⁔(Ꮡp, Ꮡcur, end);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error parseField(this ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) => jsonpath_package.parseField⁔(Ꮡp, Ꮡcur);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool advance(this ref Parser p) => jsonpath_package.advance⁔(ref p);
}
partial class jsonpathᴛRecursiveNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref RecursiveNode r) => jsonpath_package.String⁔(ref r);
}
partial class jsonpathᴛTextNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref TextNode t) => jsonpath_package.String⁔(ref t);
}
partial class jsonpathᴛUnionNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref UnionNode u) => jsonpath_package.String⁔(ref u);
}
partial class jsonpathᴛWildcardNode {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref WildcardNode i) => jsonpath_package.String⁔(ref i);
}
// </MethodForwarders>
