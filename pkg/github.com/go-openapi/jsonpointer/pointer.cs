// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using encoding;
using io = io_package;
using ꓸꓸꓸOption = variadic<jsonpointer_package.Option>;

partial class jsonpointer_package {

internal static readonly @string emptyPointer = @""u8;
internal static readonly @string pointerSeparator = @"/"u8;

partial struct Pointer {
    internal slice<@string> referenceTokens;
}

public static (Pointer, error) New(@string jsonPointerString) {
    Pointer p = default;
    var err = p.parse(jsonPointerString);

    return (p, err);
}

internal static (any, reflect.Kind, error) Get⁔(/*this*/ ref Pointer p, any document, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var o = optionsWithDefaults(opts);

    return p.get(document, o.provider);
}

internal static (any, error) Set⁔(/*this*/ ref Pointer p, any document, any value, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var o = optionsWithDefaults(opts);

    return p.set(document, value, o.provider);
}

internal static slice<@string> DecodedTokens⁔(/*this*/ ref Pointer p) {
    var result = new slice<@string>(0, len(p.referenceTokens));
    foreach (var (_, token) in range(p.referenceTokens)) {
        result = append(result, Unescape(token));
    }

    return result;
}

internal static bool IsEmpty⁔(/*this*/ ref Pointer p) {
    return len(p.referenceTokens) == 0;
}

internal static @string String⁔(/*this*/ ref Pointer p) {
    if (len(p.referenceTokens) == 0) {
        return emptyPointer;
    }

    return pointerSeparator + strings.Join(p.referenceTokens, pointerSeparator);
}

internal static (int64, error) Offset⁔(/*this*/ ref Pointer p, @string document) {
    var dec = json.NewDecoder(new strings_ReaderжReader(strings.NewReader(document)));
    int64 offset = default;
    foreach (var (_, ttk) in range(p.DecodedTokens())) {
        var (tk, err) = dec.Token();
        if (err != nil) {
            return (0, err);
        }
        switch (tk.type()) {
        case json.Delim tkΔ1: {
            switch (tkΔ1) {
            case var ᴛ when ᴛ == (json.Delim)((rune)'{'): {
                (offset, err) = offsetSingleObject(dec, ttk);
                if (err != nil) {
                    return (0, err);
                }
                break;
            }
            case var ᴛ when ᴛ == (json.Delim)((rune)'['): {
                (offset, err) = offsetSingleArray(dec, ttk);
                if (err != nil) {
                    return (0, err);
                }
                break;
            }
            default: {
                return (0, fmt.Errorf("invalid token %#v: %w"u8, tkΔ1, ErrPointer));
            }}

            break;
        }
        default: {
            var tkΔ1 = tk;
            return (0, fmt.Errorf("invalid token %#v: %w"u8, tkΔ1, ErrPointer));
        }}
    }
    return (skipJSONSeparator(document, offset), default);
}

internal static int64 skipJSONSeparator(@string document, int64 offset) {
    var n = (int64)len(document);
    while (offset < n && isJSONWhitespace(document[(nint)(offset)])) {
        offset++;
    }
    if (offset < n && document[(nint)(offset)] == ',') {
        offset++;
    }
    while (offset < n && isJSONWhitespace(document[(nint)(offset)])) {
        offset++;
    }
    return offset;
}

internal static bool isJSONWhitespace(byte c) {
    return c == ' ' || c == '\t' || c == '\n' || c == '\r';
}

internal static error parse⁔(/*this*/ ref Pointer p, @string jsonPointerString) {
    if (jsonPointerString == emptyPointer) {
        return default;
    }

    if (!strings.HasPrefix(jsonPointerString, pointerSeparator)) {
        return errors.Join(ErrInvalidStart, ErrPointer);
    }

    var referenceTokens = strings.Split(jsonPointerString, pointerSeparator);
    p.referenceTokens = appendꓸꓸꓸ(p.referenceTokens, referenceTokens[1..]);

    return default;
}

internal static (any, reflect.Kind, error) get⁔(/*this*/ ref Pointer p, any node, NameProvider nameProvider) {
    if (nameProvider == nil) {
        nameProvider = defaultOptions.provider;
    }

    reflect.Kind kind = reflect.Invalid;

    if (len(p.referenceTokens) == 0) {
        return (node, kind, default);
    }

    foreach (var (_, token) in range(p.referenceTokens)) {
        @string decodedToken = Unescape(token);

        var (r, knd, err) = getSingleImpl(node, decodedToken, nameProvider);
        if (err != nil) {
            return (default, knd, err);
        }
        node = r;
    }

    var rValue = reflect.ValueOf(node);
    kind = rValue.Kind();

    return (node, kind, default);
}

internal static (any, error) set⁔(/*this*/ ref Pointer p, any node, any data, NameProvider nameProvider) {
    reflect.Kind knd = reflect.ValueOf(node).Kind();

    if (knd != reflect.Pointer && knd != reflect.Struct && knd != reflect.Map && knd != reflect.Slice && knd != reflect.Array) {
        return (node, errors.Join(
            fmt.Errorf("unexpected type: %T"u8, node),
            ErrUnsupportedValueType,
            ErrPointer));
    }

    if (len(p.referenceTokens) == 0) {
        return (node, default);
    }

    if (nameProvider == nil) {
        nameProvider = defaultOptions.provider;
    }

    return p.setAt(node, p.referenceTokens, data, nameProvider);
}

internal static (any, error) setAt⁔(/*this*/ ref Pointer p, any node, slice<@string> tokens, any data, NameProvider nameProvider) {
    @string decodedToken = Unescape(tokens[0]);

    if (len(tokens) == 1) {
        return setSingleImpl(node, data, decodedToken, nameProvider);
    }

    var (child, err) = p.resolveNodeForToken(node, decodedToken, nameProvider);
    if (err != nil) {
        return (node, err);
    }

    (var newChild, err) = p.setAt(child, tokens[1..], data, nameProvider);
    if (err != nil) {
        return (node, err);
    }

    return rebindChild(node, decodedToken, newChild, nameProvider);
}

internal static (any, error) rebindChild(any node, @string decodedToken, any newChild, NameProvider nameProvider) {
    if (node._<JSONPointable>(out _)) {
        return (node, default);
    }

    var rValue = reflect.Indirect(reflect.ValueOf(node));

    switch (rValue.Kind()) {
    case var ᴛ when ᴛ == reflect.Struct: {
        var (nm, ok) = nameProvider.GetGoNameForType(rValue.Type(), decodedToken);
        if (!ok) {
            return (node, fmt.Errorf("object has no field %q: %w"u8, decodedToken, ErrPointer));
        }
        var fld = rValue.FieldByName(nm);
        if (!fld.CanSet()) {
            return (node, default);
        }
        assignReflectValue(fld, newChild);
        return (node, default);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        rValue.SetMapIndex(reflect.ValueOf(decodedToken), reflect.ValueOf(newChild));
        return (node, default);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (decodedToken == dashToken) {
            return (node, errDashIntermediate());
        }
        var (idx, err) = strconv.Atoi(decodedToken);
        if (err != nil) {
            return (node, errors.Join(err, ErrPointer));
        }
        var elem = rValue.Index(idx);
        if (!elem.CanSet()) {
            return (node, default);
        }
        assignReflectValue(elem, newChild);
        return (node, default);
    }
    default: {
        return (node, errInvalidReference(decodedToken));
    }}

}

internal static partial void assignReflectValue(reflect.Value dst, any src) {
    var nv = reflect.ValueOf(src);
    if (!nv.IsValid()) {
        return;
    }
    if (nv.Type().AssignableTo(dst.Type())) {
        dst.Set(nv);
        return;
    }
    if (nv.Kind() == reflect.Pointer && nv.Elem().Type().AssignableTo(dst.Type())) {
        dst.Set(nv.Elem());
    }
}

internal static (any next, error err) resolveNodeForToken⁔(/*this*/ ref Pointer p, any node, @string decodedToken, NameProvider nameProvider) {
    if (isNil(node)) {
        return (default, fmt.Errorf("cannot traverse through nil value at %q: %w"u8, decodedToken, ErrPointer));
    }

    var (pointable, ok) = node._<JSONPointable>(ᐧ);
    if (ok) {
        var (r, errΔ1) = pointable.JSONLookup(decodedToken);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }

        var fld = reflect.ValueOf(r);
        if (fld.CanAddr() && fld.Kind() != reflect.Interface && fld.Kind() != reflect.Map && fld.Kind() != reflect.Slice && fld.Kind() != reflect.Pointer) {
            return (fld.Addr().Interface(), default);
        }

        return (r, default);
    }

    var rValue = reflect.Indirect(reflect.ValueOf(node));
    reflect.Kind kind = rValue.Kind();

    switch (kind) {
    case var ᴛ when ᴛ == reflect.Struct: {
        var (nm, okΔ2) = nameProvider.GetGoNameForType(rValue.Type(), decodedToken);
        if (!okΔ2) {
            return (default, fmt.Errorf("object has no field %q: %w"u8, decodedToken, ErrPointer));
        }

        return (typeFromValue(rValue.FieldByName(nm)), default);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        var kv = reflect.ValueOf(decodedToken);
        var mv = rValue.MapIndex(kv);

        if (!mv.IsValid()) {
            return (default, errNoKey(decodedToken));
        }

        return (typeFromValue(mv), default);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (decodedToken == dashToken) {
            return (default, errDashIntermediate());
        }
        var (tokenIndex, errΔ3) = strconv.Atoi(decodedToken);
        if (errΔ3 != nil) {
            return (default, errors.Join(errΔ3, ErrPointer));
        }

        nint sLength = rValue.Len();
        if (tokenIndex < 0 || tokenIndex >= sLength) {
            return (default, errOutOfBounds(sLength, tokenIndex));
        }

        return (typeFromValue(rValue.Index(tokenIndex)), default);
    }
    default: {
        return (default, errInvalidReference(decodedToken));
    }}

}

internal static bool isNil(any input) {
    if (input == nil) {
        return true;
    }

    reflect.Kind kind = reflect.TypeOf(input).Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Chan: {
        return reflect.ValueOf(input).IsNil();
    }
    default: {
        return false;
    }}

}

internal static any typeFromValue(reflect.Value v) {
    if (v.CanAddr() && v.Kind() != reflect.Interface && v.Kind() != reflect.Map && v.Kind() != reflect.Slice && v.Kind() != reflect.Pointer) {
        return v.Addr().Interface();
    }

    return v.Interface();
}

public static (any, reflect.Kind, error) GetForToken(any document, @string decodedToken, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var o = optionsWithDefaults(opts);

    return getSingleImpl(document, decodedToken, o.provider);
}

public static (any, error) SetForToken(any document, @string decodedToken, any value, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var o = optionsWithDefaults(opts);

    return setSingleImpl(document, value, decodedToken, o.provider);
}

internal static (any, reflect.Kind, error) getSingleImpl(any node, @string decodedToken, NameProvider nameProvider) {
    var rValue = reflect.Indirect(reflect.ValueOf(node));
    reflect.Kind kind = rValue.Kind();
    if (isNil(node)) {
        return (default, kind, fmt.Errorf("nil value has no field %q: %w"u8, decodedToken, ErrPointer));
    }

    switch (node.type()) {
    case {} Δtyped when Δtyped._<JSONPointable>(out var typed): {
        var (r, err) = typed.JSONLookup(decodedToken);
        if (err != nil) {
            return (default, kind, err);
        }
        return (r, kind, default);
    }
    case ж<any> typed: {
        return getSingleImpl(typed.ValueSlot, decodedToken, nameProvider);
    }}

    switch (kind) {
    case var ᴛ when ᴛ == reflect.Struct: {
        var (nm, ok) = nameProvider.GetGoNameForType(rValue.Type(), decodedToken);
        if (!ok) {
            return (default, kind, fmt.Errorf("object has no field %q: %w"u8, decodedToken, ErrPointer));
        }

        var fld = rValue.FieldByName(nm);

        return (fld.Interface(), kind, default);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        var kv = reflect.ValueOf(decodedToken);
        var mv = rValue.MapIndex(kv);

        if (mv.IsValid()) {
            return (mv.Interface(), kind, default);
        }

        return (default, kind, errNoKey(decodedToken));
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (decodedToken == dashToken) {
            return (default, kind, errDashOnGet());
        }
        var (tokenIndex, err) = strconv.Atoi(decodedToken);
        if (err != nil) {
            return (default, kind, errors.Join(err, ErrPointer));
        }
        nint sLength = rValue.Len();
        if (tokenIndex < 0 || tokenIndex >= sLength) {
            return (default, kind, errOutOfBounds(sLength, tokenIndex));
        }

        var elem = rValue.Index(tokenIndex);
        return (elem.Interface(), kind, default);
    }
    default: {
        return (default, kind, errInvalidReference(decodedToken));
    }}

}

internal static (any, error) setSingleImpl(any node, any data, @string decodedToken, NameProvider nameProvider) {
    if (isNil(node)) {
        return (node, fmt.Errorf("cannot set field %q on nil value: %w"u8, decodedToken, ErrPointer));
    }

    if (node._<JSONSetable>(out var ns)) {
        return (node, ns.JSONSet(decodedToken, data));
    }

    var rValue = reflect.Indirect(reflect.ValueOf(node));

    switch (rValue.Kind()) {
    case var ᴛ when ᴛ == reflect.Struct: {
        var (nm, ok) = nameProvider.GetGoNameForType(rValue.Type(), decodedToken);
        if (!ok) {
            return (node, fmt.Errorf("object has no field %q: %w"u8, decodedToken, ErrPointer));
        }

        var fld = rValue.FieldByName(nm);
        if (!fld.CanSet()) {
            return (node, fmt.Errorf("can't set struct field %s to %v: %w"u8, nm, data, ErrPointer));
        }

        var value = reflect.ValueOf(data);
        var valueType = value.Type();
        var assignedType = fld.Type();

        if (!valueType.AssignableTo(assignedType)) {
            return (node, fmt.Errorf("can't set value with type %T to field %s with type %v: %w"u8, data, nm, assignedType, ErrPointer));
        }

        fld.Set(value);

        return (node, default);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        var kv = reflect.ValueOf(decodedToken);
        rValue.SetMapIndex(kv, reflect.ValueOf(data));

        return (node, default);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (decodedToken == dashToken) {
            var valueΔ1 = reflect.ValueOf(data);
            var elemType = rValue.Type().Elem();
            if (!valueΔ1.Type().AssignableTo(elemType)) {
                return (node, fmt.Errorf("can't append value of type %T to slice of %v: %w"u8, data, elemType, ErrPointer));
            }
            var newSlice = reflect.Append(rValue, valueΔ1);
            if (rValue.CanSet()) {
                rValue.Set(newSlice);
                return (node, default);
            }
            return (newSlice.Interface(), default);
        }

        var (tokenIndex, err) = strconv.Atoi(decodedToken);
        if (err != nil) {
            return (node, errors.Join(err, ErrPointer));
        }

        nint sLength = rValue.Len();
        if (tokenIndex < 0 || tokenIndex >= sLength) {
            return (node, errOutOfBounds(sLength, tokenIndex));
        }

        var elem = rValue.Index(tokenIndex);
        if (!elem.CanSet()) {
            return (node, fmt.Errorf("can't set slice index %s to %v: %w"u8, decodedToken, data, ErrPointer));
        }

        var value = reflect.ValueOf(data);
        var valueType = value.Type();
        var assignedType = elem.Type();

        if (!valueType.AssignableTo(assignedType)) {
            return (node, fmt.Errorf("can't set value with type %T to slice element %d with type %v: %w"u8, data, tokenIndex, assignedType, ErrPointer));
        }

        elem.Set(value);

        return (node, default);
    }
    default: {
        return (node, errInvalidReference(decodedToken));
    }}

}

internal static (int64, error) offsetSingleObject(ж<json.Decoder> Ꮡdec, @string decodedToken) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    while (dec.More()) {
        var offset = dec.InputOffset();
        var (tk, err) = Ꮡdec.Token();
        if (err != nil) {
            return (0, err);
        }
        var (key, ok) = tk._<@string>(ᐧ);
        if (!ok) {
            return (0, fmt.Errorf("invalid key token %#v: %w"u8, tk, ErrPointer));
        }
        if (key == decodedToken) {
            return (offset, default);
        }

        (tk, err) = Ꮡdec.Token();
        if (err != nil) {
            return (0, err);
        }
        var (delim, isDelim) = tk._<json.Delim>(ᐧ); if (isDelim) {
            switch (delim) {
            case var ᴛ when ᴛ == (json.Delim)((rune)'{') || ᴛ == (json.Delim)((rune)'['): {
                err = drainSingle(Ꮡdec); if (err != nil) {
                    return (0, err);
                }
                break;
            }}

        }
    }

    return (0, fmt.Errorf("token reference %q not found: %w"u8, decodedToken, ErrPointer));
}

internal static (int64, error) offsetSingleArray(ж<json.Decoder> Ꮡdec, @string decodedToken) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    if (decodedToken == dashToken) {
        return (0, errDashOnOffset());
    }
    var (idx, err) = strconv.Atoi(decodedToken);
    if (err != nil) {
        return (0, fmt.Errorf("token reference %q is not a number: %w: %w"u8, decodedToken, err, ErrPointer));
    }
    nint i = default;
    for (i = 0; i < idx && dec.More(); i++) {
        var (tk, errΔ1) = Ꮡdec.Token();
        if (errΔ1 != nil) {
            return (0, errΔ1);
        }

        var (delim, isDelim) = tk._<json.Delim>(ᐧ); if (isDelim) {
            switch (delim) {
            case var ᴛ when ᴛ == (json.Delim)((rune)'{'): {
                errΔ1 = drainSingle(Ꮡdec); if (errΔ1 != nil) {
                    return (0, errΔ1);
                }
                break;
            }
            case var ᴛ when ᴛ == (json.Delim)((rune)'['): {
                errΔ1 = drainSingle(Ꮡdec); if (errΔ1 != nil) {
                    return (0, errΔ1);
                }
                break;
            }}

        }
    }

    if (!dec.More()) {
        return (0, fmt.Errorf("token reference %q not found: %w"u8, decodedToken, ErrPointer));
    }

    return (dec.InputOffset(), default);
}

internal static error drainSingle(ж<json.Decoder> Ꮡdec) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    while (dec.More()) {
        var (tk, err) = Ꮡdec.Token();
        if (err != nil) {
            return err;
        }
        var (delim, isDelim) = tk._<json.Delim>(ᐧ); if (isDelim) {
            switch (delim) {
            case var ᴛ when ᴛ == (json.Delim)((rune)'{'): {
                err = drainSingle(Ꮡdec); if (err != nil) {
                    return err;
                }
                break;
            }
            case var ᴛ when ᴛ == (json.Delim)((rune)'['): {
                err = drainSingle(Ꮡdec); if (err != nil) {
                    return err;
                }
                break;
            }}

        }
    }

    {
        var (_, err) = Ꮡdec.Token(); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static readonly @string encRefTok0 = @"~0"u8;
internal static readonly @string encRefTok1 = @"~1"u8;
internal static readonly @string decRefTok0 = @"~"u8;
internal static readonly @string decRefTok1 = @"/"u8;

internal static ж<strings.Replacer> encRefTokReplacer;
internal static void initᴛencRefTokReplacer() { encRefTokReplacer = strings.NewReplacer(encRefTok1, decRefTok1, encRefTok0, decRefTok0); }
internal static ж<strings.Replacer> decRefTokReplacer;
internal static void initᴛdecRefTokReplacer() { decRefTokReplacer = strings.NewReplacer(decRefTok1, encRefTok1, decRefTok0, encRefTok0); }

public static @string Unescape(@string token) {
    return encRefTokReplacer.Replace(token);
}

public static @string Escape(@string token) {
    return decRefTokReplacer.Replace(token);
}

} // end jsonpointer_package
