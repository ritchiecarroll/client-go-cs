// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using encoding = encoding_package;
using base64 = go.encoding.base64_package;
using fmt = fmt_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using unicode = unicode_package;
using utf16 = go.unicode.utf16_package;
using utf8 = go.unicode.utf8_package;
using go.encoding;
using go.unicode;
using json = go.encoding.json_package;
using ꓸꓸꓸUnmarshalOpt = variadic<json_package.UnmarshalOpt>;

partial class json_package {

public static error Unmarshal(slice<byte> data, any v, params ꓸꓸꓸUnmarshalOpt optsʗp) {
    var opts = optsʗp.sslice();

    ref var d = ref heap(new decodeState(), out var Ꮡd);

    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡd);
    }

    var err = checkValid(data, Ꮡd.Ꮡscan);
    if (err != nil) {
        return err;
    }

    Ꮡd.init(data);
    return Ꮡd.unmarshal(v);
}

partial interface Unmarshaler {
    error UnmarshalJSON(slice<byte> _);
}

internal static error unmarshal⁔(/*this*/ ж<decodeState> Ꮡd, any v) {
    ref var d = ref Ꮡd.DerefOrNull();

    var rv = reflect.ValueOf(v);
    if (rv.Kind() != reflect.Pointer || rv.IsNil()) {
        return new json.InvalidUnmarshalErrorжerror(Ꮡ(new InvalidUnmarshalError(reflect.TypeOf(v))));
    }

    d.scan.reset();
    Ꮡd.scanWhile(scanSkipSpace);
    var err = Ꮡd.value(rv);
    if (err != nil) {
        return d.addErrorContext(err);
    }
    if (d.savedError != nil) {
        return d.savedError;
    }
    if (len(d.savedStrictErrors) > 0) {
        return new UnmarshalStrictErrorжerror(Ꮡ(new UnmarshalStrictError(Errors: d.savedStrictErrors)));
    }
    return default;
}

partial struct errorContext {
    public reflect.Type Struct;
    public slice<@string> FieldStack;
}

public partial struct decodeState {
    internal slice<byte> data;
    internal nint off;
    internal nint opcode;
    internal scanner scan;
    internal ж<errorContext> errorContext;
    internal error savedError;
    internal bool useNumber;
    internal bool disallowUnknownFields;
    internal slice<error> savedStrictErrors;
    internal map<strictError, EmptyStruct> seenStrictErrors;
    internal slice<@string> strictFieldStack;
    internal bool caseSensitive;
    internal bool preserveInts;
    internal bool disallowDuplicateFields;
}

internal static nint readIndex⁔(/*this*/ ref decodeState d) {
    return d.off - 1;
}

internal static readonly @string phasePanicMsg = "JSON decoder out of sync - data changing underfoot?"u8;

internal static ж<decodeState> init⁔(/*this*/ ж<decodeState> Ꮡd, slice<byte> data) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.data = data;
    d.off = 0;
    d.savedError = default;
    if (d.errorContext != nil) {
        d.errorContext.Struct = default;
        d.errorContext.FieldStack = d.errorContext.FieldStack[..0];
    }
    d.strictFieldStack = d.strictFieldStack[..0];
    return Ꮡd;
}

internal static void saveError⁔(/*this*/ ref decodeState d, error err) {
    if (d.savedError == nil) {
        d.savedError = d.addErrorContext(err);
    }
}

internal static error addErrorContext⁔(/*this*/ ref decodeState d, error err) {
    if (d.errorContext != nil && (d.errorContext.Struct != nil || len(d.errorContext.FieldStack) > 0)) {
        switch (err.type()) {
        case ж<UnmarshalTypeError> errΔ1: {
            errΔ1.Struct = d.errorContext.Struct.Name();
            var fieldStack = d.errorContext.FieldStack;
            if (errΔ1.Field != ""u8) {
                fieldStack = append(fieldStack, errΔ1.Field);
            }
            errΔ1.Field = strings.Join(fieldStack, ".");
            break;
        }}
    }
    return err;
}

internal static void skip⁔(/*this*/ ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    var s = Ꮡd.Ꮡscan;
    var data = d.data;
    nint i = d.off;
    nint depth = len(s.parseState);
    for (;;) {
        nint op = s.step(s, data[i]);
        i++;
        if (len(s.parseState) < depth) {
            d.off = i;
            d.opcode = op;
            return;
        }
    }
}

internal static partial void scanNext⁔(/*this*/ ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (d.off < len(d.data)) {
        d.opcode = d.scan.step(Ꮡd.Ꮡscan, d.data[d.off]);
        d.off++;
    } else {
        d.opcode = Ꮡd.Ꮡscan.eof();
        d.off = len(d.data) + 1;
    }
}

internal static void scanWhile⁔(/*this*/ ж<decodeState> Ꮡd, nint op) {
    ref var d = ref Ꮡd.DerefOrNull();

    var s = Ꮡd.Ꮡscan;
    var data = d.data;
    nint i = d.off;
    while (i < len(data)) {
        nint newOp = s.step(s, data[i]);
        i++;
        if (newOp != op) {
            d.opcode = newOp;
            d.off = i;
            return;
        }
    }

    d.off = len(data) + 1;
    d.opcode = Ꮡd.Ꮡscan.eof();
}

internal static void rescanLiteral⁔(/*this*/ ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    var data = d.data;
    nint i = d.off;
Switch:
    switch (data[i - 1]) {
    case (byte)'"': {
        for (; i < len(data); i++) {
            switch (data[i]) {
            case (byte)'\\': {
                i++;
                break;
            }
            case (byte)'"': {
                i++;
                goto break_Switch;
                break;
            }}

        }
        break;
    }
    case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9' or (byte)'-': {
        for (; i < len(data); i++) {
            switch (data[i]) {
            case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9' or (byte)'.' or (byte)'e' or (byte)'E' or (byte)'+' or (byte)'-': {
                break;
            }
            default: {
                goto break_Switch;
                break;
            }}

        }
        break;
    }
    case (byte)'t': {
        i += len("rue");
        break;
    }
    case (byte)'f': {
        i += len("alse");
        break;
    }
    case (byte)'n': {
        i += len("ull");
        break;
    }}

    break_Switch:;
    if (i < len(data)) {
        d.opcode = stateEndValue(Ꮡd.Ꮡscan, data[i]);
    } else {
        d.opcode = scanEnd;
    }
    d.off = i + 1;
}

internal static error value⁔(/*this*/ ж<decodeState> Ꮡd, reflect.Value v) {
    ref var d = ref Ꮡd.DerefOrNull();

    switch (d.opcode) {
    default: {
        throw panic(phasePanicMsg);
        break;
    }
    case var ᴛ when ᴛ == scanBeginArray: {
        if (v.IsValid()) {
            var err = Ꮡd.Δarray(v); if (err != nil) {
                return err;
            }
        } else {
            Ꮡd.skip();
        }
        Ꮡd.scanNext();
        break;
    }
    case var ᴛ when ᴛ == scanBeginObject: {
        if (v.IsValid()) {
            var err = Ꮡd.@object(v); if (err != nil) {
                return err;
            }
        } else {
            Ꮡd.skip();
        }
        Ꮡd.scanNext();
        break;
    }
    case var ᴛ when ᴛ == scanBeginLiteral: {
        nint start = d.readIndex();
        Ꮡd.rescanLiteral();

        if (v.IsValid()) {
            var evalᴛ1 = d.readIndex();
            var err = d.literalStore(d.data.slice(start, evalᴛ1), v, false); if (err != nil) {
                return err;
            }
        }
        break;
    }}

    return default;
}

partial struct unquotedValue {
}

internal static any valueQuoted⁔(/*this*/ ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    switch (d.opcode) {
    default: {
        throw panic(phasePanicMsg);
        break;
    }
    case var ᴛ when ᴛ == scanBeginArray || ᴛ == scanBeginObject: {
        Ꮡd.skip();
        Ꮡd.scanNext();
        break;
    }
    case var ᴛ when ᴛ == scanBeginLiteral: {
        var v = Ꮡd.literalInterface();
        switch (v.type()) {
        case null:
        case @string _: {
            return v;
        }}

        break;
    }}

    return new unquotedValue();
}

internal static (Unmarshaler, encoding.TextUnmarshaler, reflect.Value) indirect(reflect.Value v, bool decodingNull) {
    var v0 = v;
    var haveAddr = false;

    if (v.Kind() != reflect.Pointer && v.Type().Name() != ""u8 && v.CanAddr()) {
        haveAddr = true;
        v = v.Addr();
    }
    for (;;) {
        if (v.Kind() == reflect.Interface && !v.IsNil()) {
            var e = v.Elem();
            if (e.Kind() == reflect.Pointer && !e.IsNil() && (!decodingNull || e.Elem().Kind() == reflect.Pointer)) {
                haveAddr = false;
                v = e;
                continue;
            }
        }

        if (v.Kind() != reflect.Pointer) {
            break;
        }

        if (decodingNull && v.CanSet()) {
            break;
        }

        if (v.Elem().Kind() == reflect.Interface && v.Elem().Elem().Equal(v)) {
            v = v.Elem();
            break;
        }
        if (v.IsNil()) {
            v.Set(reflect.New(v.Type().Elem()));
        }
        if (v.Type().NumMethod() > 0 && v.CanInterface()) {
            {
                var (u, ok) = v.Interface()._<Unmarshaler>(ᐧ); if (ok) {
                    return (u, default, new reflect.Value());
                }
            }
            if (!decodingNull) {
                var (u, ok) = v.Interface()._<encoding.TextUnmarshaler>(ᐧ); if (ok) {
                    return (default, u, new reflect.Value());
                }
            }
        }

        if (haveAddr) {
            v = v0;
            haveAddr = false;
        } else {
            v = v.Elem();
        }
    }
    return (default, default, v);
}

internal static error Δarray⁔(/*this*/ ж<decodeState> Ꮡd, reflect.Value v) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    var (u, ut, pv) = indirect(v, false);
    if (u != nil) {
        nint start = d.readIndex();
        Ꮡd.skip();
        return u.UnmarshalJSON(d.data.slice(start, d.off));
    }
    if (ut != nil) {
        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "array", Type: v.Type(), Offset: (int64)d.off))));
        Ꮡd.skip();
        return default;
    }
    v = pv;

    var exprᴛ1 = v.Kind();
    var matchᴛ2 = exprᴛ1 == reflect.Interface || (exprᴛ1 == reflect.Array || exprᴛ1 == reflect.Slice);
    if (exprᴛ1 == reflect.Interface) {
        if (v.NumMethod() == 0) {
            var ai = Ꮡd.arrayInterface();
            v.Set(reflect.ValueOf(ai));
            return default;
        }
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ2) { /* default: */
        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "array", Type: v.Type(), Offset: (int64)d.off))));
        Ꮡd.skip();
        return default;
    }
    if (exprᴛ1 == reflect.Array || exprᴛ1 == reflect.Slice) {
        do {
            break;
        } while (false);
    }

    nint origStrictFieldStackLen = len(d.strictFieldStack);
    defer([GoFunc("(*decodeState).array.func1")] () => {
        Ꮡd.Value.strictFieldStack = Ꮡd.Value.strictFieldStack.slice(0, origStrictFieldStackLen);
    }, ref ᒐ);

    nint i = 0;
    for (;;) {
        Ꮡd.scanWhile(scanSkipSpace);
        if (d.opcode == scanEndArray) {
            break;
        }

        if (v.Kind() == reflect.Slice) {
            if (i >= v.Cap()) {
                v.Grow(1);
            }
            if (i >= v.Len()) {
                v.SetLen(i + 1);
            }
        }

        d.appendStrictFieldStackIndex(i);
        if (i < v.Len()) {
            var err = Ꮡd.value(v.Index(i)); if (err != nil) {
                return err;
            }
        } else {
            var err = Ꮡd.value(new reflect.Value()); if (err != nil) {
                return err;
            }
        }
        d.strictFieldStack = d.strictFieldStack.slice(0, origStrictFieldStackLen);
        i++;

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.opcode == scanEndArray) {
            break;
        }
        if (d.opcode != scanArrayValue) {
            throw panic(phasePanicMsg);
        }
    }

    if (i < v.Len()) {
        if (v.Kind() == reflect.Array) {
            for (; i < v.Len(); i++) {
                v.Index(i).SetZero();
            }
        } else {
            v.SetLen(i);
        }
    }
    if (i == 0 && v.Kind() == reflect.Slice) {
        v.Set(reflect.MakeSlice(v.Type(), 0, 0));
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<byte> nullLiteral = slice<byte>("null"u8);
internal static reflect.Type textUnmarshalerType = reflect.TypeFor<encoding.TextUnmarshaler>();

internal static error object⁔(/*this*/ ж<decodeState> Ꮡd, reflect.Value v) {
    ref var d = ref Ꮡd.DerefOrNull();

    var (u, ut, pv) = indirect(v, false);
    if (u != nil) {
        nint start = d.readIndex();
        Ꮡd.skip();
        return u.UnmarshalJSON(d.data.slice(start, d.off));
    }
    if (ut != nil) {
        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "object", Type: v.Type(), Offset: (int64)d.off))));
        Ꮡd.skip();
        return default;
    }
    v = pv;
    var t = v.Type();

    if (v.Kind() == reflect.Interface && v.NumMethod() == 0) {
        var oi = Ꮡd.objectInterface();
        v.Set(reflect.ValueOf(oi));
        return default;
    }

    ref var fields = ref heap(new structFields(), out var Ꮡfields);
    Action<nint, @string> checkDuplicateField = default;

    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Map: {
        switch (t.Key().Kind()) {
        case var ᴛ4 when ᴛ4 == reflect.String || ᴛ4 == reflect.Int || ᴛ4 == reflect.Int8 || ᴛ4 == reflect.Int16 || ᴛ4 == reflect.Int32 || ᴛ4 == reflect.Int64 || ᴛ4 == reflect.Uint || ᴛ4 == reflect.Uint8 || ᴛ4 == reflect.Uint16 || ᴛ4 == reflect.Uint32 || ᴛ4 == reflect.Uint64 || ᴛ4 == reflect.Uintptr: {
            break;
        }
        default: {
            if (!reflect.PointerTo(t.Key()).Implements(textUnmarshalerType)) {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "object", Type: t, Offset: (int64)d.off))));
                Ꮡd.skip();
                return default;
            }
            break;
        }}

        if (v.IsNil()) {
            v.Set(reflect.MakeMap(t));
        }

        if (d.disallowDuplicateFields) {
            ref var seenKeys = ref heap<map<@string, EmptyStruct>>(out var ᏑseenKeys);
            checkDuplicateField = [GoFunc("(*decodeState).object.func1")] (nint fieldNameIndex, @string fieldName) => {
                if (ᏑseenKeys.ValueSlot == nil) {
                    ᏑseenKeys.ValueSlot = new map<@string, EmptyStruct>{};
                }
                var (_, seen) = ᏑseenKeys.ValueSlot[fieldName, ꟷ]; if (seen) {
                    Ꮡd.Value.saveStrictError(Ꮡd.Value.newFieldError(duplicateStrictErrType, fieldName));
                } else {
                    ᏑseenKeys.ValueSlot[fieldName] = new EmptyStruct();
                }
            };
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        fields = cachedTypeFields(t);

        if (d.disallowDuplicateFields) {
            if (len(fields.list) <= 64) {
                uint64 seenKeys = default;
                checkDuplicateField = [GoFunc("(*decodeState).object.func2")] (nint fieldNameIndex, @string fieldName) => {
                    if ((seenKeys & (((uint64)1).Lsh((int64)(fieldNameIndex)))) != 0) {
                        Ꮡd.Value.saveStrictError(Ꮡd.Value.newFieldError(duplicateStrictErrType, fieldName));
                    } else {
                        seenKeys = seenKeys | (((uint64)1).Lsh((int64)(fieldNameIndex)));
                    }
                };
            } else {
                ref var seenIndexes = ref heap<slice<bool>>(out var ᏑseenIndexes);
                var fieldsʗ1 = fields;
                checkDuplicateField = [GoFunc("(*decodeState).object.func3")] (nint fieldNameIndex, @string fieldName) => {
                    if (ᏑseenIndexes.ValueSlot == nil) {
                        ᏑseenIndexes.ValueSlot = new slice<bool>(len(fieldsʗ1.list));
                    }
                    if (ᏑseenIndexes.ValueSlot[fieldNameIndex]) {
                        Ꮡd.Value.saveStrictError(Ꮡd.Value.newFieldError(duplicateStrictErrType, fieldName));
                    } else {
                        ᏑseenIndexes.ValueSlot[fieldNameIndex] = true;
                    }
                };
            }
        }
        break;
    }
    default: {
        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "object", Type: t, Offset: (int64)d.off))));
        Ꮡd.skip();
        return default;
    }}

    reflect.Value mapElem = new(nil);
    errorContext origErrorContext = default;
    if (d.errorContext != nil) {
        origErrorContext = d.errorContext.Value;
    }
    nint origStrictFieldStackLen = len(d.strictFieldStack);

    for (;;) {
        Ꮡd.scanWhile(scanSkipSpace);
        if (d.opcode == scanEndObject) {
            break;
        }
        if (d.opcode != scanBeginLiteral) {
            throw panic(phasePanicMsg);
        }

        nint start = d.readIndex();
        Ꮡd.rescanLiteral();
        var evalᴛ1 = d.readIndex();
        var item = d.data.slice(start, evalᴛ1);
        var (key, ok) = unquoteBytes(item);
        if (!ok) {
            throw panic(phasePanicMsg);
        }

        reflect.Value subv = new(nil);
        var destring = false;

        if (v.Kind() == reflect.Map) {
            var elemType = t.Elem();
            if (!mapElem.IsValid()) {
                mapElem = reflect.New(elemType).Elem();
            } else {
                mapElem.SetZero();
            }
            subv = mapElem;
            if (checkDuplicateField != nil) {
                checkDuplicateField(0, (@string)key);
            }
            d.appendStrictFieldStackKey((@string)key);
        } else {
            var f = fields.byExactName[builtin.tmpstring(key)];
            if (f == nil && !d.caseSensitive) {
                var evalᴛ2 = foldName(key);
                f = fields.byFoldedName[builtin.tmpstring(evalᴛ2)];
            }
            if (f != nil) {
                if (checkDuplicateField != nil) {
                    checkDuplicateField(f.listIndex, f.name);
                }
                subv = v;
                destring = f.quoted;
                if (d.errorContext == nil) {
                    d.errorContext = @new<errorContext>();
                }
                foreach (var (i, ind) in range(f.index)) {
                    if (subv.Kind() == reflect.Pointer) {
                        if (subv.IsNil()) {
                            if (!subv.CanSet()) {
                                d.saveError(fmt.Errorf("json: cannot set embedded pointer to unexported struct: %v"u8, subv.Type().Elem()));
                                subv = new reflect.Value();
                                destring = false;
                                break;
                            }
                            subv.Set(reflect.New(subv.Type().Elem()));
                        }
                        subv = subv.Elem();
                    }
                    if (i < len(f.index) - 1) {
                        var evalᴛ3 = subv.Type();
                        var evalᴛ4 = evalᴛ3.Field(ind);
                        d.errorContext.FieldStack = append(
                            d.errorContext.FieldStack,
                            evalᴛ4.Name);
                    }
                    subv = subv.Field(ind);
                }
                d.errorContext.Struct = t;
                d.errorContext.FieldStack = append(d.errorContext.FieldStack, f.name);
                d.appendStrictFieldStackKey(f.name);
            } else if (d.disallowUnknownFields) {
                d.saveStrictError(d.newFieldError(unknownStrictErrType, (@string)key));
            }
        }

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.opcode != scanObjectKey) {
            throw panic(phasePanicMsg);
        }
        Ꮡd.scanWhile(scanSkipSpace);

        if (destring) {
            var switchᴛ1 = Ꮡd.valueQuoted();
            switch (switchᴛ1.type()) {
            case null: {
                {
                    var err = d.literalStore(nullLiteral, subv, false); if (err != nil) {
                        return err;
                    }
                }
                break;
            }
            case @string qv: {
                {
                    var err = d.literalStore(slice<byte>(qv), subv, true); if (err != nil) {
                        return err;
                    }
                }
                break;
            }
            default: {
                var qv = switchᴛ1;
                d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal unquoted value into %v"u8, subv.Type()));
                break;
            }}
        } else {
            var err = Ꮡd.value(subv); if (err != nil) {
                return err;
            }
        }

        if (v.Kind() == reflect.Map) {
            var kt = t.Key();
            reflect.Value kv = new(nil);
            if (reflect.PointerTo(kt).Implements(textUnmarshalerType)) {
                kv = reflect.New(kt);
                var err = d.literalStore(item, kv, true); if (err != nil) {
                    return err;
                }
                kv = kv.Elem();
            } else {
                switch (kt.Kind()) {
                case var ᴛ when ᴛ == reflect.String: {
                    kv = reflect.New(kt).Elem();
                    kv.SetString((@string)key);
                    break;
                }
                case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
                    @string s = (@string)key;
                    var (n, err) = strconv.ParseInt(s, 10, 64);
                    if (err != nil || kt.OverflowInt(n)) {
                        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + s, Type: kt, Offset: (int64)(start + 1)))));
                        break;
                    }
                    kv = reflect.New(kt).Elem();
                    kv.SetInt(n);
                    break;
                }
                case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
                    @string s = (@string)key;
                    var (n, err) = strconv.ParseUint(s, 10, 64);
                    if (err != nil || kt.OverflowUint(n)) {
                        d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + s, Type: kt, Offset: (int64)(start + 1)))));
                        break;
                    }
                    kv = reflect.New(kt).Elem();
                    kv.SetUint(n);
                    break;
                }
                default: {
                    throw panic("json: Unexpected key type");
                    break;
                }}

            }
            if (kv.IsValid()) {
                v.SetMapIndex(kv, subv);
            }
        }

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.errorContext != nil) {
            d.errorContext.FieldStack = d.errorContext.FieldStack.slice(0, len(origErrorContext.FieldStack));
            d.errorContext.Struct = origErrorContext.Struct;
        }
        d.strictFieldStack = d.strictFieldStack.slice(0, origStrictFieldStackLen);
        if (d.opcode == scanEndObject) {
            break;
        }
        if (d.opcode != scanObjectValue) {
            throw panic(phasePanicMsg);
        }
    }
    return default;
}

internal static (any, error) convertNumber⁔(/*this*/ ref decodeState d, @string s) {
    if (d.useNumber) {
        return ((Number)s, default);
    }

    if (d.preserveInts && !strings.Contains(s, ".")) {
        var (i, errΔ1) = strconv.ParseInt(s, 10, 64); if (errΔ1 == nil) {
            return (i, default);
        }
    }

    var (f, err) = strconv.ParseFloat(s, 64);
    if (err != nil) {
        return (default, new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + s, Type: reflect.TypeFor<float64>(), Offset: (int64)d.off))));
    }
    return (f, default);
}

internal static reflect.Type numberType = reflect.TypeFor<Number>();

internal static error literalStore⁔(/*this*/ ref decodeState d, slice<byte> item, reflect.Value v, bool fromQuoted) {
    if (len(item) == 0) {
        d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type()));
        return default;
    }
    var isNull = item[0] == 'n';
    var (u, ut, pv) = indirect(v, isNull);
    if (u != nil) {
        return u.UnmarshalJSON(item);
    }
    if (ut != nil) {
        if (item[0] != '"') {
            if (fromQuoted) {
                d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type()));
                return default;
            }
            ref var val = ref heap<@string>("number", out var Ꮡval);
            switch (item[0]) {
            case (byte)'n': {
                val = "null";
                break;
            }
            case (byte)'t' or (byte)'f': {
                val = "bool";
                break;
            }}

            d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: val, Type: v.Type(), Offset: (int64)d.readIndex()))));
            return default;
        }
        var (s, ok) = unquoteBytes(item);
        if (!ok) {
            if (fromQuoted) {
                return fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type());
            }
            throw panic(phasePanicMsg);
        }
        return ut.UnmarshalText(s);
    }

    v = pv;

    var c = item[0];
    switch (c) {
    case (byte)'n': {
        if (fromQuoted && ((sstring)item) != "null"u8) {
            d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type()));
            break;
        }
        switch (v.Kind()) {
        case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Pointer || ᴛ == reflect.Map || ᴛ == reflect.Slice: {
            v.SetZero();
            break;
        }}

        break;
    }
    case (byte)'t' or (byte)'f': {
        var value = item[0] == 't';
        if (fromQuoted && ((sstring)item) != "true"u8 && ((sstring)item) != "false"u8) {
            d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type()));
            break;
        }
        switch (v.Kind()) {
        default: {
            if (fromQuoted) {
                d.saveError(fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type()));
            } else {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "bool", Type: v.Type(), Offset: (int64)d.readIndex()))));
            }
            break;
        }
        case var ᴛ when ᴛ == reflect.Bool: {
            v.SetBool(value);
            break;
        }
        case var ᴛ when ᴛ == reflect.Interface: {
            if (v.NumMethod() == 0) {
                v.Set(reflect.ValueOf(value));
            } else {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "bool", Type: v.Type(), Offset: (int64)d.readIndex()))));
            }
            break;
        }}

        break;
    }
    case (byte)'"': {
        var (s, ok) = unquoteBytes(item);
        if (!ok) {
            if (fromQuoted) {
                return fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type());
            }
            throw panic(phasePanicMsg);
        }
        switch (v.Kind()) {
        default: {
            d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "string", Type: v.Type(), Offset: (int64)d.readIndex()))));
            break;
        }
        case var ᴛ when ᴛ == reflect.Slice: {
            if (v.Type().Elem().Kind() != reflect.Uint8) {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "string", Type: v.Type(), Offset: (int64)d.readIndex()))));
                break;
            }
            var b = new slice<byte>(base64.StdEncoding.DecodedLen(len(s)));
            var (n, err) = base64.StdEncoding.Decode(b, s);
            if (err != nil) {
                d.saveError(err);
                break;
            }
            v.SetBytes(b.slice(0, n));
            break;
        }
        case var ᴛ when ᴛ == reflect.String: {
            @string t = (@string)s;
            if (AreEqual(v.Type(), numberType) && !isValidNumber(t)) {
                return fmt.Errorf("json: invalid number literal, trying to unmarshal %q into Number"u8, item);
            }
            v.SetString(t);
            break;
        }
        case var ᴛ when ᴛ == reflect.Interface: {
            if (v.NumMethod() == 0) {
                v.Set(reflect.ValueOf((@string)s));
            } else {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "string", Type: v.Type(), Offset: (int64)d.readIndex()))));
            }
            break;
        }}

        break;
    }
    default: {
        if (c != '-' && (c < '0' || c > '9')) {
            if (fromQuoted) {
                return fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type());
            }
            throw panic(phasePanicMsg);
        }
        switch (v.Kind()) {
        default: {
            if (v.Kind() == reflect.String && AreEqual(v.Type(), numberType)) {
                v.SetString((@string)item);
                break;
            }
            if (fromQuoted) {
                return fmt.Errorf("json: invalid use of ,string struct tag, trying to unmarshal %q into %v"u8, item, v.Type());
            }
            d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number", Type: v.Type(), Offset: (int64)d.readIndex()))));
            break;
        }
        case var ᴛ when ᴛ == reflect.Interface: {
            var (n, err) = d.convertNumber((@string)item);
            if (err != nil) {
                d.saveError(err);
                break;
            }
            if (v.NumMethod() != 0) {
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number", Type: v.Type(), Offset: (int64)d.readIndex()))));
                break;
            }
            v.Set(reflect.ValueOf(n));
            break;
        }
        case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
            var (n, err) = strconv.ParseInt((@string)item, 10, 64);
            if (err != nil || v.OverflowInt(n)) {
                var evalᴛ1 = v.Type();
                var evalᴛ2 = d.readIndex();
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + ((sstring)item), Type: evalᴛ1, Offset: (int64)evalᴛ2))));
                break;
            }
            v.SetInt(n);
            break;
        }
        case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
            var (n, err) = strconv.ParseUint((@string)item, 10, 64);
            if (err != nil || v.OverflowUint(n)) {
                var evalᴛ3 = v.Type();
                var evalᴛ4 = d.readIndex();
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + ((sstring)item), Type: evalᴛ3, Offset: (int64)evalᴛ4))));
                break;
            }
            v.SetUint(n);
            break;
        }
        case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
            var evalᴛ5 = v.Type();
            var evalᴛ6 = evalᴛ5.Bits();
            var (n, err) = strconv.ParseFloat((@string)item, evalᴛ6);
            if (err != nil || v.OverflowFloat(n)) {
                var evalᴛ7 = v.Type();
                var evalᴛ8 = d.readIndex();
                d.saveError(new json.UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(Value: "number "u8 + ((sstring)item), Type: evalᴛ7, Offset: (int64)evalᴛ8))));
                break;
            }
            v.SetFloat(n);
            break;
        }}

        break;
    }}

    return default;
}

internal static any /*val*/ valueInterface⁔(/*this*/ ж<decodeState> Ꮡd) {
    any val = default;
    ref var d = ref Ꮡd.DerefOrNull();

    switch (d.opcode) {
    default: {
        throw panic(phasePanicMsg);
        break;
    }
    case var ᴛ when ᴛ == scanBeginArray: {
        val = Ꮡd.arrayInterface();
        Ꮡd.scanNext();
        break;
    }
    case var ᴛ when ᴛ == scanBeginObject: {
        val = Ꮡd.objectInterface();
        Ꮡd.scanNext();
        break;
    }
    case var ᴛ when ᴛ == scanBeginLiteral: {
        val = Ꮡd.literalInterface();
        break;
    }}

    return val;
}

internal static slice<any> arrayInterface⁔(/*this*/ ж<decodeState> Ꮡd) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    nint origStrictFieldStackLen = len(d.strictFieldStack);
    defer([GoFunc("(*decodeState).arrayInterface.func1")] () => {
        Ꮡd.Value.strictFieldStack = Ꮡd.Value.strictFieldStack.slice(0, origStrictFieldStackLen);
    }, ref ᒐ);

    slice<any> v = new slice<any>(0);
    for (;;) {
        Ꮡd.scanWhile(scanSkipSpace);
        if (d.opcode == scanEndArray) {
            break;
        }

        d.appendStrictFieldStackIndex(len(v));
        v = append(v, Ꮡd.valueInterface());
        d.strictFieldStack = d.strictFieldStack.slice(0, origStrictFieldStackLen);

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.opcode == scanEndArray) {
            break;
        }
        if (d.opcode != scanArrayValue) {
            throw panic(phasePanicMsg);
        }
    }
    return v;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static map<@string, any> objectInterface⁔(/*this*/ ж<decodeState> Ꮡd) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    nint origStrictFieldStackLen = len(d.strictFieldStack);
    defer([GoFunc("(*decodeState).objectInterface.func1")] () => {
        Ꮡd.Value.strictFieldStack = Ꮡd.Value.strictFieldStack.slice(0, origStrictFieldStackLen);
    }, ref ᒐ);

    var m = new map<@string, any>();
    for (;;) {
        Ꮡd.scanWhile(scanSkipSpace);
        if (d.opcode == scanEndObject) {
            break;
        }
        if (d.opcode != scanBeginLiteral) {
            throw panic(phasePanicMsg);
        }

        nint start = d.readIndex();
        Ꮡd.rescanLiteral();
        var evalᴛ1 = d.readIndex();
        var item = d.data.slice(start, evalᴛ1);
        var (key, ok) = unquote(item);
        if (!ok) {
            throw panic(phasePanicMsg);
        }

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.opcode != scanObjectKey) {
            throw panic(phasePanicMsg);
        }
        Ꮡd.scanWhile(scanSkipSpace);

        if (d.disallowDuplicateFields) {
            var (_, exists) = m[key, ꟷ]; if (exists) {
                d.saveStrictError(d.newFieldError(duplicateStrictErrType, key));
            }
        }

        d.appendStrictFieldStackKey(key);
        m[key] = Ꮡd.valueInterface();
        d.strictFieldStack = d.strictFieldStack.slice(0, origStrictFieldStackLen);

        if (d.opcode == scanSkipSpace) {
            Ꮡd.scanWhile(scanSkipSpace);
        }
        if (d.opcode == scanEndObject) {
            break;
        }
        if (d.opcode != scanObjectValue) {
            throw panic(phasePanicMsg);
        }
    }
    return m;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static any literalInterface⁔(/*this*/ ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    nint start = d.readIndex();
    Ꮡd.rescanLiteral();

    var evalᴛ1 = d.readIndex();
    var item = d.data.slice(start, evalᴛ1);

    var c = item[0];
    switch (c) {
    case (byte)'n': {
        return default;
    }
    case (byte)'t' or (byte)'f': {
        return c == 't';
    }
    case (byte)'"': {
        var (s, ok) = unquote(item);
        if (!ok) {
            throw panic(phasePanicMsg);
        }
        return s;
    }
    default: {
        if (c != '-' && (c < '0' || c > '9')) {
            throw panic(phasePanicMsg);
        }
        var (n, err) = d.convertNumber((@string)item);
        if (err != nil) {
            d.saveError(err);
        }
        return n;
    }}

}

internal static rune getu4(slice<byte> s) {
    if (len(s) < 6 || s[0] != '\\' || s[1] != 'u') {
        return -1;
    }
    rune r = default;
    foreach (var (_, vᴛ1) in range(s[2..6])) {
        var c = vᴛ1;

        switch (ᐧ) {
        case {} when (byte)'0' <= c && c <= (byte)'9': {
            c = (byte)(c - '0');
            break;
        }
        case {} when (byte)'a' <= c && c <= (byte)'f': {
            c = (byte)(c - 'a' + 10);
            break;
        }
        case {} when (byte)'A' <= c && c <= (byte)'F': {
            c = (byte)(c - 'A' + 10);
            break;
        }
        default: {
            return -1;
        }}

        r = r * 16 + (rune)c;
    }
    return r;
}

internal static (@string t, bool ok) unquote(slice<byte> s) {
    @string t = default;
    bool ok = default;

    (s, ok) = unquoteBytes(s);
    t = (@string)s;
    return (t, ok);
}

internal static (slice<byte> t, bool ok) unquoteBytes(slice<byte> s) {
    slice<byte> t = default;
    bool ok = default;

    if (len(s) < 2 || s[0] != '"' || s[len(s) - 1] != '"') {
        return (t, ok);
    }
    s = s.slice(1, len(s) - 1);

    nint r = 0;
    while (r < len(s)) {
        var c = s[r];
        if (c == '\\' || c == '"' || c < ' ') {
            break;
        }
        if (c < utf8.RuneSelf) {
            r++;
            continue;
        }
        var (rr, size) = utf8.DecodeRune(s.slice(r));
        if (rr == utf8.RuneError && size == 1) {
            break;
        }
        r += size;
    }
    if (r == len(s)) {
        return (s, true);
    }

    var b = new slice<byte>(len(s) + (nint)(2 * utf8.UTFMax));
    nint w = copy(b, s.slice(0, r));
    while (r < len(s)) {
        if (w >= len(b) - (nint)(2 * utf8.UTFMax)) {
            var nb = new slice<byte>((len(b) + (nint)utf8.UTFMax) * 2);
            copy(nb, b.slice(0, w));
            b = nb;
        }
        var c = s[r];
        switch (ᐧ) {
        case {} when c is (byte)'\\': {
            r++;
            if (r >= len(s)) {
                return (t, ok);
            }
            switch (s[r]) {
            default: {
                return (t, ok);
            }
            case (byte)'"' or (byte)'\\' or (byte)'/' or (byte)'\'': {
                b[w] = s[r];
                r++;
                w++;
                break;
            }
            case (byte)'b': {
                b[w] = (byte)'\b';
                r++;
                w++;
                break;
            }
            case (byte)'f': {
                b[w] = (byte)'\f';
                r++;
                w++;
                break;
            }
            case (byte)'n': {
                b[w] = (byte)'\n';
                r++;
                w++;
                break;
            }
            case (byte)'r': {
                b[w] = (byte)'\r';
                r++;
                w++;
                break;
            }
            case (byte)'t': {
                b[w] = (byte)'\t';
                r++;
                w++;
                break;
            }
            case (byte)'u': {
                r--;
                var rr = getu4(s.slice(r));
                if (rr < 0) {
                    return (t, ok);
                }
                r += 6;
                if (utf16.IsSurrogate(rr)) {
                    var rr1 = getu4(s.slice(r));
                    var dec = utf16.DecodeRune(rr, rr1); if (dec != unicode.ReplacementChar) {
                        r += 6;
                        w += utf8.EncodeRune(b.slice(w), dec);
                        break;
                    }
                    rr = unicode.ReplacementChar;
                }
                w += utf8.EncodeRune(b.slice(w), rr);
                break;
            }}

            break;
        }
        case {} when c is (byte)'"' or < (byte)' ': {
            return (t, ok);
        }
        case {} when c < utf8.RuneSelf: {
            b[w] = c;
            r++;
            w++;
            break;
        }
        default: {
            var (rr, size) = utf8.DecodeRune(s.slice(r));
            r += size;
            w += utf8.EncodeRune(b.slice(w), rr);
            break;
        }}

    }
    return (b.slice(0, w), true);
}

} // end json_package
