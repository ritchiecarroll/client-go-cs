/*
Copyright 2014 Google Inc. All rights reserved.
Copyright 2014 The gofuzz Authors.
Copyright 2025 The Kubernetes Authors.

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

namespace go.sigs.k8s.io;

using fmt = fmt_package;
using rand = math.rand_package;
using reflect = reflect_package;
using regexp = regexp_package;
using sync = sync_package;
using time = time_package;
using @unsafe = unsafe_package;
using strings = strings_package;
using bytesource = go.sigs.k8s.io.randfill.bytesource_package;
using go.sigs.k8s.io.randfill;
using math;
using ꓸꓸꓸany = variadic<any>;

partial class randfill_package {

partial struct funcMap /*map[reflect.Type, reflect.Value]*/;

partial struct Filler {
    internal funcMap customFuncs;
    internal funcMap defaultFuncs;
    internal ж<rand.Rand> r;
    internal float64 nilChance;
    internal nint minElements;
    internal nint maxElements;
    internal nint maxDepth;
    internal bool allowUnexportedFields;
    internal slice<ж<regexp.Regexp>> skipFieldPatterns;
    internal sync.Mutex @lock;
}

public static ж<Filler> New() {
    return NewWithSeed(time.Now().UnixNano());
}

public static ж<Filler> NewWithSeed(int64 seed) {
    var f = Ꮡ(new Filler(
        defaultFuncs: new funcMap(new map<reflect.Type, reflect.Value>{
            [reflect.TypeOf(Ꮡ(new time.Time()))] = reflect.ValueOf(randfillTime)
        }),

        customFuncs: new funcMap(new map<reflect.Type, reflect.Value>{}),
        r: rand.New(rand.NewSource(seed)),
        nilChance: .2D,
        minElements: 1,
        maxElements: 10,
        maxDepth: 100,
        allowUnexportedFields: false
    ));
    return f;
}

public static ж<Filler> NewFromGoFuzz(slice<byte> data) {
    return New().RandSource(new bytesource_ByteSourceжSource(bytesource.New(data)));
}

internal static ж<Filler> Funcs⁔(/*this*/ ж<Filler> Ꮡf, params ꓸꓸꓸany customFuncsʗp) {
    var customFuncs = customFuncsʗp.sslice();
    ref var f = ref Ꮡf.DerefOrNull();

    foreach (var i in range(len(customFuncs))) {
        var v = reflect.ValueOf(customFuncs[i]);
        if (v.Kind() != reflect.Func) {
            throw panic("Filler.Funcs: all arguments must be functions");
        }
        var t = v.Type();
        if (t.NumIn() != 2 || t.NumOut() != 0) {
            throw panic("Filler.Funcs: all customFuncs must have 2 arguments and 0 returns");
        }
        var argT = t.In(0);
        switch (argT.Kind()) {
        case var ᴛ when ᴛ == reflect.Ptr || ᴛ == reflect.Map: {
            break;
        }
        default: {
            throw panic("Filler.Funcs: customFuncs' first argument must be a pointer or map type");
            break;
        }}

        if (!AreEqual(t.In(1), reflect.TypeOf(new Continue()))) {
            throw panic("Filler.Funcs: customFuncs' second argument must be a randfill.Continue");
        }
        f.customFuncs[argT] = v;
    }
    return Ꮡf;
}

internal static ж<Filler> RandSource⁔(/*this*/ ж<Filler> Ꮡf, rand.Source s) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.r = rand.New(s);
    return Ꮡf;
}

internal static ж<Filler> NilChance⁔(/*this*/ ж<Filler> Ꮡf, float64 p) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (p < 0D || p > 1D) {
        throw panic("Filler.NilChance: p must be between 0 and 1, inclusive");
    }
    f.nilChance = p;
    return Ꮡf;
}

internal static ж<Filler> NumElements⁔(/*this*/ ж<Filler> Ꮡf, nint min, nint max) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (min < 0) {
        throw panic("Filler.NumElements: min must be >= 0");
    }
    if (min > max) {
        throw panic("Filler.NumElements: min must be <= max");
    }
    f.minElements = min;
    f.maxElements = max;
    return Ꮡf;
}

internal static nint genElementCount⁔(/*this*/ ref Filler f) {
    if (f.minElements == f.maxElements) {
        return f.minElements;
    }
    var evalᴛ1 = f.r.Intn(f.maxElements - f.minElements + 1);
    return f.minElements + evalᴛ1;
}

internal static bool genShouldFill⁔(/*this*/ ref Filler f) {
    return f.r.Float64() >= f.nilChance;
}

internal static ж<Filler> MaxDepth⁔(/*this*/ ж<Filler> Ꮡf, nint d) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.maxDepth = d;
    return Ꮡf;
}

internal static ж<Filler> AllowUnexportedFields⁔(/*this*/ ж<Filler> Ꮡf, bool flag) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.allowUnexportedFields = flag;
    return Ꮡf;
}

internal static ж<Filler> SkipFieldsWithPattern⁔(/*this*/ ж<Filler> Ꮡf, ж<regexp.Regexp> pattern) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.skipFieldPatterns = append(f.skipFieldPatterns, pattern);
    return Ꮡf;
}

partial interface SimpleSelfFiller {
    void RandFill(ж<rand.Rand> r);
}

partial interface NativeSelfFiller {
    void RandFill(Continue c);
}

internal static void Fill⁔(/*this*/ ж<Filler> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var v = reflect.ValueOf(obj);
    if (v.Kind() != reflect.Ptr) {
        throw panic("Filler.Fill: obj must be a pointer");
    }
    v = v.Elem();
    Ꮡf.fillWithContext(v, 0);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void FillNoCustom⁔(/*this*/ ж<Filler> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var v = reflect.ValueOf(obj);
    if (v.Kind() != reflect.Ptr) {
        throw panic("Filler.FillNoCustom: obj must be a pointer");
    }
    v = v.Elem();
    Ꮡf.fillWithContext(v, flagNoCustomFill);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal const uint64 flagNoCustomFill = /* 1 << iota */ 1;

internal static void fillWithContext⁔(/*this*/ ж<Filler> Ꮡf, reflect.Value v, uint64 flags) {
    var fc = Ꮡ(new fillerContext(filler: Ꮡf));
    fc.doFill(v, flags);
}

partial struct fillerContext {
    internal ж<Filler> filler;
    internal nint curDepth;
}

internal static void doFill⁔(/*this*/ ж<fillerContext> Ꮡfc, reflect.Value v, uint64 flags) { GoFrame ᒐ = default; try {
    ref var fc = ref Ꮡfc.DerefOrNull();

    if (fc.curDepth >= fc.filler.maxDepth) {
        return;
    }
    fc.curDepth++;
    defer([GoFunc("(*fillerContext).doFill.func1")] () => {
        Ꮡfc.Value.curDepth--;
    }, ref ᒐ);

    if (!v.CanSet()) {
        if (!fc.filler.allowUnexportedFields || !v.CanAddr()) {
            return;
        }
        v = reflect.NewAt(v.Type(), (@unsafe.Pointer)v.UnsafeAddr()).Elem();
    }

    if ((flags & flagNoCustomFill) == 0) {
        if (v.CanAddr() && Ꮡfc.tryCustom(v.Addr())) {
            return;
        }
        if (Ꮡfc.tryCustom(v)) {
            return;
        }
    }

    var evalᴛ1 = v.Kind();
    var (fn, ok) = fillFuncMap[evalᴛ1, ꟷ]; if (ok) {
        fn(v, fc.filler.r);
        return;
    }

    var exprᴛ1 = v.Kind();
    var matchᴛ1 = false;
    if (exprᴛ1 == reflect.Map) { matchᴛ1 = true;
        if (fc.filler.genShouldFill()) {
            v.Set(reflect.MakeMap(v.Type()));
            nint n = fc.filler.genElementCount();
            for (nint i = 0; i < n; i++) {
                var key = reflect.New(v.Type().Key()).Elem();
                Ꮡfc.doFill(key, 0);
                var val = reflect.New(v.Type().Elem()).Elem();
                Ꮡfc.doFill(val, 0);
                v.SetMapIndex(key, val);
            }
            return;
        }
        v.Set(reflect.Zero(v.Type()));
    }
    else if (exprᴛ1 == reflect.Ptr) { matchᴛ1 = true;
        if (fc.filler.genShouldFill()) {
            v.Set(reflect.New(v.Type().Elem()));
            Ꮡfc.doFill(v.Elem(), 0);
            return;
        }
        v.Set(reflect.Zero(v.Type()));
    }
    else if (exprᴛ1 == reflect.Slice) { matchᴛ1 = true;
        if (fc.filler.genShouldFill()) {
            nint n = fc.filler.genElementCount();
            v.Set(reflect.MakeSlice(v.Type(), n, n));
            for (nint i = 0; i < n; i++) {
                Ꮡfc.doFill(v.Index(i), 0);
            }
            return;
        }
        v.Set(reflect.Zero(v.Type()));
    }
    else if (exprᴛ1 == reflect.Array) { matchᴛ1 = true;
        if (fc.filler.genShouldFill()) {
            nint n = v.Len();
            for (nint i = 0; i < n; i++) {
                Ꮡfc.doFill(v.Index(i), 0);
            }
            return;
        }
        v.Set(reflect.Zero(v.Type()));
    }
    else if (exprᴛ1 == reflect.Struct) { matchᴛ1 = true;
        for (nint i = 0; i < v.NumField(); i++) {
            var skipField = false;
            @string fieldName = v.Type().Field(i).Name;
            foreach (var (_, pattern) in range(fc.filler.skipFieldPatterns)) {
                if (pattern.MatchString(fieldName)) {
                    skipField = true;
                    break;
                }
            }
            if (!skipField) {
                Ꮡfc.doFill(v.Field(i), 0);
            }
        }
    }
    else if (exprᴛ1 == reflect.Chan) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && exprᴛ1 == reflect.Func) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && exprᴛ1 == reflect.Interface) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1) { /* default: */
        throw panic(fmt.Sprintf("can't fill type %v, kind %v"u8, v.Type(), v.Kind()));
    }

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool tryCustom⁔(/*this*/ ж<fillerContext> Ꮡfc, reflect.Value v) {
    ref var fc = ref Ꮡfc.DerefOrNull();

    var evalᴛ1 = v.Type();
    var (doCustom, ok) = fc.filler.customFuncs[evalᴛ1, ꟷ];
    if (!ok) {
        if (v.CanInterface()) {
            var intf = v.Interface();
            {
                var (fillable, okΔ1) = intf._<SimpleSelfFiller>(ᐧ); if (okΔ1) {
                    fillable.RandFill(fc.filler.r);
                    return true;
                }
            }
            {
                var (fillable, okΔ2) = intf._<NativeSelfFiller>(ᐧ); if (okΔ2) {
                    fillable.RandFill(new Continue(fc: Ꮡfc, Rand: fc.filler.r));
                    return true;
                }
            }
        }
        var evalᴛ2 = v.Type();
        (doCustom, ok) = fc.filler.defaultFuncs[evalᴛ2, ꟷ];
        if (!ok) {
            return false;
        }
    }

    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Ptr: {
        if (v.IsNil()) {
            if (!v.CanSet()) {
                return false;
            }
            v.Set(reflect.New(v.Type().Elem()));
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (v.IsNil()) {
            if (!v.CanSet()) {
                return false;
            }
            v.Set(reflect.MakeMap(v.Type()));
        }
        break;
    }
    default: {
        return false;
    }}

    doCustom.Call(slice<reflect.Value>([
        v,
        reflect.ValueOf(new Continue(
            fc: Ꮡfc,
            Rand: fc.filler.r
        ))
    ]));
    return true;
}

partial struct Continue {
    internal ж<fillerContext> fc;
    /*embed*/ public ж<math.rand_package.Rand> Rand;
}

internal static void Fill⁔(/*this*/ Continue c, any obj) {
    var (v, ok) = obj._<reflect.Value>(ᐧ);
    if (!ok) {
        v = reflect.ValueOf(obj);
    }
    if (v.Kind() != reflect.Ptr) {
        throw panic("Continue.Fill: obj must be a pointer");
    }
    v = v.Elem();
    c.fc.doFill(v, 0);
}

internal static void FillNoCustom⁔(/*this*/ Continue c, any obj) {
    var (v, ok) = obj._<reflect.Value>(ᐧ);
    if (!ok) {
        v = reflect.ValueOf(obj);
    }
    if (v.Kind() != reflect.Ptr) {
        throw panic("Continue.FillNoCustom: obj must be a pointer");
    }
    v = v.Elem();
    c.fc.doFill(v, flagNoCustomFill);
}

internal static UntypedInt defaultStringMaxLen => 20;

internal static @string String⁔(/*this*/ Continue c, nint n) {
    return randString(c.Rand, n);
}

internal static uint64 Uint64⁔(/*this*/ Continue c) {
    return randUint64(c.Rand);
}

internal static bool Bool⁔(/*this*/ Continue c) {
    return randBool(c.Rand);
}

internal static void fillInt(reflect.Value v, ж<rand.Rand> r) {
    v.SetInt((int64)randUint64(r));
}

internal static void fillUint(reflect.Value v, ж<rand.Rand> r) {
    v.SetUint(randUint64(r));
}

internal static void randfillTime(ж<time.Time> Ꮡt, Continue c) {
    ref var t = ref Ꮡt.DerefOrNull();

    int64 sec = default, nsec = default;
    sec = c.Rand.Int63n(31536000000L);
    nsec = c.Rand.Int63n(999999999);
    t = time.Unix(sec, nsec);
}

[GoLazy] partial class lazyᴛfillFuncMap { internal static map<reflect.Kind, Action<reflect.Value, ж<rand.Rand>>> fillFuncMap = new map<reflect.Kind, Action<reflect.Value, ж<rand.Rand>>>{
    [reflect.Bool] = [GoFunc("init.func1")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetBool(randBool(r));
    },
    [reflect.Int] = fillInt,
    [reflect.Int8] = fillInt,
    [reflect.Int16] = fillInt,
    [reflect.Int32] = fillInt,
    [reflect.Int64] = fillInt,
    [reflect.Uint] = fillUint,
    [reflect.Uint8] = fillUint,
    [reflect.Uint16] = fillUint,
    [reflect.Uint32] = fillUint,
    [reflect.Uint64] = fillUint,
    [reflect.Uintptr] = fillUint,
    [reflect.Float32] = [GoFunc("init.func2")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetFloat((float64)r.Float32());
    },
    [reflect.Float64] = [GoFunc("init.func3")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetFloat(r.Float64());
    },
    [reflect.Complex64] = [GoFunc("init.func4")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetComplex((complex128)complex(r.Float32(), r.Float32()));
    },
    [reflect.Complex128] = [GoFunc("init.func5")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetComplex(complex(r.Float64(), r.Float64()));
    },
    [reflect.String] = [GoFunc("init.func6")] (reflect.Value v, ж<rand.Rand> r) => {
        v.SetString(randString(r, 0));
    },
    [reflect.UnsafePointer] = [GoFunc("init.func7")] (reflect.Value v, ж<rand.Rand> r) => {
        throw panic("filling of UnsafePointers is not implemented");
    }
}; }

internal static bool randBool(ж<rand.Rand> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    return (int32)(r.Int31() & ((int32)(1 << 30))) == 0;
}

partial interface int63nPicker {
    int64 Int63n(int64 _);
}

partial struct UnicodeRange {
    public rune First, Last;
}

partial struct UnicodeRanges /*[]UnicodeRange*/;

internal static partial rune choose⁔(/*this*/ UnicodeRange ur, int63nPicker r) {
    var count = (int64)(ur.Last - ur.First + 1);
    return ur.First + (rune)r.Int63n(count);
}

internal static Action<ж<@string>, Continue> CustomStringFillFunc⁔(/*this*/ UnicodeRange ur, nint n) {
    ur.check();
    var urʗ1 = ur;
    return [GoFunc("UnicodeRange.CustomStringFillFunc.func1")] (ж<@string> s, Continue c) => {
        s.Value = urʗ1.randString(c.Rand, n);
    };
}

internal static void check⁔(/*this*/ UnicodeRange ur) {
    if (ur.Last < ur.First) {
        throw panic("UnicodeRange.check: the last encoding must be greater than the first");
    }
}

internal static @string randString⁔(/*this*/ UnicodeRange ur, ж<rand.Rand> Ꮡr, nint max) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (max == 0) {
        max = defaultStringMaxLen;
    }
    nint n = r.Intn(max);
    ref var sb = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡsb);
    Ꮡsb.Grow(n);
    for (nint i = 0; i < n; i++) {
        Ꮡsb.WriteRune(ur.choose(new rand_Randжint63nPicker(Ꮡr)));
    }
    return sb.String();
}

internal static UnicodeRanges defaultUnicodeRanges = new UnicodeRanges(new UnicodeRange[]{
    new(' ', '~'),
    new('\u00a0', '\u02af'),
    new('\u4e00', '\u9fff')
}.slice());

internal static Action<ж<@string>, Continue> CustomStringFillFunc⁔(/*this*/ UnicodeRanges ur, nint n) {
    if (len(ur) == 0) {
        throw panic("UnicodeRanges is empty");
    }
    foreach (var i in range(len(ur))) {
        ur[i].check();
    }
    var urʗ1 = ur;
    return [GoFunc("UnicodeRanges.CustomStringFillFunc.func1")] (ж<@string> s, Continue c) => {
        s.Value = urʗ1.randString(c.Rand, n);
    };
}

internal static @string randString⁔(/*this*/ UnicodeRanges ur, ж<rand.Rand> Ꮡr, nint max) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (max == 0) {
        max = defaultStringMaxLen;
    }
    nint n = r.Intn(max);
    ref var sb = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡsb);
    Ꮡsb.Grow(n);
    for (nint i = 0; i < n; i++) {
        Ꮡsb.WriteRune(ur[r.Intn(len(ur))].choose(new rand_Randжint63nPicker(Ꮡr)));
    }
    return sb.String();
}

internal static @string randString(ж<rand.Rand> r, nint max) {
    return defaultUnicodeRanges.randString(r, max);
}

internal static uint64 randUint64(ж<rand.Rand> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    return (uint64)r.Uint32() << 32 | (uint64)r.Uint32();
}

} // end randfill_package
