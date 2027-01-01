namespace go.go.yaml.@in.yaml.v2;

using encoding = encoding_package;
using base64 = global::go.encoding.base64_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using reflect = reflect_package;
using strconv = strconv_package;
using time = time_package;
using global::go.encoding;

partial class yaml_package {

internal static UntypedInt documentNode => /* 1 << iota */ 1;
internal static UntypedInt mappingNode => 2;
internal static UntypedInt sequenceNode => 4;
internal static UntypedInt scalarNode => 8;
internal static UntypedInt aliasNode => 16;

partial struct node {
    internal nint kind;
    internal nint line, column;
    internal @string tag;
    internal ж<node> alias;
    internal @string value;
    internal bool @implicit;
    internal slice<ж<node>> children;
    internal map<@string, ж<node>> anchors;
}

partial struct parser {
    internal yaml_parser_t Δparser;
    internal yaml_event_t @event;
    internal ж<node> doc;
    internal bool doneInit;
}

internal static ж<parser> newParser(slice<byte> b) {
    ref var p = ref heap<parser>(new parser(), out var Ꮡp);
    if (!yaml_parser_initialize(ref p.Δparser)) {
        throw panic("failed to initialize YAML emitter");
    }
    if (len(b) == 0) {
        b = [(byte)'\n'];
    }
    yaml_parser_set_input_string(ref p.Δparser, b);
    return Ꮡp;
}

internal static ж<parser> newParserFromReader(io.Reader r) {
    ref var p = ref heap<parser>(new parser(), out var Ꮡp);
    if (!yaml_parser_initialize(ref p.Δparser)) {
        throw panic("failed to initialize YAML emitter");
    }
    yaml_parser_set_input_reader(ref p.Δparser, r);
    return Ꮡp;
}

internal static void init⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.doneInit) {
        return;
    }
    Ꮡp.expect(yaml_STREAM_START_EVENT);
    p.doneInit = true;
}

internal static void destroy⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.@event.typ != yaml_NO_EVENT) {
        yaml_event_delete(ref builtin.nonnil(ref p).@event);
    }
    yaml_parser_delete(ref builtin.nonnil(ref p).Δparser);
}

internal static void expect⁔(/*this*/ ж<parser> Ꮡp, yaml_event_type_t e) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.@event.typ == yaml_NO_EVENT) {
        if (!yaml_parser_parse(Ꮡp.ᏑΔparser, ref builtin.nonnil(ref p).@event)) {
            p.fail();
        }
    }
    if (p.@event.typ == yaml_STREAM_END_EVENT) {
        failf("attempted to go past the end of stream; corrupted value?");
    }
    if (p.@event.typ != e) {
        p.Δparser.problem = fmt.Sprintf("expected %s event but got %s"u8, e, p.@event.typ);
        p.fail();
    }
    yaml_event_delete(ref builtin.nonnil(ref p).@event);
    p.@event.typ = yaml_NO_EVENT;
}

internal static yaml_event_type_t peek⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.@event.typ != yaml_NO_EVENT) {
        return p.@event.typ;
    }
    if (!yaml_parser_parse(Ꮡp.ᏑΔparser, ref builtin.nonnil(ref p).@event)) {
        p.fail();
    }
    return p.@event.typ;
}

internal static void fail⁔(/*this*/ ref parser p) {
    @string where = default;
    nint line = default;
    if (p.Δparser.problem_mark.line != 0) {
        line = p.Δparser.problem_mark.line;
        if (p.Δparser.error == yaml_SCANNER_ERROR) {
            line++;
        }
    } else if (p.Δparser.context_mark.line != 0) {
        line = p.Δparser.context_mark.line;
    }
    if (line != 0) {
        where = "line "u8 + strconv.Itoa(line) + ": "u8;
    }
    @string msg = default;
    if (len(p.Δparser.problem) > 0) {
        msg = p.Δparser.problem;
    } else {
        msg = "unknown problem parsing YAML content";
    }
    failf("%s%s", where, msg);
}

internal static void anchor⁔(/*this*/ ref parser p, ж<node> n, slice<byte> anchor) {
    if (anchor != nil) {
        p.doc.anchors[((@string)anchor)] = n;
    }
}

internal static ж<node> parse⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.init();
    switch (Ꮡp.peek()) {
    case var ᴛ when ᴛ == yaml_SCALAR_EVENT: {
        return Ꮡp.scalar();
    }
    case var ᴛ when ᴛ == yaml_ALIAS_EVENT: {
        return Ꮡp.alias();
    }
    case var ᴛ when ᴛ == yaml_MAPPING_START_EVENT: {
        return Ꮡp.mapping();
    }
    case var ᴛ when ᴛ == yaml_SEQUENCE_START_EVENT: {
        return Ꮡp.sequence();
    }
    case var ᴛ when ᴛ == yaml_DOCUMENT_START_EVENT: {
        return Ꮡp.document();
    }
    case var ᴛ when ᴛ == yaml_STREAM_END_EVENT: {
        return default;
    }
    default: {
        throw panic("attempted to parse unknown event: " + p.@event.typ.String());
        break;
    }}

}

internal static ж<node> node⁔(/*this*/ ref parser p, nint kind) {
    return Ꮡ(new node(
        kind: kind,
        line: p.@event.start_mark.line,
        column: p.@event.start_mark.column
    ));
}

internal static ж<node> document⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var n = p.node(documentNode);
    n.anchors = new map<@string, ж<node>>();
    p.doc = n;
    Ꮡp.expect(yaml_DOCUMENT_START_EVENT);
    var evalᴛ1 = Ꮡp.parse();
    n.children = append(n.children, evalᴛ1);
    Ꮡp.expect(yaml_DOCUMENT_END_EVENT);
    return n;
}

internal static ж<node> alias⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var n = p.node(aliasNode);
    n.value = (@string)p.@event.anchor;
    n.alias = p.doc.anchors[n.value];
    if (n.alias == nil) {
        failf("unknown anchor '%s' referenced", n.value);
    }
    Ꮡp.expect(yaml_ALIAS_EVENT);
    return n;
}

internal static ж<node> scalar⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var n = p.node(scalarNode);
    n.value = (@string)p.@event.value;
    n.tag = (@string)p.@event.tag;
    n.@implicit = p.@event.@implicit;
    p.anchor(n, p.@event.anchor);
    Ꮡp.expect(yaml_SCALAR_EVENT);
    return n;
}

internal static ж<node> sequence⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var n = p.node(sequenceNode);
    p.anchor(n, p.@event.anchor);
    Ꮡp.expect(yaml_SEQUENCE_START_EVENT);
    while (Ꮡp.peek() != yaml_SEQUENCE_END_EVENT) {
        var evalᴛ1 = Ꮡp.parse();
        n.children = append(n.children, evalᴛ1);
    }
    Ꮡp.expect(yaml_SEQUENCE_END_EVENT);
    return n;
}

internal static ж<node> mapping⁔(/*this*/ ж<parser> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var n = p.node(mappingNode);
    p.anchor(n, p.@event.anchor);
    Ꮡp.expect(yaml_MAPPING_START_EVENT);
    while (Ꮡp.peek() != yaml_MAPPING_END_EVENT) {
        var evalᴛ1 = Ꮡp.parse();
        var evalᴛ2 = Ꮡp.parse();
        n.children = append(n.children, evalᴛ1, evalᴛ2);
    }
    Ꮡp.expect(yaml_MAPPING_END_EVENT);
    return n;
}

partial struct decoder {
    internal ж<node> doc;
    internal map<ж<node>, bool> aliases;
    internal reflect.Type mapType;
    internal slice<@string> terrors;
    internal bool strict;
    internal nint decodeCount;
    internal nint aliasCount;
    internal nint aliasDepth;
}

internal static reflect.Type mapItemType = reflect.TypeOf(new MapItem());
internal static reflect.Type durationType = reflect.TypeOf((time.Duration)0);
internal static reflect.Type defaultMapType = reflect.TypeOf(new map<any, any>{});
internal static reflect.Type ifaceType = defaultMapType.Elem();
internal static reflect.Type timeType = reflect.TypeOf(new time.Time());
internal static reflect.Type ptrTimeType = reflect.TypeOf(Ꮡ(new time.Time()));

internal static ж<decoder> newDecoder(bool strict) {
    var d = Ꮡ(new decoder(mapType: defaultMapType, strict: strict));
    d.aliases = new map<ж<node>, bool>();
    return d;
}

internal static void terror⁔(/*this*/ ref decoder d, ж<node> Ꮡn, @string tag, reflect.Value @out) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.tag != ""u8) {
        tag = n.tag;
    }
    @string value = n.value;
    if (tag != yaml_SEQ_TAG && tag != yaml_MAP_TAG) {
        if (len(value) > 10) {
            value = " `" + value[..7] + "...`";
        } else {
            value = " `"u8 + value + "`"u8;
        }
    }
    var evalᴛ1 = shortTag(tag);
    var evalᴛ2 = @out.Type();
    var evalᴛ3 = fmt.Sprintf("line %d: cannot unmarshal %s%s into %s"u8, n.line + 1, evalᴛ1, value, evalᴛ2);
    d.terrors = append(d.terrors, evalᴛ3);
}

internal static bool /*good*/ callUnmarshaler⁔(/*this*/ ж<decoder> Ꮡd, ж<node> n, Unmarshaler u) {
    ref var d = ref Ꮡd.DerefOrNull();

    nint terrlen = len(d.terrors);
    var err = u.UnmarshalYAML([GoFunc("(*decoder).callUnmarshaler.func1")] error (any v) => { heap<error>(out var ᏑerrΔ1); GoFrame ᒐ = default; try {
        ref var errΔ1 = ref ᏑerrΔ1.ValueSlot;
        defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), ᏑerrΔ1, ref ᒐ, recovers: true);
        Ꮡd.unmarshal(n, reflect.ValueOf(v));
        if (len(Ꮡd.Value.terrors) > terrlen) {
            var issues = Ꮡd.Value.terrors.slice(terrlen);
            Ꮡd.Value.terrors = Ꮡd.Value.terrors.slice(0, terrlen);
            ᏑerrΔ1.ValueSlot = new TypeErrorжerror(Ꮡ(new TypeError(issues))); goto ᒐdone;
        }
        ᏑerrΔ1.ValueSlot = default; goto ᒐdone;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return ᏑerrΔ1.ValueSlot; });
    var (e, ok) = err._<ж<TypeError>>(ᐧ); if (ok) {
        d.terrors = appendꓸꓸꓸ(d.terrors, e.Errors);
        return false;
    }
    if (err != nil) {
        fail(err);
    }
    return true;
}

internal static (reflect.Value newout, bool unmarshaled, bool good) prepare⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    bool good = default;
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.tag == yaml_NULL_TAG || n.kind == scalarNode && n.tag == ""u8 && (n.value == "null"u8 || n.value == "~"u8 || n.value == ""u8 && n.@implicit)) {
        return (@out, false, false);
    }
    var again = true;
    while (again) {
        again = false;
        if (@out.Kind() == reflect.Ptr) {
            if (@out.IsNil()) {
                @out.Set(reflect.New(@out.Type().Elem()));
            }
            @out = @out.Elem();
            again = true;
        }
        if (@out.CanAddr()) {
            var (u, ok) = @out.Addr().Interface()._<Unmarshaler>(ᐧ); if (ok) {
                good = Ꮡd.callUnmarshaler(Ꮡn, u);
                return (@out, true, good);
            }
        }
    }
    return (@out, false, false);
}

internal static UntypedInt alias_ratio_range_low => 400000;
internal static UntypedInt alias_ratio_range_high => 4000000;
internal const float64 alias_ratio_range = /* float64(alias_ratio_range_high - alias_ratio_range_low) */ 3.6e+06;

internal static float64 allowedAliasRatio(nint decodeCount) {
    switch (ᐧ) {
    case {} when decodeCount <= alias_ratio_range_low: {
        return 0.99D;
    }
    case {} when decodeCount >= alias_ratio_range_high: {
        return 0.10D;
    }
    default: {
        return 0.99D - 0.89D * ((float64)(decodeCount - (nint)alias_ratio_range_low) / alias_ratio_range);
    }}

}

internal static bool /*good*/ unmarshal⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    bool good = default;
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    d.decodeCount++;
    if (d.aliasDepth > 0) {
        d.aliasCount++;
    }
    if (d.aliasCount > 100 && d.decodeCount > 1000 && ((allowedAliasRatio(d.decodeCount)) is var evalᴛ1 && (float64)d.aliasCount / (float64)d.decodeCount > evalᴛ1)) {
        failf("document contains excessive aliasing");
    }
    switch (n.kind) {
    case var ᴛ when ᴛ == documentNode: {
        return Ꮡd.document(Ꮡn, @out);
    }
    case var ᴛ when ᴛ == aliasNode: {
        return Ꮡd.alias(Ꮡn, @out);
    }}

    (@out, var unmarshaled, good) = Ꮡd.prepare(Ꮡn, @out);
    if (unmarshaled) {
        return good;
    }
    switch (n.kind) {
    case var ᴛ when ᴛ == scalarNode: {
        good = d.scalar(Ꮡn, @out);
        break;
    }
    case var ᴛ when ᴛ == mappingNode: {
        good = Ꮡd.mapping(Ꮡn, @out);
        break;
    }
    case var ᴛ when ᴛ == sequenceNode: {
        good = Ꮡd.sequence(Ꮡn, @out);
        break;
    }
    default: {
        throw panic("internal error: unknown node kind: " + strconv.Itoa(n.kind));
        break;
    }}

    return good;
}

internal static bool /*good*/ document⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    if (len(n.children) == 1) {
        d.doc = Ꮡn;
        Ꮡd.unmarshal(n.children[0], @out);
        return true;
    }
    return false;
}

internal static bool /*good*/ alias⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    bool good = default;
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    if (d.aliases[Ꮡn]) {
        failf("anchor '%s' value contains itself", n.value);
    }
    d.aliases[Ꮡn] = true;
    d.aliasDepth++;
    good = Ꮡd.unmarshal(n.alias, @out);
    d.aliasDepth--;
    delete(d.aliases, Ꮡn);
    return good;
}

internal static reflect.Value zeroValue = new(nil);

internal static void resetMap(reflect.Value @out) {
    foreach (var (_, k) in range(@out.MapKeys())) {
        @out.SetMapIndex(k, zeroValue);
    }
}

internal static bool scalar⁔(/*this*/ ref decoder d, ж<node> Ꮡn, reflect.Value @out) {
    ref var n = ref Ꮡn.DerefOrNull();

    @string tag = default;
    any resolved = default;
    if (n.tag == ""u8 && !n.@implicit) {
        tag = yaml_STR_TAG;
        resolved = n.value;
    } else {
        (tag, resolved) = resolve(n.tag, n.value);
        if (tag == yaml_BINARY_TAG) {
            var (data, err) = base64.StdEncoding.DecodeString(resolved._<@string>());
            if (err != nil) {
                failf("!!binary value contains invalid base64 data");
            }
            resolved = (@string)data;
        }
    }
    if (resolved == nil) {
        if (@out.Kind() == reflect.Map && !@out.CanAddr()) {
            resetMap(@out);
        } else {
            @out.Set(reflect.Zero(@out.Type()));
        }
        return true;
    }
    {
        var resolvedv = reflect.ValueOf(resolved); if (AreEqual(@out.Type(), resolvedv.Type())) {
            @out.Set(resolvedv);
            return true;
        }
    }
    if (@out.CanAddr()) {
        var (u, ok) = @out.Addr().Interface()._<encoding.TextUnmarshaler>(ᐧ);
        if (ok) {
            slice<byte> text = default;
            if (tag == yaml_BINARY_TAG) {
                text = slice<byte>(resolved._<@string>());
            } else {
                text = slice<byte>(n.value);
            }
            var err = u.UnmarshalText(text);
            if (err != nil) {
                fail(err);
            }
            return true;
        }
    }
    switch (@out.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        if (tag == yaml_BINARY_TAG) {
            @out.SetString(resolved._<@string>());
            return true;
        }
        if (resolved != nil) {
            @out.SetString(n.value);
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        if (resolved == nil) {
            @out.Set(reflect.Zero(@out.Type()));
        } else if (tag == yaml_TIMESTAMP_TAG) {
            @out.Set(reflect.ValueOf(n.value));
        } else {
            @out.Set(reflect.ValueOf(resolved));
        }
        return true;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        switch (resolved.type()) {
        case nint resolvedΔ5: {
            if (!@out.OverflowInt((int64)resolvedΔ5)) {
                @out.SetInt((int64)resolvedΔ5);
                return true;
            }
            break;
        }
        case int64 resolvedΔ5: {
            if (!@out.OverflowInt(resolvedΔ5)) {
                @out.SetInt(resolvedΔ5);
                return true;
            }
            break;
        }
        case uint64 resolvedΔ5: {
            if (resolvedΔ5 <= math.MaxInt64 && !@out.OverflowInt((int64)resolvedΔ5)) {
                @out.SetInt((int64)resolvedΔ5);
                return true;
            }
            break;
        }
        case float64 resolvedΔ5: {
            if (resolvedΔ5 <= math.MaxInt64 && !@out.OverflowInt(trunc<int64>(resolvedΔ5))) {
                @out.SetInt(trunc<int64>(resolvedΔ5));
                return true;
            }
            break;
        }
        case @string resolvedΔ5: {
            if (AreEqual(@out.Type(), durationType)) {
                var (dΔ2, err) = time.ParseDuration(resolvedΔ5);
                if (err == nil) {
                    @out.SetInt((int64)dΔ2);
                    return true;
                }
            }
            break;
        }}
        break;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        switch (resolved.type()) {
        case nint resolvedΔ6: {
            if (resolvedΔ6 >= 0 && !@out.OverflowUint((uint64)resolvedΔ6)) {
                @out.SetUint((uint64)resolvedΔ6);
                return true;
            }
            break;
        }
        case int64 resolvedΔ6: {
            if (resolvedΔ6 >= 0 && !@out.OverflowUint((uint64)resolvedΔ6)) {
                @out.SetUint((uint64)resolvedΔ6);
                return true;
            }
            break;
        }
        case uint64 resolvedΔ6: {
            if (!@out.OverflowUint((uint64)resolvedΔ6)) {
                @out.SetUint((uint64)resolvedΔ6);
                return true;
            }
            break;
        }
        case float64 resolvedΔ6: {
            if (resolvedΔ6 <= math.MaxUint64 && !@out.OverflowUint(trunc<uint64>(resolvedΔ6))) {
                @out.SetUint(trunc<uint64>(resolvedΔ6));
                return true;
            }
            break;
        }}
        break;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        switch (resolved.type()) {
        case bool resolvedΔ7: {
            @out.SetBool(resolvedΔ7);
            return true;
        }}
        break;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        switch (resolved.type()) {
        case nint resolvedΔ8: {
            @out.SetFloat((float64)resolvedΔ8);
            return true;
        }
        case int64 resolvedΔ8: {
            @out.SetFloat((float64)resolvedΔ8);
            return true;
        }
        case uint64 resolvedΔ8: {
            @out.SetFloat((float64)resolvedΔ8);
            return true;
        }
        case float64 resolvedΔ8: {
            @out.SetFloat(resolvedΔ8);
            return true;
        }}
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        var resolvedv = reflect.ValueOf(resolved); if (AreEqual(@out.Type(), resolvedv.Type())) {
            @out.Set(resolvedv);
            return true;
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        if (AreEqual(@out.Type().Elem(), reflect.TypeOf(resolved))) {
            var elem = reflect.New(@out.Type().Elem());
            elem.Elem().Set(reflect.ValueOf(resolved));
            @out.Set(elem);
            return true;
        }
        break;
    }}

    d.terror(Ꮡn, tag, @out);
    return false;
}

internal static reflect.Value settableValueOf(any i) {
    var v = reflect.ValueOf(i);
    var sv = reflect.New(v.Type()).Elem();
    sv.Set(v);
    return sv;
}

internal static bool /*good*/ sequence⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    nint l = len(n.children);

    reflect.Value iface = new(nil);
    switch (@out.Kind()) {
    case var ᴛ when ᴛ == reflect.Slice: {
        @out.Set(reflect.MakeSlice(@out.Type(), l, l));
        break;
    }
    case var ᴛ when ᴛ == reflect.Array: {
        if (l != @out.Len()) {
            failf("invalid array: want %d elements but got %d", @out.Len(), l);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        iface = @out;
        @out = settableValueOf(new slice<any>(l));
        break;
    }
    default: {
        d.terror(Ꮡn, yaml_SEQ_TAG, @out);
        return false;
    }}

    var et = @out.Type().Elem();

    nint j = 0;
    for (nint i = 0; i < l; i++) {
        var e = reflect.New(et).Elem();
        var ok = Ꮡd.unmarshal(n.children[i], e); if (ok) {
            @out.Index(j).Set(e);
            j++;
        }
    }
    if (@out.Kind() != reflect.Array) {
        @out.Set(@out.Slice(0, j));
    }
    if (iface.IsValid()) {
        iface.Set(@out);
    }
    return true;
}

internal static bool /*good*/ mapping⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    switch (@out.Kind()) {
    case var ᴛ when ᴛ == reflect.Struct: {
        return Ꮡd.mappingStruct(Ꮡn, @out);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return Ꮡd.mappingSlice(Ꮡn, @out);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        break;
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        if (d.mapType.Kind() == reflect.Map) {
            var iface = @out;
            @out = reflect.MakeMap(d.mapType);
            iface.Set(@out);
        } else {
            var slicev = reflect.New(d.mapType).Elem();
            if (!Ꮡd.mappingSlice(Ꮡn, slicev)) {
                return false;
            }
            @out.Set(slicev);
            return true;
        }
        break;
    }
    default: {
        d.terror(Ꮡn, yaml_MAP_TAG, @out);
        return false;
    }}

    var outt = @out.Type();
    var kt = outt.Key();
    var et = outt.Elem();

    var mapType = d.mapType;
    if (AreEqual(outt.Key(), ifaceType) && AreEqual(outt.Elem(), ifaceType)) {
        d.mapType = outt;
    }

    if (@out.IsNil()) {
        @out.Set(reflect.MakeMap(outt));
    }
    nint l = len(n.children);
    for (nint i = 0; i < l; i += 2) {
        if (isMerge(ref (n.children[i]).DerefOrNull())) {
            Ꮡd.merge(n.children[i + 1], @out);
            continue;
        }
        var k = reflect.New(kt).Elem();
        if (Ꮡd.unmarshal(n.children[i], k)) {
            reflect.Kind kkind = k.Kind();
            if (kkind == reflect.Interface) {
                kkind = k.Elem().Kind();
            }
            if (kkind == reflect.Map || kkind == reflect.Slice) {
                failf("invalid map key: %#v", k.Interface());
            }
            var e = reflect.New(et).Elem();
            if (Ꮡd.unmarshal(n.children[i + 1], e)) {
                d.setMapIndex(n.children[i + 1], @out, k, e);
            }
        }
    }
    d.mapType = mapType;
    return true;
}

internal static void setMapIndex⁔(/*this*/ ref decoder d, ж<node> Ꮡn, reflect.Value @out, reflect.Value k, reflect.Value v) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (d.strict && @out.MapIndex(k) != zeroValue) {
        var evalᴛ1 = k.Interface();
        var evalᴛ2 = fmt.Sprintf("line %d: key %#v already set in map"u8, n.line + 1, evalᴛ1);
        d.terrors = append(d.terrors, evalᴛ2);
        return;
    }
    @out.SetMapIndex(k, v);
}

internal static bool /*good*/ mappingSlice⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    var outt = @out.Type();
    if (!AreEqual(outt.Elem(), mapItemType)) {
        d.terror(Ꮡn, yaml_MAP_TAG, @out);
        return false;
    }

    var mapType = d.mapType;
    d.mapType = outt;

    slice<MapItem> Δslice = default;
    nint l = len(n.children);
    for (nint i = 0; i < l; i += 2) {
        if (isMerge(ref (n.children[i]).DerefOrNull())) {
            Ꮡd.merge(n.children[i + 1], @out);
            continue;
        }
        ref var item = ref heap<MapItem>(new MapItem(), out var Ꮡitem);
        var k = reflect.ValueOf(Ꮡitem.ᏑKey).Elem();
        if (Ꮡd.unmarshal(n.children[i], k)) {
            var v = reflect.ValueOf(Ꮡitem.of(MapItem.ᏑValue)).Elem();
            if (Ꮡd.unmarshal(n.children[i + 1], v)) {
                Δslice = append(Δslice, item);
            }
        }
    }
    @out.Set(reflect.ValueOf(Δslice));
    d.mapType = mapType;
    return true;
}

internal static bool /*good*/ mappingStruct⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var n = ref Ꮡn.DerefOrNull();

    var (sinfo, err) = getStructInfo(@out.Type());
    if (err != nil) {
        throw panic(err);
    }
    var name = settableValueOf("");
    nint l = len(n.children);

    reflect.Value inlineMap = new(nil);
    reflect.Type elemType = default;
    if (sinfo.InlineMap != -1) {
        inlineMap = @out.Field(sinfo.InlineMap);
        inlineMap.Set(reflect.New(inlineMap.Type()).Elem());
        elemType = inlineMap.Type().Elem();
    }

    slice<bool> doneFields = default;
    if (d.strict) {
        doneFields = new slice<bool>(len(sinfo.FieldsList));
    }
    for (nint i = 0; i < l; i += 2) {
        var ni = n.children[i];
        if (isMerge(ref (ni).DerefOrNull())) {
            Ꮡd.merge(n.children[i + 1], @out);
            continue;
        }
        if (!Ꮡd.unmarshal(ni, name)) {
            continue;
        }
        var evalᴛ1 = name.String();
        var (info, ok) = sinfo.FieldsMap[evalᴛ1, ꟷ]; if (ok) {
            if (d.strict) {
                if (doneFields[info.Id]) {
                    var evalᴛ2 = name.String();
                    var evalᴛ3 = @out.Type();
                    var evalᴛ4 = fmt.Sprintf("line %d: field %s already set in type %s"u8, ni.line + 1, evalᴛ2, evalᴛ3);
                    d.terrors = append(d.terrors, evalᴛ4);
                    continue;
                }
                doneFields[info.Id] = true;
            }
            reflect.Value field = new(nil);
            if (info.Inline == nil) {
                field = @out.Field(info.Num);
            } else {
                field = @out.FieldByIndex(info.Inline);
            }
            Ꮡd.unmarshal(n.children[i + 1], field);
        } else if (sinfo.InlineMap != -1) {
            if (inlineMap.IsNil()) {
                inlineMap.Set(reflect.MakeMap(inlineMap.Type()));
            }
            var value = reflect.New(elemType).Elem();
            Ꮡd.unmarshal(n.children[i + 1], value);
            d.setMapIndex(n.children[i + 1], inlineMap, name, value);
        } else if (d.strict) {
            var evalᴛ5 = name.String();
            var evalᴛ6 = @out.Type();
            var evalᴛ7 = fmt.Sprintf("line %d: field %s not found in type %s"u8, ni.line + 1, evalᴛ5, evalᴛ6);
            d.terrors = append(d.terrors, evalᴛ7);
        }
    }
    return true;
}

internal static void failWantMap() {
    failf("map merge requires map or sequence of maps as the value");
}

internal static void merge⁔(/*this*/ ж<decoder> Ꮡd, ж<node> Ꮡn, reflect.Value @out) {
    ref var n = ref Ꮡn.DerefOrNull();

    switch (n.kind) {
    case var ᴛ when ᴛ == mappingNode: {
        Ꮡd.unmarshal(Ꮡn, @out);
        break;
    }
    case var ᴛ when ᴛ == aliasNode: {
        if (n.alias != nil && n.alias.kind != mappingNode) {
            failWantMap();
        }
        Ꮡd.unmarshal(Ꮡn, @out);
        break;
    }
    case var ᴛ when ᴛ == sequenceNode: {
        for (nint i = len(n.children) - 1; i >= 0; i--) {
            var ni = n.children[i];
            if (ni.kind == aliasNode) {
                if (ni.alias != nil && ni.alias.kind != mappingNode) {
                    failWantMap();
                }
            } else if (ni.kind != mappingNode) {
                failWantMap();
            }
            Ꮡd.unmarshal(ni, @out);
        }
        break;
    }
    default: {
        failWantMap();
        break;
    }}

}

internal static bool isMerge(ref node n) {
    return n.kind == scalarNode && n.value == "<<"u8 && (n.@implicit == true || n.tag == yaml_MERGE_TAG);
}

} // end yaml_package
