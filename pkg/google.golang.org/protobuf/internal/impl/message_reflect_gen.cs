// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using reflect = reflect_package;

partial class impl_package {

internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ ж<messageState> Ꮡm) {
    return Ꮡm.messageInfo().Desc;
}
internal static protoreflect.MessageType Type⁔(/*this*/ ж<messageState> Ꮡm) {
    return new MessageInfoжMessageType(Ꮡm.messageInfo());
}
internal static partial protoreflect.Message New⁔(/*this*/ ж<messageState> Ꮡm) {
    return Ꮡm.messageInfo().New();
}
internal static protoreflect.ProtoMessage Interface⁔(/*this*/ ж<messageState> Ꮡm) {
    return Ꮡm.protoUnwrap()._<protoreflect.ProtoMessage>();
}
internal static partial any protoUnwrap⁔(/*this*/ ж<messageState> Ꮡm) {
    return Ꮡm.pointer().AsIfaceOf(Ꮡm.messageInfo().GoReflectType.Elem());
}
internal static ж<protoifaceꓸMethods> ProtoMethods⁔(/*this*/ ж<messageState> Ꮡm) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    return mi.of(MessageInfo.Ꮡmethods);
}

internal static ж<MessageInfo> ProtoMessageInfo⁔(/*this*/ ж<messageState> Ꮡm) {
    return Ꮡm.messageInfo();
}

internal static void Range⁔(/*this*/ ж<messageState> Ꮡm, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    foreach (var (_, ri) in range(mi.rangeInfos)) {
        switch (ri.type()) {
        case ж<fieldInfo> riΔ1: {
            if (riΔ1.has(Ꮡm.pointer())) {
                var evalᴛ1 = Ꮡm.pointer();
                var evalᴛ2 = riΔ1.get(evalᴛ1);
                if (!f(riΔ1.fieldDesc, evalᴛ2)) {
                    return;
                }
            }
            break;
        }
        case ж<oneofInfo> riΔ1: {
            var n = riΔ1.which(Ꮡm.pointer()); if (n > 0) {
                var fi = mi.fields[n];
                var evalᴛ3 = Ꮡm.pointer();
                var evalᴛ4 = fi.get(evalᴛ3);
                if (!f(fi.fieldDesc, evalᴛ4)) {
                    return;
                }
            }
            break;
        }}
    }
    mi.extensionMap(Ꮡm.pointer()).Range(f);
}
internal static partial bool Has⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.has(Ꮡm.pointer());
    } else {
        return mi.extensionMap(Ꮡm.pointer()).Has(xd);
    }
}
internal static partial void Clear⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        fi.clear(Ꮡm.pointer());
    } else {
        mi.extensionMap(Ꮡm.pointer()).Clear(xd);
    }
}
internal static partial protoreflect.Value Get⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.get(Ꮡm.pointer());
    } else {
        return mi.extensionMap(Ꮡm.pointer()).Get(xd);
    }
}
internal static partial void Set⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd, protoreflect.Value v) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        fi.set(Ꮡm.pointer(), v);
    } else {
        mi.extensionMap(Ꮡm.pointer()).Set(xd, v);
    }
}
internal static partial protoreflect.Value Mutable⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.mutable(Ꮡm.pointer());
    } else {
        return mi.extensionMap(Ꮡm.pointer()).Mutable(xd);
    }
}
internal static partial protoreflect.Value NewField⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.FieldDescriptor fd) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.newField();
    } else {
        return xd.Type().New();
    }
}
internal static partial protoreflect.FieldDescriptor WhichOneof⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.OneofDescriptor od) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    var evalᴛ1 = od.Name();
    var oi = mi.oneofs[evalᴛ1]; if (oi != nil && AreEqual(oi.oneofDesc, od)) {
        return od.Fields().ByNumber(oi.which(Ꮡm.pointer()));
    }
    throw panic("invalid oneof descriptor " + ((@string)od.FullName()) + " for message " + ((@string)Ꮡm.Descriptor().FullName()));
}
internal static partial protoreflect.RawFields GetUnknown⁔(/*this*/ ж<messageState> Ꮡm) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    return mi.getUnknown(Ꮡm.pointer());
}
internal static partial void SetUnknown⁔(/*this*/ ж<messageState> Ꮡm, protoreflect.RawFields b) {
    var mi = Ꮡm.messageInfo();
    mi.init();
    mi.setUnknown(Ꮡm.pointer(), b);
}
internal static bool IsValid⁔(/*this*/ ж<messageState> Ꮡm) {
    return !Ꮡm.pointer().IsNil();
}

internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ ref messageReflectWrapper m) {
    return m.messageInfo().Desc;
}
internal static protoreflect.MessageType Type⁔(/*this*/ ref messageReflectWrapper m) {
    return new MessageInfoжMessageType(m.messageInfo());
}
internal static partial protoreflect.Message New⁔(/*this*/ ref messageReflectWrapper m) {
    return m.messageInfo().New();
}
internal static protoreflect.ProtoMessage Interface⁔(/*this*/ ж<messageReflectWrapper> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var (mΔ1, ok) = m.protoUnwrap()._<protoreflect.ProtoMessage>(ᐧ); if (ok) {
        return mΔ1;
    }
    return new messageIfaceWrapperжProtoMessage(Ꮡm.Reinterpret<messageReflectWrapper, messageIfaceWrapper>());
}
internal static partial any protoUnwrap⁔(/*this*/ ref messageReflectWrapper m) {
    return m.pointer().AsIfaceOf(m.messageInfo().GoReflectType.Elem());
}
internal static ж<protoifaceꓸMethods> ProtoMethods⁔(/*this*/ ref messageReflectWrapper m) {
    var mi = m.messageInfo();
    mi.init();
    return mi.of(MessageInfo.Ꮡmethods);
}

internal static ж<MessageInfo> ProtoMessageInfo⁔(/*this*/ ref messageReflectWrapper m) {
    return m.messageInfo();
}

internal static void Range⁔(/*this*/ ref messageReflectWrapper m, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) {
    var mi = m.messageInfo();
    mi.init();
    foreach (var (_, ri) in range(mi.rangeInfos)) {
        switch (ri.type()) {
        case ж<fieldInfo> riΔ1: {
            if (riΔ1.has(m.pointer())) {
                var evalᴛ1 = m.pointer();
                var evalᴛ2 = riΔ1.get(evalᴛ1);
                if (!f(riΔ1.fieldDesc, evalᴛ2)) {
                    return;
                }
            }
            break;
        }
        case ж<oneofInfo> riΔ1: {
            var n = riΔ1.which(m.pointer()); if (n > 0) {
                var fi = mi.fields[n];
                var evalᴛ3 = m.pointer();
                var evalᴛ4 = fi.get(evalᴛ3);
                if (!f(fi.fieldDesc, evalᴛ4)) {
                    return;
                }
            }
            break;
        }}
    }
    mi.extensionMap(m.pointer()).Range(f);
}
internal static partial bool Has⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.has(m.pointer());
    } else {
        return mi.extensionMap(m.pointer()).Has(xd);
    }
}
internal static partial void Clear⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        fi.clear(m.pointer());
    } else {
        mi.extensionMap(m.pointer()).Clear(xd);
    }
}
internal static partial protoreflect.Value Get⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.get(m.pointer());
    } else {
        return mi.extensionMap(m.pointer()).Get(xd);
    }
}
internal static partial void Set⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd, protoreflect.Value v) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        fi.set(m.pointer(), v);
    } else {
        mi.extensionMap(m.pointer()).Set(xd, v);
    }
}
internal static partial protoreflect.Value Mutable⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.mutable(m.pointer());
    } else {
        return mi.extensionMap(m.pointer()).Mutable(xd);
    }
}
internal static partial protoreflect.Value NewField⁔(/*this*/ ref messageReflectWrapper m, protoreflect.FieldDescriptor fd) {
    var mi = m.messageInfo();
    mi.init();
    var (fi, xd) = mi.checkField(fd); if (fi != nil) {
        return fi.newField();
    } else {
        return xd.Type().New();
    }
}
internal static partial protoreflect.FieldDescriptor WhichOneof⁔(/*this*/ ref messageReflectWrapper m, protoreflect.OneofDescriptor od) {
    var mi = m.messageInfo();
    mi.init();
    var evalᴛ1 = od.Name();
    var oi = mi.oneofs[evalᴛ1]; if (oi != nil && AreEqual(oi.oneofDesc, od)) {
        return od.Fields().ByNumber(oi.which(m.pointer()));
    }
    throw panic("invalid oneof descriptor " + ((@string)od.FullName()) + " for message " + ((@string)m.Descriptor().FullName()));
}
internal static partial protoreflect.RawFields GetUnknown⁔(/*this*/ ref messageReflectWrapper m) {
    var mi = m.messageInfo();
    mi.init();
    return mi.getUnknown(m.pointer());
}
internal static partial void SetUnknown⁔(/*this*/ ref messageReflectWrapper m, protoreflect.RawFields b) {
    var mi = m.messageInfo();
    mi.init();
    mi.setUnknown(m.pointer(), b);
}
internal static bool IsValid⁔(/*this*/ ref messageReflectWrapper m) {
    return !m.pointer().IsNil();
}

} // end impl_package
