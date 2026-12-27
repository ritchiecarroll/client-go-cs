// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using detrand = go.google.golang.org.protobuf.@internal.detrand_package;
using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.@internal;
using go.google.golang.org.protobuf.reflect;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using ꓸꓸꓸattrAndName = variadic<descfmt_package.attrAndName>;

partial class descfmt_package {

public partial interface list :
    pragma.DoNotImplement
{
    nint Len();
}

public static partial void FormatList(fmt.State s, rune r, list vs) {
    io.WriteString(fmt_StateᴠWriter.ᐧFrom(s), formatListOpt(vs, true, r == 'v' && (s.Flag('+') || s.Flag('#'))));
}
internal static @string formatListOpt(list vs, bool isRoot, bool allowMulti) {
    @string start = "[";
    @string end = "]";
    if (isRoot) {
        @string name = default;
        switch (vs.type()) {
        case {} ᴛ0 when ᴛ0._<protoreflect.Names>(out var _): {
            name = "Names";
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.FieldNumbers>(out var _): {
            name = "FieldNumbers";
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.FieldRanges>(out var _): {
            name = "FieldRanges";
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.EnumRanges>(out var _): {
            name = "EnumRanges";
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.FileImports>(out var _): {
            name = "FileImports";
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.Descriptor>(out var _): {
            name = reflect.ValueOf(vs).MethodByName("Get").Type().Out(0).Name() + "s"u8;
            break;
        }
        default: {
            name = reflect.ValueOf(vs).Elem().Type().Name();
            break;
        }}

        (start, end) = (name + "{", "}");
    }

    slice<@string> ss = default;
    switch (vs.type()) {
    case {} ΔvsΔ1 when ΔvsΔ1._<protoreflect.Names>(out var vsΔ1): {
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            ss = append(ss, fmt.Sprint(vsΔ1.Get(i)));
        }
        return start + joinStrings(ss, false) + end;
    }
    case {} ΔvsΔ1 when ΔvsΔ1._<protoreflect.FieldNumbers>(out var vsΔ1): {
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            ss = append(ss, fmt.Sprint(vsΔ1.Get(i)));
        }
        return start + joinStrings(ss, false) + end;
    }
    case {} ΔvsΔ1 when ΔvsΔ1._<protoreflect.FieldRanges>(out var vsΔ1): {
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            var r = vsΔ1.Get(i);
            if (r[0] + 1 == r[1]) {
                ss = append(ss, fmt.Sprintf("%d"u8, r[0]));
            } else {
                ss = append(ss, fmt.Sprintf("%d:%d"u8, r[0], r[1]));
            }
        }
        return start + joinStrings(ss, false) + end;
    }
    case {} ΔvsΔ1 when ΔvsΔ1._<protoreflect.EnumRanges>(out var vsΔ1): {
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            var r = vsΔ1.Get(i);
            if (r[0] == r[1]) {
                ss = append(ss, fmt.Sprintf("%d"u8, r[0]));
            } else {
                ss = append(ss, fmt.Sprintf("%d:%d"u8, r[0], (int64)r[1] + 1));
            }
        }
        return start + joinStrings(ss, false) + end;
    }
    case {} ΔvsΔ1 when ΔvsΔ1._<protoreflect.FileImports>(out var vsΔ1): {
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            ref var rs = ref heap(new records(), out var Ꮡrs);
            var fi = vsΔ1.Get(i);
            var rv = reflect.ValueOf(fi);
            rs.Append(rv, slice<attrAndName>([
                new(fi.FileDescriptor.Path(), "Path"),
                new(fi.FileDescriptor.Package(), "Package"),
                new(fi.IsPublic, "IsPublic"),
                new(fi.IsWeak, "IsWeak")
            ]).ꓸꓸꓸ);
            ss = append(ss, "{"u8 + Ꮡrs.Join() + "}"u8);
        }
        return start + joinStrings(ss, allowMulti) + end;
    }
    default: {
        var vsΔ1 = vs;
        var (_, isEnumValue) = vsΔ1._<protoreflect.EnumValueDescriptors>(ᐧ);
        for (nint i = 0; i < vsΔ1.Len(); i++) {
            var m = reflect.ValueOf(vsΔ1).MethodByName("Get");
            var v = m.Call(slice<reflect.Value>([reflect.ValueOf(i)]))[0].Interface();
            ss = append(ss, formatDescOpt(v._<protoreflect.Descriptor>(), false, allowMulti && !isEnumValue, default));
        }
        return start + joinStrings(ss, allowMulti && isEnumValue) + end;
    }}
}

partial struct attrAndName {
    internal any attr;
    internal @string name;
}

public static partial void FormatDesc(fmt.State s, rune r, protoreflect.Descriptor t) {
    io.WriteString(fmt_StateᴠWriter.ᐧFrom(s), formatDescOpt(t, true, r == 'v' && (s.Flag('+') || s.Flag('#')), default));
}

public static @string InternalFormatDescOptForTesting(protoreflect.Descriptor t, bool isRoot, bool allowMulti, Action<@string> record) {
    return formatDescOpt(t, isRoot, allowMulti, record);
}

internal partial interface formatDescOpt_type /*dyn*/ {
    reflect.Type ΔGoType();
}

internal static @string formatDescOpt(protoreflect.Descriptor t, bool isRoot, bool allowMulti, Action<@string> record) {
    var rv = reflect.ValueOf(t);
    var rt = rv.MethodByName("ProtoType").Type().In(0);

    @string start = "{";
    @string end = "}";
    if (isRoot) {
        start = rt.Name() + "{"u8;
    }

    var (fd, isFile) = t._<protoreflect.FileDescriptor>(ᐧ);
    ref var rs = ref heap<records>(new records(
        allowMulti: allowMulti,
        record: record
    ), out var Ꮡrs);
    if (t.IsPlaceholder()) {
        if (isFile) {
            rs.Append(rv, slice<attrAndName>([
                new(fd.Path(), "Path"),
                new(fd.Package(), "Package"),
                new(fd.IsPlaceholder(), "IsPlaceholder")
            ]).ꓸꓸꓸ);
        } else {
            rs.Append(rv, slice<attrAndName>([
                new(t.FullName(), "FullName"),
                new(t.IsPlaceholder(), "IsPlaceholder")
            ]).ꓸꓸꓸ);
        }
    } else {
        switch (ᐧ) {
        case {} when isFile: {
            rs.Append(rv, new attrAndName(fd.Syntax(), "Syntax"));
            break;
        }
        case {} when isRoot: {
            rs.Append(rv, slice<attrAndName>([
                new(t.Syntax(), "Syntax"),
                new(t.FullName(), "FullName")
            ]).ꓸꓸꓸ);
            break;
        }
        default: {
            rs.Append(rv, new attrAndName(t.Name(), "Name"));
            break;
        }}

        switch (t.type()) {
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.FieldDescriptor>(out var tΔ1): {
            var accessors = slice<attrAndName>([
                new(tΔ1.Number(), "Number"),
                new(tΔ1.Cardinality(), "Cardinality"),
                new(tΔ1.Kind(), "Kind"),
                new(tΔ1.HasJSONName(), "HasJSONName"),
                new(tΔ1.JSONName(), "JSONName"),
                new(tΔ1.HasPresence(), "HasPresence"),
                new(tΔ1.IsExtension(), "IsExtension"),
                new(tΔ1.IsPacked(), "IsPacked"),
                new(tΔ1.IsWeak(), "IsWeak"),
                new(tΔ1.IsList(), "IsList"),
                new(tΔ1.IsMap(), "IsMap"),
                new(tΔ1.MapKey(), "MapKey"),
                new(tΔ1.MapValue(), "MapValue"),
                new(tΔ1.HasDefault(), "HasDefault"),
                new(tΔ1.Default(), "Default"),
                new(tΔ1.ContainingOneof(), "ContainingOneof"),
                new(tΔ1.ContainingMessage(), "ContainingMessage"),
                new(tΔ1.Message(), "Message"),
                new(tΔ1.Enum(), "Enum")
            ]);
            foreach (var (_, s) in range(accessors)) {
                var exprᴛ1 = s.name;
                switch (ᐧ) {
                case {} when exprᴛ1 == "MapKey"u8: {
                    var k = tΔ1.MapKey(); if (k != nil) {
                        var evalᴛ1 = k.Kind();
                        var evalᴛ2 = evalᴛ1.String();
                        rs.recs = append(rs.recs, array<@string>(["MapKey", evalᴛ2]));
                    }
                    break;
                }
                case {} when exprᴛ1 == "MapValue"u8: {
                    var v = tΔ1.MapValue(); if (v != nil) {
                        switch (v.Kind()) {
                        case var ᴛ when ᴛ == protoreflect.EnumKind: {
                            rs.AppendRecs("MapValue", array<@string>(["MapValue", (@string)v.Enum().FullName()]));
                            break;
                        }
                        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
                            rs.AppendRecs("MapValue", array<@string>(["MapValue", (@string)v.Message().FullName()]));
                            break;
                        }
                        default: {
                            rs.AppendRecs("MapValue", array<@string>(["MapValue", v.Kind().String()]));
                            break;
                        }}

                    }
                    break;
                }
                case {} when exprᴛ1 == "ContainingOneof"u8: {
                    var od = tΔ1.ContainingOneof(); if (od != nil) {
                        rs.AppendRecs("ContainingOneof", array<@string>(["Oneof", (@string)od.Name()]));
                    }
                    break;
                }
                case {} when exprᴛ1 == "ContainingMessage"u8: {
                    if (tΔ1.IsExtension()) {
                        rs.AppendRecs("ContainingMessage", array<@string>(["Extendee", (@string)tΔ1.ContainingMessage().FullName()]));
                    }
                    break;
                }
                case {} when exprᴛ1 == "Message"u8: {
                    if (!tΔ1.IsMap()) {
                        rs.Append(rv, s);
                    }
                    break;
                }
                default: {
                    rs.Append(rv, s);
                    break;
                }}

            }
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.OneofDescriptor>(out var tΔ1): {
            slice<@string> ss = default;
            var fs = tΔ1.Fields();
            for (nint i = 0; i < fs.Len(); i++) {
                ss = append(ss, (@string)fs.Get(i).Name());
            }
            if (len(ss) > 0) {
                rs.AppendRecs("Fields", array<@string>(["Fields", "["u8 + joinStrings(ss, false) + "]"u8]));
            }
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.FileDescriptor>(out var tΔ1): {
            rs.Append(rv, slice<attrAndName>([
                new(tΔ1.Path(), "Path"),
                new(tΔ1.Package(), "Package"),
                new(tΔ1.Imports(), "Imports"),
                new(tΔ1.Messages(), "Messages"),
                new(tΔ1.Enums(), "Enums"),
                new(tΔ1.Extensions(), "Extensions"),
                new(tΔ1.Services(), "Services")
            ]).ꓸꓸꓸ);
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.MessageDescriptor>(out var tΔ1): {
            rs.Append(rv, slice<attrAndName>([
                new(tΔ1.IsMapEntry(), "IsMapEntry"),
                new(tΔ1.Fields(), "Fields"),
                new(tΔ1.Oneofs(), "Oneofs"),
                new(tΔ1.ReservedNames(), "ReservedNames"),
                new(tΔ1.ReservedRanges(), "ReservedRanges"),
                new(tΔ1.RequiredNumbers(), "RequiredNumbers"),
                new(tΔ1.ExtensionRanges(), "ExtensionRanges"),
                new(tΔ1.Messages(), "Messages"),
                new(tΔ1.Enums(), "Enums"),
                new(tΔ1.Extensions(), "Extensions")
            ]).ꓸꓸꓸ);
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.EnumDescriptor>(out var tΔ1): {
            rs.Append(rv, slice<attrAndName>([
                new(tΔ1.Values(), "Values"),
                new(tΔ1.ReservedNames(), "ReservedNames"),
                new(tΔ1.ReservedRanges(), "ReservedRanges"),
                new(tΔ1.IsClosed(), "IsClosed")
            ]).ꓸꓸꓸ);
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.EnumValueDescriptor>(out var tΔ1): {
            rs.Append(rv, new attrAndName(tΔ1.Number(), "Number"));
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.ServiceDescriptor>(out var tΔ1): {
            rs.Append(rv, new attrAndName(tΔ1.Methods(), "Methods"));
            break;
        }
        case {} ΔtΔ1 when ΔtΔ1._<protoreflect.MethodDescriptor>(out var tΔ1): {
            rs.Append(rv, slice<attrAndName>([
                new(tΔ1.Input(), "Input"),
                new(tΔ1.Output(), "Output"),
                new(tΔ1.IsStreamingClient(), "IsStreamingClient"),
                new(tΔ1.IsStreamingServer(), "IsStreamingServer")
            ]).ꓸꓸꓸ);
            break;
        }}
        var (m, ok) = t._<formatDescOpt_type>(ᐧ); if (ok) {
            rs.Append(rv, new attrAndName(m.ΔGoType(), "GoType"));
        }
    }
    return start + Ꮡrs.Join() + end;
}

partial struct records {
    internal /*[2]*/ slice<array<@string>> recs;
    internal bool allowMulti;
    internal Action<@string> record;
}

internal static partial void AppendRecs⁔(/*this*/ ref records rs, @string fieldName, /*[2]*/ array<@string> newRecs) {
    newRecs = newRecs.Clone();

    if (rs.record != nil) {
        rs.record(fieldName);
    }
    rs.recs = append(rs.recs, newRecs.Clone());
}

internal static void Append⁔(/*this*/ ref records rs, reflect.Value v, params ꓸꓸꓸattrAndName resultsʗp) {
    var results = resultsʗp.sslice();

    foreach (var (_, r) in range(results)) {
        rs.appendAttribute(v, r.name, r.attr);
    }
}

internal static void appendAttribute⁔(/*this*/ ref records rs, reflect.Value val, @string name, any attrVal) {
    if (rs.record != nil) {
        rs.record(name);
    }
    if (attrVal == nil) {
        return;
    }
    var rv = reflect.ValueOf(attrVal);
    if (rv.Interface()._<protoreflect.Value>(out _)) {
        rv = rv.MethodByName("Interface").Call(default)[0];
        if (!rv.IsNil()) {
            rv = rv.Elem();
        }
    }

    bool isZero = default;
    switch (rv.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Slice: {
        isZero = rv.IsNil();
        break;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        isZero = rv.Bool() == false;
        break;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        isZero = rv.Int() == 0;
        break;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
        isZero = rv.Uint() == 0;
        break;
    }
    case var ᴛ when ᴛ == reflect.String: {
        isZero = rv.String() == ""u8;
        break;
    }}

    if (rv.Interface()._<list>(out var n)) {
        isZero = n.Len() == 0;
    }
    if (isZero) {
        return;
    }

    @string s = default;
    var v = rv.Interface();
    switch (v.type()) {
    case {} ΔvΔ1 when ΔvΔ1._<list>(out var vΔ1): {
        s = formatListOpt(vΔ1, false, rs.allowMulti);
        break;
    }
    case {} ᴛ0 when ᴛ0._<protoreflect.FieldDescriptor>(out var _):
    case {} ᴛ1 when ᴛ1._<protoreflect.OneofDescriptor>(out var _):
    case {} ᴛ2 when ᴛ2._<protoreflect.EnumValueDescriptor>(out var _):
    case {} ᴛ3 when ᴛ3._<protoreflect.MethodDescriptor>(out var _): {
        var vΔ1 = v;
        s = (@string)vΔ1._<protoreflect.Descriptor>().Name();
        break;
    }
    case {} ΔvΔ1 when ΔvΔ1._<protoreflect.Descriptor>(out var vΔ1): {
        s = (@string)vΔ1.FullName();
        break;
    }
    case @string vΔ1: {
        s = strconv.Quote(vΔ1);
        break;
    }
    case slice<byte> vΔ1: {
        s = fmt.Sprintf("%q"u8, vΔ1);
        break;
    }
    default: {
        var vΔ1 = v;
        s = fmt.Sprint(vΔ1);
        break;
    }}
    rs.recs = append(rs.recs, array<@string>([name, s]));
}

internal static @string Join⁔(/*this*/ ж<records> Ꮡrs) {
    ref var rs = ref Ꮡrs.DerefOrNull();

    ref var ss = ref heap<slice<@string>>(out var Ꮡss);

    if (!rs.allowMulti) {
        foreach (var (_, vᴛ1) in range(rs.recs)) {
            var r = vᴛ1.Clone();

            var evalᴛ1 = formatColon(0);
            ss = append(ss, r[0] + evalᴛ1 + r[1]);
        }
        return joinStrings(ss, false);
    }

    nint maxLen = default;
    [GoFunc("(*records).Join.func1")] void flush(nint i) {
        foreach (var (_, vᴛ2) in range(GoReflect.WithElemDims(Ꮡrs.Value.recs.slice(len(Ꮡss.ValueSlot), i), 2))) {
            var r = vᴛ2.Clone();

            var evalᴛ2 = len(r[0]);
            var evalᴛ3 = formatColon(maxLen - evalᴛ2);
            Ꮡss.ValueSlot = append(Ꮡss.ValueSlot, r[0] + evalᴛ3 + r[1]);
        }
        maxLen = 0;
    }
    foreach (var (i, vᴛ3) in range(rs.recs)) {
        var r = vᴛ3.Clone();

        var isMulti = strings.Contains(r[1], "\n"); if (isMulti) {
            flush(i);
            var evalᴛ4 = formatColon(0);
            var evalᴛ5 = strings.Split(r[1], "\n");
            var evalᴛ6 = strings.Join(evalᴛ5, "\n\t");
            ss = append(ss, r[0] + evalᴛ4 + evalᴛ6);
        } else if (maxLen < len(r[0])) {
            maxLen = len(r[0]);
        }
    }
    flush(len(rs.recs));
    return joinStrings(ss, true);
}

internal static @string formatColon(nint padding) {
    if (detrand.Bool()) {
        return ":"u8 + strings.Repeat(" ", 1 + padding);
    } else {
        return ":"u8 + strings.Repeat(" ", 1 + padding);
    }
}

internal static @string joinStrings(slice<@string> ss, bool isMulti) {
    if (len(ss) == 0) {
        return "";
    }
    if (isMulti) {
        return "\n\t"u8 + strings.Join(ss, "\n\t") + "\n"u8;
    }
    return strings.Join(ss, ", ");
}

} // end descfmt_package
