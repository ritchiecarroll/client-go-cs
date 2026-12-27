/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.util;

using fmt = fmt_package;

partial class jsonpath_package {

partial struct NodeType /*num:nint*/;

internal static NodeType Type⁔(/*this*/ NodeType t) {
    return t;
}

internal static @string String⁔(/*this*/ NodeType t) {
    return NodeTypeName[t];
}

public static NodeType NodeText => /* iota */ 0;
public static NodeType NodeArray => 1;
public static NodeType NodeList => 2;
public static NodeType NodeField => 3;
public static NodeType NodeIdentifier => 4;
public static NodeType NodeFilter => 5;
public static NodeType NodeInt => 6;
public static NodeType NodeFloat => 7;
public static NodeType NodeWildcard => 8;
public static NodeType NodeRecursive => 9;
public static NodeType NodeUnion => 10;
public static NodeType NodeBool => 11;

[GoLazy] partial class lazyᴛNodeTypeName { public static readonly ж<map<NodeType, @string>> ᏑNodeTypeName = new StaticBox<map<NodeType, @string>>(new map<NodeType, @string>{
    [NodeText] = "NodeText",
    [NodeArray] = "NodeArray",
    [NodeList] = "NodeList",
    [NodeField] = "NodeField",
    [NodeIdentifier] = "NodeIdentifier",
    [NodeFilter] = "NodeFilter",
    [NodeInt] = "NodeInt",
    [NodeFloat] = "NodeFloat",
    [NodeWildcard] = "NodeWildcard",
    [NodeRecursive] = "NodeRecursive",
    [NodeUnion] = "NodeUnion",
    [NodeBool] = "NodeBool"
}); }
public static ref map<NodeType, @string> NodeTypeName => ref ((StaticBox<map<NodeType, @string>>)ᏑNodeTypeName).ValueSlot;

partial interface Node :
    fmt.Stringer
{
    NodeType Type();
}

partial struct ListNode {
    /*embed*/ public NodeType NodeType;
    public slice<Node> Nodes;
}

internal static ж<ListNode> newList() {
    return Ꮡ(new ListNode(NodeType: NodeList));
}

internal static void append⁔(/*this*/ ref ListNode l, Node n) {
    l.Nodes = append(l.Nodes, n);
}

internal static @string String⁔(/*this*/ ref ListNode l) {
    return l.Type().String();
}

partial struct TextNode {
    /*embed*/ public NodeType NodeType;
    public @string Text;
}

internal static ж<TextNode> newText(@string text) {
    return Ꮡ(new TextNode(NodeType: NodeText, Text: text));
}

internal static @string String⁔(/*this*/ ref TextNode t) {
    return fmt.Sprintf("%s: %s"u8, t.Type(), t.Text);
}

partial struct FieldNode {
    /*embed*/ public NodeType NodeType;
    public @string Value;
}

internal static ж<FieldNode> newField(@string value) {
    return Ꮡ(new FieldNode(NodeType: NodeField, Value: value));
}

internal static @string String⁔(/*this*/ ref FieldNode f) {
    return fmt.Sprintf("%s: %s"u8, f.Type(), f.Value);
}

partial struct IdentifierNode {
    /*embed*/ public NodeType NodeType;
    public @string Name;
}

internal static ж<IdentifierNode> newIdentifier(@string value) {
    return Ꮡ(new IdentifierNode(
        NodeType: NodeIdentifier,
        Name: value
    ));
}

internal static @string String⁔(/*this*/ ref IdentifierNode f) {
    return fmt.Sprintf("%s: %s"u8, f.Type(), f.Name);
}

partial struct ParamsEntry {
    public nint Value;
    public bool Known;
    public bool Derived;
}

partial struct ArrayNode {
    /*embed*/ public NodeType NodeType;
    public array<ParamsEntry> Params = new(3);
}

internal static ж<ArrayNode> newArray(/*[3]*/ array<ParamsEntry> @params) {
    @params = @params.Clone();

    return Ꮡ(new ArrayNode(
        NodeType: NodeArray,
        Params: @params.Clone()
    ));
}

internal static @string String⁔(/*this*/ ref ArrayNode a) {
    return fmt.Sprintf("%s: %v"u8, a.Type(), a.Params.Clone());
}

partial struct FilterNode {
    /*embed*/ public NodeType NodeType;
    public ж<ListNode> Left;
    public ж<ListNode> Right;
    public @string Operator;
}

internal static ж<FilterNode> newFilter(ж<ListNode> left, ж<ListNode> right, @string @operator) {
    return Ꮡ(new FilterNode(
        NodeType: NodeFilter,
        Left: left,
        Right: right,
        Operator: @operator
    ));
}

internal static @string String⁔(/*this*/ ref FilterNode f) {
    return fmt.Sprintf("%s: %s %s %s"u8, f.Type(), f.Left.OrTypedNil(), f.Operator, f.Right.OrTypedNil());
}

partial struct IntNode {
    /*embed*/ public NodeType NodeType;
    public nint Value;
}

internal static ж<IntNode> newInt(nint num) {
    return Ꮡ(new IntNode(NodeType: NodeInt, Value: num));
}

internal static @string String⁔(/*this*/ ref IntNode i) {
    return fmt.Sprintf("%s: %d"u8, i.Type(), i.Value);
}

partial struct FloatNode {
    /*embed*/ public NodeType NodeType;
    public float64 Value;
}

internal static ж<FloatNode> newFloat(float64 num) {
    return Ꮡ(new FloatNode(NodeType: NodeFloat, Value: num));
}

internal static @string String⁔(/*this*/ ref FloatNode i) {
    return fmt.Sprintf("%s: %f"u8, i.Type(), i.Value);
}

partial struct WildcardNode {
    /*embed*/ public NodeType NodeType;
}

internal static ж<WildcardNode> newWildcard() {
    return Ꮡ(new WildcardNode(NodeType: NodeWildcard));
}

internal static @string String⁔(/*this*/ ref WildcardNode i) {
    return i.Type().String();
}

partial struct RecursiveNode {
    /*embed*/ public NodeType NodeType;
}

internal static ж<RecursiveNode> newRecursive() {
    return Ꮡ(new RecursiveNode(NodeType: NodeRecursive));
}

internal static @string String⁔(/*this*/ ref RecursiveNode r) {
    return r.Type().String();
}

partial struct UnionNode {
    /*embed*/ public NodeType NodeType;
    public slice<ж<ListNode>> Nodes;
}

internal static ж<UnionNode> newUnion(slice<ж<ListNode>> nodes) {
    return Ꮡ(new UnionNode(NodeType: NodeUnion, Nodes: nodes));
}

internal static @string String⁔(/*this*/ ref UnionNode u) {
    return u.Type().String();
}

partial struct BoolNode {
    /*embed*/ public NodeType NodeType;
    public bool Value;
}

internal static ж<BoolNode> newBool(bool value) {
    return Ꮡ(new BoolNode(NodeType: NodeBool, Value: value));
}

internal static @string String⁔(/*this*/ ref BoolNode b) {
    return fmt.Sprintf("%s: %t"u8, b.Type(), b.Value);
}

} // end jsonpath_package
