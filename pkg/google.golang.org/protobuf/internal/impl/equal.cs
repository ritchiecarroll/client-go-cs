// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using bytes = bytes_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class impl_package {

internal static protoifaceꓸEqualOutput equal(protoifaceꓸEqualInput @in) {
    return new protoifaceꓸEqualOutput(Equal: equalMessage(@in.MessageA, @in.MessageB));
}

internal static bool equalMessage(protoreflect.Message mx, protoreflect.Message my) {
    if (mx == nil || my == nil) {
        return AreEqual(mx, my);
    }
    if (!AreEqual(mx.Descriptor(), my.Descriptor())) {
        return false;
    }

    var (msx, ok) = mx._<ж<messageState>>(ᐧ);
    if (!ok) {
        return protoreflect.ValueOfMessage(mx).Equal(protoreflect.ValueOfMessage(my));
    }
    (var msy, ok) = my._<ж<messageState>>(ᐧ);
    if (!ok) {
        return protoreflect.ValueOfMessage(mx).Equal(protoreflect.ValueOfMessage(my));
    }

    var mi = msx.messageInfo();
    var miy = msy.messageInfo();
    if (mi != miy) {
        return protoreflect.ValueOfMessage(mx).Equal(protoreflect.ValueOfMessage(my));
    }
    mi.init();
    foreach (var (_, ri) in range(mi.rangeInfos)) {
        protoreflect.FieldDescriptor fd = default;
        protoreflect.Value vx = new(nil), vy = new(nil);

        switch (ri.type()) {
        case ж<fieldInfo> riΔ1: {
            var hx = riΔ1.has(msx.pointer());
            var hy = riΔ1.has(msy.pointer());
            if (hx != hy) {
                return false;
            }
            if (!hx) {
                continue;
            }
            fd = riΔ1.fieldDesc;
            vx = riΔ1.get(msx.pointer());
            vy = riΔ1.get(msy.pointer());
            break;
        }
        case ж<oneofInfo> riΔ1: {
            var fnx = riΔ1.which(msx.pointer());
            var fny = riΔ1.which(msy.pointer());
            if (fnx != fny) {
                return false;
            }
            if (fnx <= 0) {
                continue;
            }
            var fi = mi.fields[fnx];
            fd = fi.fieldDesc;
            vx = fi.get(msx.pointer());
            vy = fi.get(msy.pointer());
            break;
        }}

        if (!equalValue(fd, vx, vy)) {
            return false;
        }
    }

    var emx = mi.extensionMap(msx.pointer());
    var emy = mi.extensionMap(msy.pointer());
    if (emx != nil) {
        foreach (var (k, vᴛ1) in emx.ValueSlot) {
            ref var x = ref heap(new ExtensionField(), out var Ꮡx);
            x = vᴛ1;

            var xd = x.Type().TypeDescriptor();
            var xv = Ꮡx.Value();
            ref var y = ref heap(new ExtensionField(), out var Ꮡy);
            var okΔ1 = false;
            if (emy != nil) {
                (y, okΔ1) = (emy.ValueSlot)[k, ꟷ];
            }
            if (emy == nil || !okΔ1) {
                if (xd.IsList() && xv.List().Len() == 0) {
                    continue;
                }
                return false;
            }

            if (!equalValue(xd, xv, Ꮡy.Value())) {
                return false;
            }
        }
    }
    if (emy != nil) {
        foreach (var (k, vᴛ2) in emy.ValueSlot) {
            ref var y = ref heap(new ExtensionField(), out var Ꮡy);
            y = vᴛ2;

            if (emx != nil) {
                var (_, okΔ2) = (emx.ValueSlot)[k, ꟷ]; if (okΔ2) {
                    continue;
                }
            }
            if (y.Type().TypeDescriptor().IsList() && Ꮡy.Value().List().Len() == 0) {
                continue;
            }

            return false;
        }
    }

    return equalUnknown(mx.GetUnknown(), my.GetUnknown());
}

internal static partial bool equalValue(protoreflect.FieldDescriptor fd, protoreflect.Value vx, protoreflect.Value vy) {
    if (fd.Kind() != protoreflect.MessageKind) {
        return vx.Equal(vy);
    }

    if (fd.IsMap()) {
        if (fd.MapValue().Kind() == protoreflect.MessageKind) {
            return equalMessageMap(vx.Map(), vy.Map());
        }
        return vx.Equal(vy);
    }

    if (fd.IsList()) {
        return equalMessageList(vx.List(), vy.List());
    }

    return equalMessage(vx.Message(), vy.Message());
}

internal static bool equalMessageMap(protoreflect.Map mx, protoreflect.Map my) {
    if (mx.Len() != my.Len()) {
        return false;
    }
    var equal = true;
    mx.Range([GoFunc("equalMessageMap.func1")] (protoreflect.MapKey k, protoreflect.Value vx) => {
        if (!my.Has(k)) {
            equal = false;
            return false;
        }
        var vy = my.Get(k);
        equal = equalMessage(vx.Message(), vy.Message());
        return equal;
    });
    return equal;
}

internal static bool equalMessageList(protoreflect.List lx, protoreflect.List ly) {
    if (lx.Len() != ly.Len()) {
        return false;
    }
    for (nint i = 0; i < lx.Len(); i++) {
        if (!equalMessage(lx.Get(i).Message(), ly.Get(i).Message())) {
            return false;
        }
    }
    return true;
}

internal static bool equalUnknown(protoreflect.RawFields x, protoreflect.RawFields y) {
    if (len(x) != len(y)) {
        return false;
    }
    if (bytes.Equal((slice<byte>)x, (slice<byte>)y)) {
        return true;
    }

    var mx = new map<protowire.Number, protoreflect.RawFields>();
    var my = new map<protowire.Number, protoreflect.RawFields>();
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
    if (len(mx) != len(my)) {
        return false;
    }

    foreach (var (k, v1) in mx) {
        var (v2, ok) = my[k, ꟷ]; if (!ok || !bytes.Equal((slice<byte>)v1, (slice<byte>)v2)) {
            return false;
        }
    }

    return true;
}

} // end impl_package
