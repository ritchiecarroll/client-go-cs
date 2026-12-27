// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using stdjson = encoding.json_package;
using fmt = fmt_package;
using iter = iter_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using go.github.com.go_openapi.swag;
using go.github.com.go_openapi.swag.jsonutils.adapters;

partial class json_package {

internal static ifaces.OrderedMap _ᴛ3ʗ = new MapSliceжOrderedMap(Ꮡ(new MapSlice(new MapItem[]{}.slice())));

partial struct MapSlice /*[]MapItem*/;

internal static iter.Seq2<@string, any> OrderedItems⁔(/*this*/ MapSlice s) {
    var sʗ1 = s;
    return [GoFunc("MapSlice.OrderedItems.func1")] (Func<@string, any, bool> yield) => {
        foreach (var (_, item) in range<MapItem>(sʗ1)) {
            if (!yield(item.Key, item.Value)) {
                return;
            }
        }
    };
}

internal static void SetOrderedItems⁔(/*this*/ ref MapSlice s, iter.Seq2<@string, any> items) {
    if (items == nil) {
        s = default;

        return;
    }

    ref var m = ref heap<MapSlice>(s, out var Ꮡm);
    if (len(m) > 0) {
        var idx = new map<@string, nint>(len(m));

        foreach (var (i, item) in range<MapItem>(m)) {
            idx[item.Key] = i;
        }

        // for k, v := range items
        var rangeᴛ1 = new golib.RangeFuncState();
        var idxʗ1 = idx;
        items([GoFunc("(*MapSlice).SetOrderedItems-range1")] (@string k, any v) => {
            rangeᴛ1.Enter();
            var (idxΔ1, ok) = idxʗ1[k, ꟷ];
            if (ok) {
                Ꮡm.ValueSlot[idxΔ1].Value = v;

                return rangeᴛ1.Continue();
            }
            Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new MapItem(Key: k, Value: v));
            return rangeᴛ1.Continue();
        });
        rangeᴛ1.Exit();

        s = m;

        return;
    }

    // for k, v := range items
    var rangeᴛ2 = new golib.RangeFuncState();
    items([GoFunc("(*MapSlice).SetOrderedItems-range2")] (@string k, any v) => {
        rangeᴛ2.Enter();
        Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new MapItem(Key: k, Value: v));
        return rangeᴛ2.Continue();
    });
    rangeᴛ2.Exit();

    s = m;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ MapSlice s) {
    return s.OrderedMarshalJSON();
}

internal static (slice<byte>, error) OrderedMarshalJSON⁔(/*this*/ MapSlice s) { GoFrame ᒐ = default; try {
    var (w, redeem) = poolOfWriters.BorrowWithRedeem();
    var redeemʗ1 = redeem;
    defer(redeemʗ1, ref ᒐ);
    w.setBuf();

    s.marshalObject(w, 1);

    return w.BuildBytes();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error UnmarshalJSON⁔(/*this*/ ж<MapSlice> Ꮡs, slice<byte> data) {
    return Ꮡs.OrderedUnmarshalJSON(data);
}

internal static error OrderedUnmarshalJSON⁔(/*this*/ ж<MapSlice> Ꮡs, slice<byte> data) {
    return Ꮡs.orderedUnmarshalJSON(data, defaultMaxNestingDepth);
}

internal static error orderedUnmarshalJSON⁔(/*this*/ ж<MapSlice> Ꮡs, slice<byte> data, nint maxDepth) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    var (l, redeem) = poolOfLexers.BorrowWithRedeem();
    var redeemʗ1 = redeem;
    defer(redeemʗ1, ref ᒐ);

    var redeemBuf = l.setBuf(data);
    var redeemBufʗ1 = redeemBuf;
    defer(redeemBufʗ1, ref ᒐ);

    if (maxDepth > 0) {
        l.maxDepth = maxDepth;
    }

    s.unmarshalObject(l);

    return l.Error();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void marshalObject⁔(/*this*/ MapSlice s, ж<jwriter> Ꮡw, nint depth) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (s == nil) {
        w.RawString("null");

        return;
    }

    if (depth > defaultMaxNestingDepth) {
        w.SetErr(fmt.Errorf("maximum nesting depth of %d exceeded: %w"u8, (nint)(defaultMaxNestingDepth), ErrStdlib));

        return;
    }

    w.RawByte((byte)'{');

    if (len(s) == 0) {
        w.RawByte((byte)'}');

        return;
    }

    s[0].marshalJSON(Ꮡw, depth);

    for (nint i = 1; i < len(s); i++) {
        w.RawByte((byte)',');
        s[i].marshalJSON(Ꮡw, depth);
    }

    w.RawByte((byte)'}');
}

internal static void unmarshalObject⁔(/*this*/ ref MapSlice s, ж<jlexer> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (@in.IsNull()) {
        @in.Skip();

        return;
    }

    @in.Delim((byte)'{');
    if (!@in.Ok()) {
        return;
    }

    var result = new MapSlice(0);

    while (@in.Ok() && !@in.IsDelim((byte)'}')) {
        MapItem mi = default;

        mi.unmarshalKeyValue(Ꮡin);
        result = append(result, mi);
    }

    @in.Delim((byte)'}');

    if (!@in.Ok()) {
        return;
    }

    s = result;
}

partial struct MapItem {
    public @string Key;
    public any Value;
}

internal static void marshalJSON⁔(/*this*/ MapItem s, ж<jwriter> Ꮡw, nint depth) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.String(s.Key);
    w.RawByte((byte)':');

    var (nested, ok) = s.Value._<MapSlice>(ᐧ); if (ok) {
        nested.marshalObject(Ꮡw, depth + 1);

        return;
    }

    var (ᴛ1, ᴛ2) = stdjson.Marshal(s.Value);
    w.Raw(ᴛ1, ᴛ2);
}

internal static void unmarshalKeyValue⁔(/*this*/ ref MapItem s, ж<jlexer> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    @string key = @in.String();
    var value = s.asInterface(Ꮡin);

    if (!@in.Ok()) {
        return;
    }

    s.Key = key;
    s.Value = value;
}

internal static slice<any> unmarshalArray⁔(/*this*/ ref MapItem s, ж<jlexer> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (@in.IsNull()) {
        @in.Skip();

        return default;
    }

    @in.Delim((byte)'[');
    if (!@in.Ok()) {
        return default;
    }

    var ret = new slice<any>(0);

    while (@in.Ok() && !@in.IsDelim((byte)']')) {
        ret = append(ret, s.asInterface(Ꮡin));
    }

    @in.Delim((byte)']');
    if (!@in.Ok()) {
        return default;
    }

    return ret;
}

internal static any asInterface⁔(/*this*/ ref MapItem s, ж<jlexer> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (!@in.Ok()) {
        return default;
    }

    var tok = @in.PeekToken();
    var kind = tok.Kind();

    var matchᴛ1 = false;
    if (kind == tokenString) { matchᴛ1 = true;
        return @in.String();
    }
    if (kind == tokenNumber || kind == tokenFloat) { matchᴛ1 = true;
        return @in.Number();
    }
    if (kind == tokenBool) { matchᴛ1 = true;
        return @in.Bool();
    }
    if (kind == tokenNull) { matchᴛ1 = true;
        @in.Null();

        return default;
    }
    if (kind == tokenDelim) { matchᴛ1 = true;
        switch (tok.Delim()) {
        case (byte)'{': {
            var ret = new MapSlice(0);
            ret.unmarshalObject(Ꮡin);

            if (@in.Ok()) {
                return ret;
            }

            return default;
        }
        case (byte)'[': {
            return s.unmarshalArray(Ꮡin);
        }
        default: {
            @in.SetErr(fmt.Errorf("unexpected delimiter: %v: %w"u8, tok, ErrStdlib));
            return default;
        }}

    }
    else if (kind == tokenUndef) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1) { /* default: */
        if (@in.Ok()) {
            @in.SetErr(fmt.Errorf("unexpected token: %v: %w"u8, tok, ErrStdlib));
        }

        return default;
    }
    return default;

}

} // end json_package
