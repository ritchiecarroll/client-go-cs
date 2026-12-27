namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using io = io_package;
using strings = strings_package;
using @unsafe = unsafe_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using global::go.github.com.modern_go;
using reflect = reflect_package;

partial class jsoniter_package {

internal static ValDecoder decoderOfStruct(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var bindings = new map<@string, ж<Binding>>{};
    var structDescriptor = describeStruct(Ꮡctx, typ);
    foreach (var (_, binding) in range(structDescriptor.Fields)) {
        foreach (var (_, fromName) in range(binding.FromNames)) {
            var old = bindings[fromName];
            if (old == nil) {
                bindings[fromName] = binding;
                continue;
            }
            var (ignoreOld, ignoreNew) = resolveConflictBinding(ctx.frozenConfig, ref (old).DerefOrNull(), ref (binding).DerefOrNull());
            if (ignoreOld) {
                delete(bindings, fromName);
            }
            if (!ignoreNew) {
                bindings[fromName] = binding;
            }
        }
    }
    var fields = new map<@string, ж<structFieldDecoder>>{};
    foreach (var (k, binding) in bindings) {
        fields[k] = binding.Decoder._<ж<structFieldDecoder>>();
    }

    if (!ctx.caseSensitive()) {
        foreach (var (k, binding) in bindings) {
            var (_, found) = fields[strings.ToLower(k), ꟷ]; if (!found) {
                fields[strings.ToLower(k)] = binding.Decoder._<ж<structFieldDecoder>>();
            }
        }
    }

    return createStructDecoder(Ꮡctx, typ, fields);
}

internal static ValDecoder createStructDecoder(ж<ctx> Ꮡctx, reflect2.Type typ, map<@string, ж<structFieldDecoder>> fields) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    if (ctx.disallowUnknownFields) {
        return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ: typ, fields: fields, disallowUnknownFields: true)));
    }
    var knownHash = new map<int64, EmptyStruct>{
        [0] = new()
    };

    switch (len(fields)) {
    case 0: {
        return new skipObjectDecoderжValDecoder(Ꮡ(new skipObjectDecoder(typ)));
    }
    case 1: {
        foreach (var (fieldName, fieldDecoder) in fields) {
            ref var fieldHash = ref heap<int64>(calcHash(fieldName, ctx.caseSensitive()), out var ᏑfieldHash);
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            return new oneFieldStructDecoderжValDecoder(Ꮡ(new oneFieldStructDecoder(typ, fieldHash, fieldDecoder)));
        }
        break;
    }
    case 2: {
        ref var fieldHash1 = ref heap(new int64(), out var ᏑfieldHash1);
        ref var fieldHash2 = ref heap(new int64(), out var ᏑfieldHash2);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldHash1 == 0) {
                fieldHash1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else {
                fieldHash2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            }
        }
        return new twoFieldsStructDecoderжValDecoder(Ꮡ(new twoFieldsStructDecoder(typ, fieldHash1, fieldDecoder1, fieldHash2, fieldDecoder2)));
    }
    case 3: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            }
        }
        return new threeFieldsStructDecoderжValDecoder(Ꮡ(new threeFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3)));
    }
    case 4: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            }
        }
        return new fourFieldsStructDecoderжValDecoder(Ꮡ(new fourFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4)));
    }
    case 5: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            }
        }
        return new fiveFieldsStructDecoderжValDecoder(Ꮡ(new fiveFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5)));
    }
    case 6: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ref var fieldName6 = ref heap(new int64(), out var ᏑfieldName6);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        ж<structFieldDecoder> fieldDecoder6 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else if (fieldName5 == 0) {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            } else {
                fieldName6 = fieldHash;
                fieldDecoder6 = fieldDecoder;
            }
        }
        return new sixFieldsStructDecoderжValDecoder(Ꮡ(new sixFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5,
            fieldName6, fieldDecoder6)));
    }
    case 7: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ref var fieldName6 = ref heap(new int64(), out var ᏑfieldName6);
        ref var fieldName7 = ref heap(new int64(), out var ᏑfieldName7);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        ж<structFieldDecoder> fieldDecoder6 = default;
        ж<structFieldDecoder> fieldDecoder7 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else if (fieldName5 == 0) {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            } else if (fieldName6 == 0) {
                fieldName6 = fieldHash;
                fieldDecoder6 = fieldDecoder;
            } else {
                fieldName7 = fieldHash;
                fieldDecoder7 = fieldDecoder;
            }
        }
        return new sevenFieldsStructDecoderжValDecoder(Ꮡ(new sevenFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5,
            fieldName6, fieldDecoder6,
            fieldName7, fieldDecoder7)));
    }
    case 8: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ref var fieldName6 = ref heap(new int64(), out var ᏑfieldName6);
        ref var fieldName7 = ref heap(new int64(), out var ᏑfieldName7);
        ref var fieldName8 = ref heap(new int64(), out var ᏑfieldName8);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        ж<structFieldDecoder> fieldDecoder6 = default;
        ж<structFieldDecoder> fieldDecoder7 = default;
        ж<structFieldDecoder> fieldDecoder8 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else if (fieldName5 == 0) {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            } else if (fieldName6 == 0) {
                fieldName6 = fieldHash;
                fieldDecoder6 = fieldDecoder;
            } else if (fieldName7 == 0) {
                fieldName7 = fieldHash;
                fieldDecoder7 = fieldDecoder;
            } else {
                fieldName8 = fieldHash;
                fieldDecoder8 = fieldDecoder;
            }
        }
        return new eightFieldsStructDecoderжValDecoder(Ꮡ(new eightFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5,
            fieldName6, fieldDecoder6,
            fieldName7, fieldDecoder7,
            fieldName8, fieldDecoder8)));
    }
    case 9: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ref var fieldName6 = ref heap(new int64(), out var ᏑfieldName6);
        ref var fieldName7 = ref heap(new int64(), out var ᏑfieldName7);
        ref var fieldName8 = ref heap(new int64(), out var ᏑfieldName8);
        ref var fieldName9 = ref heap(new int64(), out var ᏑfieldName9);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        ж<structFieldDecoder> fieldDecoder6 = default;
        ж<structFieldDecoder> fieldDecoder7 = default;
        ж<structFieldDecoder> fieldDecoder8 = default;
        ж<structFieldDecoder> fieldDecoder9 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else if (fieldName5 == 0) {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            } else if (fieldName6 == 0) {
                fieldName6 = fieldHash;
                fieldDecoder6 = fieldDecoder;
            } else if (fieldName7 == 0) {
                fieldName7 = fieldHash;
                fieldDecoder7 = fieldDecoder;
            } else if (fieldName8 == 0) {
                fieldName8 = fieldHash;
                fieldDecoder8 = fieldDecoder;
            } else {
                fieldName9 = fieldHash;
                fieldDecoder9 = fieldDecoder;
            }
        }
        return new nineFieldsStructDecoderжValDecoder(Ꮡ(new nineFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5,
            fieldName6, fieldDecoder6,
            fieldName7, fieldDecoder7,
            fieldName8, fieldDecoder8,
            fieldName9, fieldDecoder9)));
    }
    case 10: {
        ref var fieldName1 = ref heap(new int64(), out var ᏑfieldName1);
        ref var fieldName2 = ref heap(new int64(), out var ᏑfieldName2);
        ref var fieldName3 = ref heap(new int64(), out var ᏑfieldName3);
        ref var fieldName4 = ref heap(new int64(), out var ᏑfieldName4);
        ref var fieldName5 = ref heap(new int64(), out var ᏑfieldName5);
        ref var fieldName6 = ref heap(new int64(), out var ᏑfieldName6);
        ref var fieldName7 = ref heap(new int64(), out var ᏑfieldName7);
        ref var fieldName8 = ref heap(new int64(), out var ᏑfieldName8);
        ref var fieldName9 = ref heap(new int64(), out var ᏑfieldName9);
        ref var fieldName10 = ref heap(new int64(), out var ᏑfieldName10);
        ж<structFieldDecoder> fieldDecoder1 = default;
        ж<structFieldDecoder> fieldDecoder2 = default;
        ж<structFieldDecoder> fieldDecoder3 = default;
        ж<structFieldDecoder> fieldDecoder4 = default;
        ж<structFieldDecoder> fieldDecoder5 = default;
        ж<structFieldDecoder> fieldDecoder6 = default;
        ж<structFieldDecoder> fieldDecoder7 = default;
        ж<structFieldDecoder> fieldDecoder8 = default;
        ж<structFieldDecoder> fieldDecoder9 = default;
        ж<structFieldDecoder> fieldDecoder10 = default;
        foreach (var (fieldName, fieldDecoder) in fields) {
            var fieldHash = calcHash(fieldName, ctx.caseSensitive());
            var (_, known) = knownHash[fieldHash, ꟷ];
            if (known) {
                return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
            }
            knownHash[fieldHash] = new EmptyStruct();
            if (fieldName1 == 0) {
                fieldName1 = fieldHash;
                fieldDecoder1 = fieldDecoder;
            } else if (fieldName2 == 0) {
                fieldName2 = fieldHash;
                fieldDecoder2 = fieldDecoder;
            } else if (fieldName3 == 0) {
                fieldName3 = fieldHash;
                fieldDecoder3 = fieldDecoder;
            } else if (fieldName4 == 0) {
                fieldName4 = fieldHash;
                fieldDecoder4 = fieldDecoder;
            } else if (fieldName5 == 0) {
                fieldName5 = fieldHash;
                fieldDecoder5 = fieldDecoder;
            } else if (fieldName6 == 0) {
                fieldName6 = fieldHash;
                fieldDecoder6 = fieldDecoder;
            } else if (fieldName7 == 0) {
                fieldName7 = fieldHash;
                fieldDecoder7 = fieldDecoder;
            } else if (fieldName8 == 0) {
                fieldName8 = fieldHash;
                fieldDecoder8 = fieldDecoder;
            } else if (fieldName9 == 0) {
                fieldName9 = fieldHash;
                fieldDecoder9 = fieldDecoder;
            } else {
                fieldName10 = fieldHash;
                fieldDecoder10 = fieldDecoder;
            }
        }
        return new tenFieldsStructDecoderжValDecoder(Ꮡ(new tenFieldsStructDecoder(typ,
            fieldName1, fieldDecoder1,
            fieldName2, fieldDecoder2,
            fieldName3, fieldDecoder3,
            fieldName4, fieldDecoder4,
            fieldName5, fieldDecoder5,
            fieldName6, fieldDecoder6,
            fieldName7, fieldDecoder7,
            fieldName8, fieldDecoder8,
            fieldName9, fieldDecoder9,
            fieldName10, fieldDecoder10)));
    }}

    return new generalStructDecoderжValDecoder(Ꮡ(new generalStructDecoder(typ, fields, false)));
}

partial struct generalStructDecoder {
    internal reflect2.Type typ;
    internal map<@string, ж<structFieldDecoder>> fields;
    internal bool disallowUnknownFields;
}

internal static void Decode⁔(/*this*/ ref generalStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    byte c = default;
    for (c = (byte)','; c == ','; c = iter.nextToken()) {
        decoder.decodeOneField(ptr, Ꮡiter);
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    if (c != '}') {
        iter.ReportError("struct Decode", @"expect }, but found "u8 + ((sstring)slice<byte>([c])));
    }
    iter.decrementDepth();
}

internal static void decodeOneField⁔(/*this*/ ref generalStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    @string field = default;
    ж<structFieldDecoder> fieldDecoder = default;
    if (iter.cfg.objectFieldMustBeSimpleString) {
        ref var fieldBytes = ref heap<slice<byte>>(iter.ReadStringAsSlice(), out var ᏑfieldBytes);
        field = ~ᏑfieldBytes.Reinterpret<slice<byte>, @string>();
        fieldDecoder = decoder.fields[field];
        if (fieldDecoder == nil && !iter.cfg.caseSensitive) {
            var evalᴛ1 = strings.ToLower(field);
            fieldDecoder = decoder.fields[evalᴛ1];
        }
    } else {
        field = iter.ReadString();
        fieldDecoder = decoder.fields[field];
        if (fieldDecoder == nil && !iter.cfg.caseSensitive) {
            var evalᴛ2 = strings.ToLower(field);
            fieldDecoder = decoder.fields[evalᴛ2];
        }
    }
    if (fieldDecoder == nil) {
        if (decoder.disallowUnknownFields) {
            @string msg = "found unknown field: "u8 + field;
            iter.ReportError("ReadObject", msg);
        }
        var cΔ1 = iter.nextToken();
        if (cΔ1 != ':') {
            iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([cΔ1])));
        }
        Ꮡiter.Skip();
        return;
    }
    var c = iter.nextToken();
    if (c != ':') {
        iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
    }
    fieldDecoder.Decode(ptr, Ꮡiter);
}

partial struct skipObjectDecoder {
    internal reflect2.Type typ;
}

internal static void Decode⁔(/*this*/ ref skipObjectDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    ValueType valueType = iter.WhatIsNext();
    if (valueType != ObjectValue && valueType != NilValue) {
        iter.ReportError("skipObjectDecoder", "expect object or null");
        return;
    }
    Ꮡiter.Skip();
}

partial struct oneFieldStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash;
    internal ж<structFieldDecoder> fieldDecoder;
}

internal static void Decode⁔(/*this*/ ref oneFieldStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        if (iter.readFieldHash() == decoder.fieldHash) {
            decoder.fieldDecoder.Decode(ptr, Ꮡiter);
        } else {
            Ꮡiter.Skip();
        }
        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct twoFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
}

internal static void Decode⁔(/*this*/ ref twoFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct threeFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
}

internal static void Decode⁔(/*this*/ ref threeFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct fourFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
}

internal static void Decode⁔(/*this*/ ref fourFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct fiveFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
}

internal static void Decode⁔(/*this*/ ref fiveFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct sixFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
    internal int64 fieldHash6;
    internal ж<structFieldDecoder> fieldDecoder6;
}

internal static void Decode⁔(/*this*/ ref sixFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash6: {
            decoder.fieldDecoder6.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct sevenFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
    internal int64 fieldHash6;
    internal ж<structFieldDecoder> fieldDecoder6;
    internal int64 fieldHash7;
    internal ж<structFieldDecoder> fieldDecoder7;
}

internal static void Decode⁔(/*this*/ ref sevenFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash6: {
            decoder.fieldDecoder6.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash7: {
            decoder.fieldDecoder7.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct eightFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
    internal int64 fieldHash6;
    internal ж<structFieldDecoder> fieldDecoder6;
    internal int64 fieldHash7;
    internal ж<structFieldDecoder> fieldDecoder7;
    internal int64 fieldHash8;
    internal ж<structFieldDecoder> fieldDecoder8;
}

internal static void Decode⁔(/*this*/ ref eightFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash6: {
            decoder.fieldDecoder6.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash7: {
            decoder.fieldDecoder7.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash8: {
            decoder.fieldDecoder8.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct nineFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
    internal int64 fieldHash6;
    internal ж<structFieldDecoder> fieldDecoder6;
    internal int64 fieldHash7;
    internal ж<structFieldDecoder> fieldDecoder7;
    internal int64 fieldHash8;
    internal ж<structFieldDecoder> fieldDecoder8;
    internal int64 fieldHash9;
    internal ж<structFieldDecoder> fieldDecoder9;
}

internal static void Decode⁔(/*this*/ ref nineFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash6: {
            decoder.fieldDecoder6.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash7: {
            decoder.fieldDecoder7.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash8: {
            decoder.fieldDecoder8.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash9: {
            decoder.fieldDecoder9.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct tenFieldsStructDecoder {
    internal reflect2.Type typ;
    internal int64 fieldHash1;
    internal ж<structFieldDecoder> fieldDecoder1;
    internal int64 fieldHash2;
    internal ж<structFieldDecoder> fieldDecoder2;
    internal int64 fieldHash3;
    internal ж<structFieldDecoder> fieldDecoder3;
    internal int64 fieldHash4;
    internal ж<structFieldDecoder> fieldDecoder4;
    internal int64 fieldHash5;
    internal ж<structFieldDecoder> fieldDecoder5;
    internal int64 fieldHash6;
    internal ж<structFieldDecoder> fieldDecoder6;
    internal int64 fieldHash7;
    internal ж<structFieldDecoder> fieldDecoder7;
    internal int64 fieldHash8;
    internal ж<structFieldDecoder> fieldDecoder8;
    internal int64 fieldHash9;
    internal ж<structFieldDecoder> fieldDecoder9;
    internal int64 fieldHash10;
    internal ж<structFieldDecoder> fieldDecoder10;
}

internal static void Decode⁔(/*this*/ ref tenFieldsStructDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.readObjectStart()) {
        return;
    }
    if (!iter.incrementDepth()) {
        return;
    }
    for (;;) {
        switch (iter.readFieldHash()) {
        case var ᴛ when ᴛ == decoder.fieldHash1: {
            decoder.fieldDecoder1.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash2: {
            decoder.fieldDecoder2.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash3: {
            decoder.fieldDecoder3.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash4: {
            decoder.fieldDecoder4.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash5: {
            decoder.fieldDecoder5.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash6: {
            decoder.fieldDecoder6.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash7: {
            decoder.fieldDecoder7.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash8: {
            decoder.fieldDecoder8.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash9: {
            decoder.fieldDecoder9.Decode(ptr, Ꮡiter);
            break;
        }
        case var ᴛ when ᴛ == decoder.fieldHash10: {
            decoder.fieldDecoder10.Decode(ptr, Ꮡiter);
            break;
        }
        default: {
            Ꮡiter.Skip();
            break;
        }}

        if (iter.isObjectEnd()) {
            break;
        }
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF) && len(decoder.typ.Type1().Name()) != 0) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v.%s"u8, decoder.typ, evalᴛ1);
    }
    iter.decrementDepth();
}

partial struct structFieldDecoder {
    internal reflect2.StructField field;
    internal ValDecoder fieldDecoder;
}

internal static partial void Decode⁔(/*this*/ ref structFieldDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    @unsafe.Pointer fieldPtr = decoder.field.UnsafeGet(ptr);
    decoder.fieldDecoder.Decode(fieldPtr, Ꮡiter);
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        iter.Error = fmt.Errorf("%s: %s"u8, decoder.field.Name(), iter.Error.Error());
    }
}

partial struct stringModeStringDecoder {
    internal ValDecoder elemDecoder;
    internal ж<frozenConfig> cfg;
}

internal static void Decode⁔(/*this*/ ж<stringModeStringDecoder> Ꮡdecoder, @unsafe.Pointer ptr, ж<Iterator> iter) { GoFrame ᒐ = default; try {
    ref var decoder = ref Ꮡdecoder.DerefOrNull();

    decoder.elemDecoder.Decode(ptr, iter);
    @string str = (@unsafe.Pointer.To<@string>(ptr)).Value;
    var tempIter = decoder.cfg.BorrowIterator(slice<byte>(str));
    defer(Ꮡdecoder.Value.cfg.ReturnIterator, tempIter, ref ᒐ);
    (@unsafe.Pointer.To<@string>(ptr)).Value = tempIter.ReadString();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct stringModeNumberDecoder {
    internal ValDecoder elemDecoder;
}

internal static partial void Decode⁔(/*this*/ ref stringModeNumberDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.WhatIsNext() == NilValue) {
        decoder.elemDecoder.Decode(ptr, Ꮡiter);
        return;
    }

    var c = iter.nextToken();
    if (c != '"') {
        iter.ReportError("stringModeNumberDecoder", @"expect "", but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    decoder.elemDecoder.Decode(ptr, Ꮡiter);
    if (iter.Error != nil) {
        return;
    }
    c = iter.readByte();
    if (c != '"') {
        iter.ReportError("stringModeNumberDecoder", @"expect "", but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
}

} // end jsoniter_package
