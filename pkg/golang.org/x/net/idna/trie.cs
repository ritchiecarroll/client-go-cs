// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

partial class idna_package {

partial struct valueRange {
    internal uint16 value;
    internal byte lo, hi;
}

partial struct sparseBlocks {
    internal slice<valueRange> values;
    internal slice<uint16> offset;
}

[GoLazy] partial class lazyᴛidnaSparse { internal static readonly ж<sparseBlocks> ᏑidnaSparse = new StaticBox<sparseBlocks>(new sparseBlocks(
    values: idnaSparseValues[..],
    offset: idnaSparseOffset[..]
)); }
internal static ref sparseBlocks idnaSparse => ref ((StaticBox<sparseBlocks>)ᏑidnaSparse).ValueSlot;

internal static ж<idnaTrie> trie = Ꮡ(new idnaTrie());

internal static uint16 lookup⁔(/*this*/ ref sparseBlocks t, uint32 n, byte b) {
    var offset = t.offset[n];
    var header = t.values[offset];
    var lo = (uint16)(offset + 1);
    var hi = (uint16)(lo + (uint16)header.lo);
    while (lo < hi) {
        var m = (uint16)(lo + (uint16)(hi - lo) / 2);
        var r = t.values[m];
        if (r.lo <= b && b <= r.hi) {
            return (uint16)(r.value + (uint16)((byte)(b - r.lo)) * header.value);
        }
        if (b < r.lo) {
            hi = m;
        } else {
            lo = (uint16)(m + 1);
        }
    }
    return 0;
}

} // end idna_package
