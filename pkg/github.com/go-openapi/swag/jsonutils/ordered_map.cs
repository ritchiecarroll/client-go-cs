// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using iter = iter_package;
using adapters = go.github.com.go_openapi.swag.jsonutils.adapters_package;
using typeutils = go.github.com.go_openapi.swag.typeutils_package;
using go.github.com.go_openapi.swag;
using go.github.com.go_openapi.swag.jsonutils;
using go.github.com.go_openapi.swag.jsonutils.adapters;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;

partial class jsonutils_package {

partial struct JSONMapSlice /*[]JSONMapItem*/;

internal static iter.Seq2<@string, any> OrderedItems⁔(/*this*/ JSONMapSlice s) {
    var sʗ1 = s;
    return [GoFunc("JSONMapSlice.OrderedItems.func1")] (Func<@string, any, bool> yield) => {
        foreach (var (_, item) in range<JSONMapItem>(sʗ1)) {
            if (!yield(item.Key, item.Value)) {
                return;
            }
        }
    };
}

internal static void SetOrderedItems⁔(/*this*/ ref JSONMapSlice s, iter.Seq2<@string, any> items) {
    if (items == nil) {
        s = default;

        return;
    }

    ref var m = ref heap<JSONMapSlice>(s, out var Ꮡm);
    if (len(m) > 0) {
        var idx = new map<@string, nint>(len(m));

        foreach (var (i, item) in range<JSONMapItem>(m)) {
            idx[item.Key] = i;
        }

        // for k, v := range items
        var rangeᴛ1 = new golib.RangeFuncState();
        var idxʗ1 = idx;
        items([GoFunc("(*JSONMapSlice).SetOrderedItems-range1")] (@string k, any v) => {
            rangeᴛ1.Enter();
            var (idxΔ1, ok) = idxʗ1[k, ꟷ];
            if (ok) {
                Ꮡm.ValueSlot[idxΔ1].Value = v;

                return rangeᴛ1.Continue();
            }

            Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new JSONMapItem(Key: k, Value: v));
            return rangeᴛ1.Continue();
        });
        rangeᴛ1.Exit();

        s = m;

        return;
    }

    // for k, v := range items
    var rangeᴛ2 = new golib.RangeFuncState();
    items([GoFunc("(*JSONMapSlice).SetOrderedItems-range2")] (@string k, any v) => {
        rangeᴛ2.Enter();
        Ꮡm.ValueSlot = append(Ꮡm.ValueSlot, new JSONMapItem(Key: k, Value: v));
        return rangeᴛ2.Continue();
    });
    rangeᴛ2.Exit();

    s = m;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ JSONMapSlice s) { GoFrame ᒐ = default; try {
    var orderedMarshaler = adapters.OrderedMarshalAdapterFor(s);
    defer(orderedMarshaler.Redeem, ref ᒐ);

    return orderedMarshaler.OrderedMarshal(s);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error UnmarshalJSON⁔(/*this*/ ж<JSONMapSlice> Ꮡs, slice<byte> data) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    if (typeutils.IsNil(s)) {
        s = new JSONMapSlice(new JSONMapItem[]{}.slice());
    }

    var orderedUnmarshaler = adapters.OrderedUnmarshalAdapterFor(new JSONMapSliceжSetOrdered(Ꮡs));
    defer(orderedUnmarshaler.Redeem, ref ᒐ);

    return orderedUnmarshaler.OrderedUnmarshal(data, new JSONMapSliceжSetOrdered(Ꮡs));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct JSONMapItem {
    public @string Key;
    public any Value;
}

} // end jsonutils_package
