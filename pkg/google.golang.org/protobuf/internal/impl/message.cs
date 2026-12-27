// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using SizeCache = int;
global using WeakFields = go.map<int, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>;
global using UnknownFields = go.slice<byte>;
global using unknownFieldsA = go.slice<byte>;
global using unknownFieldsB = go.ж<go.slice<byte>>;
global using ExtensionFields = go.map<int, go.google.golang.org.protobuf.@internal.impl_package.ExtensionField>;

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.sync;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct MessageInfo {
    public reflect.Type GoReflectType;
    public protoreflect.MessageDescriptor Desc;
    public exporter Exporter;
    public slice<any> OneofWrappers;
    internal sync.Mutex initMu;
    internal uint32 initDone;
    /*embed*/ internal reflectMessageInfo reflectMessageInfo;
    /*embed*/ internal coderMessageInfo coderMessageInfo;
}

public delegate any exporter(any v, nint i);

internal partial interface getMessageInfo_type /*dyn*/ {
    ж<MessageInfo> ProtoMessageInfo();
}

internal static partial ж<MessageInfo> getMessageInfo(reflect.Type mt) {
    var (m, ok) = reflect.Zero(mt).Interface()._<protoreflect.ProtoMessage>(ᐧ);
    if (!ok) {
        return default;
    }
    (var mr, ok) = m.ProtoReflect()._<getMessageInfo_type>(ᐧ);
    if (!ok) {
        return default;
    }
    return mr.ProtoMessageInfo();
}

internal static void init⁔(/*this*/ ж<MessageInfo> Ꮡmi) {
    if (atomic.LoadUint32(Ꮡmi.ᏑinitDone) == 0) {
        Ꮡmi.initOnce();
    }
}

internal static void initOnce⁔(/*this*/ ж<MessageInfo> Ꮡmi) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var mi = ref Ꮡmi.DerefOrNull();

    mi.initMu.Lock();
    /* defer mi.initMu.Unlock() */ ᒐd1 = true;
    if (mi.initDone == 1) {
        return;
    }
    if (opaqueInitHook(Ꮡmi)) {
        return;
    }

    var t = mi.GoReflectType;
    if (t.Kind() != reflect.Ptr && t.Elem().Kind() != reflect.Struct) {
        throw panic(fmt.Sprintf("got %v, want *struct kind"u8, t));
    }
    t = t.Elem();

    var si = mi.makeStructInfo(t);
    Ꮡmi.makeReflectFuncs(t, si);
    Ꮡmi.makeCoderMethods(t, si);

    atomic.StoreUint32(Ꮡmi.ᏑinitDone, 1);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡmi.DerefOrNull().initMu.Unlock(); ᒐ.Run(); } }

internal static (pointer p, bool ok) getPointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoreflect.Message m) {
    switch (m.type()) {
    case ж<messageState> mΔ1: {
        return (mΔ1.pointer(), mΔ1.messageInfo() == Ꮡmi);
    }
    case ж<messageReflectWrapper> mΔ1: {
        return (mΔ1.pointer(), mΔ1.messageInfo() == Ꮡmi);
    }}
    return (new pointer(), false);
}

internal static reflect.Type sizecacheType;
internal static void initᴛsizecacheType() { sizecacheType = reflect.TypeOf((SizeCache)0); }
internal static reflect.Type unknownFieldsAType;
internal static void initᴛunknownFieldsAType() { unknownFieldsAType = reflect.TypeOf((unknownFieldsA)default); }
internal static reflect.Type unknownFieldsBType;
internal static void initᴛunknownFieldsBType() { unknownFieldsBType = reflect.TypeOf((unknownFieldsB)nil); }
internal static reflect.Type extensionFieldsType;
internal static void initᴛextensionFieldsType() { extensionFieldsType = reflect.TypeOf((ExtensionFields)default); }

partial struct structInfo {
    internal offset sizecacheOffset;
    internal reflect.Type sizecacheType;
    internal offset unknownOffset;
    internal reflect.Type unknownType;
    internal offset extensionOffset;
    internal reflect.Type extensionType;
    internal offset lazyOffset;
    internal offset presenceOffset;
    internal map<protowire.Number, reflect.StructField> fieldsByNumber;
    internal map<protoreflect.Name, reflect.StructField> oneofsByName;
    internal map<reflect.Type, protowire.Number> oneofWrappersByType;
    internal map<protowire.Number, reflect.Type> oneofWrappersByNumber;
}

internal static structInfo makeStructInfo⁔(/*this*/ ref MessageInfo mi, reflect.Type t) {
    var si = new structInfo(
        sizecacheOffset: invalidOffset,
        unknownOffset: invalidOffset,
        extensionOffset: invalidOffset,
        lazyOffset: invalidOffset,
        presenceOffset: invalidOffset,

        fieldsByNumber: new map<protowire.Number, reflect.StructField>{},
        oneofsByName: new map<protoreflect.Name, reflect.StructField>{},
        oneofWrappersByType: new map<reflect.Type, protowire.Number>{},
        oneofWrappersByNumber: new map<protowire.Number, reflect.Type>{}
    );

fieldLoop:
    for (nint i = 0; i < t.NumField(); i++) {
        var f = t.Field(i);
        var exprᴛ1 = f.Name;
        switch (ᐧ) {
        case {} when exprᴛ1 == genid.SizeCache_goname || exprᴛ1 == genid.SizeCacheA_goname: {
            if (AreEqual(f.Type, sizecacheType)) {
                si.sizecacheOffset = offsetOf(f);
                si.sizecacheType = f.Type;
            }
            break;
        }
        case {} when exprᴛ1 == genid.UnknownFields_goname || exprᴛ1 == genid.UnknownFieldsA_goname: {
            if (AreEqual(f.Type, unknownFieldsAType) || AreEqual(f.Type, unknownFieldsBType)) {
                si.unknownOffset = offsetOf(f);
                si.unknownType = f.Type;
            }
            break;
        }
        case {} when exprᴛ1 == genid.ExtensionFields_goname || exprᴛ1 == genid.ExtensionFieldsA_goname || exprᴛ1 == genid.ExtensionFieldsB_goname: {
            if (AreEqual(f.Type, extensionFieldsType)) {
                si.extensionOffset = offsetOf(f);
                si.extensionType = f.Type;
            }
            break;
        }
        case {} when exprᴛ1 == "lazyFields"u8 || exprᴛ1 == "XXX_lazyUnmarshalInfo"u8: {
            si.lazyOffset = offsetOf(f);
            break;
        }
        case {} when exprᴛ1 == "XXX_presence"u8: {
            si.presenceOffset = offsetOf(f);
            break;
        }
        default: {
            foreach (var (_, s) in range(strings.Split(f.Tag.Get("protobuf"), ","))) {
                if (len(s) > 0 && strings.Trim(s, "0123456789") == ""u8) {
                    var (n, _) = strconv.ParseUint(s, 10, 64);
                    si.fieldsByNumber[((protowire.Number)(int32)n)] = f;
                    goto continue_fieldLoop;
                }
            }
            {
                @string s = f.Tag.Get("protobuf_oneof"); if (len(s) > 0) {
                    si.oneofsByName[((protoreflect.Name)s)] = f;
                    goto continue_fieldLoop;
                }
            }
            break;
        }}

continue_fieldLoop:;
    }
break_fieldLoop:;

    var oneofWrappers = mi.OneofWrappers;
    var methods = new slice<reflect.Method>(0, () => new(), 2);
    {
        var (m, ok) = reflect.PtrTo(t).MethodByName("XXX_OneofFuncs"); if (ok) {
            methods = append(methods, m);
        }
    }
    {
        var (m, ok) = reflect.PtrTo(t).MethodByName("XXX_OneofWrappers"); if (ok) {
            methods = append(methods, m);
        }
    }
    foreach (var (_, fn) in range(methods)) {
        foreach (var (_, v) in range(fn.Func.Call(slice<reflect.Value>([reflect.Zero(fn.Type.In(0))])))) {
            var (vs, ok) = v.Interface()._<slice<any>>(ᐧ); if (ok) {
                oneofWrappers = vs;
            }
        }
    }
    foreach (var (_, v) in range(oneofWrappers)) {
        var tf = reflect.TypeOf(v).Elem();
        var f = tf.Field(0);
        foreach (var (_, s) in range(strings.Split(f.Tag.Get("protobuf"), ","))) {
            if (len(s) > 0 && strings.Trim(s, "0123456789") == ""u8) {
                var (n, _) = strconv.ParseUint(s, 10, 64);
                si.oneofWrappersByType[tf] = (protowire.Number)(int32)n;
                si.oneofWrappersByNumber[((protowire.Number)(int32)n)] = tf;
                break;
            }
        }
    }

    return si;
}

internal static partial protoreflect.Message New⁔(/*this*/ ж<MessageInfo> Ꮡmi) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var m = reflect.New(mi.GoReflectType.Elem()).Interface();
    var (r, ok) = m._<protoreflect.ProtoMessage>(ᐧ); if (ok) {
        return r.ProtoReflect();
    }
    return Ꮡmi.MessageOf(m);
}
internal static protoreflect.Message Zero⁔(/*this*/ ж<MessageInfo> Ꮡmi) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    return Ꮡmi.MessageOf(reflect.Zero(mi.GoReflectType).Interface());
}
internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ ref MessageInfo mi) {
    return mi.Desc;
}
internal static partial protoreflect.EnumType Enum⁔(/*this*/ ж<MessageInfo> Ꮡmi, nint i) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    var fd = mi.Desc.Fields().Get(i);
    var evalᴛ1 = fd.Number();
    return new Export().EnumTypeOf(mi.fieldTypes[evalᴛ1]);
}
internal static protoreflect.MessageType Message⁔(/*this*/ ж<MessageInfo> Ꮡmi, nint i) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    var fd = mi.Desc.Fields().Get(i);
    switch (ᐧ) {
    case {} when fd.IsMap(): {
        var evalᴛ1 = fd.Message();
        var evalᴛ2 = fd.Number();
        return new mapEntryType(evalᴛ1, mi.fieldTypes[evalᴛ2]);
    }
    default: {
        var evalᴛ3 = fd.Number();
        return new Export().MessageTypeOf(mi.fieldTypes[evalᴛ3]);
    }}

}

partial struct mapEntryType {
    internal protoreflect.MessageDescriptor desc;
    internal any valType;
}

internal static protoreflect.Message New⁔(/*this*/ mapEntryType mt) {
    return default;
}
internal static protoreflect.Message Zero⁔(/*this*/ mapEntryType mt) {
    return default;
}
internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ mapEntryType mt) {
    return mt.desc;
}
internal static partial protoreflect.EnumType Enum⁔(/*this*/ mapEntryType mt, nint i) {
    var fd = mt.desc.Fields().Get(i);
    if (fd.Enum() == nil) {
        return default;
    }
    return new Export().EnumTypeOf(mt.valType);
}
internal static partial protoreflect.MessageType Message⁔(/*this*/ mapEntryType mt, nint i) {
    var fd = mt.desc.Fields().Get(i);
    if (fd.Message() == nil) {
        return default;
    }
    return new Export().MessageTypeOf(mt.valType);
}

} // end impl_package
