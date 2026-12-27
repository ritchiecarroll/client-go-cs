// Copyright 2021 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment;

using cmp = cmp_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using slices = slices_package;
using strconv = strconv_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using jsonflags = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package;
using jsonwire = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonwire_package;
using go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal;
using go.unicode;
using ꓸꓸꓸany = variadic<any>;

partial class json_package {

public partial interface isZeroer {
    bool IsZero();
}

internal static reflect.Type isZeroerType;
internal static void initᴛisZeroerType() { isZeroerType = reflect.TypeFor<isZeroer>(); }

partial struct structFields {
    internal slice<structField> flattened;
    internal map<@string, ж<structField>> byActualName;
    internal map<@string, slice<ж<structField>>> byFoldedName;
    internal ж<structField> inlinedFallback;
}

internal static void reindex⁔(/*this*/ ref structFields sf) {
    [GoFunc("(*structFields).reindex.func1")] void reindex(ж<structField> f) {
        f.index0 = f.index[0];
        f.index = f.index[1..];
        if (len(f.index) == 0) {
            f.index = default;
        }
    }
    foreach (var i in range(len(sf.flattened))) {
        reindex(Ꮡ(sf.flattened, i));
    }
    if (sf.inlinedFallback != nil) {
        reindex(sf.inlinedFallback);
    }
}

internal static slice<ж<structField>> lookupByFoldedName⁔(/*this*/ ref structFields fs, slice<byte> name) {
    var evalᴛ1 = foldName(name);
    return fs.byFoldedName[builtin.tmpstring(evalᴛ1)];
}

partial struct structField {
    internal nint id;
    internal nint index0;
    internal slice<nint> index;
    internal reflect.Type typ;
    internal ж<arshaler> fncs;
    internal Func<addressableValue, bool> isZero;
    internal Func<addressableValue, bool> isEmpty;
    /*embed*/ internal fieldOptions fieldOptions;
}

internal static error errNoExportedFields = errors.New("Go struct has no exported fields");

internal partial struct makeStructFields_queueEntry /*dyn*/ {
    internal reflect.Type typ;
    internal slice<nint> index;
    internal bool visitChildren;
}

internal static (structFields fs, ж<SemanticError> serr) makeStructFields(reflect.Type root) {
    structFields fs = default;
    ж<SemanticError> serr = default;

    [GoFunc("makeStructFields.func1")] ж<SemanticError> orErrorf(ж<SemanticError> serrΔ1, reflect.Type t, @string f, params ꓸꓸꓸany aʗp) {
        var a = aʗp;
        return cmp.Or(serrΔ1, Ꮡ(new SemanticError(ΔGoType: t, Err: fmt.Errorf(f, a.ꓸꓸꓸ))));
    }

    nint queueIndex = default;
    var queue = slice<makeStructFields_queueEntry>([new(root, default, true)]);
    var seen = new map<reflect.Type, bool>{[root] = true};

    slice<structField> allFields = default, inlinedFallbacks = default;
    while (queueIndex < len(queue)) {
        var qe = queue[queueIndex];
        queueIndex++;

        var t = qe.typ;
        nint inlinedFallbackIndex = -1;
        var namesIndex = new map<@string, nint>();
        bool hasAnyJSONTag = default;
        bool hasAnyJSONField = default;
        foreach (var i in range(t.NumField())) {
            var sf = t.Field(i);
            var (_, hasTag) = sf.Tag.Lookup("json");
            hasAnyJSONTag = hasAnyJSONTag || hasTag;
            var (options, ignored, err) = parseFieldOptions(sf);
            if (err != nil) {
                serr = cmp.Or(serr, Ꮡ(new SemanticError(ΔGoType: t, Err: err)));
            }
            if (ignored) {
                continue;
            }
            hasAnyJSONField = true;
            var f = new structField(
                index: append(appendꓸꓸꓸ(new slice<nint>(0, len(qe.index) + 1), qe.index), i),
                typ: sf.Type,
                fieldOptions: options
            );
            if (sf.Anonymous && !f.hasName) {
                if (indirectType(f.typ).Kind() != reflect.Struct) {
                    serr = orErrorf(serr, t, "embedded Go struct field %s of non-struct type must be explicitly given a JSON name", sf.Name);
                } else {
                    f.inline = true;
                }
            }
            if (f.inline || f.unknown) {
                switch (f.fieldOptions) {
                case var ᴛ when ᴛ == new fieldOptions(name: f.name, quotedName: f.quotedName, inline: true): {
                    break;
                }
                case var ᴛ when ᴛ == new fieldOptions(name: f.name, quotedName: f.quotedName, unknown: true): {
                    break;
                }
                case var ᴛ when ᴛ == new fieldOptions(name: f.name, quotedName: f.quotedName, inline: true, unknown: true): {
                    serr = orErrorf(serr, t, "Go struct field %s cannot have both `inline` and `unknown` specified", sf.Name);
                    f.inline = false;
                    break;
                }
                default: {
                    serr = orErrorf(serr, t, "Go struct field %s cannot have any options other than `inline` or `unknown` specified", sf.Name);
                    if (f.hasName) {
                        continue;
                    }
                    f.fieldOptions = new fieldOptions(name: f.name, quotedName: f.quotedName, inline: f.inline, unknown: f.unknown);
                    if (f.inline && f.unknown) {
                        f.inline = false;
                    }
                    break;
                }}

                var tf = indirectType(f.typ);
                if (implementsAny(tf, allMethodTypes.ꓸꓸꓸ) && !AreEqual(tf, jsontextValueType)) {
                    serr = orErrorf(serr, t, "inlined Go struct field %s of type %s must not implement marshal or unmarshal methods", sf.Name, tf);
                }

                if (tf.Kind() == reflect.Struct) {
                    if (f.unknown) {
                        serr = orErrorf(serr, t, "inlined Go struct field %s of type %s with `unknown` tag must be a Go map of string key or a jsontext.Value", sf.Name, tf);
                        continue;
                    }
                    if (qe.visitChildren) {
                        queue = append(queue, new makeStructFields_queueEntry(tf, f.index, !seen[tf]));
                    }
                    seen[tf] = true;
                    continue;
                } else if (!sf.IsExported()) {
                    serr = orErrorf(serr, t, "inlined Go struct field %s is not exported", sf.Name);
                    continue;
                }

                switch (ᐧ) {
                case {} when AreEqual(tf, jsontextValueType): {
                    f.fncs = default;
                    break;
                }
                case {} when tf.Kind() == reflect.Map && tf.Key().Kind() == reflect.String: {
                    if (implementsAny(tf.Key(), allMethodTypes.ꓸꓸꓸ)) {
                        serr = orErrorf(serr, t, "inlined map field %s of type %s must have a string key that does not implement marshal or unmarshal methods", sf.Name, tf);
                        continue;
                    }
                    f.fncs = lookupArshaler(tf.Elem());
                    break;
                }
                default: {
                    serr = orErrorf(serr, t, "inlined Go struct field %s of type %s must be a Go struct, Go map of string key, or jsontext.Value", sf.Name, tf);
                    continue;
                    break;
                }}

                if (inlinedFallbackIndex >= 0) {
                    serr = orErrorf(serr, t, "inlined Go struct fields %s and %s cannot both be a Go map or jsontext.Value", t.Field(inlinedFallbackIndex).Name, sf.Name);
                }
                inlinedFallbackIndex = i;

                inlinedFallbacks = append(inlinedFallbacks, f);
            } else {
                if (!sf.IsExported()) {
                    var tf = indirectType(f.typ);
                    if (!(sf.Anonymous && tf.Kind() == reflect.Struct)) {
                        serr = orErrorf(serr, t, "Go struct field %s is not exported", sf.Name);
                        continue;
                    }
                    if (implementsAny(tf, allMethodTypes.ꓸꓸꓸ) || (f.omitzero && implementsAny(tf, isZeroerType))) {
                        serr = orErrorf(serr, t, "Go struct field %s is not exported for method calls", sf.Name);
                        continue;
                    }
                }

                switch (ᐧ) {
                case {} when sf.Type.Kind() == reflect.Interface && sf.Type.Implements(isZeroerType): {
                    f.isZero = [GoFunc("makeStructFields.func2")] (addressableValue va) => va.Value.IsNil() || (va.Value.Elem().Kind() == reflect.Pointer && va.Value.Elem().IsNil()) || va.Value.Interface()._<isZeroer>().IsZero();
                    break;
                }
                case {} when sf.Type.Kind() == reflect.Pointer && sf.Type.Implements(isZeroerType): {
                    f.isZero = [GoFunc("makeStructFields.func3")] (addressableValue va) => va.Value.IsNil() || va.Value.Interface()._<isZeroer>().IsZero();
                    break;
                }
                case {} when sf.Type.Implements(isZeroerType): {
                    f.isZero = [GoFunc("makeStructFields.func4")] (addressableValue va) => va.Value.Interface()._<isZeroer>().IsZero();
                    break;
                }
                case {} when reflect.PointerTo(sf.Type).Implements(isZeroerType): {
                    f.isZero = [GoFunc("makeStructFields.func5")] (addressableValue va) => va.Value.Addr().Interface()._<isZeroer>().IsZero();
                    break;
                }}

                switch (sf.Type.Kind()) {
                case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Map || ᴛ == reflect.Array || ᴛ == reflect.Slice: {
                    f.isEmpty = [GoFunc("makeStructFields.func6")] (addressableValue va) => va.Value.Len() == 0;
                    break;
                }
                case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.Interface: {
                    f.isEmpty = [GoFunc("makeStructFields.func7")] (addressableValue va) => va.Value.IsNil();
                    break;
                }}

                var (j, ok) = namesIndex[f.name, ꟷ]; if (ok) {
                    serr = orErrorf(serr, t, "Go struct fields %s and %s conflict over JSON object name %q", t.Field(j).Name, sf.Name, f.name);
                }
                namesIndex[f.name] = i;

                f.id = len(allFields);
                f.fncs = lookupArshaler(sf.Type);
                allFields = append(allFields, f);
            }
        }

        var isEmptyStruct = t.NumField() == 0;
        if (!isEmptyStruct && !hasAnyJSONTag && !hasAnyJSONField) {
            serr = cmp.Or(serr, Ꮡ(new SemanticError(ΔGoType: t, Err: errNoExportedFields)));
        }
    }

    var flattened = allFields[..0];
    slices.SortStableFunc(allFields, [GoFunc("makeStructFields.func8")] (structField x, structField y) => cmp.Or(
            strings.Compare(x.name, y.name),
            cmp.Compare(len(x.index), len(y.index)),
            boolsCompare(!x.hasName, !y.hasName)));
    while (len(allFields) > 0) {
        nint n = 1;
        while (n < len(allFields) && allFields[n - 1].name == allFields[n].name) {
            n++;
        }
        if (n == 1 || len(allFields[0].index) != len(allFields[1].index) || allFields[0].hasName != allFields[1].hasName) {
            flattened = append(flattened, allFields[0]);
        }
        allFields = allFields.slice(n);
    }

    slices.SortFunc(flattened, [GoFunc("makeStructFields.func9")] (structField x, structField y) => cmp.Compare(x.id, y.id));
    foreach (var i in range(len(flattened))) {
        flattened[i].id = i;
    }

    slices.SortFunc(flattened, [GoFunc("makeStructFields.func10")] (structField x, structField y) => slices.Compare<slice<nint>, nint>(x.index, y.index));

    fs = new structFields(
        flattened: flattened,
        byActualName: new map<@string, ж<structField>>(len(flattened)),
        byFoldedName: new map<@string, slice<ж<structField>>>(len(flattened))
    );
    foreach (var (i, f) in range(fs.flattened)) {
        @string foldedName = (@string)foldName(slice<byte>(f.name));
        fs.byActualName[f.name] = Ꮡ(fs.flattened, i);
        fs.byFoldedName[foldedName] = append(fs.byFoldedName[foldedName], Ꮡ(fs.flattened, i));
    }
    foreach (var (foldedName, fields) in fs.byFoldedName) {
        if (len(fields) > 1) {
            slices.SortFunc(fields, [GoFunc("makeStructFields.func11")] (ж<structField> x, ж<structField> y) => cmp.Compare(x.id, y.id));
            fs.byFoldedName[foldedName] = fields;
        }
    }
    {
        nint n = len(inlinedFallbacks); if (n == 1 || (n > 1 && len(inlinedFallbacks[0].index) != len(inlinedFallbacks[1].index))) {
            fs.inlinedFallback = Ꮡ(inlinedFallbacks, 0);
        }
    }
    fs.reindex();
    return (fs, serr);
}

internal static partial reflect.Type indirectType(reflect.Type t) {
    if (t.Kind() == reflect.Pointer && t.Name() == ""u8) {
        t = t.Elem();
    }
    return t;
}

internal static bool matchFoldedName⁔(/*this*/ ref structField f, slice<byte> name, ж<jsonflags.Flags> flags) {
    if (f.casing == caseIgnore || (flags.Get(jsonflags.MatchCaseInsensitiveNames) && f.casing != caseStrict)) {
        if (!flags.Get(jsonflags.MatchCaseSensitiveDelimiter) || strings.EqualFold((@string)name, f.name)) {
            return true;
        }
    }
    return false;
}

internal static UntypedInt caseIgnore => 1;
internal static UntypedInt caseStrict => 2;

partial struct fieldOptions {
    internal @string name;
    internal @string quotedName;
    internal bool hasName;
    internal bool nameNeedEscape;
    internal int8 casing;
    internal bool inline;
    internal bool unknown;
    internal bool omitzero;
    internal bool omitempty;
    internal bool @string;
    internal @string format;
}

internal static (fieldOptions @out, bool ignored, error err) parseFieldOptions(reflect.StructField sf) { fieldOptions @out = default; bool ignored = default; error err = default; GoFrame ᒐ = default; try {
    var (tag, hasTag) = sf.Tag.Lookup("json");
    @string tagOrig = tag;

    if (tag == "-"u8) {
        (@out, ignored, err) = (new fieldOptions(), true, default); goto ᒐdone;
    }

    if (!sf.IsExported() && !sf.Anonymous) {
        if (hasTag) {
            var evalᴛ1 = fmt.Errorf("unexported Go struct field %s cannot have non-ignored `json:%q` tag"u8, sf.Name, tag);
            err = cmp.Or(err, evalᴛ1);
        }
        (@out, ignored, err) = (new fieldOptions(), true, err); goto ᒐdone;
    }

    @out.name = sf.Name;
    if (len(tag) > 0 && !strings.HasPrefix(tag, ",")) {
        nint n = len(tag) - len(strings.TrimLeftFunc(tag, [GoFunc("parseFieldOptions.func1")] (rune r) => !strings.ContainsRune(",\\'\"`", r)));
        @string name = tag.slice(0, n);

        error err2 = default;
        if (!strings.HasPrefix(tag.slice(n), ",") && len(name) != len(tag)) {
            (name, n, err2) = consumeTagOption(tag);
            if (err2 != nil) {
                var evalᴛ2 = fmt.Errorf("Go struct field %s has malformed `json` tag: %v"u8, sf.Name, err2);
                err = cmp.Or(err, evalᴛ2);
            }
        }
        if (!utf8.ValidString(name)) {
            var evalᴛ3 = fmt.Errorf("Go struct field %s has JSON object name %q with invalid UTF-8"u8, sf.Name, name);
            err = cmp.Or(err, evalᴛ3);
            name = (@string)slice<rune>(name);
        }
        if (name == "-"u8 && tag[0] == '-') {
            var sfʗ1 = sf;
            defer([GoFunc("parseFieldOptions.func2")] () => {
                var evalᴛ4 = strconv.Quote(tagOrig);
                var evalᴛ5 = strings.TrimPrefix(evalᴛ4, @"""-");
                var evalᴛ6 = fmt.Errorf("Go struct field %s has JSON object name %q; either "u8 + "use `json:\"-\"` to ignore the field or "u8 + "use `json:\"'-'%s` to specify %q as the name"u8, sfʗ1.Name, @out.name, evalᴛ5, name);
                err = cmp.Or(err, evalᴛ6);
            }, ref ᒐ);
        }
        if (err2 == nil) {
            @out.hasName = true;
            @out.name = name;
        }
        tag = tag.slice(n);
    }
    var (b, _) = jsonwire.AppendQuote(default, @out.name, Ꮡ(new jsonflags.Flags()));
    @out.quotedName = (@string)b;
    @out.nameNeedEscape = jsonwire.NeedEscape(@out.name);

    bool wasFormat = default;
    var seenOpts = new map<@string, bool>();
    while (len(tag) > 0) {
        if (tag[0] != ',') {
            var evalᴛ7 = tag[0];
            var evalᴛ8 = fmt.Errorf("Go struct field %s has malformed `json` tag: invalid character %q before next option (expecting ',')"u8, sf.Name, evalᴛ7);
            err = cmp.Or(err, evalᴛ8);
        } else {
            tag = tag[(int)(len(","))..];
            if (len(tag) == 0) {
                var evalᴛ9 = fmt.Errorf("Go struct field %s has malformed `json` tag: invalid trailing ',' character"u8, sf.Name);
                err = cmp.Or(err, evalᴛ9);
                break;
            }
        }

        var (opt, n, err2) = consumeTagOption(tag);
        if (err2 != nil) {
            var evalᴛ10 = fmt.Errorf("Go struct field %s has malformed `json` tag: %v"u8, sf.Name, err2);
            err = cmp.Or(err, evalᴛ10);
        }
        @string rawOpt = tag.slice(0, n);
        tag = tag.slice(n);
        switch (ᐧ) {
        case {} when wasFormat: {
            var evalᴛ11 = fmt.Errorf("Go struct field %s has `format` tag option that was not specified last"u8, sf.Name);
            err = cmp.Or(err, evalᴛ11);
            break;
        }
        case {} when strings.HasPrefix(rawOpt, "'") && strings.TrimFunc(opt, isLetterOrDigit) == ""u8: {
            var evalᴛ12 = fmt.Errorf("Go struct field %s has unnecessarily quoted appearance of `%s` tag option; specify `%s` instead"u8, sf.Name, rawOpt, opt);
            err = cmp.Or(err, evalᴛ12);
            break;
        }}

        switch (ᐧ) {
        case {} when opt == "case"u8: {
            if (!strings.HasPrefix(tag, ":")) {
                var evalᴛ13 = fmt.Errorf("Go struct field %s is missing value for `case` tag option; specify `case:ignore` or `case:strict` instead"u8, sf.Name);
                err = cmp.Or(err, evalᴛ13);
                break;
            }
            tag = tag[(int)(len(":"))..];
            var (optΔ2, nΔ2, err2Δ2) = consumeTagOption(tag);
            if (err2Δ2 != nil) {
                var evalᴛ14 = fmt.Errorf("Go struct field %s has malformed value for `case` tag option: %v"u8, sf.Name, err2Δ2);
                err = cmp.Or(err, evalᴛ14);
                break;
            }
            @string rawOptΔ2 = tag.slice(0, nΔ2);
            tag = tag.slice(nΔ2);
            if (strings.HasPrefix(rawOptΔ2, "'")) {
                var evalᴛ15 = fmt.Errorf("Go struct field %s has unnecessarily quoted appearance of `case:%s` tag option; specify `case:%s` instead"u8, sf.Name, rawOptΔ2, optΔ2);
                err = cmp.Or(err, evalᴛ15);
            }
            switch (ᐧ) {
            case {} when optΔ2 == "ignore"u8: {
                @out.casing |= (int8)(caseIgnore);
                break;
            }
            case {} when optΔ2 == "strict"u8: {
                @out.casing |= (int8)(caseStrict);
                break;
            }
            default: {
                var evalᴛ16 = fmt.Errorf("Go struct field %s has unknown `case:%s` tag value"u8, sf.Name, rawOptΔ2);
                err = cmp.Or(err, evalᴛ16);
                break;
            }}

            break;
        }
        case {} when opt == "inline"u8: {
            @out.inline = true;
            break;
        }
        case {} when opt == "unknown"u8: {
            @out.unknown = true;
            break;
        }
        case {} when opt == "omitzero"u8: {
            @out.omitzero = true;
            break;
        }
        case {} when opt == "omitempty"u8: {
            @out.omitempty = true;
            break;
        }
        case {} when opt == "string"u8: {
            @out.@string = true;
            break;
        }
        case {} when opt == "format"u8: {
            if (!strings.HasPrefix(tag, ":")) {
                var evalᴛ17 = fmt.Errorf("Go struct field %s is missing value for `format` tag option"u8, sf.Name);
                err = cmp.Or(err, evalᴛ17);
                break;
            }
            tag = tag[(int)(len(":"))..];
            var (optΔ3, nΔ3, err2Δ3) = consumeTagOption(tag);
            if (err2Δ3 != nil) {
                var evalᴛ18 = fmt.Errorf("Go struct field %s has malformed value for `format` tag option: %v"u8, sf.Name, err2Δ3);
                err = cmp.Or(err, evalᴛ18);
                break;
            }
            tag = tag.slice(nΔ3);
            @out.format = optΔ3;
            wasFormat = true;
            break;
        }
        default: {
            @string normOpt = strings.ReplaceAll(strings.ToLower(opt), "_", "");
            switch (ᐧ) {
            case {} when normOpt == "case"u8 || normOpt == "inline"u8 || normOpt == "unknown"u8 || normOpt == "omitzero"u8 || normOpt == "omitempty"u8 || normOpt == "string"u8 || normOpt == "format"u8: {
                var evalᴛ19 = fmt.Errorf("Go struct field %s has invalid appearance of `%s` tag option; specify `%s` instead"u8, sf.Name, opt, normOpt);
                err = cmp.Or(err, evalᴛ19);
                break;
            }}

            break;
        }}

        switch (ᐧ) {
        case {} when @out.casing == (int8)((int8)caseIgnore | (int8)caseStrict): {
            var evalᴛ20 = fmt.Errorf("Go struct field %s cannot have both `case:ignore` and `case:strict` tag options"u8, sf.Name);
            err = cmp.Or(err, evalᴛ20);
            break;
        }
        case {} when seenOpts[opt]: {
            var evalᴛ21 = fmt.Errorf("Go struct field %s has duplicate appearance of `%s` tag option"u8, sf.Name, rawOpt);
            err = cmp.Or(err, evalᴛ21);
            break;
        }}

        seenOpts[opt] = true;
    }
    (@out, ignored, err) = (@out, false, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (@out, ignored, err); }

internal static (@string, nint, error) consumeTagOption(@string @in) {
    nint i = strings.IndexByte(@in, (byte)',');
    if (i < 0) {
        i = len(@in);
    }

    var (r, _) = utf8.DecodeRuneInString(@in);
    switch (ᐧ) {
    case {} when r == '_' || unicode.IsLetter(r): {
        nint n = len(@in) - len(strings.TrimLeftFunc(@in, isLetterOrDigit));
        return (@in.slice(0, n), n, default);
    }
    case {} when r is '\'': {
        bool inEscape = default;
        var b = slice<byte>([(byte)'"']);
        nint n = len(@"'");
        while (len(@in) > n) {
            var (rΔ2, rn) = utf8.DecodeRuneInString(@in.slice(n));
            switch (ᐧ) {
            case {} when inEscape: {
                if (rΔ2 == '\'') {
                    b = b.slice(0, len(b) - 1);
                }
                inEscape = false;
                break;
            }
            case {} when rΔ2 is '\\': {
                inEscape = true;
                break;
            }
            case {} when rΔ2 is '"': {
                b = append(b, (byte)'\\');
                break;
            }
            case {} when rΔ2 is '\'': {
                b = append(b, (byte)'"');
                n += len(@"'");
                var (@out, err) = strconv.Unquote((@string)b);
                if (err != nil) {
                    return (@in.slice(0, i), i, fmt.Errorf("invalid single-quoted string: %s"u8, @in.slice(0, n)));
                }
                return (@out, n, default);
            }}

            b = append(b, @in.slice(n).slice(0, rn).ꓸꓸꓸ);
            n += rn;
        }
        if (n > 10) {
            n = 10;
        }
        return (@in.slice(0, i), i, fmt.Errorf("single-quoted string not terminated: %s..."u8, @in.slice(0, n)));
    }
    case {} when len(@in) is 0: {
        return (@in.slice(0, i), i, io.ErrUnexpectedEOF);
    }
    default: {
        return (@in.slice(0, i), i, fmt.Errorf("invalid character %q at start of option (expecting Unicode letter or single quote)"u8, r));
    }}

}

internal static bool isLetterOrDigit(rune r) {
    return r == '_' || unicode.IsLetter(r) || unicode.IsNumber(r);
}

internal static nint boolsCompare(bool x, bool y) {
    switch (ᐧ) {
    case {} when !x && y: {
        return -1;
    }
    default: {
        return 0;
    }
    case {} when x && !y: {
        return +1;
    }}

}

} // end json_package
