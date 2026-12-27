/*
Copyright 2024 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using fmt = fmt_package;
using reflect = reflect_package;
using sync = sync_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cbor_package {

internal static readonly ж<transcoders> ᏑsharedTranscoders = new StaticBox<transcoders>(default(transcoders));
internal static ref transcoders sharedTranscoders => ref ((StaticBox<transcoders>)ᏑsharedTranscoders).ValueSlot;

internal static map<reflect.Type, Func<reflect.Value, error>> rawTypeTranscodeFuncs = new map<reflect.Type, Func<reflect.Value, error>>{
    [reflect.TypeFor<runtime.RawExtension>()] = [GoFunc("init.func1")] error (reflect.Value rv) => {
        if (!rv.CanAddr()) {
            return default;
        }
        var re = rv.Addr().Interface()._<ж<runtime.RawExtension>>();
        if (re.Raw == nil) {
            return default;
        }
        var (j, err) = re.MarshalJSON();
        if (err != nil) {
            return fmt.Errorf("failed to transcode RawExtension to JSON: %w"u8, err);
        }
        re.Raw = j;
        return default;
    },
    [reflect.TypeFor<metav1.FieldsV1>()] = [GoFunc("init.func2")] error (reflect.Value rv) => {
        if (!rv.CanAddr()) {
            return default;
        }
        var fields = rv.Addr().Interface()._<ж<metav1.FieldsV1>>();
        if (fields.GetRawReader().Size() == 0) {
            return default;
        }
        var (j, err) = fields.MarshalJSON();
        if (err != nil) {
            return fmt.Errorf("failed to transcode FieldsV1 to JSON: %w"u8, err);
        }
        fields.SetRawBytes(j);
        return default;
    }
};

internal static partial error transcodeRawTypes(any v) {
    if (v == nil) {
        return default;
    }

    var rv = reflect.ValueOf(v);
    return ᏑsharedTranscoders.getTranscoder(rv.Type()).fn(rv);
}

partial struct transcoder {
    internal Func<reflect.Value, error> fn;
}

internal static readonly ж<transcoder> Ꮡnoop = new StaticBox<transcoder>(new transcoder(
    fn: [GoFunc("init.func3")] (reflect.Value _) => default
));
internal static ref transcoder noop => ref ((StaticBox<transcoder>)Ꮡnoop).ValueSlot;

partial struct transcoders {
    internal sync.RWMutex @lock;
    internal map<reflect.Type, ж<ж<transcoder>>> m;
}

internal static transcoder getTranscoder⁔(/*this*/ ж<transcoders> Ꮡts, reflect.Type rt) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var ts = ref Ꮡts.DerefOrNull();

    Ꮡts.Ꮡlock.RLock();
    var (tpp, ok) = ts.m[rt, ꟷ];
    Ꮡts.Ꮡlock.RUnlock();
    if (ok) {
        return (tpp.ValueSlot).Value;
    }

    Ꮡts.Ꮡlock.Lock();
    /* defer ts.lock.Unlock() */ ᒐd1 = true;
    var tp = Ꮡts.getTranscoderLocked(rt);
    return tp.Value;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡts.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal partial struct getTranscoderLocked_fieldTranscoder /*dyn*/ {
    public nint Index;
    public ж<transcoder> Transcoder;
}

internal static ж<transcoder> getTranscoderLocked⁔(/*this*/ ж<transcoders> Ꮡts, reflect.Type rt) {
    ref var ts = ref Ꮡts.DerefOrNull();

    var (tpp, ok) = ts.m[rt, ꟷ]; if (ok) {
        return tpp.ValueSlot;
    }

    ref var t = ref heap<ж<transcoder>>(@new<transcoder>(), out var Ꮡt);
    if (ts.m == nil) {
        ts.m = new map<reflect.Type, ж<ж<transcoder>>>();
    }
    ts.m[rt] = Ꮡt;

    foreach (var (rawType, fn) in rawTypeTranscodeFuncs) {
        if (AreEqual(rt, rawType)) {
            t = Ꮡ(new transcoder(fn: fn));
            return t;
        }
    }

    switch (rt.Kind()) {
    case var ᴛ when ᴛ == reflect.Array: {
        var te = Ꮡts.getTranscoderLocked(rt.Elem());
        nint rtlen = rt.Len();
        if (rtlen == 0 || te == Ꮡnoop) {
            t = Ꮡnoop;
            break;
        }
        var teʗ1 = te;
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func1")] error (reflect.Value rv) => {
            for (nint i = 0; i < rtlen; i++) {
                var err = teʗ1.fn(rv.Index(i)); if (err != nil) {
                    return err;
                }
            }
            return default;
        };
        break;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func2")] error (reflect.Value rv) => {
            if (rv.IsNil()) {
                return default;
            }
            rv = rv.Elem();
            return Ꮡts.getTranscoder(rv.Type()).fn(rv);
        };
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        var rtk = rt.Key();
        var tk = Ꮡts.getTranscoderLocked(rtk);
        var rte = rt.Elem();
        var te = Ꮡts.getTranscoderLocked(rte);
        if (tk == Ꮡnoop && te == Ꮡnoop) {
            t = Ꮡnoop;
            break;
        }
        var rteʗ1 = rte;
        var rtkʗ1 = rtk;
        var teʗ2 = te;
        var tkʗ1 = tk;
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func3")] error (reflect.Value rv) => {
            var iter = rv.MapRange();
            var rvk = reflect.New(rtkʗ1).Elem();
            var rve = reflect.New(rteʗ1).Elem();
            while (iter.Next()) {
                rvk.SetIterKey(iter);
                {
                    var err = tkʗ1.fn(rvk); if (err != nil) {
                        return err;
                    }
                }
                rve.SetIterValue(iter);
                {
                    var err = teʗ2.fn(rve); if (err != nil) {
                        return err;
                    }
                }
            }
            return default;
        };
        break;
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        var te = Ꮡts.getTranscoderLocked(rt.Elem());
        if (te == Ꮡnoop) {
            t = Ꮡnoop;
            break;
        }
        var teʗ3 = te;
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func4")] error (reflect.Value rv) => {
            if (rv.IsNil()) {
                return default;
            }
            return teʗ3.fn(rv.Elem());
        };
        break;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        var te = Ꮡts.getTranscoderLocked(rt.Elem());
        if (te == Ꮡnoop) {
            t = Ꮡnoop;
            break;
        }
        var teʗ4 = te;
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func5")] error (reflect.Value rv) => {
            for (nint i = 0; i < rv.Len(); i++) {
                var err = teʗ4.fn(rv.Index(i)); if (err != nil) {
                    return err;
                }
            }
            return default;
        };
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        slice<getTranscoderLocked_fieldTranscoder> fieldTranscoders = default;
        for (nint i = 0; i < rt.NumField(); i++) {
            var f = rt.Field(i);
            var tf = Ꮡts.getTranscoderLocked(f.Type);
            if (tf == Ꮡnoop) {
                continue;
            }
            fieldTranscoders = append(fieldTranscoders, new getTranscoderLocked_fieldTranscoder(Index: i, Transcoder: tf));
        }
        if (len(fieldTranscoders) == 0) {
            t = Ꮡnoop;
            break;
        }
        var fieldTranscodersʗ1 = fieldTranscoders;
        t.fn = [GoFunc("(*transcoders).getTranscoderLocked.func6")] error (reflect.Value rv) => {
            foreach (var (_, ft) in range(fieldTranscodersʗ1)) {
                var err = ft.Transcoder.fn(rv.Field(ft.Index)); if (err != nil) {
                    return err;
                }
            }
            return default;
        };
        break;
    }
    default: {
        t = Ꮡnoop;
        break;
    }}

    return t;
}

} // end cbor_package
