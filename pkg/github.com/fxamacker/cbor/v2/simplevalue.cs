// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;

partial class cbor_package {

partial struct SimpleValue /*num:uint8*/;

internal static reflect.Type typeSimpleValue;
internal static void initᴛtypeSimpleValue() { typeSimpleValue = reflect.TypeOf((SimpleValue)0); }

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ SimpleValue sv) {
    switch (ᐧ) {
    case {} when sv <= maxSimpleValueInAdditionalInformation: {
        return (slice<byte>([(byte)((byte)cborTypePrimitives | (byte)sv)]), default);
    }
    case {} when sv >= minSimpleValueIn1ByteArgument: {
        return (slice<byte>([(byte)((byte)cborTypePrimitives | (byte)additionalInformationWith1ByteArgument), (byte)sv]), default);
    }
    default: {
        return (default, new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(msg: fmt.Sprintf("SimpleValue(%d)"u8, sv)))));
    }}

}

internal static error UnmarshalCBOR⁔(/*this*/ ж<SimpleValue> Ꮡsv, slice<byte> data) {
    if (Ꮡsv == nil) {
        return errors.New("cbor.SimpleValue: UnmarshalCBOR on nil pointer");
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var err = d.wellformed(false, false);
    if (err != nil) {
        return err;
    }

    return Ꮡsv.unmarshalCBOR(data);
}

internal static error unmarshalCBOR⁔(/*this*/ ж<SimpleValue> Ꮡsv, slice<byte> data) {
    ref var sv = ref Ꮡsv.DerefOrNull();

    if (Ꮡsv == nil) {
        return errors.New("cbor.SimpleValue: UnmarshalCBOR on nil pointer");
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var (typ, ai, val) = d.getHead();

    if (typ != cborTypePrimitives) {
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: typ.String(), ΔGoType: "SimpleValue")));
    }
    if (ai > additionalInformationWith1ByteArgument) {
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: typ.String(), ΔGoType: "SimpleValue", errorMsg: "not simple values")));
    }

    sv = (SimpleValue)(uint8)val;
    return default;
}

} // end cbor_package
