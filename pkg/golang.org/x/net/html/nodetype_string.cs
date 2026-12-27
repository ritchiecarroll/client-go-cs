namespace go.golang.org.x.net;

using strconv = strconv_package;

partial class html_package {

internal static void _ᴛ1() {
    array<EmptyStruct> x = new(1);
    _ = x[ErrorNode - 0];
    _ = x[TextNode - 1];
    _ = x[DocumentNode - 2];
    _ = x[ElementNode - 3];
    _ = x[CommentNode - 4];
    _ = x[DoctypeNode - 5];
    _ = x[RawNode - 6];
    _ = x[scopeMarkerNode - 7];
}

internal static readonly @string _NodeType_name = "ErrorNodeTextNodeDocumentNodeElementNodeCommentNodeDoctypeNodeRawNodescopeMarkerNode"u8;

internal static array<uint8> _NodeType_index = array<uint8>([0, 9, 17, 29, 40, 51, 62, 69, 84]);

internal static @string String⁔(/*this*/ NodeType i) {
    nint idx = (nint)i - 0;
    if (i < 0 || idx >= len(_NodeType_index) - 1) {
        return "NodeType("u8 + strconv.FormatInt((int64)i, 10) + ")"u8;
    }
    return _NodeType_name.slice(_NodeType_index[idx], _NodeType_index[idx + 1]);
}

} // end html_package
