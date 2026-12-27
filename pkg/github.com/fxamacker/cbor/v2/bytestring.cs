// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using errors = errors_package;
using bytes = bytes_package;

partial class cbor_package {

partial struct ByteString /*@string*/;

internal static slice<byte> Bytes⁔(/*this*/ ByteString bs) {
    return slice<byte>((@string)bs);
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ ByteString bs) { GoFrame ᒐ = default; try {
    var e = getEncodeBuffer();
    defer(putEncodeBuffer, e, ref ᒐ);

    encodeHead(e, (byte)cborTypeByteString, (uint64)len(bs));

    var buf = new slice<byte>(e.Len() + len(bs));
    nint n = copy(buf, e.Bytes());
    copy(buf.slice(n), bs);

    return (buf, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error UnmarshalCBOR⁔(/*this*/ ж<ByteString> Ꮡbs, slice<byte> data) {
    if (Ꮡbs == nil) {
        return errors.New("cbor.ByteString: UnmarshalCBOR on nil pointer");
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var err = d.wellformed(false, false);
    if (err != nil) {
        return err;
    }

    return Ꮡbs.unmarshalCBOR(data);
}

internal static partial error unmarshalCBOR⁔(/*this*/ ж<ByteString> Ꮡbs, slice<byte> data) {
    ref var bs = ref Ꮡbs.DerefOrNull();

    if (Ꮡbs == nil) {
        return errors.New("cbor.ByteString: UnmarshalCBOR on nil pointer");
    }

    if (len(data) == 1 && (data[0] == 0xf6 || data[0] == 0xf7)) {
        bs = ""u8;
        return default;
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var typ = d.nextCBORType(); if (typ != cborTypeByteString) {
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: typ.String(), ΔGoType: typeByteString.String())));
    }

    var (b, _) = d.parseByteString();
    bs = (ByteString)b;
    return default;
}

} // end cbor_package
