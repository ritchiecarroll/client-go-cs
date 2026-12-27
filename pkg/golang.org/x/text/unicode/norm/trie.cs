// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

partial class norm_package {

partial struct valueRange {
    internal uint16 value;
    internal byte lo, hi;
}

partial struct sparseBlocks {
    internal slice<valueRange> values;
    internal slice<uint16> offset;
}

[GoLazy] partial class lazyᴛnfcSparse { internal static readonly ж<sparseBlocks> ᏑnfcSparse = new StaticBox<sparseBlocks>(new sparseBlocks(
    values: nfcSparseValues[..],
    offset: nfcSparseOffset[..]
)); }
internal static ref sparseBlocks nfcSparse => ref ((StaticBox<sparseBlocks>)ᏑnfcSparse).ValueSlot;

[GoLazy] partial class lazyᴛnfkcSparse { internal static readonly ж<sparseBlocks> ᏑnfkcSparse = new StaticBox<sparseBlocks>(new sparseBlocks(
    values: nfkcSparseValues[..],
    offset: nfkcSparseOffset[..]
)); }
internal static ref sparseBlocks nfkcSparse => ref ((StaticBox<sparseBlocks>)ᏑnfkcSparse).ValueSlot;

internal static ж<nfcTrie> nfcData;
internal static void initᴛnfcData() { nfcData = newNfcTrie(0); }
internal static ж<nfkcTrie> nfkcData;
internal static void initᴛnfkcData() { nfkcData = newNfkcTrie(0); }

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

} // end norm_package
