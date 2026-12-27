namespace go.go.yaml.@in.yaml.v2;

using encoding = encoding_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using regexp = regexp_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using utf8 = global::go.unicode.utf8_package;
using global::go.unicode;

partial class yaml_package {

partial interface jsonNumber :
    fmt.Stringer
{
    (float64, error) Float64();
    (int64, error) Int64();
}

partial struct encoder {
    internal yaml_emitter_t emitter;
    internal yaml_event_t @event;
    internal slice<byte> @out;
    internal bool flow;
    internal bool doneInit;
}

internal static ж<encoder> newEncoder() {
    var e = Ꮡ(new encoder());
    yaml_emitter_initialize(ref (e.Ꮡemitter).DerefOrNull());
    yaml_emitter_set_output_string(ref (e.Ꮡemitter).DerefOrNull(), e.Ꮡout);
    yaml_emitter_set_unicode(ref (e.Ꮡemitter).DerefOrNull(), true);
    return e;
}

internal static ж<encoder> newEncoderWithWriter(io.Writer w) {
    var e = Ꮡ(new encoder());
    yaml_emitter_initialize(ref (e.Ꮡemitter).DerefOrNull());
    yaml_emitter_set_output_writer(ref (e.Ꮡemitter).DerefOrNull(), w);
    yaml_emitter_set_unicode(ref (e.Ꮡemitter).DerefOrNull(), true);
    return e;
}

internal static void init⁔(/*this*/ ж<encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (e.doneInit) {
        return;
    }
    yaml_stream_start_event_initialize(ref builtin.nonnil(ref e).@event, yaml_UTF8_ENCODING);
    Ꮡe.emit();
    e.doneInit = true;
}

internal static void finish⁔(/*this*/ ж<encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.emitter.open_ended = false;
    yaml_stream_end_event_initialize(ref builtin.nonnil(ref e).@event);
    Ꮡe.emit();
}

internal static void destroy⁔(/*this*/ ж<encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    yaml_emitter_delete(ref builtin.nonnil(ref e).emitter);
}

internal static void emit⁔(/*this*/ ж<encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.must(yaml_emitter_emit(Ꮡe.Ꮡemitter, ref builtin.nonnil(ref e).@event));
}

internal static void must⁔(/*this*/ ref encoder e, bool ok) {
    if (!ok) {
        @string msg = e.emitter.problem;
        if (msg == ""u8) {
            msg = "unknown problem generating YAML content";
        }
        failf("%s", msg);
    }
}

internal static void marshalDoc⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.init();
    yaml_document_start_event_initialize(ref builtin.nonnil(ref e).@event, nil, default, true);
    Ꮡe.emit();
    Ꮡe.marshal(tag, @in);
    yaml_document_end_event_initialize(ref builtin.nonnil(ref e).@event, true);
    Ꮡe.emit();
}

internal static void marshal⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    if (!@in.IsValid() || @in.Kind() == reflect.Ptr && @in.IsNil()) {
        Ꮡe.nilv();
        return;
    }
    var iface = @in.Interface();
    switch (iface.type()) {
    case {} Δm when Δm._<jsonNumber>(out var m): {
        var (integer, err) = m.Int64();
        if (err == nil) {
            @in = reflect.ValueOf(integer);
            break;
        }
        (var @float, err) = m.Float64();
        if (err == nil) {
            @in = reflect.ValueOf(@float);
            break;
        }
        @in = reflect.ValueOf(m.String());
        break;
    }
    case time.Time _:
    case ж<time.Time> _: {
        var m = iface;
        break;
    }
    case {} Δm when Δm._<Marshaler>(out var m): {
        var (v, err) = m.MarshalYAML();
        if (err != nil) {
            fail(err);
        }
        if (v == nil) {
            Ꮡe.nilv();
            return;
        }
        @in = reflect.ValueOf(v);
        break;
    }
    case {} Δm when Δm._<encoding.TextMarshaler>(out var m): {
        var (text, err) = m.MarshalText();
        if (err != nil) {
            fail(err);
        }
        @in = reflect.ValueOf((@string)text);
        break;
    }
    case null: {
        Ꮡe.nilv();
        return;
    }}
    switch (@in.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface: {
        Ꮡe.marshal(tag, @in.Elem());
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        Ꮡe.mapv(tag, @in);
        break;
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        if (AreEqual(@in.Type(), ptrTimeType)) {
            Ꮡe.timev(tag, @in.Elem());
        } else {
            Ꮡe.marshal(tag, @in.Elem());
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        if (AreEqual(@in.Type(), timeType)) {
            Ꮡe.timev(tag, @in);
        } else {
            Ꮡe.structv(tag, @in);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Slice || ᴛ == reflect.Array: {
        if (AreEqual(@in.Type().Elem(), mapItemType)) {
            Ꮡe.itemsv(tag, @in);
        } else {
            Ꮡe.slicev(tag, @in);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.String: {
        Ꮡe.stringv(tag, @in);
        break;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        if (AreEqual(@in.Type(), durationType)) {
            Ꮡe.stringv(tag, reflect.ValueOf(iface._<time.Duration>().String()));
        } else {
            Ꮡe.intv(tag, @in);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        Ꮡe.uintv(tag, @in);
        break;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        Ꮡe.floatv(tag, @in);
        break;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        Ꮡe.boolv(tag, @in);
        break;
    }
    default: {
        throw panic("cannot marshal type: " + @in.Type().String());
        break;
    }}

}

internal static partial void mapv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    var inʗ1 = @in;
    Ꮡe.mappingv(tag, [GoFunc("(*encoder).mapv.func1")] () => {
        var keys = (keyList)inʗ1.MapKeys();
        sort.Sort(keys);
        foreach (var (_, k) in range<reflect.Value>(keys)) {
            Ꮡe.marshal("", k);
            Ꮡe.marshal("", inʗ1.MapIndex(k));
        }
    });
}

internal static partial void itemsv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    var inʗ1 = @in;
    Ꮡe.mappingv(tag, [GoFunc("(*encoder).itemsv.func1")] () => {
        var Δslice = inʗ1.Convert(reflect.TypeOf(slice<MapItem>([]))).Interface()._<slice<MapItem>>();
        foreach (var (_, item) in range(Δslice)) {
            Ꮡe.marshal("", reflect.ValueOf(item.Key));
            Ꮡe.marshal("", reflect.ValueOf(item.Value));
        }
    });
}

internal static void structv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    var (sinfo, err) = getStructInfo(@in.Type());
    if (err != nil) {
        throw panic(err);
    }
    var inʗ1 = @in;
    var sinfoʗ1 = sinfo;
    Ꮡe.mappingv(tag, [GoFunc("(*encoder).structv.func1")] () => {
        foreach (var (_, info) in range(sinfoʗ1.FieldsList)) {
            reflect.Value value = new(nil);
            if (info.Inline == nil) {
                value = inʗ1.Field(info.Num);
            } else {
                value = inʗ1.FieldByIndex(info.Inline);
            }
            if (info.OmitEmpty && isZero(value)) {
                continue;
            }
            Ꮡe.marshal("", reflect.ValueOf(info.Key));
            Ꮡe.Value.flow = info.Flow;
            Ꮡe.marshal("", value);
        }
        if (sinfoʗ1.InlineMap >= 0) {
            var m = inʗ1.Field(sinfoʗ1.InlineMap);
            if (m.Len() > 0) {
                Ꮡe.Value.flow = false;
                var keys = (keyList)m.MapKeys();
                sort.Sort(keys);
                foreach (var (_, k) in range<reflect.Value>(keys)) {
                    var evalᴛ1 = k.String();
                    var (_, found) = sinfoʗ1.FieldsMap[evalᴛ1, ꟷ]; if (found) {
                        throw panic(fmt.Sprintf("Can't have key %q in inlined map; conflicts with struct field"u8, k.String()));
                    }
                    Ꮡe.marshal("", k);
                    Ꮡe.Value.flow = false;
                    Ꮡe.marshal("", m.MapIndex(k));
                }
            }
        }
    });
}

internal static partial void mappingv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, Action f) {
    ref var e = ref Ꮡe.DerefOrNull();

    var @implicit = tag == ""u8;
    var style = yaml_BLOCK_MAPPING_STYLE;
    if (e.flow) {
        e.flow = false;
        style = yaml_FLOW_MAPPING_STYLE;
    }
    yaml_mapping_start_event_initialize(ref builtin.nonnil(ref e).@event, default, slice<byte>(tag), @implicit, style);
    Ꮡe.emit();
    f();
    yaml_mapping_end_event_initialize(ref builtin.nonnil(ref e).@event);
    Ꮡe.emit();
}

internal static void slicev⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    ref var e = ref Ꮡe.DerefOrNull();

    var @implicit = tag == ""u8;
    var style = yaml_BLOCK_SEQUENCE_STYLE;
    if (e.flow) {
        e.flow = false;
        style = yaml_FLOW_SEQUENCE_STYLE;
    }
    e.must(yaml_sequence_start_event_initialize(ref builtin.nonnil(ref e).@event, default, slice<byte>(tag), @implicit, style));
    Ꮡe.emit();
    nint n = @in.Len();
    for (nint i = 0; i < n; i++) {
        Ꮡe.marshal("", @in.Index(i));
    }
    e.must(yaml_sequence_end_event_initialize(ref builtin.nonnil(ref e).@event));
    Ꮡe.emit();
}

internal static bool /*result*/ isBase60Float(@string s) {
    if (s == ""u8) {
        return false;
    }
    var c = s[0];
    if (!(c == '+' || c == '-' || c >= '0' && c <= '9') || strings.IndexByte(s, (byte)':') < 0) {
        return false;
    }
    return base60float.MatchString(s);
}

internal static ж<regexp.Regexp> base60float = regexp.MustCompile(@"^[-+]?[0-9][0-9_]*(?::[0-5]?[0-9])+(?:\.[0-9_]*)?$");

internal static void stringv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    yaml_scalar_style_t style = default;
    @string s = @in.String();
    var canUsePlain = true;
    switch (ᐧ) {
    case {} when !utf8.ValidString(s): {
        if (tag == yaml_BINARY_TAG) {
            failf("explicitly tagged !!binary data must be base64-encoded");
        }
        if (tag != ""u8) {
            failf("cannot marshal invalid UTF-8 data as %s", shortTag(tag));
        }
        tag = yaml_BINARY_TAG;
        s = encodeBase64(s);
        break;
    }
    case {} when tag == ""u8: {
        var (rtag, _) = resolve("", s);
        canUsePlain = rtag == yaml_STR_TAG && !isBase60Float(s);
        break;
    }}

    switch (ᐧ) {
    case {} when strings.Contains(s, "\n"): {
        style = yaml_LITERAL_SCALAR_STYLE;
        break;
    }
    case {} when canUsePlain: {
        style = yaml_PLAIN_SCALAR_STYLE;
        break;
    }
    default: {
        style = yaml_DOUBLE_QUOTED_SCALAR_STYLE;
        break;
    }}

    Ꮡe.emitScalar(s, "", tag, style);
}

internal static void boolv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    @string s = default;
    if (@in.Bool()) {
        s = "true";
    } else {
        s = "false";
    }
    Ꮡe.emitScalar(s, "", tag, yaml_PLAIN_SCALAR_STYLE);
}

internal static void intv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    @string s = strconv.FormatInt(@in.Int(), 10);
    Ꮡe.emitScalar(s, "", tag, yaml_PLAIN_SCALAR_STYLE);
}

internal static void uintv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    @string s = strconv.FormatUint(@in.Uint(), 10);
    Ꮡe.emitScalar(s, "", tag, yaml_PLAIN_SCALAR_STYLE);
}

internal static void timev⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    var t = @in.Interface()._<time.Time>();
    @string s = t.Format(time.RFC3339Nano);
    Ꮡe.emitScalar(s, "", tag, yaml_PLAIN_SCALAR_STYLE);
}

internal static void floatv⁔(/*this*/ ж<encoder> Ꮡe, @string tag, reflect.Value @in) {
    nint precision = 64;
    if (@in.Kind() == reflect.Float32) {
        precision = 32;
    }

    @string s = strconv.FormatFloat(@in.Float(), (byte)'g', -1, precision);
    switch (ᐧ) {
    case {} when s == "+Inf"u8: {
        s = ".inf";
        break;
    }
    case {} when s == "-Inf"u8: {
        s = "-.inf";
        break;
    }
    case {} when s == "NaN"u8: {
        s = ".nan";
        break;
    }}

    Ꮡe.emitScalar(s, "", tag, yaml_PLAIN_SCALAR_STYLE);
}

internal static void nilv⁔(/*this*/ ж<encoder> Ꮡe) {
    Ꮡe.emitScalar("null", "", "", yaml_PLAIN_SCALAR_STYLE);
}

internal static void emitScalar⁔(/*this*/ ж<encoder> Ꮡe, @string value, @string anchor, @string tag, yaml_scalar_style_t style) {
    ref var e = ref Ꮡe.DerefOrNull();

    var @implicit = tag == ""u8;
    e.must(yaml_scalar_event_initialize(ref builtin.nonnil(ref e).@event, slice<byte>(anchor), slice<byte>(tag), slice<byte>(value), @implicit, @implicit, style));
    Ꮡe.emit();
}

} // end yaml_package
