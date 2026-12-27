// Copyright 2019 Montgomery Edwards⁴⁴⁸ and Faye Amacker
//
// Special thanks to Kathryn Long for her Rust implementation
// of float16 at github.com/starkat99/half-rs (MIT license)

namespace go.github.com.x448;

using math = math_package;
using strconv = strconv_package;

partial class float16_package {

partial struct Float16 /*num:uint16*/;

partial struct Precision /*num:nint*/;

public static Precision PrecisionExact => /* iota */ 0;
public static Precision PrecisionUnknown => 1;
public static Precision PrecisionInexact => 2;
public static Precision PrecisionUnderflow => 3;
public static Precision PrecisionOverflow => 4;

public static Precision PrecisionFromfloat32(float32 f32) {
    var u32 = math.Float32bits(f32);

    if (u32 == 0 || u32 == 0x80000000U) {
        return PrecisionExact;
    }

    const uint32 COEFMASK = 0x7fffff;
    const uint32 EXPSHIFT = 23;
    const uint32 EXPBIAS = 127;
    const uint32 EXPMASK = /* uint32(0xff) << EXPSHIFT */ 2139095040;
    const uint32 DROPMASK = /* COEFMASK >> 10 */ 8191;

    var exp = (int32)(((u32 & EXPMASK) >> (int)(EXPSHIFT)) - EXPBIAS);
    var coef = u32 & COEFMASK;

    if (exp == 128) {
        return PrecisionExact;
    }

    if (exp < -24) {
        return PrecisionUnderflow;
    }
    if (exp > 15) {
        return PrecisionOverflow;
    }
    if ((coef & DROPMASK) != (uint32)0) {
        return PrecisionInexact;
    }

    if (exp < -14) {
        return PrecisionUnknown;
    }

    return PrecisionExact;
}

public static Float16 Frombits(uint16 u16) {
    return (Float16)u16;
}

public static Float16 Fromfloat32(float32 f32) {
    return (Float16)f32bitsToF16bits(math.Float32bits(f32));
}

public static readonly float16Error ErrInvalidNaNValue = "float16: invalid NaN value, expected IEEE 754 NaN"u8;

public partial struct float16Error /*@string*/;

internal static @string Error⁔(/*this*/ float16Error e) { return (@string)e; }

public static (Float16, error) FromNaN32ps(float32 nan) {
    Float16 SNAN = /* Float16(uint16(0x7c01)) */ 31745;

    var u32 = math.Float32bits(nan);
    var sign = u32 & 0x80000000U;
    var exp = u32 & 0x7f800000;
    var coef = u32 & 0x007fffff;

    if ((exp != 0x7f800000) || (coef == 0)) {
        return (SNAN, ErrInvalidNaNValue);
    }

    var u16 = (uint16)((sign >> 16) | (uint32)0x7c00 | (coef >> 13));

    if (((uint16)(u16 & 0x03ff)) == 0) {
        u16 = (uint16)(u16 | 0x0001);
    }

    return ((Float16)u16, default);
}

public static Float16 NaN() {
    return (Float16)0x7e01;
}

public static Float16 Inf(nint sign) {
    if (sign >= 0) {
        return (Float16)0x7c00;
    }
    return (Float16)(0x8000 | 0x7c00);
}

internal static float32 Float32⁔(/*this*/ Float16 f) {
    var u32 = f16bitsToF32bits((uint16)f);
    return math.Float32frombits(u32);
}

internal static uint16 Bits⁔(/*this*/ Float16 f) {
    return (uint16)f;
}

internal static bool IsNaN⁔(/*this*/ Float16 f) {
    return ((Float16)(f & 0x7c00) == 0x7c00) && ((Float16)(f & 0x03ff) != 0);
}

internal static bool IsQuietNaN⁔(/*this*/ Float16 f) {
    return ((Float16)(f & 0x7c00) == 0x7c00) && ((Float16)(f & 0x03ff) != 0) && ((Float16)(f & 0x0200) != 0);
}

internal static bool IsInf⁔(/*this*/ Float16 f, nint sign) {
    return ((f == 0x7c00) && sign >= 0) || (f == 0xfc00 && sign <= 0);
}

internal static bool IsFinite⁔(/*this*/ Float16 f) {
    return ((uint16)((uint16)f & (uint16)0x7c00)) != (uint16)0x7c00;
}

internal static bool IsNormal⁔(/*this*/ Float16 f) {
    var exp = (uint16)((uint16)f & (uint16)0x7c00);
    return (exp != (uint16)0x7c00) && (exp != 0);
}

internal static bool Signbit⁔(/*this*/ Float16 f) {
    return ((uint16)((uint16)f & (uint16)0x8000)) != 0;
}

internal static @string String⁔(/*this*/ Float16 f) {
    return strconv.FormatFloat((float64)f.Float32(), (byte)'f', -1, 32);
}

internal static uint32 f16bitsToF32bits(uint16 @in) {
    var sign = (uint32)((uint16)(@in & 0x8000)) << 16;
    var exp = (uint32)((uint16)(@in & 0x7c00)) >> 10;
    var coef = (uint32)((uint16)(@in & 0x03ff)) << 13;

    if (exp == 0x1f) {
        if (coef == 0) {
            return sign | 0x7f800000 | coef;
        }
        return sign | 0x7fc00000 | coef;
    }

    if (exp == 0) {
        if (coef == 0) {
            return sign;
        }

        exp++;
        while ((coef & 0x7f800000) == 0) {
            coef <<= 1;
            exp--;
        }
        coef &= (uint32)(0x007fffff);
    }

    return sign | ((exp + (0x7f - 0xf)) << 23) | coef;
}

internal static uint16 f32bitsToF16bits(uint32 u32) {
    var sign = u32 & 0x80000000U;
    var exp = u32 & 0x7f800000;
    var coef = u32 & 0x007fffff;

    if (exp == 0x7f800000) {
        var nanBit = (uint32)0;
        if (coef != 0) {
            nanBit = (uint32)0x0200;
        }
        return (uint16)((sign >> 16) | (uint32)0x7c00 | nanBit | (coef >> 13));
    }

    var halfSign = sign >> 16;

    var unbiasedExp = (int32)(exp >> 23) - 127;
    var halfExp = unbiasedExp + 15;

    if (halfExp >= 0x1f) {
        return (uint16)(halfSign | (uint32)0x7c00);
    }

    if (halfExp <= 0) {
        if (14 - halfExp > 24) {
            return (uint16)halfSign;
        }
        var coefΔ1 = coef | (uint32)0x00800000;
        var halfCoefΔ1 = coefΔ1.Rsh((uint64)((uint32)(14 - halfExp)));
        var roundBitΔ1 = ((uint32)1).Lsh((uint64)((uint32)(13 - halfExp)));
        if ((coefΔ1 & roundBitΔ1) != 0 && (coefΔ1 & (3 * roundBitΔ1 - 1)) != 0) {
            halfCoefΔ1++;
        }
        return (uint16)(halfSign | halfCoefΔ1);
    }

    var uHalfExp = (uint32)halfExp << 10;
    var halfCoef = coef >> 13;
    var roundBit = (uint32)0x00001000;
    if ((coef & roundBit) != 0 && (coef & (3 * roundBit - 1)) != 0) {
        return (uint16)((halfSign | uHalfExp | halfCoef) + 1);
    }
    return (uint16)(halfSign | uHalfExp | halfCoef);
}

} // end float16_package
