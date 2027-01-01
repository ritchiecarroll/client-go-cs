namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using math = math_package;
using strconv = strconv_package;

partial class jsoniter_package {

internal static slice<uint64> pow10;

internal static void initΔ3() {
    pow10 = [1, 10, 100, 1000, 10000, 100000, 1000000];
}

internal static void WriteFloat32⁔(/*this*/ ref Stream stream, float32 val) {
    if (math.IsInf((float64)val, 0) || math.IsNaN((float64)val)) {
        stream.Error = fmt.Errorf("unsupported value: %f"u8, val);
        return;
    }
    var abs = math.Abs((float64)val);
    var fmtΔ1 = (byte)'f';
    if (abs != 0D) {
        if ((float32)abs < 1e-6F || (float32)abs >= 1e21F) {
            fmtΔ1 = (byte)'e';
        }
    }
    stream.buf = strconv.AppendFloat(stream.buf, (float64)val, fmtΔ1, -1, 32);
}

internal static void WriteFloat32Lossy⁔(/*this*/ ref Stream stream, float32 val) {
    if (math.IsInf((float64)val, 0) || math.IsNaN((float64)val)) {
        stream.Error = fmt.Errorf("unsupported value: %f"u8, val);
        return;
    }
    if (val < 0F) {
        stream.writeByte((byte)'-');
        val = -val;
    }
    if (val > 83886080F) {
        stream.WriteFloat32(val);
        return;
    }
    nint precision = 6;
    var exp = (uint64)1000000;
    var lval = trunc<uint64>((float64)val * (float64)exp + 0.5D);
    stream.WriteUint64(lval / exp);
    var fval = lval % exp;
    if (fval == 0) {
        return;
    }
    stream.writeByte((byte)'.');
    for (nint p = precision - 1; p > 0 && fval < pow10[p]; p--) {
        stream.writeByte((byte)'0');
    }
    stream.WriteUint64(fval);
    while (stream.buf[len(stream.buf) - 1] == '0') {
        stream.buf = stream.buf.slice(0, len(stream.buf) - 1);
    }
}

internal static void WriteFloat64⁔(/*this*/ ref Stream stream, float64 val) {
    if (math.IsInf(val, 0) || math.IsNaN(val)) {
        stream.Error = fmt.Errorf("unsupported value: %f"u8, val);
        return;
    }
    var abs = math.Abs(val);
    var fmtΔ1 = (byte)'f';
    if (abs != 0D) {
        if (abs < 1e-6D || abs >= 1e21D) {
            fmtΔ1 = (byte)'e';
        }
    }
    stream.buf = strconv.AppendFloat(stream.buf, (float64)val, fmtΔ1, -1, 64);
}

internal static void WriteFloat64Lossy⁔(/*this*/ ref Stream stream, float64 val) {
    if (math.IsInf(val, 0) || math.IsNaN(val)) {
        stream.Error = fmt.Errorf("unsupported value: %f"u8, val);
        return;
    }
    if (val < 0D) {
        stream.writeByte((byte)'-');
        val = -val;
    }
    if (val > 83886079D) {
        stream.WriteFloat64(val);
        return;
    }
    nint precision = 6;
    var exp = (uint64)1000000;
    var lval = trunc<uint64>(val * (float64)exp + 0.5D);
    stream.WriteUint64(lval / exp);
    var fval = lval % exp;
    if (fval == 0) {
        return;
    }
    stream.writeByte((byte)'.');
    for (nint p = precision - 1; p > 0 && fval < pow10[p]; p--) {
        stream.writeByte((byte)'0');
    }
    stream.WriteUint64(fval);
    while (stream.buf[len(stream.buf) - 1] == '0') {
        stream.buf = stream.buf.slice(0, len(stream.buf) - 1);
    }
}

} // end jsoniter_package
