// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using reflect = reflect_package;
using sync = sync_package;

partial class cbor_package {

partial struct mapKeyValueEncodeFunc {
    internal encodeFunc kf, ef;
    internal sync.Pool kpool, vpool;
}

internal static error encodeKeyValues⁔(/*this*/ ж<mapKeyValueEncodeFunc> Ꮡme, ж<bytes.Buffer> Ꮡe, ж<encMode> em, reflect.Value v, slice<keyValue> kvs) { GoFrame ᒐ = default; try {
    ref var me = ref Ꮡme.DerefOrNull();
    ref var e = ref Ꮡe.DerefOrNull();

    var iterk = Ꮡme.Ꮡkpool.Get()._<ж<reflect.Value>>();
    var iterkʗ1 = iterk;
    defer([GoFunc("(*mapKeyValueEncodeFunc).encodeKeyValues.func1")] () => {
        (~iterkʗ1).SetZero();
        Ꮡme.Ꮡkpool.Put(iterkʗ1.OrTypedNil());
    }, ref ᒐ);
    var iterv = Ꮡme.Ꮡvpool.Get()._<ж<reflect.Value>>();
    var itervʗ1 = iterv;
    defer([GoFunc("(*mapKeyValueEncodeFunc).encodeKeyValues.func2")] () => {
        (~itervʗ1).SetZero();
        Ꮡme.Ꮡvpool.Put(itervʗ1.OrTypedNil());
    }, ref ᒐ);

    if (kvs == nil) {
        for ((nint i, var iter) = (0, v.MapRange()); iter.Next(); i++) {
            (~iterk).SetIterKey(iter);
            (~iterv).SetIterValue(iter);

            {
                var err = me.kf(Ꮡe, em, iterk.Value); if (err != nil) {
                    return err;
                }
            }
            {
                var err = me.ef(Ꮡe, em, iterv.Value); if (err != nil) {
                    return err;
                }
            }
        }
        return default;
    }

    nint initial = e.Len();
    for ((nint i, var iter) = (0, v.MapRange()); iter.Next(); i++) {
        (~iterk).SetIterKey(iter);
        (~iterv).SetIterValue(iter);

        nint offset = e.Len();
        {
            var err = me.kf(Ꮡe, em, iterk.Value); if (err != nil) {
                return err;
            }
        }
        nint valueOffset = e.Len();
        {
            var err = me.ef(Ꮡe, em, iterv.Value); if (err != nil) {
                return err;
            }
        }
        kvs[i] = new keyValue(
            offset: offset - initial,
            valueOffset: valueOffset - initial,
            nextOffset: e.Len() - initial
        );
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static encodeFunc getEncodeMapFunc(reflect.Type t) {
    var (kf, _, _) = getEncodeFunc(t.Key());
    var (ef, _, _) = getEncodeFunc(t.Elem());
    if (kf == nil || ef == nil) {
        return default;
    }
    var mkv = Ꮡ(new mapKeyValueEncodeFunc(
        kf: kf,
        ef: ef,
        kpool: new sync.Pool(
            New: [GoFunc("getEncodeMapFunc.func1")] () => {
                ref var rk = ref heap<reflect.Value>(reflect.New(t.Key()).Elem(), out var Ꮡrk);
                return Ꮡrk;
            }
        ),
        vpool: new sync.Pool(
            New: [GoFunc("getEncodeMapFunc.func2")] () => {
                ref var rv = ref heap<reflect.Value>(reflect.New(t.Elem()).Elem(), out var Ꮡrv);
                return Ꮡrv;
            }
        )
    ));
    var recvʗ1 = new mapEncodeFunc(
        e: new encodeKeyValueFunc(mkv.encodeKeyValues)
    );
    return [GoWrapper("mapEncodeFunc.encode-fm")] (ж<bytes.Buffer> p1, ж<encMode> p2, reflect.Value p3) => recvʗ1.encode(p1, p2, p3);
}

} // end cbor_package
