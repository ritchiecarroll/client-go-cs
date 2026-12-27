// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using errors = errors_package;
using io = io_package;
using reflect = reflect_package;

partial class cbor_package {

partial struct Decoder {
    internal io.Reader r;
    internal decoder d;
    internal slice<byte> buf;
    internal nint off;
    internal nint bytesRead;
}

public static ж<Decoder> NewDecoder(io.Reader r) {
    return defaultDecMode.NewDecoder(r);
}

internal static error Decode⁔(/*this*/ ж<Decoder> Ꮡdec, any v) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    var (_, err) = dec.readNext();
    if (err != nil) {
        return err;
    }

    dec.d.reset(dec.buf.slice(dec.off));
    err = Ꮡdec.Ꮡd.value(v);

    dec.off += dec.d.off;
    dec.bytesRead += dec.d.off;

    return err;
}

internal static error Skip⁔(/*this*/ ref Decoder dec) {
    var (n, err) = dec.readNext();
    if (err != nil) {
        return err;
    }

    dec.off += n;
    dec.bytesRead += n;
    return default;
}

internal static nint NumBytesRead⁔(/*this*/ ref Decoder dec) {
    return dec.bytesRead;
}

internal static io.Reader Buffered⁔(/*this*/ ref Decoder dec) {
    return new bytes_ReaderжReader(bytes.NewReader(dec.buf.slice(dec.off)));
}

internal static (nint, error) readNext⁔(/*this*/ ref Decoder dec) {
    error readErr = default;
    error validErr = default;

    for (;;) {
        if (dec.off < len(dec.buf)) {
            dec.d.reset(dec.buf.slice(dec.off));
            nint off = dec.off;
            validErr = dec.d.wellformed(true, false);
            dec.off = off;

            if (validErr == nil) {
                return (dec.d.off, default);
            }

            if (!AreEqual(validErr, io.ErrUnexpectedEOF)) {
                return (0, validErr);
            }

            if (readErr != nil) {
                if (AreEqual(readErr, io.EOF)) {
                    return (0, io.ErrUnexpectedEOF);
                }
                return (0, readErr);
            }
        }

        nint n = default;
        while (n == 0) {
            (n, readErr) = dec.read();
            if (n == 0 && readErr != nil) {
                if (AreEqual(readErr, io.EOF)) {
                    if (AreEqual(validErr, io.ErrUnexpectedEOF)) {
                        return (0, io.ErrUnexpectedEOF);
                    }
                }
                return (0, readErr);
            }
        }
    }
}

internal static partial (nint, error) read⁔(/*this*/ ref Decoder dec) {
    const nint minRead = 512;
    if (cap(dec.buf) - len(dec.buf) + dec.off < minRead) {
        var oldUnreadBuf = dec.buf.slice(dec.off);
        dec.buf = new slice<byte>(len(dec.buf) - dec.off, 2 * cap(dec.buf) + minRead);
        dec.overwriteBuf(oldUnreadBuf);
    }

    if (dec.off > 0) {
        dec.overwriteBuf(dec.buf.slice(dec.off));
    }

    var (n, err) = dec.r.Read(dec.buf.slice(len(dec.buf), cap(dec.buf)));
    dec.buf = dec.buf.slice(0, len(dec.buf) + n);
    return (n, err);
}

internal static void overwriteBuf⁔(/*this*/ ref Decoder dec, slice<byte> newBuf) {
    nint n = copy(dec.buf, newBuf);
    dec.buf = dec.buf.slice(0, n);
    dec.off = 0;
}

partial struct Encoder {
    internal io.Writer w;
    internal ж<encMode> em;
    internal slice<cborType> indefTypes;
}

public static ж<Encoder> NewEncoder(io.Writer w) {
    return defaultEncMode.NewEncoder(w);
}

internal static error Encode⁔(/*this*/ ref Encoder enc, any v) {
    if (len(enc.indefTypes) > 0) {
        switch (enc.indefTypes[len(enc.indefTypes) - 1]) {
        case var ᴛ when ᴛ == cborTypeTextString: {
            if (v == nil) {
                return errors.New("cbor: cannot encode nil for indefinite-length text string");
            }
            reflect.Kind k = reflect.TypeOf(v).Kind();
            if (k != reflect.String) {
                return errors.New("cbor: cannot encode item type "u8 + k.String() + " for indefinite-length text string"u8);
            }
            break;
        }
        case var ᴛ when ᴛ == cborTypeByteString: {
            if (v == nil) {
                return errors.New("cbor: cannot encode nil for indefinite-length byte string");
            }
            var t = reflect.TypeOf(v);
            reflect.Kind k = t.Kind();
            if ((k != reflect.Array && k != reflect.Slice) || t.Elem().Kind() != reflect.Uint8) {
                return errors.New("cbor: cannot encode item type "u8 + k.String() + " for indefinite-length byte string"u8);
            }
            break;
        }}

    }

    var buf = getEncodeBuffer();

    var evalᴛ1 = reflect.ValueOf(v);
    var err = encode(buf, enc.em, evalᴛ1);
    if (err == nil) {
        var evalᴛ2 = buf.Bytes();
        (_, err) = enc.w.Write(evalᴛ2);
    }

    putEncodeBuffer(buf);
    return err;
}

internal static error StartIndefiniteByteString⁔(/*this*/ ref Encoder enc) {
    return enc.startIndefinite(cborTypeByteString);
}

internal static error StartIndefiniteTextString⁔(/*this*/ ref Encoder enc) {
    return enc.startIndefinite(cborTypeTextString);
}

internal static error StartIndefiniteArray⁔(/*this*/ ref Encoder enc) {
    return enc.startIndefinite(cborTypeArray);
}

internal static error StartIndefiniteMap⁔(/*this*/ ref Encoder enc) {
    return enc.startIndefinite(cborTypeMap);
}

internal static partial error EndIndefinite⁔(/*this*/ ref Encoder enc) {
    if (len(enc.indefTypes) == 0) {
        return errors.New("cbor: cannot encode \"break\" code outside indefinite length values");
    }
    var (_, err) = enc.w.Write([cborBreakFlag]);
    if (err == nil) {
        enc.indefTypes = enc.indefTypes.slice(0, len(enc.indefTypes) - 1);
    }
    return err;
}

internal static error startIndefinite⁔(/*this*/ ref Encoder enc, cborType typ) {
    if (enc.em.indefLength == IndefLengthForbidden) {
        return new IndefiniteLengthErrorжerror(Ꮡ(new IndefiniteLengthError(typ)));
    }
    byte head = default;
    switch (typ) {
    case var ᴛ when ᴛ == cborTypeByteString: {
        head = cborByteStringWithIndefiniteLengthHead;
        break;
    }
    case var ᴛ when ᴛ == cborTypeTextString: {
        head = cborTextStringWithIndefiniteLengthHead;
        break;
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        head = cborArrayWithIndefiniteLengthHead;
        break;
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        head = cborMapWithIndefiniteLengthHead;
        break;
    }}

    var (_, err) = enc.w.Write([head]);
    if (err == nil) {
        enc.indefTypes = append(enc.indefTypes, typ);
    }
    return err;
}

partial struct RawMessage /*[]byte*/;

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ RawMessage m) {
    if (len(m) == 0) {
        var b = new slice<byte>(len(cborNil));
        copy(b, cborNil);
        return (b, default);
    }
    return (m, default);
}

internal static error UnmarshalCBOR⁔(/*this*/ ж<RawMessage> Ꮡm, slice<byte> data) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return errors.New("cbor.RawMessage: UnmarshalCBOR on nil pointer");
    }
    m = appendꓸꓸꓸ((m)[0..0], data);
    return default;
}

} // end cbor_package
