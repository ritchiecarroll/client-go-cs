namespace go.go.yaml.@in.yaml.v2;

using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using ꓸꓸꓸany = variadic<any>;

partial class yaml_package {

partial struct MapSlice /*[]MapItem*/;

partial struct MapItem {
    public any Key, Value;
}

partial interface Unmarshaler {
    error UnmarshalYAML(Func<any, error> unmarshal);
}

partial interface Marshaler {
    (any, error) MarshalYAML();
}

public static error /*err*/ Unmarshal(slice<byte> @in, any @out) {
    return unmarshal(@in, @out, false);
}

public static error /*err*/ UnmarshalStrict(slice<byte> @in, any @out) {
    return unmarshal(@in, @out, true);
}

partial struct Decoder {
    internal bool strict;
    internal ж<parser> parser;
}

public static ж<Decoder> NewDecoder(io.Reader r) {
    return Ꮡ(new Decoder(
        parser: newParserFromReader(r)
    ));
}

internal static void SetStrict⁔(/*this*/ ref Decoder dec, bool strict) {
    dec.strict = strict;
}

internal static error /*err*/ Decode⁔(/*this*/ ж<Decoder> Ꮡdec, any v) { heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var dec = ref Ꮡdec.DerefOrNull();
    ref var err = ref Ꮡerr.ValueSlot;

    var d = newDecoder(dec.strict);
    defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), Ꮡerr, ref ᒐ, recovers: true);
    var node = dec.parser.parse();
    if (node == nil) {
        err = io.EOF; goto ᒐdone;
    }
    var @out = reflect.ValueOf(v);
    if (@out.Kind() == reflect.Ptr && !@out.IsNil()) {
        @out = @out.Elem();
    }
    d.unmarshal(node, @out);
    if (len(d.terrors) > 0) {
        err = new TypeErrorжerror(Ꮡ(new TypeError(d.terrors))); goto ᒐdone;
    }
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return Ꮡerr.ValueSlot; }

internal static error /*err*/ unmarshal(slice<byte> @in, any @out, bool strict) { heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var err = ref Ꮡerr.ValueSlot;

    defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), Ꮡerr, ref ᒐ, recovers: true);
    var d = newDecoder(strict);
    var p = newParser(@in);
    var pʗ1 = p;
    defer(pʗ1.destroy, ref ᒐ);
    var node = p.parse();
    if (node != nil) {
        var v = reflect.ValueOf(@out);
        if (v.Kind() == reflect.Ptr && !v.IsNil()) {
            v = v.Elem();
        }
        d.unmarshal(node, v);
    }
    if (len(d.terrors) > 0) {
        err = new TypeErrorжerror(Ꮡ(new TypeError(d.terrors))); goto ᒐdone;
    }
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return Ꮡerr.ValueSlot; }

public static (slice<byte> @out, error err) Marshal(any @in) { slice<byte> @out = default; heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var err = ref Ꮡerr.ValueSlot;

    defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), Ꮡerr, ref ᒐ, recovers: true);
    var e = newEncoder();
    var eʗ1 = e;
    defer(eʗ1.destroy, ref ᒐ);
    e.marshalDoc("", reflect.ValueOf(@in));
    e.finish();
    @out = e.@out;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (@out, Ꮡerr.ValueSlot); }

partial struct Encoder {
    internal ж<encoder> encoder;
}

public static ж<Encoder> NewEncoder(io.Writer w) {
    return Ꮡ(new Encoder(
        encoder: newEncoderWithWriter(w)
    ));
}

internal static error /*err*/ Encode⁔(/*this*/ ж<Encoder> Ꮡe, any v) { heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var err = ref Ꮡerr.ValueSlot;

    defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), Ꮡerr, ref ᒐ, recovers: true);
    var evalᴛ1 = reflect.ValueOf(v);
    e.encoder.marshalDoc("", evalᴛ1);
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return Ꮡerr.ValueSlot; }

internal static error /*err*/ Close⁔(/*this*/ ж<Encoder> Ꮡe) { heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var err = ref Ꮡerr.ValueSlot;

    defer(ᴛ1 => handleErr(ref ᴛ1.DerefOrNull()), Ꮡerr, ref ᒐ, recovers: true);
    e.encoder.finish();
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return Ꮡerr.ValueSlot; }

internal static void handleErr(ref error err) { GoFrame ᒐ = default; try {
    var calledByDefer = GoFrame.TakeDeferredCall(); // Go: is this call the deferred one?

    var v = recover(calledByDefer); if (v != nil) {
        var (e, ok) = v._<yamlError>(ᐧ); if (ok) {
            err = e.err;
        } else {
            throw panic(v);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct yamlError {
    internal error err;
}

internal static void fail(error err) {
    throw panic(new yamlError(err));
}

internal static void failf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    throw panic(new yamlError(fmt.Errorf("yaml: "u8 + format, args.ꓸꓸꓸ)));
}

partial struct TypeError {
    public slice<@string> Errors;
}

internal static @string Error⁔(/*this*/ ref TypeError e) {
    return fmt.Sprintf("yaml: unmarshal errors:\n  %s"u8, strings.Join(e.Errors, "\n  "));
}

partial struct structInfo {
    public map<@string, fieldInfo> FieldsMap;
    public slice<fieldInfo> FieldsList;
    public nint InlineMap;
}

public partial struct fieldInfo {
    public @string Key;
    public nint Num;
    public bool OmitEmpty;
    public bool Flow;
    public nint Id;
    public slice<nint> Inline;
}

internal static map<reflect.Type, ж<structInfo>> structMap = new map<reflect.Type, ж<structInfo>>();
internal static readonly ж<sync.RWMutex> ᏑfieldMapMutex = new StaticBox<sync.RWMutex>(default(sync.RWMutex));
internal static ref sync.RWMutex fieldMapMutex => ref ((StaticBox<sync.RWMutex>)ᏑfieldMapMutex).ValueSlot;

internal static (ж<structInfo>, error) getStructInfo(reflect.Type st) {
    ᏑfieldMapMutex.RLock();
    var (sinfo, found) = structMap[st, ꟷ];
    ᏑfieldMapMutex.RUnlock();
    if (found) {
        return (sinfo, default);
    }

    nint n = st.NumField();
    var fieldsMap = new map<@string, fieldInfo>();
    var fieldsList = new slice<fieldInfo>(0, n);
    ref var inlineMap = ref heap<nint>(-1, out var ᏑinlineMap);
    for (nint i = 0; i != n; i++) {
        var field = st.Field(i);
        if (field.PkgPath != ""u8 && !field.Anonymous) {
            continue;
        }

        var info = new fieldInfo(Num: i);

        @string tag = field.Tag.Get("yaml");
        if (tag == ""u8 && strings.Index((@string)field.Tag, ":") < 0) {
            tag = (@string)field.Tag;
        }
        if (tag == "-"u8) {
            continue;
        }

        var inline = false;
        var fields = strings.Split(tag, ",");
        if (len(fields) > 1) {
            foreach (var (_, flag) in range(fields[1..])) {
                switch (ᐧ) {
                case {} when flag == "omitempty"u8: {
                    info.OmitEmpty = true;
                    break;
                }
                case {} when flag == "flow"u8: {
                    info.Flow = true;
                    break;
                }
                case {} when flag == "inline"u8: {
                    inline = true;
                    break;
                }
                default: {
                    return (default, errors.New(fmt.Sprintf("Unsupported flag %q in tag %q of type %s"u8, flag, tag, st)));
                }}

            }
            tag = fields[0];
        }

        if (inline) {
            switch (field.Type.Kind()) {
            case var ᴛ when ᴛ == reflect.Map: {
                if (inlineMap >= 0) {
                    return (default, errors.New("Multiple ,inline maps in struct "u8 + st.String()));
                }
                if (!AreEqual(field.Type.Key(), reflect.TypeOf(""))) {
                    return (default, errors.New("Option ,inline needs a map with string keys in struct "u8 + st.String()));
                }
                inlineMap = info.Num;
                break;
            }
            case var ᴛ when ᴛ == reflect.Struct: {
                var (sinfoΔ2, err) = getStructInfo(field.Type);
                if (err != nil) {
                    return (default, err);
                }
                foreach (var (_, vᴛ1) in range(sinfoΔ2.FieldsList)) {
                    var finfo = vᴛ1;

                    var (_, foundΔ2) = fieldsMap[finfo.Key, ꟷ]; if (foundΔ2) {
                        @string msg = "Duplicated key '"u8 + finfo.Key + "' in struct "u8 + st.String();
                        return (default, errors.New(msg));
                    }
                    if (finfo.Inline == nil) {
                        finfo.Inline = [i, finfo.Num];
                    } else {
                        finfo.Inline = appendꓸꓸꓸ(slice<nint>([i]), finfo.Inline);
                    }
                    finfo.Id = len(fieldsList);
                    fieldsMap[finfo.Key] = finfo;
                    fieldsList = append(fieldsList, finfo);
                }
                break;
            }
            default: {
                return (default, errors.New("Option ,inline needs a struct value field"));
            }}

            continue;
        }

        if (tag != ""u8) {
            info.Key = tag;
        } else {
            info.Key = strings.ToLower(field.Name);
        }

        (_, found) = fieldsMap[info.Key, ꟷ]; if (found) {
            @string msg = "Duplicated key '"u8 + info.Key + "' in struct "u8 + st.String();
            return (default, errors.New(msg));
        }

        info.Id = len(fieldsList);
        fieldsList = append(fieldsList, info);
        fieldsMap[info.Key] = info;
    }

    sinfo = Ꮡ(new structInfo(
        FieldsMap: fieldsMap,
        FieldsList: fieldsList,
        InlineMap: inlineMap
    ));

    ᏑfieldMapMutex.Lock();
    structMap[st] = sinfo;
    ᏑfieldMapMutex.Unlock();
    return (sinfo, default);
}

partial interface IsZeroer {
    bool IsZero();
}

internal static bool isZero(reflect.Value v) {
    reflect.Kind kind = v.Kind();
    var (z, ok) = v.Interface()._<IsZeroer>(ᐧ); if (ok) {
        if ((kind == reflect.Ptr || kind == reflect.Interface) && v.IsNil()) {
            return true;
        }
        return z.IsZero();
    }
    switch (kind) {
    case var ᴛ when ᴛ == reflect.String: {
        return len(v.String()) == 0;
    }
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Ptr: {
        return v.IsNil();
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return v.Int() == 0;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        return v.Float() == 0D;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return v.Uint() == 0;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        return !v.Bool();
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        var vt = v.Type();
        for (nint i = v.NumField() - 1; i >= 0; i--) {
            if (vt.Field(i).PkgPath != ""u8) {
                continue;
            }
            if (!isZero(v.Field(i))) {
                return false;
            }
        }
        return true;
    }}

    return false;
}

public static void FutureLineWrap() {
    disableLineWrapping = true;
}

} // end yaml_package
