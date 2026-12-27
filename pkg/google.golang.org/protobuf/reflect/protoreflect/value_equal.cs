// Copyright 2022 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using bytes = bytes_package;
using fmt = fmt_package;
using math = math_package;
using reflect = reflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using go.google.golang.org.protobuf.encoding;

partial class protoreflect_package {

internal static bool Equal⁔(/*this*/ Value v1, Value v2) {
    return equalValue(v1, v2);
}

internal static bool equalValue(Value x, Value y) {
    var eqType = x.typ == y.typ;
    switch (x.typ) {
    case var ᴛ when ᴛ == nilType: {
        return eqType;
    }
    case var ᴛ when ᴛ == boolType: {
        return eqType && x.Bool() == y.Bool();
    }
    case var ᴛ when ᴛ == int32Type || ᴛ == int64Type: {
        return eqType && x.Int() == y.Int();
    }
    case var ᴛ when ᴛ == uint32Type || ᴛ == uint64Type: {
        return eqType && x.Uint() == y.Uint();
    }
    case var ᴛ when ᴛ == float32Type || ᴛ == float64Type: {
        return eqType && equalFloat(x.Float(), y.Float());
    }
    case var ᴛ when ᴛ == stringType: {
        return eqType && x.String() == y.String();
    }
    case var ᴛ when ᴛ == bytesType: {
        return eqType && bytes.Equal(x.Bytes(), y.Bytes());
    }
    case var ᴛ when ᴛ == enumType: {
        return eqType && x.Enum() == y.Enum();
    }
    default: {
        var switchᴛ1 = x.Interface();
        switch (switchᴛ1.type()) {
        case {} ΔxΔ2 when ΔxΔ2._<Message>(out var xΔ2): {
            var (yΔ4, ok) = y.Interface()._<Message>(ᐧ);
            return ok && equalMessage(xΔ2, yΔ4);
        }
        case {} ΔxΔ2 when ΔxΔ2._<List>(out var xΔ2): {
            var (yΔ5, ok) = y.Interface()._<List>(ᐧ);
            return ok && equalList(xΔ2, yΔ5);
        }
        case {} ΔxΔ2 when ΔxΔ2._<Map>(out var xΔ2): {
            var (yΔ6, ok) = y.Interface()._<Map>(ᐧ);
            return ok && equalMap(xΔ2, yΔ6);
        }
        default: {
            var xΔ2 = switchᴛ1;
            throw panic(fmt.Sprintf("unknown type: %T"u8, xΔ2));
            break;
        }}
        break;
    }}

}

internal static bool equalFloat(float64 x, float64 y) {
    if (math.IsNaN(x) || math.IsNaN(y)) {
        return math.IsNaN(x) && math.IsNaN(y);
    }
    return x == y;
}

internal static bool equalMessage(Message mx, Message my) {
    if (!AreEqual(mx.Descriptor(), my.Descriptor())) {
        return false;
    }

    nint nx = 0;
    var equal = true;
    mx.Range([GoFunc("equalMessage.func1")] (FieldDescriptor fd, Value vx) => {
        nx++;
        var vy = my.Get(fd);
        equal = my.Has(fd) && equalValue(vx, vy);
        return equal;
    });
    if (!equal) {
        return false;
    }
    nint ny = 0;
    my.Range([GoFunc("equalMessage.func2")] (FieldDescriptor fd, Value vx) => {
        ny++;
        return true;
    });
    if (nx != ny) {
        return false;
    }

    return equalUnknown(mx.GetUnknown(), my.GetUnknown());
}

internal static bool equalList(List x, List y) {
    if (x.Len() != y.Len()) {
        return false;
    }
    for (nint i = x.Len() - 1; i >= 0; i--) {
        if (!equalValue(x.Get(i), y.Get(i))) {
            return false;
        }
    }
    return true;
}

internal static bool equalMap(Map x, Map y) {
    if (x.Len() != y.Len()) {
        return false;
    }
    var equal = true;
    x.Range([GoFunc("equalMap.func1")] (MapKey k, Value vx) => {
        var vy = y.Get(k);
        equal = y.Has(k) && equalValue(vx, vy);
        return equal;
    });
    return equal;
}

internal static bool equalUnknown(RawFields x, RawFields y) {
    if (len(x) != len(y)) {
        return false;
    }
    if (bytes.Equal((slice<byte>)x, (slice<byte>)y)) {
        return true;
    }

    var mx = new map<FieldNumber, RawFields>();
    var my = new map<FieldNumber, RawFields>();
    while (len(x) > 0) {
        var (fnum, _, n) = protowire.ConsumeField(x);
        mx[fnum] = appendꓸꓸꓸ(mx[fnum], x.slice(0, n));
        x = x.slice(n);
    }
    while (len(y) > 0) {
        var (fnum, _, n) = protowire.ConsumeField(y);
        my[fnum] = appendꓸꓸꓸ(my[fnum], y.slice(0, n));
        y = y.slice(n);
    }
    return reflect.DeepEqual(mx, my);
}

} // end protoreflect_package
