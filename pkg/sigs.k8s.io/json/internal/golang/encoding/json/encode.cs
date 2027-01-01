// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using bytes = bytes_package;
using cmp = cmp_package;
using encoding = encoding_package;
using base64 = go.encoding.base64_package;
using fmt = fmt_package;
using math = math_package;
using reflect = reflect_package;
using slices = slices_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using @unsafe = unsafe_package;
using go.encoding;
using go.unicode;

partial class json_package {

public static (slice<byte>, error) Marshal(any v) { GoFrame ᒐ = default; try {
    var e = newEncodeState();
    defer(ᏑencodeStatePool.Put, e.OrTypedNil(), ref ᒐ);

    var err = e.marshal(v, new encOpts(escapeHTML: true));
    if (err != nil) {
        return (default, err);
    }
    var buf = appendꓸꓸꓸ(slice<byte>(default), e.of(encodeState.ᏑBuffer).Bytes());

    return (buf, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (slice<byte>, error) MarshalIndent(any v, @string prefix, @string indent) {
    var (b, err) = Marshal(v);
    if (err != nil) {
        return (default, err);
    }
    var b2 = new slice<byte>(0, (nint)indentGrowthFactor * len(b));
    (b2, err) = appendIndent(b2, b, prefix, indent);
    if (err != nil) {
        return (default, err);
    }
    return (b2, default);
}

partial interface Marshaler {
    (slice<byte>, error) MarshalJSON();
}

partial struct UnsupportedTypeError {
    public reflect.Type Type;
}

internal static partial @string Error⁔(/*this*/ ref UnsupportedTypeError e) {
    return "json: unsupported type: "u8 + e.Type.String();
}

partial struct UnsupportedValueError {
    public reflect.Value Value;
    public @string Str;
}

internal static @string Error⁔(/*this*/ ref UnsupportedValueError e) {
    return "json: unsupported value: "u8 + e.Str;
}

partial struct InvalidUTF8Error {
    public @string S;
}

internal static @string Error⁔(/*this*/ ref InvalidUTF8Error e) {
    return "json: invalid UTF-8 in string: "u8 + strconv.Quote(e.S);
}

partial struct MarshalerError {
    public reflect.Type Type;
    public error Err;
    internal @string sourceFunc;
}

internal static partial @string Error⁔(/*this*/ ref MarshalerError e) {
    @string srcFunc = e.sourceFunc;
    if (srcFunc == ""u8) {
        srcFunc = "MarshalJSON";
    }
    return "json: error calling "u8 + srcFunc + " for type "u8 + e.Type.String() + ": "u8 + e.Err.Error();
}

internal static error Unwrap⁔(/*this*/ ref MarshalerError e) { return e.Err; }

internal static readonly @string hex = "0123456789abcdef"u8;

partial struct encodeState {
    /*embed*/ public bytes_package.Buffer Buffer;
    internal nuint ptrLevel;
    internal map<any, EmptyStruct> ptrSeen;
}

internal static UntypedInt startDetectingCyclesAfter => 1000;

internal static readonly ж<sync.Pool> ᏑencodeStatePool = new StaticBox<sync.Pool>(default(sync.Pool));
internal static ref sync.Pool encodeStatePool => ref ((StaticBox<sync.Pool>)ᏑencodeStatePool).ValueSlot;

internal static ж<encodeState> newEncodeState() {
    var v = ᏑencodeStatePool.Get(); if (v != nil) {
        var e = v._<ж<encodeState>>();
        e.of(encodeState.ᏑBuffer).Reset();
        if (len(e.ptrSeen) > 0) {
            throw panic("ptrEncoder.encode should have emptied ptrSeen via defers");
        }
        e.ptrLevel = 0;
        return e;
    }
    return Ꮡ(new encodeState(ptrSeen: new map<any, EmptyStruct>()));
}

partial struct jsonError {
    /*embed*/ internal error error;
}

internal static error /*err*/ marshal⁔(/*this*/ ж<encodeState> Ꮡe, any v, encOpts opts) { error err = default; GoFrame ᒐ = default; try {
    defer([GoFunc("(*encodeState).marshal.func1")] () => {
        var r = recover(); if (r != nil) {
            ref var je = ref heap<jsonError>(out var Ꮡje);
            (je, var ok) = r._<jsonError>(ᐧ); if (ok) {
                err = je.error;
            } else {
                throw panic(r);
            }
        }
    }, ref ᒐ);
    Ꮡe.reflectValue(reflect.ValueOf(v), opts);
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return err; }

internal static void error⁔(/*this*/ ref encodeState e, error err) {
    throw panic(new jsonError(err));
}

internal static bool isEmptyValue(reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.String: {
        return v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Interface || ᴛ == reflect.Pointer: {
        return v.IsZero();
    }}

    return false;
}

internal static partial void reflectValue⁔(/*this*/ ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    valueEncoder(v)(Ꮡe, v, opts);
}

partial struct encOpts {
    internal bool quoted;
    internal bool escapeHTML;
}

internal delegate void encoderFunc(ж<encodeState> e, reflect.Value v, encOpts opts);

internal static readonly ж<sync.Map> ᏑencoderCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map encoderCache => ref ((StaticBox<sync.Map>)ᏑencoderCache).ValueSlot;

internal static encoderFunc valueEncoder(reflect.Value v) {
    if (!v.IsValid()) {
        return invalidValueEncoder;
    }
    return typeEncoder(v.Type());
}

internal static encoderFunc typeEncoder(reflect.Type t) {
    var (fiΔ1, ok) = ᏑencoderCache.Load(t); if (ok) {
        return fiΔ1._ᶠ<encoderFunc>();
    }

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    ref var f = ref heap<encoderFunc>(out var Ꮡf);
    Ꮡwg.Add(1);
    var (fi, loaded) = ᏑencoderCache.LoadOrStore(t, new encoderFunc([GoFunc("typeEncoder.func1")] (ж<encodeState> e, reflect.Value v, encOpts opts) => {
        Ꮡwg.Wait();
        Ꮡf.ValueSlot(e, v, opts);
    }));
    if (loaded) {
        return fi._ᶠ<encoderFunc>();
    }

    f = newTypeEncoder(t, true);
    Ꮡwg.Done();
    ᏑencoderCache.Store(t, (f).OrTypedNilFunc());
    return f;
}

internal static reflect.Type marshalerType;
internal static void initᴛmarshalerType() { marshalerType = reflect.TypeFor<Marshaler>(); }
internal static reflect.Type textMarshalerType;
internal static void initᴛtextMarshalerType() { textMarshalerType = reflect.TypeFor<encoding.TextMarshaler>(); }

internal static encoderFunc newTypeEncoder(reflect.Type t, bool allowAddr) {
    if (t.Kind() != reflect.Pointer && allowAddr && reflect.PointerTo(t).Implements(marshalerType)) {
        return newCondAddrEncoder(new encoderFunc(addrMarshalerEncoder), newTypeEncoder(t, false));
    }
    if (t.Implements(marshalerType)) {
        return marshalerEncoder;
    }
    if (t.Kind() != reflect.Pointer && allowAddr && reflect.PointerTo(t).Implements(textMarshalerType)) {
        return newCondAddrEncoder(new encoderFunc(addrTextMarshalerEncoder), newTypeEncoder(t, false));
    }
    if (t.Implements(textMarshalerType)) {
        return textMarshalerEncoder;
    }

    switch (t.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool: {
        return boolEncoder;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return intEncoder;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return uintEncoder;
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        return (float32Encoder is {} fnᴛ1 ? new encoderFunc(fnᴛ1) : null);
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return (float64Encoder is {} fnᴛ2 ? new encoderFunc(fnᴛ2) : null);
    }
    case var ᴛ when ᴛ == reflect.String: {
        return stringEncoder;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        return interfaceEncoder;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return newStructEncoder(t);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return newMapEncoder(t);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return newSliceEncoder(t);
    }
    case var ᴛ when ᴛ == reflect.Array: {
        return newArrayEncoder(t);
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        return newPtrEncoder(t);
    }
    default: {
        return unsupportedTypeEncoder;
    }}

}

internal static void invalidValueEncoder(ж<encodeState> e, reflect.Value v, encOpts _) {
    e.of(encodeState.ᏑBuffer).WriteString("null");
}

internal static partial void marshalerEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.Kind() == reflect.Pointer && v.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var (m, ok) = v.Interface()._<Marshaler>(ᐧ);
    if (!ok) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var (b, err) = m.MarshalJSON();
    if (err == nil) {
        Ꮡe.of(encodeState.ᏑBuffer).Grow(len(b));
        var @out = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
        (@out, err) = appendCompact(@out, b, opts.escapeHTML);
        e.Buffer.Write(@out);
    }
    if (err != nil) {
        e.error(new MarshalerErrorжerror(Ꮡ(new MarshalerError(v.Type(), err, "MarshalJSON"))));
    }
}

internal static partial void addrMarshalerEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    var va = v.Addr();
    if (va.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var m = va.Interface()._<Marshaler>();
    var (b, err) = m.MarshalJSON();
    if (err == nil) {
        Ꮡe.of(encodeState.ᏑBuffer).Grow(len(b));
        var @out = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
        (@out, err) = appendCompact(@out, b, opts.escapeHTML);
        e.Buffer.Write(@out);
    }
    if (err != nil) {
        e.error(new MarshalerErrorжerror(Ꮡ(new MarshalerError(v.Type(), err, "MarshalJSON"))));
    }
}

internal static partial void textMarshalerEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.Kind() == reflect.Pointer && v.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var (m, ok) = v.Interface()._<encoding.TextMarshaler>(ᐧ);
    if (!ok) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var (b, err) = m.MarshalText();
    if (err != nil) {
        e.error(new MarshalerErrorжerror(Ꮡ(new MarshalerError(v.Type(), err, "MarshalText"))));
    }
    var evalᴛ1 = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
    var evalᴛ2 = appendString(evalᴛ1, b, opts.escapeHTML);
    Ꮡe.of(encodeState.ᏑBuffer).Write(evalᴛ2);
}

internal static partial void addrTextMarshalerEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    var va = v.Addr();
    if (va.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    var m = va.Interface()._<encoding.TextMarshaler>();
    var (b, err) = m.MarshalText();
    if (err != nil) {
        e.error(new MarshalerErrorжerror(Ꮡ(new MarshalerError(v.Type(), err, "MarshalText"))));
    }
    var evalᴛ1 = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
    var evalᴛ2 = appendString(evalᴛ1, b, opts.escapeHTML);
    Ꮡe.of(encodeState.ᏑBuffer).Write(evalᴛ2);
}

internal static void boolEncoder(ж<encodeState> e, reflect.Value v, encOpts opts) {
    var b = e.of(encodeState.ᏑBuffer).AvailableBuffer();
    b = mayAppendQuote(b, opts.quoted);
    b = strconv.AppendBool(b, v.Bool());
    b = mayAppendQuote(b, opts.quoted);
    e.of(encodeState.ᏑBuffer).Write(b);
}

internal static void intEncoder(ж<encodeState> e, reflect.Value v, encOpts opts) {
    var b = e.of(encodeState.ᏑBuffer).AvailableBuffer();
    b = mayAppendQuote(b, opts.quoted);
    b = strconv.AppendInt(b, v.Int(), 10);
    b = mayAppendQuote(b, opts.quoted);
    e.of(encodeState.ᏑBuffer).Write(b);
}

internal static void uintEncoder(ж<encodeState> e, reflect.Value v, encOpts opts) {
    var b = e.of(encodeState.ᏑBuffer).AvailableBuffer();
    b = mayAppendQuote(b, opts.quoted);
    b = strconv.AppendUint(b, v.Uint(), 10);
    b = mayAppendQuote(b, opts.quoted);
    e.of(encodeState.ᏑBuffer).Write(b);
}

partial struct floatEncoder /*num:nint*/;

internal static void encode⁔(/*this*/ floatEncoder bits, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    var f = v.Float();
    if (math.IsInf(f, 0) || math.IsNaN(f)) {
        e.error(new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(v, strconv.FormatFloat(f, (byte)'g', -1, (nint)bits)))));
    }

    var b = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
    b = mayAppendQuote(b, opts.quoted);
    var abs = math.Abs(f);
    var fmt = (byte)'f';
    if (abs != 0D) {
        if (bits == 64 && (abs < 1e-6D || abs >= 1e21D) || bits == 32 && ((float32)abs < 1e-6F || (float32)abs >= 1e21F)) {
            fmt = (byte)'e';
        }
    }
    b = strconv.AppendFloat(b, f, fmt, -1, (nint)bits);
    if (fmt == 'e') {
        nint n = len(b);
        if (n >= 4 && b[n - 4] == 'e' && b[n - 3] == '-' && b[n - 2] == '0') {
            b[n - 2] = b[n - 1];
            b = b.slice(0, n - 1);
        }
    }
    b = mayAppendQuote(b, opts.quoted);
    Ꮡe.of(encodeState.ᏑBuffer).Write(b);
}

internal static Action<ж<encodeState>, reflect.Value, encOpts> float32Encoder;
internal static void initᴛfloat32Encoder() { float32Encoder = [GoWrapper("floatEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => (((floatEncoder)32)).encode(p1, p2, p3); }
internal static Action<ж<encodeState>, reflect.Value, encOpts> float64Encoder;
internal static void initᴛfloat64Encoder() { float64Encoder = [GoWrapper("floatEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => (((floatEncoder)64)).encode(p1, p2, p3); }

internal static void stringEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (AreEqual(v.Type(), numberType)) {
        @string numStr = v.String();
        if (numStr == ""u8) {
            numStr = "0";
        }
        if (!isValidNumber(numStr)) {
            e.error(fmt.Errorf("json: invalid number literal %q"u8, numStr));
        }
        var b = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
        b = mayAppendQuote(b, opts.quoted);
        b = append(b, numStr.ꓸꓸꓸ);
        b = mayAppendQuote(b, opts.quoted);
        Ꮡe.of(encodeState.ᏑBuffer).Write(b);
        return;
    }
    if (opts.quoted) {
        var b = appendString(default, v.String(), opts.escapeHTML);
        var evalᴛ1 = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
        var evalᴛ2 = appendString(evalᴛ1, b, false);
        Ꮡe.of(encodeState.ᏑBuffer).Write(evalᴛ2);
    } else {
        var evalᴛ3 = Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer();
        var evalᴛ4 = v.String();
        var evalᴛ5 = appendString(evalᴛ3, evalᴛ4, opts.escapeHTML);
        Ꮡe.of(encodeState.ᏑBuffer).Write(evalᴛ5);
    }
}

internal static bool isValidNumber(@string s) {
    if (s == ""u8) {
        return false;
    }

    if (s[0] == '-') {
        s = s[1..];
        if (s == ""u8) {
            return false;
        }
    }

    switch (ᐧ) {
    default: {
        return false;
    }
    case {} when s[0] is (byte)'0': {
        s = s[1..];
        break;
    }
    case {} when (byte)'1' <= s[0] && s[0] <= (byte)'9': {
        s = s[1..];
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
        }
        break;
    }}

    if (len(s) >= 2 && s[0] == '.' && '0' <= s[1] && s[1] <= '9') {
        s = s[2..];
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
        }
    }

    if (len(s) >= 2 && (s[0] == 'e' || s[0] == 'E')) {
        s = s[1..];
        if (s[0] == '+' || s[0] == '-') {
            s = s[1..];
            if (s == ""u8) {
                return false;
            }
        }
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
        }
    }

    return s == ""u8;
}

internal static void interfaceEncoder(ж<encodeState> e, reflect.Value v, encOpts opts) {
    if (v.IsNil()) {
        e.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    e.reflectValue(v.Elem(), opts);
}

internal static void unsupportedTypeEncoder(ж<encodeState> Ꮡe, reflect.Value v, encOpts _) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.error(new UnsupportedTypeErrorжerror(Ꮡ(new UnsupportedTypeError(v.Type()))));
}

partial struct structEncoder {
    internal structFields fields;
}

partial struct structFields {
    internal slice<field> list;
    internal map<@string, ж<field>> byExactName;
    internal map<@string, ж<field>> byFoldedName;
}

internal static void encode⁔(/*this*/ structEncoder se, ж<encodeState> e, reflect.Value v, encOpts opts) {
    var next = (byte)'{';
FieldLoop:
    foreach (var i in range(len(se.fields.list))) {
        var f = Ꮡ(se.fields.list, i);

        var fv = v;
        foreach (var (_, iΔ1) in range(f.index)) {
            if (fv.Kind() == reflect.Pointer) {
                if (fv.IsNil()) {
                    goto continue_FieldLoop;
                }
                fv = fv.Elem();
            }
            fv = fv.Field(iΔ1);
        }

        if ((f.omitEmpty && isEmptyValue(fv)) || (f.omitZero && (f.isZero == nil && fv.IsZero() || (f.isZero != nil && f.isZero(fv))))) {
            continue;
        }
        e.of(encodeState.ᏑBuffer).WriteByte(next);
        next = (byte)',';
        if (opts.escapeHTML) {
            e.of(encodeState.ᏑBuffer).WriteString(f.nameEscHTML);
        } else {
            e.of(encodeState.ᏑBuffer).WriteString(f.nameNonEsc);
        }
        opts.quoted = f.quoted;
        f.encoder(e, fv, opts);
continue_FieldLoop:;
    }
break_FieldLoop:;
    if (next == '{') {
        e.of(encodeState.ᏑBuffer).WriteString("{}");
    } else {
        e.of(encodeState.ᏑBuffer).WriteByte((byte)'}');
    }
}

internal static encoderFunc newStructEncoder(reflect.Type t) {
    var se = new structEncoder(fields: cachedTypeFields(t));
    var seʗ1 = se;
    return [GoWrapper("structEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => seʗ1.encode(p1, p2, p3);
}

partial struct mapEncoder {
    internal encoderFunc elemEnc;
}

internal static void encode⁔(/*this*/ mapEncoder me, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    {
        e.ptrLevel++; if (e.ptrLevel > startDetectingCyclesAfter) {
            @unsafe.Pointer ptr = v.UnsafePointer();
            var (_, ok) = e.ptrSeen[@unsafe.Pointer.OrTypedNil(ptr), ꟷ]; if (ok) {
                e.error(new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(v, fmt.Sprintf("encountered a cycle via %s"u8, v.Type())))));
            }
            e.ptrSeen[@unsafe.Pointer.OrTypedNil(ptr)] = new EmptyStruct();
            defer((ᴛ1, ᴛ2) => delete(ᴛ1, ᴛ2), Ꮡe.Value.ptrSeen, @unsafe.Pointer.OrTypedNil(ptr), ref ᒐ);
        }
    }
    Ꮡe.of(encodeState.ᏑBuffer).WriteByte((byte)'{');

    slice<reflectWithString> sv = new slice<reflectWithString>(v.Len(), () => new());
    ж<reflect.MapIter> mi = v.MapRange();
    error err = default;
    for (nint i = 0; mi.Next(); i++) {
        (sv[i].ks, err) = resolveKeyName(mi.Key()); if (err != nil) {
            e.error(fmt.Errorf("json: encoding error for type %q: %q"u8, v.Type().String(), err.Error()));
        }
        sv[i].v = mi.Value();
    }
    slices.SortFunc(sv, [GoFunc("mapEncoder.encode.func1")] (reflectWithString i, reflectWithString j) => strings.Compare(i.ks, j.ks));

    foreach (var (i, kv) in range(sv)) {
        if (i > 0) {
            Ꮡe.of(encodeState.ᏑBuffer).WriteByte((byte)',');
        }
        Ꮡe.of(encodeState.ᏑBuffer).Write(appendString(Ꮡe.of(encodeState.ᏑBuffer).AvailableBuffer(), kv.ks, opts.escapeHTML));
        Ꮡe.of(encodeState.ᏑBuffer).WriteByte((byte)':');
        me.elemEnc(Ꮡe, kv.v, opts);
    }
    Ꮡe.of(encodeState.ᏑBuffer).WriteByte((byte)'}');
    e.ptrLevel--;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static encoderFunc newMapEncoder(reflect.Type t) {
    switch (t.Key().Kind()) {
    case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        break;
    }
    default: {
        if (!t.Key().Implements(textMarshalerType)) {
            return unsupportedTypeEncoder;
        }
        break;
    }}

    var me = new mapEncoder(typeEncoder(t.Elem()));
    var meʗ1 = me;
    return [GoWrapper("mapEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => meʗ1.encode(p1, p2, p3);
}

internal static void encodeByteSlice(ж<encodeState> e, reflect.Value v, encOpts _) {
    if (v.IsNil()) {
        e.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }

    var s = v.Bytes();
    var b = e.of(encodeState.ᏑBuffer).AvailableBuffer();
    b = append(b, (byte)'"');
    b = base64.StdEncoding.AppendEncode(b, s);
    b = append(b, (byte)'"');
    e.of(encodeState.ᏑBuffer).Write(b);
}

partial struct sliceEncoder {
    internal encoderFunc arrayEnc;
}

internal partial struct encode_ptr /*dyn*/ {
    internal any ptr;
    internal nint len;
}

internal static void encode⁔(/*this*/ sliceEncoder se, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    {
        e.ptrLevel++; if (e.ptrLevel > startDetectingCyclesAfter) {
            ref var ptr = ref heap<encode_ptr>(new encode_ptr(@unsafe.Pointer.OrTypedNil(v.UnsafePointer()), v.Len()), out var Ꮡptr);
            var (_, ok) = e.ptrSeen[ptr, ꟷ]; if (ok) {
                e.error(new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(v, fmt.Sprintf("encountered a cycle via %s"u8, v.Type())))));
            }
            e.ptrSeen[ptr] = new EmptyStruct();
            defer((ᴛ1, ᴛ2) => delete(ᴛ1, ᴛ2), Ꮡe.Value.ptrSeen, ptr, ref ᒐ);
        }
    }
    se.arrayEnc(Ꮡe, v, opts);
    e.ptrLevel--;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial encoderFunc newSliceEncoder(reflect.Type t) {
    if (t.Elem().Kind() == reflect.Uint8) {
        var p = reflect.PointerTo(t.Elem());
        if (!p.Implements(marshalerType) && !p.Implements(textMarshalerType)) {
            return encodeByteSlice;
        }
    }
    var enc = new sliceEncoder(newArrayEncoder(t));
    var encʗ1 = enc;
    return [GoWrapper("sliceEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => encʗ1.encode(p1, p2, p3);
}

partial struct arrayEncoder {
    internal encoderFunc elemEnc;
}

internal static void encode⁔(/*this*/ arrayEncoder ae, ж<encodeState> e, reflect.Value v, encOpts opts) {
    e.of(encodeState.ᏑBuffer).WriteByte((byte)'[');
    nint n = v.Len();
    for (nint i = 0; i < n; i++) {
        if (i > 0) {
            e.of(encodeState.ᏑBuffer).WriteByte((byte)',');
        }
        ae.elemEnc(e, v.Index(i), opts);
    }
    e.of(encodeState.ᏑBuffer).WriteByte((byte)']');
}

internal static partial encoderFunc newArrayEncoder(reflect.Type t) {
    var enc = new arrayEncoder(typeEncoder(t.Elem()));
    var encʗ1 = enc;
    return [GoWrapper("arrayEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => encʗ1.encode(p1, p2, p3);
}

partial struct ptrEncoder {
    internal encoderFunc elemEnc;
}

internal static void encode⁔(/*this*/ ptrEncoder pe, ж<encodeState> Ꮡe, reflect.Value v, encOpts opts) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.IsNil()) {
        Ꮡe.of(encodeState.ᏑBuffer).WriteString("null");
        return;
    }
    {
        e.ptrLevel++; if (e.ptrLevel > startDetectingCyclesAfter) {
            var ptr = v.Interface();
            var (_, ok) = e.ptrSeen[ptr, ꟷ]; if (ok) {
                e.error(new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(v, fmt.Sprintf("encountered a cycle via %s"u8, v.Type())))));
            }
            e.ptrSeen[ptr] = new EmptyStruct();
            defer((ᴛ1, ᴛ2) => delete(ᴛ1, ᴛ2), Ꮡe.Value.ptrSeen, ptr, ref ᒐ);
        }
    }
    pe.elemEnc(Ꮡe, v.Elem(), opts);
    e.ptrLevel--;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial encoderFunc newPtrEncoder(reflect.Type t) {
    var enc = new ptrEncoder(typeEncoder(t.Elem()));
    var encʗ1 = enc;
    return [GoWrapper("ptrEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => encʗ1.encode(p1, p2, p3);
}

partial struct condAddrEncoder {
    internal encoderFunc canAddrEnc, elseEnc;
}

internal static partial void encode⁔(/*this*/ condAddrEncoder ce, ж<encodeState> e, reflect.Value v, encOpts opts) {
    if (v.CanAddr()) {
        ce.canAddrEnc(e, v, opts);
    } else {
        ce.elseEnc(e, v, opts);
    }
}

internal static encoderFunc newCondAddrEncoder(encoderFunc canAddrEnc, encoderFunc elseEnc) {
    var enc = new condAddrEncoder(canAddrEnc: canAddrEnc, elseEnc: elseEnc);
    var encʗ1 = enc;
    return [GoWrapper("condAddrEncoder.encode-fm")] (ж<encodeState> p1, reflect.Value p2, encOpts p3) => encʗ1.encode(p1, p2, p3);
}

internal static bool isValidTag(@string s) {
    if (s == ""u8) {
        return false;
    }
    foreach (var (_, c) in s) {
        switch (ᐧ) {
        case {} when strings.ContainsRune("!#$%&()*+-./:;<=>?@[]^_{|}~ ", c): {
            break;
        }
        case {} when !unicode.IsLetter(c) && !unicode.IsDigit(c): {
            return false;
        }}

    }
    return true;
}

internal static reflect.Type typeByIndex(reflect.Type t, slice<nint> index) {
    foreach (var (_, i) in range(index)) {
        if (t.Kind() == reflect.Pointer) {
            t = t.Elem();
        }
        t = t.Field(i).Type;
    }
    return t;
}

partial struct reflectWithString {
    internal reflect.Value v;
    internal @string ks;
}

internal static (@string, error) resolveKeyName(reflect.Value k) {
    if (k.Kind() == reflect.String) {
        return (k.String(), default);
    }
    var (tm, ok) = k.Interface()._<encoding.TextMarshaler>(ᐧ); if (ok) {
        if (k.Kind() == reflect.Pointer && k.IsNil()) {
            return ("", default);
        }
        var (buf, err) = tm.MarshalText();
        return ((@string)buf, err);
    }
    switch (k.Kind()) {
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return (strconv.FormatInt(k.Int(), 10), default);
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return (strconv.FormatUint(k.Uint(), 10), default);
    }}

    throw panic("unexpected map key type");
}

internal static slice<byte> appendString<Bytes>(slice<byte> dst, Bytes src, bool escapeHTML)
    where Bytes : /* []byte | string */ IByteSeq<Bytes, byte>, new()
{
    dst = append(dst, (byte)'"');
    nint start = 0;
    for (nint i = 0; i < len(src); ) {
        var b = src[i]; if (b < utf8.RuneSelf) {
            if (htmlSafeSet[b] || (!escapeHTML && safeSet[b])) {
                i++;
                continue;
            }
            dst = append(dst, src.slice(start, i).ꓸꓸꓸ);
            switch (b) {
            case (byte)'\\' or (byte)'"': {
                dst = append(dst, (byte)'\\', b);
                break;
            }
            case (byte)'\b': {
                dst = append(dst, (byte)'\\', (byte)'b');
                break;
            }
            case (byte)'\f': {
                dst = append(dst, (byte)'\\', (byte)'f');
                break;
            }
            case (byte)'\n': {
                dst = append(dst, (byte)'\\', (byte)'n');
                break;
            }
            case (byte)'\r': {
                dst = append(dst, (byte)'\\', (byte)'r');
                break;
            }
            case (byte)'\t': {
                dst = append(dst, (byte)'\\', (byte)'t');
                break;
            }
            default: {
                dst = append(dst, (byte)'\\', (byte)'u', (byte)'0', (byte)'0', hex[(b >> 4)], hex[(byte)(b & 0xF)]);
                break;
            }}

            i++;
            start = i;
            continue;
        }
        nint n = len(src) - i;
        if (n > utf8.UTFMax) {
            n = utf8.UTFMax;
        }
        var (c, size) = utf8.DecodeRuneInString(src.slice(i, i + n).ToGoString());
        if (c == utf8.RuneError && size == 1) {
            dst = append(dst, src.slice(start, i).ꓸꓸꓸ);
            dst = append(dst, ((@string)@"\ufffd").ꓸꓸꓸ);
            i += size;
            start = i;
            continue;
        }
        if (c == '\u2028' || c == '\u2029') {
            dst = append(dst, src.slice(start, i).ꓸꓸꓸ);
            dst = append(dst, (byte)'\\', (byte)'u', (byte)'2', (byte)'0', (byte)'2', hex[(c & 0xF)]);
            i += size;
            start = i;
            continue;
        }
        i += size;
    }
    dst = append(dst, src.slice(start).ꓸꓸꓸ);
    dst = append(dst, (byte)'"');
    return dst;
}

partial struct field {
    internal @string name;
    internal slice<byte> nameBytes;
    internal nint listIndex;
    internal @string nameNonEsc;
    internal @string nameEscHTML;
    internal bool tag;
    internal slice<nint> index;
    internal reflect.Type typ;
    internal bool omitEmpty;
    internal bool omitZero;
    internal Func<reflect.Value, bool> isZero;
    internal bool quoted;
    internal encoderFunc encoder;
}

public partial interface isZeroer {
    bool IsZero();
}

internal static reflect.Type isZeroerType;
internal static void initᴛisZeroerType() { isZeroerType = reflect.TypeFor<isZeroer>(); }

internal static structFields typeFields(reflect.Type t) {
    var current = slice<field>([]);
    var next = slice<field>([new(typ: t)]);

    map<reflect.Type, nint> count = default, nextCount = default;

    var visited = new map<reflect.Type, bool>{};

    slice<field> fields = default;

    slice<byte> nameEscBuf = default;

    while (len(next) > 0) {
        (current, next) = (next, current[..0]);
        (count, nextCount) = (nextCount, new map<reflect.Type, nint>{});

        foreach (var (_, f) in range(current)) {
            if (visited[f.typ]) {
                continue;
            }
            visited[f.typ] = true;

            for (nint i = 0; i < f.typ.NumField(); i++) {
                var sf = f.typ.Field(i);
                if (sf.Anonymous) {
                    var tΔ1 = sf.Type;
                    if (tΔ1.Kind() == reflect.Pointer) {
                        tΔ1 = tΔ1.Elem();
                    }
                    if (!sf.IsExported() && tΔ1.Kind() != reflect.Struct) {
                        continue;
                    }
                } else if (!sf.IsExported()) {
                    continue;
                }
                @string tag = sf.Tag.Get("json");
                if (tag == "-"u8) {
                    continue;
                }
                var (name, opts) = parseTag(tag);
                if (!isValidTag(name)) {
                    name = "";
                }
                var index = new slice<nint>(len(f.index) + 1);
                copy(index, f.index);
                index[len(f.index)] = i;

                var ft = sf.Type;
                if (ft.Name() == ""u8 && ft.Kind() == reflect.Pointer) {
                    ft = ft.Elem();
                }

                var quoted = false;
                if (opts.Contains("string")) {
                    switch (ft.Kind()) {
                    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.String: {
                        quoted = true;
                        break;
                    }}

                }

                if (name != ""u8 || !sf.Anonymous || ft.Kind() != reflect.Struct) {
                    var tagged = name != ""u8;
                    if (name == ""u8) {
                        name = sf.Name;
                    }
                    var field = new field(
                        name: name,
                        tag: tagged,
                        index: index,
                        typ: ft,
                        omitEmpty: opts.Contains("omitempty"),
                        omitZero: opts.Contains("omitzero"),
                        quoted: quoted
                    );
                    field.nameBytes = slice<byte>(field.name);

                    nameEscBuf = appendHTMLEscape(nameEscBuf[..0], field.nameBytes);
                    field.nameEscHTML = @""""u8 + ((sstring)nameEscBuf) + @""":"u8;
                    field.nameNonEsc = @""""u8 + field.name + @""":"u8;

                    if (field.omitZero) {
                        var tΔ2 = sf.Type;
                        switch (ᐧ) {
                        case {} when tΔ2.Kind() == reflect.Interface && tΔ2.Implements(isZeroerType): {
                            field.isZero = [GoFunc("typeFields.func1")] (reflect.Value v) => v.IsNil() || (v.Elem().Kind() == reflect.Pointer && v.Elem().IsNil()) || v.Interface()._<isZeroer>().IsZero();
                            break;
                        }
                        case {} when tΔ2.Kind() == reflect.Pointer && tΔ2.Implements(isZeroerType): {
                            field.isZero = [GoFunc("typeFields.func2")] (reflect.Value v) => v.IsNil() || v.Interface()._<isZeroer>().IsZero();
                            break;
                        }
                        case {} when tΔ2.Implements(isZeroerType): {
                            field.isZero = [GoFunc("typeFields.func3")] (reflect.Value v) => v.Interface()._<isZeroer>().IsZero();
                            break;
                        }
                        case {} when reflect.PointerTo(tΔ2).Implements(isZeroerType): {
                            field.isZero = [GoFunc("typeFields.func4")] (reflect.Value v) => {
                                if (!v.CanAddr()) {
                                    var v2 = reflect.New(v.Type()).Elem();
                                    v2.Set(v);
                                    v = v2;
                                }
                                return v.Addr().Interface()._<isZeroer>().IsZero();
                            };
                            break;
                        }}

                    }

                    fields = append(fields, field);
                    if (count[f.typ] > 1) {
                        fields = append(fields, fields[len(fields) - 1]);
                    }
                    continue;
                }

                nextCount[ft]++;
                if (nextCount[ft] == 1) {
                    next = append(next, new field(name: ft.Name(), index: index, typ: ft));
                }
            }
        }
    }

    slices.SortFunc(fields, [GoFunc("typeFields.func5")] (field a, field b) => {
        {
            nint c = strings.Compare(a.name, b.name); if (c != 0) {
                return c;
            }
        }
        {
            nint c = cmp.Compare(len(a.index), len(b.index)); if (c != 0) {
                return c;
            }
        }
        if (a.tag != b.tag) {
            if (a.tag) {
                return -1;
            }
            return +1;
        }
        return slices.Compare<slice<nint>, nint>(a.index, b.index);
    });

    var @out = fields[..0];
    for ((nint advance, nint i) = (0, 0); i < len(fields); i += advance) {
        var fi = fields[i];
        @string name = fi.name;
        for (advance = 1; i + advance < len(fields); advance++) {
            var fj = fields[i + advance];
            if (fj.name != name) {
                break;
            }
        }
        if (advance == 1) {
            @out = append(@out, fi);
            continue;
        }
        var (dominant, ok) = dominantField(fields.slice(i, i + advance));
        if (ok) {
            @out = append(@out, dominant);
        }
    }

    fields = @out;
    slices.SortFunc(fields, [GoFunc("typeFields.func6")] (field i, field j) => slices.Compare<slice<nint>, nint>(i.index, j.index));

    foreach (var i in range(len(fields))) {
        var f = Ꮡ(fields, i);
        f.encoder = typeEncoder(typeByIndex(t, f.index));
    }
    var exactNameIndex = new map<@string, ж<field>>(len(fields));
    var foldedNameIndex = new map<@string, ж<field>>(len(fields));
    foreach (var (i, field) in range(fields)) {
        fields[i].listIndex = i;
        exactNameIndex[field.name] = Ꮡ(fields, i);
        var (_, ok) = foldedNameIndex[builtin.tmpstring(foldName(field.nameBytes)), ꟷ]; if (!ok) {
            foldedNameIndex[((@string)foldName(field.nameBytes))] = Ꮡ(fields, i);
        }
    }
    return new structFields(fields, exactNameIndex, foldedNameIndex);
}

internal static (field, bool) dominantField(slice<field> fields) {
    if (len(fields) > 1 && len(fields[0].index) == len(fields[1].index) && fields[0].tag == fields[1].tag) {
        return (new field(), false);
    }
    return (fields[0], true);
}

internal static readonly ж<sync.Map> ᏑfieldCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map fieldCache => ref ((StaticBox<sync.Map>)ᏑfieldCache).ValueSlot;

internal static structFields cachedTypeFields(reflect.Type t) {
    var (fΔ1, ok) = ᏑfieldCache.Load(t); if (ok) {
        return fΔ1._<structFields>();
    }
    var (f, _) = ᏑfieldCache.LoadOrStore(t, typeFields(t));
    return f._<structFields>();
}

internal static slice<byte> mayAppendQuote(slice<byte> b, bool quoted) {
    if (quoted) {
        b = append(b, (byte)'"');
    }
    return b;
}

} // end json_package
