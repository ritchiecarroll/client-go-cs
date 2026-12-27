// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using atom = go.golang.org.x.net.html.atom_package;
using go.golang.org.x.net.html;

partial class html_package {

partial struct NodeType /*num:uint32*/;

public static NodeType ErrorNode => /* iota */ 0;
public static NodeType TextNode => 1;
public static NodeType DocumentNode => 2;
public static NodeType ElementNode => 3;
public static NodeType CommentNode => 4;
public static NodeType DoctypeNode => 5;
public static NodeType RawNode => 6;
internal static NodeType scopeMarkerNode => 7;

internal static readonly ж<Node> ᏑscopeMarker = new StaticBox<Node>(new Node(Type: scopeMarkerNode));
internal static ref Node scopeMarker => ref ((StaticBox<Node>)ᏑscopeMarker).ValueSlot;

partial struct Node {
    public ж<Node> Parent, FirstChild, LastChild, PrevSibling, NextSibling;
    public NodeType Type;
    public atom.Atom DataAtom;
    public @string Data;
    public @string Namespace;
    public slice<Attribute> Attr;
}

internal static void InsertBefore⁔(/*this*/ ж<Node> Ꮡn, ж<Node> ᏑnewChild, ж<Node> ᏑoldChild) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var newChild = ref ᏑnewChild.DerefOrNull();
    ref var oldChild = ref ᏑoldChild.DerefOrNull();

    if (newChild.Parent != nil || newChild.PrevSibling != nil || newChild.NextSibling != nil) {
        throw panic("html: InsertBefore called for an attached child Node");
    }
    ж<Node> prev = default, next = default;
    if (ᏑoldChild != nil) {
        (prev, next) = (oldChild.PrevSibling, ᏑoldChild);
    } else {
        prev = n.LastChild;
    }
    if (prev != nil) {
        prev.NextSibling = ᏑnewChild;
    } else {
        n.FirstChild = ᏑnewChild;
    }
    if (next != nil) {
        next.PrevSibling = ᏑnewChild;
    } else {
        n.LastChild = ᏑnewChild;
    }
    newChild.Parent = Ꮡn;
    newChild.PrevSibling = prev;
    newChild.NextSibling = next;
}

internal static void AppendChild⁔(/*this*/ ж<Node> Ꮡn, ж<Node> Ꮡc) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var c = ref Ꮡc.DerefOrNull();

    if (c.Parent != nil || c.PrevSibling != nil || c.NextSibling != nil) {
        throw panic("html: AppendChild called for an attached child Node");
    }
    var last = n.LastChild;
    if (last != nil) {
        last.NextSibling = Ꮡc;
    } else {
        n.FirstChild = Ꮡc;
    }
    n.LastChild = Ꮡc;
    c.Parent = Ꮡn;
    c.PrevSibling = last;
}

internal static void RemoveChild⁔(/*this*/ ж<Node> Ꮡn, ж<Node> Ꮡc) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var c = ref Ꮡc.DerefOrNull();

    if (c.Parent != Ꮡn) {
        throw panic("html: RemoveChild called for a non-child Node");
    }
    if (n.FirstChild == Ꮡc) {
        n.FirstChild = c.NextSibling;
    }
    if (c.NextSibling != nil) {
        c.NextSibling.PrevSibling = c.PrevSibling;
    }
    if (n.LastChild == Ꮡc) {
        n.LastChild = c.PrevSibling;
    }
    if (c.PrevSibling != nil) {
        c.PrevSibling.NextSibling = c.NextSibling;
    }
    c.Parent = default;
    c.PrevSibling = default;
    c.NextSibling = default;
}

internal static void reparentChildren(ж<Node> dst, ж<Node> Ꮡsrc) {
    ref var src = ref Ꮡsrc.DerefOrNull();

    for (;;) {
        var child = src.FirstChild;
        if (child == nil) {
            break;
        }
        Ꮡsrc.RemoveChild(child);
        dst.AppendChild(child);
    }
}

internal static ж<Node> clone⁔(/*this*/ ref Node n) {
    var m = Ꮡ(new Node(
        Type: n.Type,
        DataAtom: n.DataAtom,
        Data: n.Data,
        Attr: new slice<Attribute>(len(n.Attr))
    ));
    copy(m.Attr, n.Attr);
    return m;
}

partial struct nodeStack /*[]ж<Node>*/;

internal static ж<Node> pop⁔(/*this*/ ref nodeStack s) {
    nint i = len(s);
    var n = (s)[i - 1];
    s = (s).slice(0, i - 1);
    return n;
}

internal static ж<Node> top⁔(/*this*/ ref nodeStack s) {
    nint i = len(s); if (i > 0) {
        return (s)[i - 1];
    }
    return default;
}

internal static nint index⁔(/*this*/ ref nodeStack s, ж<Node> n) {
    for (nint i = len(s) - 1; i >= 0; i--) {
        if ((s)[i] == n) {
            return i;
        }
    }
    return -1;
}

internal static bool contains⁔(/*this*/ ref nodeStack s, atom.Atom a) {
    foreach (var (_, n) in range<ж<Node>>(s)) {
        if (n.DataAtom == a && n.Namespace == ""u8) {
            return true;
        }
    }
    return false;
}

internal static void insert⁔(/*this*/ ref nodeStack s, nint i, ж<Node> n) {
    s = append(s, (ж<Node>)(nil));
    copy((s).slice(i + 1), (s).slice(i));
    (s)[i] = n;
}

internal static void remove⁔(/*this*/ ref nodeStack s, ж<Node> n) {
    nint i = s.index(n);
    if (i == -1) {
        return;
    }
    copy((s).slice(i), (s).slice(i + 1));
    nint j = len(s) - 1;
    (s)[j] = default;
    s = (s).slice(0, j);
}

partial struct insertionModeStack /*[]insertionMode*/;

internal static insertionMode /*im*/ pop⁔(/*this*/ ref insertionModeStack s) {
    insertionMode im = default;

    nint i = len(s);
    im = (s)[i - 1];
    s = (s).slice(0, i - 1);
    return im;
}

internal static insertionMode top⁔(/*this*/ ref insertionModeStack s) {
    nint i = len(s); if (i > 0) {
        return (s)[i - 1];
    }
    return default;
}

} // end html_package
