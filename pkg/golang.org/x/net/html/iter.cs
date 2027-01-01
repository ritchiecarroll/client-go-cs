// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using iter = iter_package;

partial class html_package {

internal static iter.Seq<ж<Node>> Ancestors⁔(/*this*/ ж<Node> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    _ = builtin.nonnil(ref n).Parent;

    return [GoFunc("(*Node).Ancestors.func1")] (Func<ж<Node>, bool> yield) => {
        for (var p = Ꮡn.Value.Parent; p != nil && yield(p); p = p.Parent) {
        }
    };
}

internal static iter.Seq<ж<Node>> ChildNodes⁔(/*this*/ ж<Node> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    _ = builtin.nonnil(ref n).FirstChild;

    return [GoFunc("(*Node).ChildNodes.func1")] (Func<ж<Node>, bool> yield) => {
        for (var c = Ꮡn.Value.FirstChild; c != nil && yield(c); c = c.NextSibling) {
        }
    };
}

internal static iter.Seq<ж<Node>> Descendants⁔(/*this*/ ж<Node> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    _ = builtin.nonnil(ref n).FirstChild;

    return [GoFunc("(*Node).Descendants.func1")] (Func<ж<Node>, bool> yield) => {
        Ꮡn.descendants(yield);
    };
}

internal static bool descendants⁔(/*this*/ ж<Node> Ꮡn, Func<ж<Node>, bool> yield) {
    bool retᴛ1 = default;
    // for c := range n.ChildNodes()
    var seqᴛ1 = Ꮡn.ChildNodes();
    var rangeᴛ1 = new golib.RangeFuncState();
    nint nextᴛ1 = default;
    seqᴛ1([GoFunc("(*Node).descendants-range1")] (ж<Node> c) => {
        rangeᴛ1.Enter();
        if (!yield(c) || !c.descendants(yield)) {
            retᴛ1 = false;
            nextᴛ1 = -1;
            return rangeᴛ1.Break();
        }
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();
    if (nextᴛ1 == -1) {
        return retᴛ1;
    }
    return true;
}

} // end html_package
