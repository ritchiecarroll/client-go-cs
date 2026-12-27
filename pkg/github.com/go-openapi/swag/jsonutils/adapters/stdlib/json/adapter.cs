// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using stdjson = encoding.json_package;
using fmt = fmt_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using typeutils = go.github.com.go_openapi.swag.typeutils_package;
using go.github.com.go_openapi.swag;
using go.github.com.go_openapi.swag.jsonutils.adapters;
using iter = iter_package;
using ꓸꓸꓸOption = variadic<json_package.Option>;

partial class json_package {

internal static UntypedInt sensibleBufferSize => 8192;

public partial struct jsonError /*@string*/;

internal static @string Error⁔(/*this*/ jsonError e) {
    return (@string)e;
}

public static readonly ж<jsonError> ᏑErrStdlib = new StaticBox<jsonError>((@string)"error from the JSON adapter stdlib");
public static ref jsonError ErrStdlib => ref ((StaticBox<jsonError>)ᏑErrStdlib).ValueSlot;

internal static ifaces.Adapter _ᴛ1ʗ = new AdapterжAdapter(Ꮡ(new Adapter()));

partial struct Adapter {
    /*embed*/ internal options options;
}

public static ж<Adapter> NewAdapter(params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    options o = default;

    return Ꮡ(new Adapter(
        options: buildOptions(o, opts)
    ));
}

internal static (slice<byte>, error) Marshal⁔(/*this*/ ref Adapter a, any value) {
    return stdjson.Marshal(value);
}

internal static error Unmarshal⁔(/*this*/ ref Adapter a, slice<byte> data, any value) {
    return stdjson.Unmarshal(data, value);
}

internal static (slice<byte>, error) OrderedMarshal⁔(/*this*/ ж<Adapter> Ꮡa, ifaces.Ordered value) { GoFrame ᒐ = default; try {
    var (w, redeem) = poolOfWriters.BorrowWithRedeem();
    var redeemʗ1 = redeem;
    defer(redeemʗ1, ref ᒐ);
    w.setBuf();

    Ꮡa.orderedMarshal(w, value, 1);

    return w.BuildBytes();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error OrderedUnmarshal⁔(/*this*/ ref Adapter a, slice<byte> data, ifaces.SetOrdered value) {
    ref var m = ref heap<MapSlice>(out var Ꮡm);
    var err = Ꮡm.orderedUnmarshalJSON(data, a.maxDepth()); if (err != nil) {
        return err;
    }

    if (typeutils.IsNil(m)) {
        value.SetOrderedItems(default);

        return default;
    }

    value.SetOrderedItems(m.OrderedItems());

    return default;
}

internal static ifaces.OrderedMap NewOrderedMap⁔(/*this*/ ref Adapter a, nint capacity) {
    ref var m = ref heap<MapSlice>(new MapSlice(0, capacity), out var Ꮡm);

    return new MapSliceжOrderedMap(Ꮡm);
}

internal static void Redeem⁔(/*this*/ ж<Adapter> Ꮡa) {
    if (Ꮡa == nil) {
        return;
    }

    RedeemAdapter(Ꮡa);
}

internal static void Reset⁔(/*this*/ ref Adapter a) {
    a.options = new options();
}

internal static void orderedMarshal⁔(/*this*/ ж<Adapter> Ꮡa, ж<jwriter> Ꮡw, ifaces.Ordered value, nint depth) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var w = ref Ꮡw.DerefOrNull();

    if (typeutils.IsNil(value)) {
        w.RawString("null");

        return;
    }

    nint maxDepth = a.maxDepth(); if (depth > maxDepth) {
        w.SetErr(fmt.Errorf("maximum nesting depth of %d exceeded: %w"u8, maxDepth, ErrStdlib));

        return;
    }

    w.RawByte((byte)'{');
    var first = true;
    // for k, v := range value.OrderedItems()
    var seqᴛ1 = value.OrderedItems();
    var rangeᴛ1 = new golib.RangeFuncState();
    seqᴛ1([GoFunc("(*Adapter).orderedMarshal-range1")] (@string k, any v) => {
        rangeᴛ1.Enter();
        if (first) {
            first = false;
        } else {
            Ꮡw.Value.RawByte((byte)',');
        }

        Ꮡw.Value.String(k);
        Ꮡw.Value.RawByte((byte)':');

        switch (v.type()) {
        case {} Δval when Δval._<ifaces.Ordered>(out var val): {
            Ꮡa.orderedMarshal(Ꮡw, val, depth + 1);
            break;
        }
        default: {
            var val = v;
            var (ᴛ2, ᴛ3) = stdjson.Marshal(v);
            Ꮡw.Value.Raw(ᴛ2, ᴛ3);
            break;
        }}
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();

    w.RawByte((byte)'}');
}

} // end json_package
