// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using math = math_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using errors = go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.@internal;
using go.google.golang.org.protobuf.encoding;
using go.google.golang.org.protobuf.reflect;

partial class messageset_package {

public static protowire.Number FieldItem => /* protowire.Number(1) */ 1;
public static protowire.Number FieldTypeID => /* protowire.Number(2) */ 2;
public static protowire.Number FieldMessage => /* protowire.Number(3) */ 3;

public static readonly @string ExtensionName = "message_set_extension"u8;

internal partial interface IsMessageSet_type /*dyn*/ {
    bool IsMessageSet();
}

public static partial bool IsMessageSet(protoreflect.MessageDescriptor md) {
    var (xmd, ok) = md._<IsMessageSet_type>(ᐧ);
    return ok && xmd.IsMessageSet();
}

public static bool IsMessageSetExtension(protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when fd.Name() != ((protoreflect.Name)ExtensionName): {
        return false;
    }
    case {} when !IsMessageSet(fd.ContainingMessage()): {
        return false;
    }
    case {} when fd.FullName().Parent() != fd.Message().FullName(): {
        return false;
    }}

    return true;
}

public static nint SizeField(protowire.Number num) {
    return 2 * protowire.SizeTag(FieldItem) + protowire.SizeTag(FieldTypeID) + protowire.SizeVarint((uint64)num);
}

public static error Unmarshal(slice<byte> b, bool wantLen, Func<protowire.Number, slice<byte>, error> fn) {
    while (len(b) > 0) {
        var (num, wtyp, n) = protowire.ConsumeTag(b);
        if (n < 0) {
            return protowire.ParseError(n);
        }
        b = b.slice(n);
        if (num != FieldItem || wtyp != protowire.StartGroupType) {
            nint nΔ1 = protowire.ConsumeFieldValue(num, wtyp, b);
            if (nΔ1 < 0) {
                return protowire.ParseError(nΔ1);
            }
            b = b.slice(nΔ1);
            continue;
        }
        (var typeID, var value, n, var err) = ConsumeFieldValue(b, wantLen);
        if (err != nil) {
            return err;
        }
        b = b.slice(n);
        if (typeID == 0) {
            continue;
        }
        var errΔ1 = fn(typeID, value); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    return default;
}

public static (protowire.Number typeid, slice<byte> message, nint n, error err) ConsumeFieldValue(slice<byte> b, bool wantLen) {
    protowire.Number typeid = default;
    slice<byte> message = default;

    nint ilen = len(b);
    for (;;) {
        var (num, wtyp, nΔ1) = protowire.ConsumeTag(b);
        if (nΔ1 < 0) {
            return (0, default, 0, protowire.ParseError(nΔ1));
        }
        b = b.slice(nΔ1);
        switch (ᐧ) {
        case {} when num == FieldItem && wtyp == protowire.EndGroupType: {
            if (wantLen && len(message) == 0) {
                message = protowire.AppendVarint(message, 0);
            }
            return (typeid, message, ilen - len(b), default);
        }
        case {} when num == FieldTypeID && wtyp == protowire.VarintType: {
            var (v, nΔ3) = protowire.ConsumeVarint(b);
            if (nΔ3 < 0) {
                return (0, default, 0, protowire.ParseError(nΔ3));
            }
            b = b.slice(nΔ3);
            if (v < 1 || v > math.MaxInt32) {
                return (0, default, 0, errors.New("invalid type_id in message set"));
            }
            typeid = (protowire.Number)(int32)v;
            break;
        }
        case {} when num == FieldMessage && wtyp == protowire.BytesType: {
            var (m, nΔ4) = protowire.ConsumeBytes(b);
            if (nΔ4 < 0) {
                return (0, default, 0, protowire.ParseError(nΔ4));
            }
            if (message == nil) {
                if (wantLen) {
                    message = b.slice(0, nΔ4, nΔ4);
                } else {
                    message = m.slice(0, len(m), len(m));
                }
            } else {
                if (wantLen) {
                    var (_, nn) = protowire.ConsumeVarint(message);
                    var m0 = message.slice(nn);
                    message = default;
                    message = protowire.AppendVarint(message, (uint64)(len(m0) + len(m)));
                    message = appendꓸꓸꓸ(message, m0);
                    message = appendꓸꓸꓸ(message, m);
                } else {
                    message = appendꓸꓸꓸ(message, m);
                }
            }
            b = b.slice(nΔ4);
            break;
        }
        default: {
            nint nΔ5 = protowire.ConsumeFieldValue(num, wtyp, b);
            if (nΔ5 < 0) {
                return (0, default, 0, protowire.ParseError(nΔ5));
            }
            b = b.slice(nΔ5);
            break;
        }}

    }
}

public static slice<byte> AppendFieldStart(slice<byte> b, protowire.Number num) {
    b = protowire.AppendTag(b, FieldItem, protowire.StartGroupType);
    b = protowire.AppendTag(b, FieldTypeID, protowire.VarintType);
    b = protowire.AppendVarint(b, (uint64)num);
    return b;
}

public static slice<byte> AppendFieldEnd(slice<byte> b) {
    return protowire.AppendTag(b, FieldItem, protowire.EndGroupType);
}

public static nint /*size*/ SizeUnknown(slice<byte> unknown) {
    nint size = default;

    while (len(unknown) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(unknown);
        if (n < 0 || typ != protowire.BytesType) {
            return 0;
        }
        unknown = unknown.slice(n);
        (_, n) = protowire.ConsumeBytes(unknown);
        if (n < 0) {
            return 0;
        }
        unknown = unknown.slice(n);
        size += SizeField(num) + protowire.SizeTag(FieldMessage) + n;
    }
    return size;
}

public static (slice<byte>, error) AppendUnknown(slice<byte> b, slice<byte> unknown) {
    while (len(unknown) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(unknown);
        if (n < 0 || typ != protowire.BytesType) {
            return (default, errors.New("invalid data in message set unknown fields"));
        }
        unknown = unknown.slice(n);
        (_, n) = protowire.ConsumeBytes(unknown);
        if (n < 0) {
            return (default, errors.New("invalid data in message set unknown fields"));
        }
        b = AppendFieldStart(b, num);
        b = protowire.AppendTag(b, FieldMessage, protowire.BytesType);
        b = appendꓸꓸꓸ(b, unknown.slice(0, n));
        b = AppendFieldEnd(b);
        unknown = unknown.slice(n);
    }
    return (b, default);
}

} // end messageset_package
