// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using cmp = cmp_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using slices = slices_package;
using strings = strings_package;
using a = go.golang.org.x.net.html.atom_package;
using atom = go.golang.org.x.net.html.atom_package;
using go.golang.org.x.net.html;
using ꓸꓸꓸParseOption = variadic<html_package.ParseOption>;
using ꓸꓸꓸatomꓸAtom = variadic<go.golang.org.x.net.html.atom_package.Atom>;
using ꓸꓸꓸstring = variadic<@string>;

partial class html_package {

public partial struct parser {
    internal ж<Tokenizer> tokenizer;
    internal Token tok;
    internal bool hasSelfClosingToken;
    internal ж<Node> doc;
    internal nodeStack oe, afe;
    internal ж<Node> head, form;
    internal bool scripting, framesetOK;
    internal insertionModeStack templateStack;
    internal insertionMode im;
    internal insertionMode originalIM;
    internal bool fosterParenting;
    internal bool quirks;
    internal bool fragment;
    internal ж<Node> context;
}

internal static ж<Node> top⁔(/*this*/ ref parser p) {
    var n = p.oe.top(); if (n != nil) {
        return n;
    }
    return p.doc;
}

[GoLazy] partial class lazyᴛdefaultScopeStopTags { internal static map<@string, slice<a.Atom>> defaultScopeStopTags = new map<@string, slice<a.Atom>>{
    [""] = [a.Applet, a.Caption, a.Html, a.Table, a.Td, a.Th, a.Marquee, a.Object, a.Template, a.Select],
    ["math"] = [a.AnnotationXml, a.Mi, a.Mn, a.Mo, a.Ms, a.Mtext],
    ["svg"] = [a.Desc, a.ForeignObject, a.Title]
}; }

partial struct scope /*num:nint*/;

internal static scope defaultScope => /* iota */ 0;
internal static scope listItemScope => 1;
internal static scope buttonScope => 2;
internal static scope tableScope => 3;
internal static scope tableRowScope => 4;
internal static scope tableBodyScope => 5;

internal static bool popUntil⁔(/*this*/ ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) {
    var matchTags = matchTagsʗp;

    nint i = p.indexOfElementInScope(s, matchTags.ꓸꓸꓸ); if (i != -1) {
        p.oe = p.oe.slice(0, i);
        return true;
    }
    return false;
}

internal static nint indexOfElementInScope⁔(/*this*/ ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) {
    var matchTags = matchTagsʗp.sslice();

    for (nint i = len(p.oe) - 1; i >= 0; i--) {
        var tagAtom = p.oe[i].DataAtom;
        if (p.oe[i].Namespace == ""u8) {
            foreach (var (_, t) in range(matchTags)) {
                if (t == tagAtom) {
                    return i;
                }
            }
            switch (s) {
            case var ᴛ when ᴛ == defaultScope: {
                break;
            }
            case var ᴛ when ᴛ == listItemScope: {
                if (tagAtom == a.Ol || tagAtom == a.Ul) {
                    return -1;
                }
                break;
            }
            case var ᴛ when ᴛ == buttonScope: {
                if (tagAtom == a.Button) {
                    return -1;
                }
                break;
            }
            case var ᴛ when ᴛ == tableScope: {
                if (tagAtom == a.Html || tagAtom == a.Table || tagAtom == a.Template) {
                    return -1;
                }
                break;
            }
            default: {
                throw panic(fmt.Sprintf("html: internal error: indexOfElementInScope unknown scope: %d"u8, s));
                break;
            }}

        }
        switch (s) {
        case var ᴛ when ᴛ == defaultScope || ᴛ == listItemScope || ᴛ == buttonScope: {
            foreach (var (_, t) in range(defaultScopeStopTags[p.oe[i].Namespace])) {
                if (t == tagAtom) {
                    return -1;
                }
            }
            break;
        }}

    }
    return -1;
}

internal static bool elementInScope⁔(/*this*/ ref parser p, scope s, params ꓸꓸꓸatomꓸAtom matchTagsʗp) {
    var matchTags = matchTagsʗp;

    return p.indexOfElementInScope(s, matchTags.ꓸꓸꓸ) != -1;
}

internal static void clearStackToContext⁔(/*this*/ ref parser p, scope s) {
    for (nint i = len(p.oe) - 1; i >= 0; i--) {
        var tagAtom = p.oe[i].DataAtom;
        switch (s) {
        case var ᴛ when ᴛ == tableScope: {
            if (tagAtom == a.Html || tagAtom == a.Table || tagAtom == a.Template) {
                p.oe = p.oe.slice(0, i + 1);
                return;
            }
            break;
        }
        case var ᴛ when ᴛ == tableRowScope: {
            if (tagAtom == a.Html || tagAtom == a.Tr || tagAtom == a.Template) {
                p.oe = p.oe.slice(0, i + 1);
                return;
            }
            break;
        }
        case var ᴛ when ᴛ == tableBodyScope: {
            if (tagAtom == a.Html || tagAtom == a.Tbody || tagAtom == a.Tfoot || tagAtom == a.Thead || tagAtom == a.Template) {
                p.oe = p.oe.slice(0, i + 1);
                return;
            }
            break;
        }
        default: {
            throw panic(fmt.Sprintf("html: internal error: clearStackToContext unknown scope: %d"u8, s));
            break;
        }}

    }
}

internal static void parseGenericRawTextElement⁔(/*this*/ ref parser p) {
    p.addElement();
    p.originalIM = p.im;
    p.im = textIM;
}

internal static void generateImpliedEndTags⁔(/*this*/ ref parser p, params ꓸꓸꓸstring exceptionsʗp) {
    var exceptions = exceptionsʗp.sslice();

    nint i = default;
loop:
    for (i = len(p.oe) - 1; i >= 0; i--) {
        var n = p.oe[i];
        if (n.Type != ElementNode) {
            break;
        }
        switch (n.DataAtom) {
        case var ᴛ when ᴛ == a.Dd || ᴛ == a.Dt || ᴛ == a.Li || ᴛ == a.Optgroup || ᴛ == a.Option || ᴛ == a.P || ᴛ == a.Rb || ᴛ == a.Rp || ᴛ == a.Rt || ᴛ == a.Rtc: {
            foreach (var (_, except) in range(exceptions)) {
                if (n.Data == except) {
                    goto break_loop;
                }
            }
            continue;
            break;
        }}

        break;
continue_loop:;
    }
break_loop:;

    p.oe = p.oe.slice(0, i + 1);
}

internal static void addChild⁔(/*this*/ ref parser p, ж<Node> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (p.shouldFosterParent()) {
        p.fosterParent(Ꮡn);
    } else {
        p.top().AppendChild(Ꮡn);
    }

    if (n.Type == ElementNode) {
        p.insertOpenElement(Ꮡn);
    }
}

internal static void insertOpenElement⁔(/*this*/ ref parser p, ж<Node> n) {
    p.oe = append(p.oe, n);
    if (len(p.oe) > 512) {
        throw panic("html: open stack of elements exceeds 512 nodes");
    }
}

internal static bool shouldFosterParent⁔(/*this*/ ref parser p) {
    if (p.fosterParenting) {
        switch (p.top().DataAtom) {
        case var ᴛ when ᴛ == a.Table || ᴛ == a.Tbody || ᴛ == a.Tfoot || ᴛ == a.Thead || ᴛ == a.Tr: {
            return true;
        }}

    }
    return false;
}

internal static void fosterParent⁔(/*this*/ ref parser p, ж<Node> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    ж<Node> table = default, parent = default, prev = default, template = default;
    nint i = default;
    for (i = len(p.oe) - 1; i >= 0; i--) {
        if (p.oe[i].DataAtom == a.Table) {
            table = p.oe[i];
            break;
        }
    }

    nint j = default;
    for (j = len(p.oe) - 1; j >= 0; j--) {
        if (p.oe[j].DataAtom == a.Template) {
            template = p.oe[j];
            break;
        }
    }

    if (template != nil && (table == nil || j > i)) {
        template.AppendChild(Ꮡn);
        return;
    }

    if (table == nil) {
        parent = p.oe[0];
    } else {
        parent = table.Parent;
    }
    if (parent == nil) {
        parent = p.oe[i - 1];
    }

    if (table != nil) {
        prev = table.PrevSibling;
    } else {
        prev = parent.LastChild;
    }
    if (prev != nil && prev.Type == TextNode && n.Type == TextNode) {
        prev.Data += n.Data;
        return;
    }

    parent.InsertBefore(Ꮡn, table);
}

internal static void addText⁔(/*this*/ ref parser p, @string text) {
    if (text == ""u8) {
        return;
    }

    if (p.shouldFosterParent()) {
        p.fosterParent(Ꮡ(new Node(
            Type: TextNode,
            Data: text
        )));
        return;
    }

    var t = p.top();
    var n = t.LastChild; if (n != nil && n.Type == TextNode) {
        n.Data += text;
        return;
    }
    p.addChild(Ꮡ(new Node(
        Type: TextNode,
        Data: text
    )));
}

internal static nint attrCompare(Attribute a, Attribute b) {
    return cmp.Or(
        cmp.Compare(a.Namespace, b.Namespace),
        cmp.Compare(a.Key, b.Key),
        cmp.Compare(a.Val, b.Val));
}

internal static void addElement⁔(/*this*/ ref parser p) {
    p.addChild(Ꮡ(new Node(
        Type: ElementNode,
        DataAtom: p.tok.DataAtom,
        Data: p.tok.Data,
        Attr: p.tok.Attr
    )));
}

internal static void addFormattingElement⁔(/*this*/ ref parser p) {
    var (tagAtom, attr) = (p.tok.DataAtom, p.tok.Attr);
    p.addElement();

    slices.SortFunc<slice<Attribute>, Attribute>(attr, attrCompare);

    nint identicalElements = 0;
findIdenticalElements:
    for (nint i = len(p.afe) - 1; i >= 0; i--) {
        var n = p.afe[i];
        if (n.Type == scopeMarkerNode) {
            break;
        }
        if (n.Type != ElementNode) {
            continue;
        }
        if (n.Namespace != ""u8) {
            continue;
        }
        if (n.DataAtom != tagAtom) {
            continue;
        }
        if (!slices.Equal<slice<Attribute>, Attribute>(n.Attr, attr)) {
            goto continue_findIdenticalElements;
        }

        identicalElements++;
        if (identicalElements >= 3) {
            p.afe.remove(n);
        }
continue_findIdenticalElements:;
    }
break_findIdenticalElements:;

    var top = p.top();
    slices.SortFunc<slice<Attribute>, Attribute>(top.Attr, attrCompare);

    p.afe = append(p.afe, top);
}

internal static void clearActiveFormattingElements⁔(/*this*/ ref parser p) {
    for (;;) {
        var n = p.afe.pop(); if (len(p.afe) == 0 || n.Type == scopeMarkerNode) {
            return;
        }
    }
}

internal static void reconstructActiveFormattingElements⁔(/*this*/ ref parser p) {
    var n = p.afe.top();
    if (n == nil) {
        return;
    }
    if (n.Type == scopeMarkerNode || p.oe.index(n) != -1) {
        return;
    }
    nint i = len(p.afe) - 1;
    while (n.Type != scopeMarkerNode && p.oe.index(n) == -1) {
        if (i == 0) {
            i = -1;
            break;
        }
        i--;
        n = p.afe[i];
    }
    for (;;) {
        i++;
        var clone = p.afe[i].clone();
        p.addChild(clone);
        p.afe[i] = clone;
        if (i == len(p.afe) - 1) {
            break;
        }
    }
}

internal static void acknowledgeSelfClosingTag⁔(/*this*/ ref parser p) {
    p.hasSelfClosingToken = false;
}

internal delegate bool insertionMode(ж<parser> _);

internal static void setOriginalIM⁔(/*this*/ ref parser p) {
    if (p.originalIM != nil) {
        throw panic("html: bad parser state: originalIM was set twice");
    }
    p.originalIM = p.im;
}

internal static void resetInsertionMode⁔(/*this*/ ref parser p) {
    for (nint i = len(p.oe) - 1; i >= 0; i--) {
        var n = p.oe[i];
        var last = i == 0;
        if (last && p.context != nil) {
            n = p.context;
        }

        switch (n.DataAtom) {
        case var ᴛ when ᴛ == a.Td || ᴛ == a.Th: {
            p.im = inCellIM;
            break;
        }
        case var ᴛ when ᴛ == a.Tr: {
            p.im = inRowIM;
            break;
        }
        case var ᴛ when ᴛ == a.Tbody || ᴛ == a.Thead || ᴛ == a.Tfoot: {
            p.im = inTableBodyIM;
            break;
        }
        case var ᴛ when ᴛ == a.Caption: {
            p.im = inCaptionIM;
            break;
        }
        case var ᴛ when ᴛ == a.Colgroup: {
            p.im = inColumnGroupIM;
            break;
        }
        case var ᴛ when ᴛ == a.Table: {
            p.im = inTableIM;
            break;
        }
        case var ᴛ when ᴛ == a.Template: {
            if (n.Namespace != ""u8) {
                continue;
            }
            p.im = p.templateStack.top();
            break;
        }
        case var ᴛ when ᴛ == a.Head: {
            p.im = inHeadIM;
            break;
        }
        case var ᴛ when ᴛ == a.Body: {
            p.im = inBodyIM;
            break;
        }
        case var ᴛ when ᴛ == a.Frameset: {
            p.im = inFramesetIM;
            break;
        }
        case var ᴛ when ᴛ == a.Html: {
            if (p.head == nil) {
                p.im = beforeHeadIM;
            } else {
                p.im = afterHeadIM;
            }
            break;
        }
        default: {
            if (last) {
                p.im = inBodyIM;
                return;
            }
            continue;
            break;
        }}

        return;
    }
}

internal static readonly @string whitespace = " \t\r\n\f"u8;

internal static bool initialIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        p.tok.Data = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(p.tok.Data) == 0) {
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.doc.AppendChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        var (n, quirks) = parseDoctype(p.tok.Data);
        p.doc.AppendChild(n);
        p.quirks = quirks;
        p.im = beforeHTMLIM;
        return true;
    }}

    p.quirks = true;
    p.im = beforeHTMLIM;
    return false;
}

internal static bool beforeHTMLIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }
    case var ᴛ when ᴛ == TextToken: {
        p.tok.Data = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(p.tok.Data) == 0) {
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        if (p.tok.DataAtom == a.Html) {
            p.addElement();
            p.im = beforeHeadIM;
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Head || ᴛ2 == a.Body || ᴛ2 == a.Html || ᴛ2 == a.Br: {
            Ꮡp.parseImpliedToken(StartTagToken, a.Html, a.Html.String());
            return false;
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.doc.AppendChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }}

    Ꮡp.parseImpliedToken(StartTagToken, a.Html, a.Html.String());
    return false;
}

internal static bool beforeHeadIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        p.tok.Data = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(p.tok.Data) == 0) {
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Head: {
            p.addElement();
            p.head = p.top();
            p.im = inHeadIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Head || ᴛ2 == a.Body || ᴛ2 == a.Html || ᴛ2 == a.Br: {
            Ꮡp.parseImpliedToken(StartTagToken, a.Head, a.Head.String());
            return false;
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }}

    Ꮡp.parseImpliedToken(StartTagToken, a.Head, a.Head.String());
    return false;
}

internal static bool inHeadIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) < len(p.tok.Data)) {
            p.addText(p.tok.Data.slice(0, len(p.tok.Data) - len(s)));
            if (s == ""u8) {
                return true;
            }
            p.tok.Data = s;
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Base || ᴛ2 == a.Basefont || ᴛ2 == a.Bgsound || ᴛ2 == a.Link || ᴛ2 == a.Meta: {
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Noscript: {
            if (p.scripting) {
                p.parseGenericRawTextElement();
                return true;
            }
            p.addElement();
            p.im = inHeadNoscriptIM;
            p.tokenizer.NextIsNotRawText();
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Script || ᴛ2 == a.Title: {
            p.addElement();
            p.setOriginalIM();
            p.im = textIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Noframes || ᴛ2 == a.Style: {
            p.parseGenericRawTextElement();
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Head: {
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            foreach (var (_, e) in range<ж<Node>>(p.oe)) {
                if (e.Namespace != ""u8) {
                    p.im = ignoreTheRemainingTokens;
                    return true;
                }
            }

            p.addElement();
            p.afe = append(p.afe, ᏑscopeMarker);
            p.framesetOK = false;
            p.im = inTemplateIM;
            p.templateStack = append(p.templateStack, new insertionMode(inTemplateIM));
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Head: {
            p.oe.pop();
            p.im = afterHeadIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Html || ᴛ2 == a.Br: {
            Ꮡp.parseImpliedToken(EndTagToken, a.Head, a.Head.String());
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            if (!p.oe.contains(a.Template)) {
                return true;
            }
            p.generateImpliedEndTags();
            for (nint i = len(p.oe) - 1; i >= 0; i--) {
                var n = p.oe[i]; if (n.Namespace == ""u8 && n.DataAtom == a.Template) {
                    p.oe = p.oe.slice(0, i);
                    break;
                }
            }
            p.clearActiveFormattingElements();
            p.templateStack.pop();
            p.resetInsertionMode();
            return true;
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }}

    Ꮡp.parseImpliedToken(EndTagToken, a.Head, a.Head.String());
    return false;
}

internal static bool inHeadNoscriptIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Basefont || ᴛ2 == a.Bgsound || ᴛ2 == a.Link || ᴛ2 == a.Meta || ᴛ2 == a.Noframes || ᴛ2 == a.Style: {
            return inHeadIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Head: {
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Noscript: {
            p.tokenizer.NextIsNotRawText();
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Noscript || ᴛ2 == a.Br: {
            break;
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) == 0) {
            return inHeadIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        return inHeadIM(Ꮡp);
    }}

    p.oe.pop();
    if (p.top().DataAtom != a.Head) {
        throw panic("html: the new current node will be a head element.");
    }
    p.im = inHeadIM;
    if (p.tok.DataAtom == a.Noscript) {
        return true;
    }
    return false;
}

internal static bool afterHeadIM(ж<parser> Ꮡp) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) < len(p.tok.Data)) {
            p.addText(p.tok.Data.slice(0, len(p.tok.Data) - len(s)));
            if (s == ""u8) {
                return true;
            }
            p.tok.Data = s;
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Body: {
            p.addElement();
            p.framesetOK = false;
            p.im = inBodyIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Frameset: {
            p.addElement();
            p.im = inFramesetIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Base || ᴛ2 == a.Basefont || ᴛ2 == a.Bgsound || ᴛ2 == a.Link || ᴛ2 == a.Meta || ᴛ2 == a.Noframes || ᴛ2 == a.Script || ᴛ2 == a.Style || ᴛ2 == a.Template || ᴛ2 == a.Title: {
            p.insertOpenElement(p.head);
            defer(Ꮡp.Ꮡoe.remove, Ꮡp.Value.head, ref ᒐ);
            return inHeadIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Head: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Html || ᴛ2 == a.Br: {
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }}

    Ꮡp.parseImpliedToken(StartTagToken, a.Body, a.Body.String());
    p.framesetOK = true;
    if (p.tok.Type == ErrorToken) {
        return true;
    }
    return false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void copyAttributes(ref Node dst, Token src) {
    if (len(src.Attr) == 0) {
        return;
    }
    var attr = new map<@string, @string>{};
    foreach (var (_, t) in range(dst.Attr)) {
        attr[t.Key] = t.Val;
    }
    foreach (var (_, t) in range(src.Attr)) {
        var (_, ok) = attr[t.Key, ꟷ]; if (!ok) {
            dst.Attr = append(dst.Attr, t);
            attr[t.Key] = t.Val;
        }
    }
}

internal static bool inBodyIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        @string d = p.tok.Data;
        {
            var n = p.oe.top();
            switch (n.DataAtom) {
            case var ᴛ2 when ᴛ2 == a.Pre || ᴛ2 == a.Listing: {
                if (n.FirstChild == nil) {
                    if (d != ""u8 && d[0] == '\r') {
                        d = d[1..];
                    }
                    if (d != ""u8 && d[0] == '\n') {
                        d = d[1..];
                    }
                }
                break;
            }}
        }

        d = strings.Replace(d, "\x00", "", -1);
        if (d == ""u8) {
            return true;
        }
        p.reconstructActiveFormattingElements();
        p.addText(d);
        if (p.framesetOK && strings.TrimLeft(d, whitespace) != ""u8) {
            p.framesetOK = false;
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            if (p.oe.contains(a.Template)) {
                return true;
            }
            copyAttributes(ref (p.oe[0]).DerefOrNull(), p.tok);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Base || ᴛ2 == a.Basefont || ᴛ2 == a.Bgsound || ᴛ2 == a.Link || ᴛ2 == a.Meta || ᴛ2 == a.Noframes || ᴛ2 == a.Script || ᴛ2 == a.Style || ᴛ2 == a.Template || ᴛ2 == a.Title: {
            return inHeadIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Body: {
            if (p.oe.contains(a.Template)) {
                return true;
            }
            if (len(p.oe) >= 2) {
                var body = p.oe[1];
                if (body.Type == ElementNode && body.DataAtom == a.Body) {
                    p.framesetOK = false;
                    copyAttributes(ref (body).DerefOrNull(), p.tok);
                }
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Frameset: {
            if (!p.framesetOK || len(p.oe) < 2 || p.oe[1].DataAtom != a.Body) {
                return true;
            }
            var body = p.oe[1];
            if (body.Parent != nil) {
                body.Parent.RemoveChild(body);
            }
            p.oe = p.oe[..1];
            p.addElement();
            p.im = inFramesetIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Address || ᴛ2 == a.Article || ᴛ2 == a.Aside || ᴛ2 == a.Blockquote || ᴛ2 == a.Center || ᴛ2 == a.Details || ᴛ2 == a.Dialog || ᴛ2 == a.Dir || ᴛ2 == a.Div || ᴛ2 == a.Dl || ᴛ2 == a.Fieldset || ᴛ2 == a.Figcaption || ᴛ2 == a.Figure || ᴛ2 == a.Footer || ᴛ2 == a.Header || ᴛ2 == a.Hgroup || ᴛ2 == a.Main || ᴛ2 == a.Menu || ᴛ2 == a.Nav || ᴛ2 == a.Ol || ᴛ2 == a.P || ᴛ2 == a.Search || ᴛ2 == a.Section || ᴛ2 == a.Summary || ᴛ2 == a.Ul: {
            p.popUntil(buttonScope, a.P);
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.H1 || ᴛ2 == a.H2 || ᴛ2 == a.H3 || ᴛ2 == a.H4 || ᴛ2 == a.H5 || ᴛ2 == a.H6: {
            p.popUntil(buttonScope, a.P);
            {
                var n = p.top();
                switch (n.DataAtom) {
                case var ᴛ3 when ᴛ3 == a.H1 || ᴛ3 == a.H2 || ᴛ3 == a.H3 || ᴛ3 == a.H4 || ᴛ3 == a.H5 || ᴛ3 == a.H6: {
                    p.oe.pop();
                    break;
                }}
            }

            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Pre || ᴛ2 == a.Listing: {
            p.popUntil(buttonScope, a.P);
            p.addElement();
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Form: {
            if (p.form != nil && !p.oe.contains(a.Template)) {
                return true;
            }
            p.popUntil(buttonScope, a.P);
            p.addElement();
            if (!p.oe.contains(a.Template)) {
                p.form = p.top();
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Li: {
            p.framesetOK = false;
            for (nint i = len(p.oe) - 1; i >= 0; i--) {
                var node = p.oe[i];
                switch (node.DataAtom) {
                case var ᴛ3 when ᴛ3 == a.Li: {
                    p.oe = p.oe.slice(0, i);
                    break;
                }
                case var ᴛ3 when ᴛ3 == a.Address || ᴛ3 == a.Div || ᴛ3 == a.P: {
                    continue;
                    break;
                }
                default: {
                    if (!isSpecialElement(ref (node).DerefOrNull())) {
                        continue;
                    }
                    break;
                }}

                break;
            }
            p.popUntil(buttonScope, a.P);
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Dd || ᴛ2 == a.Dt: {
            p.framesetOK = false;
            for (nint i = len(p.oe) - 1; i >= 0; i--) {
                var node = p.oe[i];
                switch (node.DataAtom) {
                case var ᴛ3 when ᴛ3 == a.Dd || ᴛ3 == a.Dt: {
                    p.oe = p.oe.slice(0, i);
                    break;
                }
                case var ᴛ3 when ᴛ3 == a.Address || ᴛ3 == a.Div || ᴛ3 == a.P: {
                    continue;
                    break;
                }
                default: {
                    if (!isSpecialElement(ref (node).DerefOrNull())) {
                        continue;
                    }
                    break;
                }}

                break;
            }
            p.popUntil(buttonScope, a.P);
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Plaintext: {
            p.popUntil(buttonScope, a.P);
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Button: {
            if (p.elementInScope(defaultScope, a.Button)) {
                p.generateImpliedEndTags();
                p.popUntil(defaultScope, a.Button);
            }
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.A: {
            for (nint i = len(p.afe) - 1; i >= 0 && p.afe[i].Type != scopeMarkerNode; i--) {
                var n = p.afe[i]; if (n.Type == ElementNode && n.DataAtom == a.A) {
                    p.inBodyEndTagFormatting(a.A, "a");
                    p.oe.remove(n);
                    p.afe.remove(n);
                    break;
                }
            }
            p.reconstructActiveFormattingElements();
            p.addFormattingElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.B || ᴛ2 == a.Big || ᴛ2 == a.Code || ᴛ2 == a.Em || ᴛ2 == a.Font || ᴛ2 == a.I || ᴛ2 == a.S || ᴛ2 == a.Small || ᴛ2 == a.Strike || ᴛ2 == a.Strong || ᴛ2 == a.Tt || ᴛ2 == a.U: {
            p.reconstructActiveFormattingElements();
            p.addFormattingElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Nobr: {
            p.reconstructActiveFormattingElements();
            if (p.elementInScope(defaultScope, a.Nobr)) {
                p.inBodyEndTagFormatting(a.Nobr, "nobr");
                p.reconstructActiveFormattingElements();
            }
            p.addFormattingElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Applet || ᴛ2 == a.Marquee || ᴛ2 == a.Object: {
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.afe = append(p.afe, ᏑscopeMarker);
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (!p.quirks) {
                p.popUntil(buttonScope, a.P);
            }
            p.addElement();
            p.framesetOK = false;
            p.im = inTableIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Area || ᴛ2 == a.Br || ᴛ2 == a.Embed || ᴛ2 == a.Img || ᴛ2 == a.Keygen || ᴛ2 == a.Wbr: {
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Input: {
            if (p.fragment && p.context.DataAtom == a.Select) {
                return true;
            }
            p.popUntil(defaultScope, a.Select);
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            if (p.tok.DataAtom == a.Input) {
                foreach (var (_, t) in range(p.tok.Attr)) {
                    if (t.Key == "type"u8) {
                        if (strings.EqualFold(t.Val, "hidden")) {
                            return true;
                        }
                    }
                }
            }
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Param || ᴛ2 == a.Source || ᴛ2 == a.Track: {
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Hr: {
            if (p.elementInScope(buttonScope, a.P)) {
                p.generateImpliedEndTags("p");
                p.popUntil(defaultScope, a.P);
            }
            if (p.elementInScope(defaultScope, a.Select)) {
                p.generateImpliedEndTags();
            }
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            p.framesetOK = false;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Image: {
            p.tok.DataAtom = a.Img;
            p.tok.Data = a.Img.String();
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Textarea: {
            p.addElement();
            p.setOriginalIM();
            p.framesetOK = false;
            p.im = textIM;
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Xmp: {
            p.popUntil(buttonScope, a.P);
            p.reconstructActiveFormattingElements();
            p.framesetOK = false;
            p.parseGenericRawTextElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Iframe: {
            p.framesetOK = false;
            p.parseGenericRawTextElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Noembed: {
            p.parseGenericRawTextElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Noscript: {
            if (p.scripting) {
                p.parseGenericRawTextElement();
                return true;
            }
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.tokenizer.NextIsNotRawText();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Select: {
            if (p.fragment && p.context.DataAtom == a.Select) {
                return true;
            } else if (p.popUntil(defaultScope, a.Select)) {
                return true;
            }
            p.reconstructActiveFormattingElements();
            p.addElement();
            p.framesetOK = false;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Option: {
            if (p.elementInScope(defaultScope, a.Select)) {
                p.generateImpliedEndTags("optgroup");
            } else if (p.top().DataAtom == a.Option) {
                p.oe.pop();
            }
            p.reconstructActiveFormattingElements();
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Optgroup: {
            if (p.elementInScope(defaultScope, a.Select)) {
                p.generateImpliedEndTags();
            } else if (p.top().DataAtom == a.Option) {
                p.oe.pop();
            }
            p.reconstructActiveFormattingElements();
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Rb || ᴛ2 == a.Rtc: {
            if (p.elementInScope(defaultScope, a.Ruby)) {
                p.generateImpliedEndTags();
            }
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Rp || ᴛ2 == a.Rt: {
            if (p.elementInScope(defaultScope, a.Ruby)) {
                p.generateImpliedEndTags("rtc");
            }
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Math || ᴛ2 == a.Svg: {
            p.reconstructActiveFormattingElements();
            if (p.tok.DataAtom == a.Math) {
                adjustAttributeNames(p.tok.Attr, mathMLAttributeAdjustments);
            } else {
                adjustAttributeNames(p.tok.Attr, svgAttributeAdjustments);
            }
            adjustForeignAttributes(p.tok.Attr);
            p.addElement();
            p.top().Namespace = p.tok.Data;
            if (p.hasSelfClosingToken) {
                p.oe.pop();
                p.acknowledgeSelfClosingTag();
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Frame || ᴛ2 == a.Head || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Th || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            break;
        }
        default: {
            p.reconstructActiveFormattingElements();
            p.addElement();
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Body: {
            if (p.elementInScope(defaultScope, a.Body)) {
                p.im = afterBodyIM;
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Html: {
            if (p.elementInScope(defaultScope, a.Body)) {
                Ꮡp.parseImpliedToken(EndTagToken, a.Body, a.Body.String());
                return false;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Address || ᴛ2 == a.Article || ᴛ2 == a.Aside || ᴛ2 == a.Blockquote || ᴛ2 == a.Button || ᴛ2 == a.Center || ᴛ2 == a.Details || ᴛ2 == a.Dialog || ᴛ2 == a.Dir || ᴛ2 == a.Div || ᴛ2 == a.Dl || ᴛ2 == a.Fieldset || ᴛ2 == a.Figcaption || ᴛ2 == a.Figure || ᴛ2 == a.Footer || ᴛ2 == a.Header || ᴛ2 == a.Hgroup || ᴛ2 == a.Listing || ᴛ2 == a.Main || ᴛ2 == a.Menu || ᴛ2 == a.Nav || ᴛ2 == a.Ol || ᴛ2 == a.Pre || ᴛ2 == a.Search || ᴛ2 == a.Section || ᴛ2 == a.Select || ᴛ2 == a.Summary || ᴛ2 == a.Ul: {
            if (!p.elementInScope(defaultScope, p.tok.DataAtom)) {
                return true;
            }
            p.generateImpliedEndTags();
            p.popUntil(defaultScope, p.tok.DataAtom);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Form: {
            if (p.oe.contains(a.Template)) {
                nint i = p.indexOfElementInScope(defaultScope, a.Form);
                if (i == -1) {
                    return true;
                }
                p.generateImpliedEndTags();
                if (p.oe[i].DataAtom != a.Form) {
                    return true;
                }
                p.popUntil(defaultScope, a.Form);
            } else {
                var node = p.form;
                p.form = default;
                nint i = p.indexOfElementInScope(defaultScope, a.Form);
                if (node == nil || i == -1 || p.oe[i] != node) {
                    return true;
                }
                p.generateImpliedEndTags();
                p.oe.remove(node);
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.P: {
            if (!p.elementInScope(buttonScope, a.P)) {
                Ꮡp.parseImpliedToken(StartTagToken, a.P, a.P.String());
            }
            p.popUntil(buttonScope, a.P);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Li: {
            p.popUntil(listItemScope, a.Li);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Dd || ᴛ2 == a.Dt: {
            p.popUntil(defaultScope, p.tok.DataAtom);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.H1 || ᴛ2 == a.H2 || ᴛ2 == a.H3 || ᴛ2 == a.H4 || ᴛ2 == a.H5 || ᴛ2 == a.H6: {
            p.popUntil(defaultScope, a.H1, a.H2, a.H3, a.H4, a.H5, a.H6);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.A || ᴛ2 == a.B || ᴛ2 == a.Big || ᴛ2 == a.Code || ᴛ2 == a.Em || ᴛ2 == a.Font || ᴛ2 == a.I || ᴛ2 == a.Nobr || ᴛ2 == a.S || ᴛ2 == a.Small || ᴛ2 == a.Strike || ᴛ2 == a.Strong || ᴛ2 == a.Tt || ᴛ2 == a.U: {
            p.inBodyEndTagFormatting(p.tok.DataAtom, p.tok.Data);
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Applet || ᴛ2 == a.Marquee || ᴛ2 == a.Object: {
            if (p.popUntil(defaultScope, p.tok.DataAtom)) {
                p.clearActiveFormattingElements();
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Br: {
            p.tok.Type = StartTagToken;
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }
        default: {
            p.inBodyEndTagOther(p.tok.DataAtom, p.tok.Data);
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        break;
    }
    case var ᴛ when ᴛ == ErrorToken: {
        if (len(p.templateStack) > 0) {
            p.im = inTemplateIM;
            return false;
        }
        foreach (var (_, e) in range<ж<Node>>(p.oe)) {
            switch (e.DataAtom) {
            case var ᴛ2 when ᴛ2 == a.Dd || ᴛ2 == a.Dt || ᴛ2 == a.Li || ᴛ2 == a.Optgroup || ᴛ2 == a.Option || ᴛ2 == a.P || ᴛ2 == a.Rb || ᴛ2 == a.Rp || ᴛ2 == a.Rt || ᴛ2 == a.Rtc || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Th || ᴛ2 == a.Thead || ᴛ2 == a.Tr || ᴛ2 == a.Body || ᴛ2 == a.Html: {
                break;
            }
            default: {
                return true;
            }}

        }
        break;
    }}

    return true;
}

internal static void inBodyEndTagFormatting⁔(/*this*/ ref parser p, a.Atom tagAtom, @string tagName) {
    var current = p.oe.top(); if (current.Data == tagName && p.afe.index(current) == -1) {
        p.oe.pop();
        return;
    }

    for (nint i = 0; i < 8; i++) {
        ж<Node> formattingElement = default;
        for (nint jΔ1 = len(p.afe) - 1; jΔ1 >= 0; jΔ1--) {
            if (p.afe[jΔ1].Type == scopeMarkerNode) {
                break;
            }
            if (p.afe[jΔ1].DataAtom == tagAtom) {
                formattingElement = p.afe[jΔ1];
                break;
            }
        }
        if (formattingElement == nil) {
            p.inBodyEndTagOther(tagAtom, tagName);
            return;
        }

        nint feIndex = p.oe.index(formattingElement);
        if (feIndex == -1) {
            p.afe.remove(formattingElement);
            return;
        }
        if (!p.elementInScope(defaultScope, tagAtom)) {
            return;
        }

        ж<Node> furthestBlock = default;
        foreach (var (_, e) in range<ж<Node>>(p.oe.slice(feIndex))) {
            if (isSpecialElement(ref (e).DerefOrNull())) {
                furthestBlock = e;
                break;
            }
        }
        if (furthestBlock == nil) {
            var e = p.oe.pop();
            while (e != formattingElement) {
                e = p.oe.pop();
            }
            p.afe.remove(e);
            return;
        }

        var commonAncestor = p.oe[feIndex - 1];
        nint bookmark = p.afe.index(formattingElement);

        var lastNode = furthestBlock;
        var node = furthestBlock;
        nint x = p.oe.index(node);
        nint j = 0;
        for (;;) {
            j++;
            x--;
            node = p.oe[x];
            if (node == formattingElement) {
                break;
            }
            nint ni = p.afe.index(node); if (j > 3 && ni > -1) {
                p.afe.remove(node);
                if (ni <= bookmark) {
                    bookmark--;
                }
                continue;
            }
            if (p.afe.index(node) == -1) {
                p.oe.remove(node);
                continue;
            }
            var cloneΔ1 = node.clone();
            var evalᴛ1 = p.afe.index(node);
            p.afe[evalᴛ1] = cloneΔ1;
            var evalᴛ2 = p.oe.index(node);
            p.oe[evalᴛ2] = cloneΔ1;
            node = cloneΔ1;
            if (lastNode == furthestBlock) {
                bookmark = p.afe.index(node) + 1;
            }
            if (lastNode.Parent != nil) {
                lastNode.Parent.RemoveChild(lastNode);
            }
            node.AppendChild(lastNode);
            lastNode = node;
        }

        if (lastNode.Parent != nil) {
            lastNode.Parent.RemoveChild(lastNode);
        }
        switch (commonAncestor.DataAtom) {
        case var ᴛ when ᴛ == a.Table || ᴛ == a.Tbody || ᴛ == a.Tfoot || ᴛ == a.Thead || ᴛ == a.Tr: {
            p.fosterParent(lastNode);
            break;
        }
        default: {
            commonAncestor.AppendChild(lastNode);
            break;
        }}

        var clone = formattingElement.clone();
        reparentChildren(clone, furthestBlock);
        furthestBlock.AppendChild(clone);

        nint oldLoc = p.afe.index(formattingElement); if (oldLoc != -1 && oldLoc < bookmark) {
            bookmark--;
        }
        p.afe.remove(formattingElement);
        p.afe.insert(bookmark, clone);

        p.oe.remove(formattingElement);
        p.oe.insert(p.oe.index(furthestBlock) + 1, clone);
    }
}

internal static void inBodyEndTagOther⁔(/*this*/ ref parser p, a.Atom tagAtom, @string tagName) {
    for (nint i = len(p.oe) - 1; i >= 0; i--) {
        if (p.oe[i].Namespace == ""u8 && (p.oe[i].DataAtom == tagAtom) && ((tagAtom != 0) || (p.oe[i].Data == tagName))) {
            p.oe = p.oe.slice(0, i);
            break;
        }
        if (isSpecialElement(ref (p.oe[i]).DerefOrNull())) {
            break;
        }
    }
}

internal static bool textIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == ErrorToken: {
        p.oe.pop();
        break;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string d = p.tok.Data;
        var n = p.oe.top(); if (n.DataAtom == a.Textarea && n.FirstChild == nil) {
            if (d != ""u8 && d[0] == '\r') {
                d = d[1..];
            }
            if (d != ""u8 && d[0] == '\n') {
                d = d[1..];
            }
        }
        if (d == ""u8) {
            return true;
        }
        p.addText(d);
        return true;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        p.oe.pop();
        break;
    }}

    p.im = p.originalIM;
    p.originalIM = default;
    return p.tok.Type == EndTagToken;
}

internal static bool inTableIM(ж<parser> Ꮡp) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        p.tok.Data = strings.Replace(p.tok.Data, "\x00", "", -1);
        switch (p.oe.top().DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Table || ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            if (strings.Trim(p.tok.Data, whitespace) == ""u8) {
                p.addText(p.tok.Data);
                return true;
            }
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Caption: {
            p.clearStackToContext(tableScope);
            p.afe = append(p.afe, ᏑscopeMarker);
            p.addElement();
            p.im = inCaptionIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Colgroup: {
            p.clearStackToContext(tableScope);
            p.addElement();
            p.im = inColumnGroupIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Col: {
            Ꮡp.parseImpliedToken(StartTagToken, a.Colgroup, a.Colgroup.String());
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead: {
            p.clearStackToContext(tableScope);
            p.addElement();
            p.im = inTableBodyIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Td || ᴛ2 == a.Th || ᴛ2 == a.Tr: {
            Ꮡp.parseImpliedToken(StartTagToken, a.Tbody, a.Tbody.String());
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (p.popUntil(tableScope, a.Table)) {
                p.resetInsertionMode();
                return false;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Style || ᴛ2 == a.Script || ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Input: {
            foreach (var (_, t) in range(p.tok.Attr)) {
                if (t.Key == "type"u8 && strings.EqualFold(t.Val, "hidden")) {
                    p.addElement();
                    p.oe.pop();
                    return true;
                }
            }
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Form: {
            if (p.oe.contains(a.Template) || p.form != nil) {
                return true;
            }
            p.addElement();
            p.form = p.oe.pop();
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (p.popUntil(tableScope, a.Table)) {
                p.resetInsertionMode();
                return true;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Html || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Th || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }
    case var ᴛ when ᴛ == ErrorToken: {
        return inBodyIM(Ꮡp);
    }}

    p.fosterParenting = true;
    defer([GoFunc("inTableIM.func1")] () => {
        Ꮡp.Value.fosterParenting = false;
    }, ref ᒐ);

    return inBodyIM(Ꮡp);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool inCaptionIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            if (!p.popUntil(tableScope, a.Caption)) {
                return true;
            }
            p.clearActiveFormattingElements();
            p.im = inTableIM;
            return false;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Caption: {
            if (p.popUntil(tableScope, a.Caption)) {
                p.clearActiveFormattingElements();
                p.im = inTableIM;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (!p.popUntil(tableScope, a.Caption)) {
                return true;
            }
            p.clearActiveFormattingElements();
            p.im = inTableIM;
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Html || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Th || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            return true;
        }}

        break;
    }}

    return inBodyIM(Ꮡp);
}

internal static bool inColumnGroupIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) < len(p.tok.Data)) {
            p.addText(p.tok.Data.slice(0, len(p.tok.Data) - len(s)));
            if (s == ""u8) {
                return true;
            }
            p.tok.Data = s;
        }
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return true;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Col: {
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Colgroup: {
            if (p.oe.top().DataAtom == a.Colgroup) {
                p.oe.pop();
                p.im = inTableIM;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Col: {
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == ErrorToken: {
        return inBodyIM(Ꮡp);
    }}

    if (p.oe.top().DataAtom != a.Colgroup) {
        return true;
    }
    p.oe.pop();
    p.im = inTableIM;
    return false;
}

internal static bool inTableBodyIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Tr: {
            p.clearStackToContext(tableBodyScope);
            p.addElement();
            p.im = inRowIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Td || ᴛ2 == a.Th: {
            Ꮡp.parseImpliedToken(StartTagToken, a.Tr, a.Tr.String());
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead: {
            if (p.popUntil(tableScope, a.Tbody, a.Thead, a.Tfoot)) {
                p.im = inTableIM;
                return false;
            }
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead: {
            if (p.elementInScope(tableScope, p.tok.DataAtom)) {
                p.clearStackToContext(tableBodyScope);
                p.oe.pop();
                p.im = inTableIM;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (p.popUntil(tableScope, a.Tbody, a.Thead, a.Tfoot)) {
                p.im = inTableIM;
                return false;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Html || ᴛ2 == a.Td || ᴛ2 == a.Th || ᴛ2 == a.Tr: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }}

    return inTableIM(Ꮡp);
}

internal static bool inRowIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Td || ᴛ2 == a.Th: {
            p.clearStackToContext(tableRowScope);
            p.addElement();
            p.afe = append(p.afe, ᏑscopeMarker);
            p.im = inCellIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            if (p.elementInScope(tableScope, a.Tr)) {
                p.clearStackToContext(tableRowScope);
                p.oe.pop();
                p.im = inTableBodyIM;
                return false;
            }
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Tr: {
            if (p.elementInScope(tableScope, a.Tr)) {
                p.clearStackToContext(tableRowScope);
                p.oe.pop();
                p.im = inTableBodyIM;
                return true;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Table: {
            if (p.elementInScope(tableScope, a.Tr)) {
                p.clearStackToContext(tableRowScope);
                p.oe.pop();
                p.im = inTableBodyIM;
                return false;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead: {
            if (p.elementInScope(tableScope, p.tok.DataAtom) && p.elementInScope(tableScope, a.Tr)) {
                p.clearStackToContext(tableRowScope);
                p.oe.pop();
                p.im = inTableBodyIM;
                return false;
            }
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Html || ᴛ2 == a.Td || ᴛ2 == a.Th: {
            return true;
        }}

        break;
    }}

    return inTableIM(Ꮡp);
}

internal static bool inCellIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Tbody || ᴛ2 == a.Td || ᴛ2 == a.Tfoot || ᴛ2 == a.Th || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            if (p.popUntil(tableScope, a.Td, a.Th)) {
                p.clearActiveFormattingElements();
                p.im = inRowIM;
                return false;
            }
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Td || ᴛ2 == a.Th: {
            if (!p.popUntil(tableScope, p.tok.DataAtom)) {
                return true;
            }
            p.clearActiveFormattingElements();
            p.im = inRowIM;
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Body || ᴛ2 == a.Caption || ᴛ2 == a.Col || ᴛ2 == a.Colgroup || ᴛ2 == a.Html: {
            return true;
        }
        case var ᴛ2 when ᴛ2 == a.Table || ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead || ᴛ2 == a.Tr: {
            if (!p.elementInScope(tableScope, p.tok.DataAtom)) {
                return true;
            }
            if (p.popUntil(tableScope, a.Td, a.Th)) {
                p.clearActiveFormattingElements();
            }
            p.im = inRowIM;
            return false;
        }}

        break;
    }}

    return inBodyIM(Ꮡp);
}

internal static bool inTemplateIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken || ᴛ == CommentToken || ᴛ == DoctypeToken: {
        return inBodyIM(Ꮡp);
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Base || ᴛ2 == a.Basefont || ᴛ2 == a.Bgsound || ᴛ2 == a.Link || ᴛ2 == a.Meta || ᴛ2 == a.Noframes || ᴛ2 == a.Script || ᴛ2 == a.Style || ᴛ2 == a.Template || ᴛ2 == a.Title: {
            return inHeadIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Caption || ᴛ2 == a.Colgroup || ᴛ2 == a.Tbody || ᴛ2 == a.Tfoot || ᴛ2 == a.Thead: {
            p.templateStack.pop();
            p.templateStack = append(p.templateStack, new insertionMode(inTableIM));
            p.im = inTableIM;
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Col: {
            p.templateStack.pop();
            p.templateStack = append(p.templateStack, new insertionMode(inColumnGroupIM));
            p.im = inColumnGroupIM;
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Tr: {
            p.templateStack.pop();
            p.templateStack = append(p.templateStack, new insertionMode(inTableBodyIM));
            p.im = inTableBodyIM;
            return false;
        }
        case var ᴛ2 when ᴛ2 == a.Td || ᴛ2 == a.Th: {
            p.templateStack.pop();
            p.templateStack = append(p.templateStack, new insertionMode(inRowIM));
            p.im = inRowIM;
            return false;
        }
        default: {
            p.templateStack.pop();
            p.templateStack = append(p.templateStack, new insertionMode(inBodyIM));
            p.im = inBodyIM;
            return false;
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Template: {
            return inHeadIM(Ꮡp);
        }
        default: {
            return true;
        }}

        break;
    }
    case var ᴛ when ᴛ == ErrorToken: {
        if (!p.oe.contains(a.Template)) {
            return true;
        }
        p.generateImpliedEndTags();
        for (nint i = len(p.oe) - 1; i >= 0; i--) {
            var n = p.oe[i]; if (n.Namespace == ""u8 && n.DataAtom == a.Template) {
                p.oe = p.oe.slice(0, i);
                break;
            }
        }
        p.clearActiveFormattingElements();
        p.templateStack.pop();
        p.resetInsertionMode();
        return false;
    }}

    return false;
}

internal static bool afterBodyIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == ErrorToken: {
        return true;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) == 0) {
            return inBodyIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        if (p.tok.DataAtom == a.Html) {
            return inBodyIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        if (p.tok.DataAtom == a.Html) {
            if (!p.fragment) {
                p.im = afterAfterBodyIM;
            }
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        if (len(p.oe) < 1 || p.oe[0].DataAtom != a.Html) {
            throw panic("html: bad parser state: <html> element not found, in the after-body insertion mode");
        }
        p.oe[0].AppendChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }}

    p.im = inBodyIM;
    return false;
}

internal static bool inFramesetIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        break;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.Map([GoFunc("inFramesetIM.func1")] (rune c) => {
            switch (c) {
            case ' ' or '\t' or '\n' or '\f' or '\r': {
                return c;
            }}

            return -1;
        }, p.tok.Data);
        if (s != ""u8) {
            p.addText(s);
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Frameset: {
            p.addElement();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Frame: {
            p.addElement();
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
            break;
        }
        case var ᴛ2 when ᴛ2 == a.Noframes: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Frameset: {
            if (p.oe.top().DataAtom != a.Html) {
                p.oe.pop();
                if (p.oe.top().DataAtom != a.Frameset) {
                    p.im = afterFramesetIM;
                    return true;
                }
            }
            break;
        }}

        break;
    }
    default: {
        break;
    }}

    return true;
}

internal static bool afterFramesetIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        break;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.Map([GoFunc("afterFramesetIM.func1")] (rune c) => {
            switch (c) {
            case ' ' or '\t' or '\n' or '\f' or '\r': {
                return c;
            }}

            return -1;
        }, p.tok.Data);
        if (s != ""u8) {
            p.addText(s);
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Noframes: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            p.im = afterAfterFramesetIM;
            return true;
        }}

        break;
    }
    default: {
        break;
    }}

    return true;
}

internal static bool afterAfterBodyIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == ErrorToken: {
        return true;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.TrimLeft(p.tok.Data, whitespace);
        if (len(s) == 0) {
            return inBodyIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        if (p.tok.DataAtom == a.Html) {
            return inBodyIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.doc.AppendChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        return true;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return inBodyIM(Ꮡp);
    }}

    p.im = inBodyIM;
    return false;
}

internal static bool afterAfterFramesetIM(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == CommentToken: {
        p.doc.AppendChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        break;
    }
    case var ᴛ when ᴛ == TextToken: {
        @string s = strings.Map([GoFunc("afterAfterFramesetIM.func1")] (rune c) => {
            switch (c) {
            case ' ' or '\t' or '\n' or '\f' or '\r': {
                return c;
            }}

            return -1;
        }, p.tok.Data);
        if (s != ""u8) {
            p.tok.Data = s;
            return inBodyIM(Ꮡp);
        }
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        switch (p.tok.DataAtom) {
        case var ᴛ2 when ᴛ2 == a.Html: {
            return inBodyIM(Ꮡp);
        }
        case var ᴛ2 when ᴛ2 == a.Noframes: {
            return inHeadIM(Ꮡp);
        }}

        break;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return inBodyIM(Ꮡp);
    }
    default: {
        break;
    }}

    return true;
}

internal static bool ignoreTheRemainingTokens(ж<parser> p) {
    return true;
}

internal static readonly @string whitespaceOrNUL = " \t\r\n\f\x00";

internal static bool parseForeignContent(ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    switch (p.tok.Type) {
    case var ᴛ when ᴛ == TextToken: {
        if (p.framesetOK) {
            p.framesetOK = strings.TrimLeft(p.tok.Data, whitespaceOrNUL) == ""u8;
        }
        p.tok.Data = strings.Replace(p.tok.Data, "\x00", "\ufffd", -1);
        p.addText(p.tok.Data);
        break;
    }
    case var ᴛ when ᴛ == CommentToken: {
        p.addChild(Ꮡ(new Node(
            Type: CommentNode,
            Data: p.tok.Data
        )));
        break;
    }
    case var ᴛ when ᴛ == StartTagToken: {
        var b = breakout[p.tok.Data];
        if (p.tok.DataAtom == a.Font) {
loop:
            foreach (var (_, attr) in range(p.tok.Attr)) {
                var exprᴛ2 = attr.Key;
                switch (ᐧ) {
                case {} when exprᴛ2 == "color"u8 || exprᴛ2 == "face"u8 || exprᴛ2 == "size"u8: {
                    b = true;
                    goto break_loop;
                    break;
                }}

continue_loop:;
            }
break_loop:;
        }
        if (b) {
            for (nint i = len(p.oe) - 1; i >= 0; i--) {
                var n = p.oe[i];
                if (n.Namespace == ""u8 || htmlIntegrationPoint(ref (n).DerefOrNull()) || mathMLTextIntegrationPoint(ref (n).DerefOrNull())) {
                    p.oe = p.oe.slice(0, i + 1);
                    break;
                }
            }
            return p.im(Ꮡp);
        }
        var current = p.adjustedCurrentNode();
        var exprᴛ3 = current.Namespace;
        switch (ᐧ) {
        case {} when exprᴛ3 == "math"u8: {
            adjustAttributeNames(p.tok.Attr, mathMLAttributeAdjustments);
            break;
        }
        case {} when exprᴛ3 == "svg"u8: {
            @string x = svgTagNameAdjustments[p.tok.Data]; if (x != ""u8) {
                p.tok.DataAtom = a.Lookup(slice<byte>(x));
                p.tok.Data = x;
            }
            adjustAttributeNames(p.tok.Attr, svgAttributeAdjustments);
            break;
        }
        default: {
            throw panic("html: bad parser state: unexpected namespace");
            break;
        }}

        adjustForeignAttributes(p.tok.Attr);
        @string @namespace = current.Namespace;
        p.addElement();
        p.top().Namespace = @namespace;
        if (@namespace != ""u8) {
            p.tokenizer.NextIsNotRawText();
        }
        if (p.hasSelfClosingToken) {
            p.oe.pop();
            p.acknowledgeSelfClosingTag();
        }
        break;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        if (strings.EqualFold(p.oe[len(p.oe) - 1].Data, p.tok.Data)) {
            p.oe = p.oe.slice(0, len(p.oe) - 1);
            return true;
        }
        for (nint i = len(p.oe) - 1; i >= 0; i--) {
            if (strings.EqualFold(p.oe[i].Data, p.tok.Data)) {
                p.oe = p.oe.slice(0, i);
                return true;
            }
            if (i > 0 && p.oe[i - 1].Namespace == ""u8) {
                break;
            }
        }
        return p.im(Ꮡp);
    }
    default: {
        break;
    }}

    return true;
}

internal static ж<Node> adjustedCurrentNode⁔(/*this*/ ref parser p) {
    if (len(p.oe) == 1 && p.fragment && p.context != nil) {
        return p.context;
    }
    return p.oe.top();
}

internal static bool inForeignContent⁔(/*this*/ ref parser p) {
    if (len(p.oe) == 0) {
        return false;
    }
    var n = p.adjustedCurrentNode();
    if (n.Namespace == ""u8) {
        return false;
    }
    if (mathMLTextIntegrationPoint(ref (n).DerefOrNull())) {
        if (p.tok.Type == StartTagToken && p.tok.DataAtom != a.Mglyph && p.tok.DataAtom != a.Malignmark) {
            return false;
        }
        if (p.tok.Type == TextToken) {
            return false;
        }
    }
    if (n.Namespace == "math"u8 && n.DataAtom == a.AnnotationXml && p.tok.Type == StartTagToken && p.tok.DataAtom == a.Svg) {
        return false;
    }
    if (htmlIntegrationPoint(ref (n).DerefOrNull()) && (p.tok.Type == StartTagToken || p.tok.Type == TextToken)) {
        return false;
    }
    if (p.tok.Type == ErrorToken) {
        return false;
    }
    return true;
}

internal static void parseImpliedToken⁔(/*this*/ ж<parser> Ꮡp, TokenType t, a.Atom dataAtom, @string data) {
    ref var p = ref Ꮡp.DerefOrNull();

    var (realToken, selfClosing) = (p.tok, p.hasSelfClosingToken);
    p.tok = new Token(
        Type: t,
        DataAtom: dataAtom,
        Data: data
    );
    p.hasSelfClosingToken = false;
    Ꮡp.parseCurrentToken();
    (p.tok, p.hasSelfClosingToken) = (realToken, selfClosing);
}

internal static void parseCurrentToken⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.tok.Type == SelfClosingTagToken) {
        p.hasSelfClosingToken = true;
        p.tok.Type = StartTagToken;
    }

    var consumed = false;
    while (!consumed) {
        if (p.inForeignContent()) {
            consumed = parseForeignContent(Ꮡp);
        } else {
            consumed = p.im(Ꮡp);
        }
    }

    if (p.hasSelfClosingToken) {
        p.hasSelfClosingToken = false;
    }
}

internal static error /*err*/ parse⁔(/*this*/ ж<parser> Ꮡp) { error err = default; GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    defer([GoFunc("(*parser).parse.func1")] () => {
        var panicErr = recover(); if (panicErr != nil) {
            err = fmt.Errorf("%s"u8, panicErr);
        }
    }, ref ᒐ);
    while (!AreEqual(err, io.EOF)) {
        var n = p.oe.top();
        p.tokenizer.AllowCDATA(n != nil && n.Namespace != ""u8);
        p.tokenizer.Next();
        p.tok = p.tokenizer.Token();
        if (p.tok.Type == ErrorToken) {
            err = p.tokenizer.Err();
            if (err != nil && !AreEqual(err, io.EOF)) {
                goto ᒐdone;
            }
        }
        Ꮡp.parseCurrentToken();
    }
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

public static (ж<Node>, error) Parse(io.Reader r) {
    return ParseWithOptions(r);
}

public static (slice<ж<Node>>, error) ParseFragment(io.Reader r, ж<Node> context) {
    return ParseFragmentWithOptions(r, context);
}

public delegate void ParseOption(ж<parser> p);

public static ParseOption ParseOptionEnableScripting(bool enable) {
    return [GoFunc("ParseOptionEnableScripting.func1")] (ж<parser> p) => {
        p.scripting = enable;
    };
}

public static (ж<Node>, error) ParseWithOptions(io.Reader r, params ꓸꓸꓸParseOption optsʗp) {
    var opts = optsʗp.sslice();

    var p = Ꮡ(new parser(
        tokenizer: NewTokenizer(r),
        doc: Ꮡ(new Node(
            Type: DocumentNode
        )),
        scripting: true,
        framesetOK: true,
        im: new insertionMode(initialIM)
    ));

    foreach (var (_, f) in range(opts)) {
        f(p);
    }

    var err = p.parse(); if (err != nil) {
        return (default, err);
    }
    return (p.doc, default);
}

public static (slice<ж<Node>>, error) ParseFragmentWithOptions(io.Reader r, ж<Node> Ꮡcontext, params ꓸꓸꓸParseOption optsʗp) {
    var opts = optsʗp.sslice();
    ref var context = ref Ꮡcontext.DerefOrNull();

    @string contextTag = "";
    if (Ꮡcontext != nil) {
        if (context.Type != ElementNode) {
            return (default, errors.New("html: ParseFragment of non-element Node"));
        }
        var evalᴛ1 = slice<byte>(context.Data);
        var evalᴛ2 = a.Lookup(evalᴛ1);
        if (context.DataAtom != evalᴛ2) {
            return (default, fmt.Errorf("html: inconsistent Node: DataAtom=%q, Data=%q"u8, context.DataAtom, context.Data));
        }
        contextTag = context.DataAtom.String();
    }
    var p = Ꮡ(new parser(
        doc: Ꮡ(new Node(
            Type: DocumentNode
        )),
        scripting: true,
        fragment: true,
        context: Ꮡcontext
    ));
    if (Ꮡcontext != nil && context.Namespace != ""u8) {
        p.tokenizer = NewTokenizer(r);
    } else {
        p.tokenizer = NewTokenizerFragment(r, contextTag);
    }

    foreach (var (_, f) in range(opts)) {
        f(p);
    }

    var root = Ꮡ(new Node(
        Type: ElementNode,
        DataAtom: a.Html,
        Data: a.Html.String()
    ));
    p.doc.AppendChild(root);
    p.oe = new nodeStack(new ж<Node>[]{root}.slice());
    if (Ꮡcontext != nil && context.DataAtom == a.Template) {
        p.templateStack = append(p.templateStack, new insertionMode(inTemplateIM));
    }
    p.resetInsertionMode();

    for (var n = Ꮡcontext; n != nil; n = n.Parent) {
        if (n.Type == ElementNode && n.DataAtom == a.Form) {
            p.form = n;
            break;
        }
    }

    var err = p.parse(); if (err != nil) {
        return (default, err);
    }

    var parent = p.doc;
    if (Ꮡcontext != nil) {
        parent = root;
    }

    slice<ж<Node>> result = default;
    for (var c = parent.FirstChild; c != nil; ) {
        var next = c.NextSibling;
        parent.RemoveChild(c);
        result = append(result, c);
        c = next;
    }
    return (result, default);
}

} // end html_package
