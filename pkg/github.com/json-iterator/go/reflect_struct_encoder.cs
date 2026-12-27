namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using io = io_package;
using reflect = reflect_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal partial struct encoderOfStruct_bindingTo /*dyn*/ {
    internal ж<Binding> binding;
    internal @string toName;
    internal bool ignored;
}

internal static ValEncoder encoderOfStruct(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var orderedBindings = slice<ж<encoderOfStruct_bindingTo>>([]);
    var structDescriptor = describeStruct(Ꮡctx, typ);
    foreach (var (_, binding) in range(structDescriptor.Fields)) {
        {
            ref var toName = ref heap(new @string(), out var ᏑtoName);
            foreach (var (_, vᴛ1) in range(binding.ToNames)) {
                toName = vᴛ1;

                var @new = Ꮡ(new encoderOfStruct_bindingTo(
                    binding: binding,
                    toName: toName
                ));
                foreach (var (_, old) in range(orderedBindings)) {
                    if (old.toName != toName) {
                        continue;
                    }
                    (old.ignored, @new.ignored) = resolveConflictBinding(ctx.frozenConfig, ref (old.binding).DerefOrNull(), ref (@new.binding).DerefOrNull());
                }
                orderedBindings = append(orderedBindings, @new);
            }
        }
    }
    if (len(orderedBindings) == 0) {
        return new emptyStructEncoderжValEncoder(Ꮡ(new emptyStructEncoder()));
    }
    var finalOrderedFields = slice<structFieldTo>([]);
    foreach (var (_, bindingTo) in range(orderedBindings)) {
        if (!bindingTo.ignored) {
            finalOrderedFields = append(finalOrderedFields, new structFieldTo(
                encoder: bindingTo.binding.Encoder._<ж<structFieldEncoder>>(),
                toName: bindingTo.toName
            ));
        }
    }
    return new structEncoderжValEncoder(Ꮡ(new structEncoder(typ, finalOrderedFields)));
}

internal static checkIsEmpty createCheckIsEmpty(ж<ctx> ctx, reflect2.Type typ) {
    var encoder = createEncoderOfNative(ctx, typ);
    if (encoder != nil) {
        return ValEncoderᴠcheckIsEmpty.ᐧFrom(encoder);
    }
    reflect.Kind kind = typ.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Interface: {
        return new dynamicEncoderжcheckIsEmpty(Ꮡ(new dynamicEncoder(typ)));
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return new structEncoderжcheckIsEmpty(Ꮡ(new structEncoder(typ: typ)));
    }
    case var ᴛ when ᴛ == reflect.Array: {
        return new arrayEncoderжcheckIsEmpty(Ꮡ(new arrayEncoder()));
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return new sliceEncoderжcheckIsEmpty(Ꮡ(new sliceEncoder()));
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return ValEncoderᴠcheckIsEmpty.ᐧFrom(encoderOfMap(ctx, typ));
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        return new OptionalEncoderжcheckIsEmpty(Ꮡ(new OptionalEncoder()));
    }
    default: {
        return new lazyErrorEncoderжcheckIsEmpty(Ꮡ(new lazyErrorEncoder(err: fmt.Errorf("unsupported type: %v"u8, typ))));
    }}

}

internal static partial (bool ignoreOld, bool ignoreNew) resolveConflictBinding(ж<frozenConfig> Ꮡcfg, ref Binding old, ref Binding @new) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var newTagged = @new.Field.Tag().Get(cfg.getTagKey()) != ""u8;
    var oldTagged = old.Field.Tag().Get(cfg.getTagKey()) != ""u8;
    if (newTagged) {
        if (oldTagged) {
            if (len(old.levels) > len(@new.levels)) {
                return (true, false);
            } else if (len(@new.levels) > len(old.levels)) {
                return (false, true);
            } else {
                return (true, true);
            }
        } else {
            return (true, false);
        }
    } else {
        if (oldTagged) {
            return (true, false);
        }
        if (len(old.levels) > len(@new.levels)) {
            return (true, false);
        } else if (len(@new.levels) > len(old.levels)) {
            return (false, true);
        } else {
            return (true, true);
        }
    }
}

partial struct structFieldEncoder {
    internal reflect2.StructField field;
    internal ValEncoder fieldEncoder;
    internal bool omitempty;
}

internal static partial void Encode⁔(/*this*/ ref structFieldEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    @unsafe.Pointer fieldPtr = encoder.field.UnsafeGet(ptr);
    encoder.fieldEncoder.Encode(fieldPtr, Ꮡstream);
    if (stream.Error != nil && !AreEqual(stream.Error, io.EOF)) {
        stream.Error = fmt.Errorf("%s: %s"u8, encoder.field.Name(), stream.Error.Error());
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref structFieldEncoder encoder, @unsafe.Pointer ptr) {
    @unsafe.Pointer fieldPtr = encoder.field.UnsafeGet(ptr);
    return encoder.fieldEncoder.IsEmpty(fieldPtr);
}

internal static partial bool IsEmbeddedPtrNil⁔(/*this*/ ref structFieldEncoder encoder, @unsafe.Pointer ptr) {
    var (isEmbeddedPtrNil, converted) = encoder.fieldEncoder._<IsEmbeddedPtrNil>(ᐧ);
    if (!converted) {
        return false;
    }
    @unsafe.Pointer fieldPtr = encoder.field.UnsafeGet(ptr);
    return isEmbeddedPtrNil.IsEmbeddedPtrNil(fieldPtr);
}

partial interface IsEmbeddedPtrNil {
    bool IsEmbeddedPtrNil(@unsafe.Pointer ptr);
}

partial struct structEncoder {
    internal reflect2.Type typ;
    internal slice<structFieldTo> fields;
}

partial struct structFieldTo {
    internal ж<structFieldEncoder> encoder;
    internal @string toName;
}

internal static void Encode⁔(/*this*/ ref structEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteObjectStart();
    var isNotFirst = false;
    foreach (var (_, field) in range(encoder.fields)) {
        if (field.encoder.omitempty && field.encoder.IsEmpty(ptr)) {
            continue;
        }
        if (field.encoder.IsEmbeddedPtrNil(ptr)) {
            continue;
        }
        if (isNotFirst) {
            stream.WriteMore();
        }
        Ꮡstream.WriteObjectField(field.toName);
        field.encoder.Encode(ptr, Ꮡstream);
        isNotFirst = true;
    }
    stream.WriteObjectEnd();
    if (stream.Error != nil && !AreEqual(stream.Error, io.EOF)) {
        var evalᴛ1 = stream.Error.Error();
        stream.Error = fmt.Errorf("%v.%s"u8, encoder.typ, evalᴛ1);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref structEncoder encoder, @unsafe.Pointer ptr) {
    return false;
}

partial struct emptyStructEncoder {
}

internal static void Encode⁔(/*this*/ ref emptyStructEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteEmptyObject();
}

internal static bool IsEmpty⁔(/*this*/ ref emptyStructEncoder encoder, @unsafe.Pointer ptr) {
    return false;
}

partial struct stringModeNumberEncoder {
    internal ValEncoder elemEncoder;
}

internal static partial void Encode⁔(/*this*/ ref stringModeNumberEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.writeByte((byte)'"');
    encoder.elemEncoder.Encode(ptr, Ꮡstream);
    stream.writeByte((byte)'"');
}

internal static partial bool IsEmpty⁔(/*this*/ ref stringModeNumberEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.elemEncoder.IsEmpty(ptr);
}

partial struct stringModeStringEncoder {
    internal ValEncoder elemEncoder;
    internal ж<frozenConfig> cfg;
}

internal static void Encode⁔(/*this*/ ж<stringModeStringEncoder> Ꮡencoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) { GoFrame ᒐ = default; try {
    ref var encoder = ref Ꮡencoder.DerefOrNull();
    ref var stream = ref Ꮡstream.DerefOrNull();

    var tempStream = encoder.cfg.BorrowStream(default);
    tempStream.Attachment = stream.Attachment;
    defer(Ꮡencoder.Value.cfg.ReturnStream, tempStream, ref ᒐ);
    encoder.elemEncoder.Encode(ptr, tempStream);
    Ꮡstream.WriteString((@string)tempStream.Buffer());
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial bool IsEmpty⁔(/*this*/ ref stringModeStringEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.elemEncoder.IsEmpty(ptr);
}

} // end jsoniter_package
