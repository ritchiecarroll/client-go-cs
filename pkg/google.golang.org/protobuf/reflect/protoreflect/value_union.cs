// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using fmt = fmt_package;
using math = math_package;

partial class protoreflect_package {

partial struct Value /*value*/;

public static Value ValueOf(any v) {
    switch (v.type()) {
    case null: {
        return new Value(new value());
    }
    case bool vΔ1: {
        return ValueOfBool(vΔ1);
    }
    case int32 vΔ1: {
        return ValueOfInt32(vΔ1);
    }
    case int64 vΔ1: {
        return ValueOfInt64(vΔ1);
    }
    case uint32 vΔ1: {
        return ValueOfUint32(vΔ1);
    }
    case uint64 vΔ1: {
        return ValueOfUint64(vΔ1);
    }
    case float32 vΔ1: {
        return ValueOfFloat32(vΔ1);
    }
    case float64 vΔ1: {
        return ValueOfFloat64(vΔ1);
    }
    case @string vΔ1: {
        return ValueOfString(vΔ1);
    }
    case slice<byte> vΔ1: {
        return ValueOfBytes(vΔ1);
    }
    case EnumNumber vΔ1: {
        return ValueOfEnum(vΔ1);
    }
    case {} ᴛ0 when ᴛ0._<Message>(out var _):
    case {} ᴛ1 when ᴛ1._<List>(out var _):
    case {} ᴛ2 when ᴛ2._<Map>(out var _): {
        var vΔ1 = v;
        return valueOfIface(vΔ1);
    }
    case {} ΔvΔ1 when ΔvΔ1._<ProtoMessage>(out var vΔ1): {
        throw panic(fmt.Sprintf("invalid proto.Message(%T) type, expected a protoreflect.Message type"u8, vΔ1));
        break;
    }
    default: {
        var vΔ1 = v;
        throw panic(fmt.Sprintf("invalid type: %T"u8, vΔ1));
        break;
    }}
}

public static Value ValueOfBool(bool v) {
    if (v) {
        return new Value(new value(typ: boolType, num: 1));
    } else {
        return new Value(new value(typ: boolType, num: 0));
    }
}

public static Value ValueOfInt32(int32 v) {
    return new Value(new value(typ: int32Type, num: (uint64)v));
}

public static Value ValueOfInt64(int64 v) {
    return new Value(new value(typ: int64Type, num: (uint64)v));
}

public static Value ValueOfUint32(uint32 v) {
    return new Value(new value(typ: uint32Type, num: (uint64)v));
}

public static Value ValueOfUint64(uint64 v) {
    return new Value(new value(typ: uint64Type, num: v));
}

public static Value ValueOfFloat32(float32 v) {
    var evalᴛ1 = math.Float64bits((float64)v);
    return new Value(new value(typ: float32Type, num: (uint64)evalᴛ1));
}

public static Value ValueOfFloat64(float64 v) {
    var evalᴛ1 = math.Float64bits((float64)v);
    return new Value(new value(typ: float64Type, num: (uint64)evalᴛ1));
}

public static Value ValueOfString(@string v) {
    return valueOfString(v);
}

public static Value ValueOfBytes(slice<byte> v) {
    return valueOfBytes(v.slice(0, len(v), len(v)));
}

public static Value ValueOfEnum(EnumNumber v) {
    return new Value(new value(typ: enumType, num: (uint64)v));
}

public static Value ValueOfMessage(Message v) {
    return valueOfIface(v);
}

public static Value ValueOfList(List v) {
    return valueOfIface(v);
}

public static Value ValueOfMap(Map v) {
    return valueOfIface(v);
}

internal static bool IsValid⁔(/*this*/ Value v) {
    return v.typ != nilType;
}

internal static any Interface⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == nilType: {
        return default;
    }
    case var ᴛ when ᴛ == boolType: {
        return v.Bool();
    }
    case var ᴛ when ᴛ == int32Type: {
        return (int32)v.Int();
    }
    case var ᴛ when ᴛ == int64Type: {
        return (int64)v.Int();
    }
    case var ᴛ when ᴛ == uint32Type: {
        return (uint32)v.Uint();
    }
    case var ᴛ when ᴛ == uint64Type: {
        return (uint64)v.Uint();
    }
    case var ᴛ when ᴛ == float32Type: {
        return (float32)v.Float();
    }
    case var ᴛ when ᴛ == float64Type: {
        return (float64)v.Float();
    }
    case var ᴛ when ᴛ == stringType: {
        return v.String();
    }
    case var ᴛ when ᴛ == bytesType: {
        return v.Bytes();
    }
    case var ᴛ when ᴛ == enumType: {
        return v.Enum();
    }
    default: {
        return v.getIface();
    }}

}

internal static @string typeName⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == nilType: {
        return "nil";
    }
    case var ᴛ when ᴛ == boolType: {
        return "bool";
    }
    case var ᴛ when ᴛ == int32Type: {
        return "int32";
    }
    case var ᴛ when ᴛ == int64Type: {
        return "int64";
    }
    case var ᴛ when ᴛ == uint32Type: {
        return "uint32";
    }
    case var ᴛ when ᴛ == uint64Type: {
        return "uint64";
    }
    case var ᴛ when ᴛ == float32Type: {
        return "float32";
    }
    case var ᴛ when ᴛ == float64Type: {
        return "float64";
    }
    case var ᴛ when ᴛ == stringType: {
        return "string";
    }
    case var ᴛ when ᴛ == bytesType: {
        return "bytes";
    }
    case var ᴛ when ᴛ == enumType: {
        return "enum";
    }
    default: {
        var switchᴛ2 = v.getIface();
        switch (switchᴛ2.type()) {
        case {} ΔvΔ2 when ΔvΔ2._<Message>(out var vΔ2): {
            return "message";
        }
        case {} ΔvΔ2 when ΔvΔ2._<List>(out var vΔ2): {
            return "list";
        }
        case {} ΔvΔ2 when ΔvΔ2._<Map>(out var vΔ2): {
            return "map";
        }
        default: {
            var vΔ2 = switchᴛ2;
            return fmt.Sprintf("<unknown: %T>"u8, vΔ2);
        }}
        break;
    }}

}

internal static @string panicMessage⁔(/*this*/ Value v, @string what) {
    return fmt.Sprintf("type mismatch: cannot convert %v to %s"u8, v.typeName(), what);
}

internal static bool Bool⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == boolType: {
        return v.num > 0;
    }
    default: {
        throw panic(v.panicMessage("bool"));
        break;
    }}

}

internal static int64 Int⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == int32Type || ᴛ == int64Type: {
        return (int64)v.num;
    }
    default: {
        throw panic(v.panicMessage("int"));
        break;
    }}

}

internal static uint64 Uint⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == uint32Type || ᴛ == uint64Type: {
        return (uint64)v.num;
    }
    default: {
        throw panic(v.panicMessage("uint"));
        break;
    }}

}

internal static float64 Float⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == float32Type || ᴛ == float64Type: {
        return math.Float64frombits((uint64)v.num);
    }
    default: {
        throw panic(v.panicMessage("float"));
        break;
    }}

}

internal static @string String⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == stringType: {
        return v.getString();
    }
    default: {
        return fmt.Sprint(v.Interface());
    }}

}

internal static slice<byte> Bytes⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == bytesType: {
        return v.getBytes();
    }
    default: {
        throw panic(v.panicMessage("bytes"));
        break;
    }}

}

internal static EnumNumber Enum⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == enumType: {
        return (EnumNumber)(int32)v.num;
    }
    default: {
        throw panic(v.panicMessage("enum"));
        break;
    }}

}

internal static Message Message⁔(/*this*/ Value v) {
    var switchᴛ3 = v.getIface();
    switch (switchᴛ3.type()) {
    case {} Δvi when Δvi._<Message>(out var vi): {
        return vi;
    }
    default: {
        var vi = switchᴛ3;
        throw panic(v.panicMessage("message"));
        break;
    }}
}

internal static List List⁔(/*this*/ Value v) {
    var switchᴛ4 = v.getIface();
    switch (switchᴛ4.type()) {
    case {} Δvi when Δvi._<List>(out var vi): {
        return vi;
    }
    default: {
        var vi = switchᴛ4;
        throw panic(v.panicMessage("list"));
        break;
    }}
}

internal static Map Map⁔(/*this*/ Value v) {
    var switchᴛ5 = v.getIface();
    switch (switchᴛ5.type()) {
    case {} Δvi when Δvi._<Map>(out var vi): {
        return vi;
    }
    default: {
        var vi = switchᴛ5;
        throw panic(v.panicMessage("map"));
        break;
    }}
}

internal static MapKey MapKey⁔(/*this*/ Value v) {
    switch (v.typ) {
    case var ᴛ when ᴛ == boolType || ᴛ == int32Type || ᴛ == int64Type || ᴛ == uint32Type || ᴛ == uint64Type || ᴛ == stringType: {
        return (MapKey)v;
    }
    default: {
        throw panic(v.panicMessage("map key"));
        break;
    }}

}

partial struct MapKey /*value*/;

internal static bool IsValid⁔(/*this*/ MapKey k) {
    return ((Value)k).IsValid();
}

internal static any Interface⁔(/*this*/ MapKey k) {
    return ((Value)k).Interface();
}

internal static bool Bool⁔(/*this*/ MapKey k) {
    return ((Value)k).Bool();
}

internal static int64 Int⁔(/*this*/ MapKey k) {
    return ((Value)k).Int();
}

internal static uint64 Uint⁔(/*this*/ MapKey k) {
    return ((Value)k).Uint();
}

internal static @string String⁔(/*this*/ MapKey k) {
    return ((Value)k).String();
}

internal static Value Value⁔(/*this*/ MapKey k) {
    return (Value)k;
}

} // end protoreflect_package
