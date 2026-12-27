// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using ptag = global::go.google.golang.org.protobuf.@internal.encoding.tag_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

internal static partial protoreflect.Message legacyWrapMessage(reflect.Value v) {
    var t = v.Type();
    if (t.Kind() != reflect.Ptr || t.Elem().Kind() != reflect.Struct) {
        return new aberrantMessage(v: v);
    }
    var mt = legacyLoadMessageInfo(t, ""u8);
    return mt.MessageOf(v.Interface());
}

internal static partial protoreflect.MessageType legacyLoadMessageType(reflect.Type t, protoreflect.FullName name) {
    if (t.Kind() != reflect.Ptr || t.Elem().Kind() != reflect.Struct) {
        return new aberrantMessageType(t);
    }
    return new MessageInfoжMessageType(legacyLoadMessageInfo(t, name));
}

internal static readonly ж<sync.Map> ᏑlegacyMessageTypeCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map legacyMessageTypeCache => ref ((StaticBox<sync.Map>)ᏑlegacyMessageTypeCache).ValueSlot;

internal static ж<MessageInfo> legacyLoadMessageInfo(reflect.Type t, protoreflect.FullName name) {
    {
        var (mt, ok) = ᏑlegacyMessageTypeCache.Load(t); if (ok) {
            return mt._<ж<MessageInfo>>();
        }
    }

    var mi = Ꮡ(new MessageInfo(
        Desc: legacyLoadMessageDesc(t, name),
        GoReflectType: t
    ));

    bool hasMarshal = default, hasUnmarshal = default;
    var v = reflect.Zero(t).Interface();
    (_, hasMarshal) = v._<legacyMarshaler>(ᐧ); if (hasMarshal) {
        mi.methods.Marshal = legacyMarshal;

        mi.methods.Flags |= (protoifaceꓸSupportFlags)(protoiface.SupportMarshalDeterministic);
    }
    (_, hasUnmarshal) = v._<legacyUnmarshaler>(ᐧ); if (hasUnmarshal) {
        mi.methods.Unmarshal = legacyUnmarshal;
    }
    var (_, hasMerge) = v._<legacyMerger>(ᐧ); if (hasMerge || (hasMarshal && hasUnmarshal)) {
        mi.methods.Merge = legacyMerge;
    }

    {
        var (miΔ1, ok) = ᏑlegacyMessageTypeCache.LoadOrStore(t, mi.OrTypedNil()); if (ok) {
            return miΔ1._<ж<MessageInfo>>();
        }
    }
    return mi;
}

internal static readonly ж<sync.Map> ᏑlegacyMessageDescCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map legacyMessageDescCache => ref ((StaticBox<sync.Map>)ᏑlegacyMessageDescCache).ValueSlot;

public static protoreflect.MessageDescriptor LegacyLoadMessageDesc(reflect.Type t) {
    return legacyLoadMessageDesc(t, ""u8);
}
internal static protoreflect.MessageDescriptor legacyLoadMessageDesc(reflect.Type t, protoreflect.FullName name) {
    var (mi, okΔ1) = ᏑlegacyMessageDescCache.Load(t); if (okΔ1) {
        return mi._<protoreflect.MessageDescriptor>();
    }

    var mv = reflect.Zero(t).Interface();
    var (_, okΔ2) = mv._<protoreflect.ProtoMessage>(ᐧ); if (okΔ2) {
        throw panic(fmt.Sprintf("%v already implements proto.Message"u8, t));
    }
    var (mdV1, ok) = mv._<messageV1>(ᐧ);
    if (!ok) {
        return aberrantLoadMessageDesc(t, name);
    }

    var mdV1ʗ1 = mdV1;
    var (b, idxs) = func([GoFunc("legacyLoadMessageDesc.func1")] (slice<byte>, slice<nint>) () => { GoFrame ᒐ = default; try {
        defer([GoFunc("legacyLoadMessageDesc.func1.1")] () => {
            recover();
        }, ref ᒐ);
        return mdV1ʗ1.Descriptor();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
    if (b == nil) {
        return aberrantLoadMessageDesc(t, name);
    }

    if (t.Elem().Kind() == reflect.Struct) {
        nint nfield = t.Elem().NumField(); if (nfield > 0) {
            var hasProtoField = false;
            for (nint i = 0; i < nfield; i++) {
                var f = t.Elem().Field(i);
                if (f.Tag.Get("protobuf") != ""u8 || f.Tag.Get("protobuf_oneof") != ""u8 || strings.HasPrefix(f.Name, "XXX_")) {
                    hasProtoField = true;
                    break;
                }
            }
            if (!hasProtoField) {
                return aberrantLoadMessageDesc(t, name);
            }
        }
    }

    var md = legacyLoadFileDesc(b).Messages().Get(idxs[0]);
    foreach (var (_, i) in range(idxs[1..])) {
        md = md.Messages().Get(i);
    }
    if (name != ""u8 && md.FullName() != name) {
        throw panic(fmt.Sprintf("mismatching message name: got %v, want %v"u8, md.FullName(), name));
    }
    var (mdΔ1, okΔ3) = ᏑlegacyMessageDescCache.LoadOrStore(t, md); if (okΔ3) {
        return mdΔ1._<protoreflect.MessageDescriptor>();
    }
    return md;
}

internal static readonly ж<sync.Mutex> ᏑaberrantMessageDescLock = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex aberrantMessageDescLock => ref ((StaticBox<sync.Mutex>)ᏑaberrantMessageDescLock).ValueSlot;
internal static map<reflect.Type, protoreflect.MessageDescriptor> aberrantMessageDescCache;

internal static protoreflect.MessageDescriptor aberrantLoadMessageDesc(reflect.Type t, protoreflect.FullName name) { GoFrame ᒐ = default; try {
    ᏑaberrantMessageDescLock.Lock();
    defer(ᏑaberrantMessageDescLock.Unlock, ref ᒐ);
    if (aberrantMessageDescCache == nil) {
        aberrantMessageDescCache = new map<reflect.Type, protoreflect.MessageDescriptor>();
    }
    return aberrantLoadMessageDescReentrant(t, name);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }
internal static protoreflect.MessageDescriptor aberrantLoadMessageDescReentrant(reflect.Type t, protoreflect.FullName name) {
    if (aberrantMessageDescCache[t, ꟷ] is (var mdΔ1, true)) {
        return mdΔ1;
    }

    var md = Ꮡ(new filedesc.Message(L2: @new<filedesc.MessageL2>()));
    md.L0.FullName = aberrantDeriveMessageName(t, name);
    md.L0.ParentFile = filedesc.SurrogateProto2;
    aberrantMessageDescCache[t] = new filedesc.MessageжMessageDescriptor(md);

    if (t.Kind() != reflect.Ptr || t.Elem().Kind() != reflect.Struct) {
        return new filedesc.MessageжMessageDescriptor(md);
    }

    for (nint i = 0; i < t.Elem().NumField(); i++) {
        var f = t.Elem().Field(i);
        @string tag = f.Tag.Get("protobuf"); if (tag != ""u8) {
            switch (f.Type.Kind()) {
            case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.String: {
                md.L0.ParentFile = filedesc.SurrogateProto3;
                break;
            }}

            foreach (var (_, s) in range(strings.Split(tag, ","))) {
                if (s == "proto3"u8) {
                    md.L0.ParentFile = filedesc.SurrogateProto3;
                }
            }
        }
    }

    md.L1.EditionFeatures = md.L0.ParentFile.L1.EditionFeatures;
    slice<reflect.Type> oneofWrappers = default;
    var methods = new slice<reflect.Method>(0, () => new(), 2);
    {
        var (m, ok) = t.MethodByName("XXX_OneofFuncs"); if (ok) {
            methods = append(methods, m);
        }
    }
    {
        var (m, ok) = t.MethodByName("XXX_OneofWrappers"); if (ok) {
            methods = append(methods, m);
        }
    }
    foreach (var (_, fn) in range(methods)) {
        foreach (var (_, v) in range(fn.Func.Call(slice<reflect.Value>([reflect.Zero(fn.Type.In(0))])))) {
            var (vs, ok) = v.Interface()._<slice<any>>(ᐧ); if (ok) {
                foreach (var (_, vΔ1) in range(vs)) {
                    oneofWrappers = append(oneofWrappers, reflect.TypeOf(vΔ1));
                }
            }
        }
    }

    {
        var (fn, ok) = t.MethodByName("ExtensionRangeArray"); if (ok) {
            var vs = fn.Func.Call(slice<reflect.Value>([reflect.Zero(fn.Type.In(0))]))[0];
            for (nint i = 0; i < vs.Len(); i++) {
                var v = vs.Index(i);
                var evalᴛ1 = v.FieldByName("Start");
                var evalᴛ2 = evalᴛ1.Int();
                var evalᴛ3 = v.FieldByName("End");
                var evalᴛ4 = evalᴛ3.Int();
                md.L2.ExtensionRanges.List = append(md.L2.ExtensionRanges.List, array<protowire.Number>([
                    (protowire.Number)(int32)evalᴛ2,
                    (protowire.Number)(int32)(evalᴛ4 + 1)
                ]));
                md.L2.ExtensionRangeOptions = append(md.L2.ExtensionRangeOptions, (Func<protoreflect.ProtoMessage>)(default));
            }
        }
    }

    for (nint i = 0; i < t.Elem().NumField(); i++) {
        var f = t.Elem().Field(i);
        {
            @string tag = f.Tag.Get("protobuf"); if (tag != ""u8) {
                @string tagKey = f.Tag.Get("protobuf_key");
                @string tagVal = f.Tag.Get("protobuf_val");
                aberrantAppendField(md, f.Type, tag, tagKey, tagVal);
            }
        }
        {
            @string tag = f.Tag.Get("protobuf_oneof"); if (tag != ""u8) {
                nint n = len(md.L2.Oneofs.List);
                md.L2.Oneofs.List = append(md.L2.Oneofs.List, new filedesc.Oneof());
                var od = Ꮡ(md.L2.Oneofs.List, n);
                od.L0.FullName = md.of(filedesc.Message.ᏑBase).FullName().Append((protoreflect.Name)tag);
                od.L0.ParentFile = md.L0.ParentFile;
                od.L1.EditionFeatures = md.L1.EditionFeatures;
                od.L0.Parent = new filedesc.MessageжDescriptor(md);
                od.L0.Index = n;

                foreach (var (_, tΔ1) in range(oneofWrappers)) {
                    if (tΔ1.Implements(f.Type)) {
                        var fΔ1 = tΔ1.Elem().Field(0);
                        @string tagΔ1 = fΔ1.Tag.Get("protobuf"); if (tagΔ1 != ""u8) {
                            aberrantAppendField(md, fΔ1.Type, tagΔ1, "", "");
                            var fd = Ꮡ(md.L2.Fields.List, len(md.L2.Fields.List) - 1);
                            fd.L1.ContainingOneof = new filedesc.OneofжOneofDescriptor(od);
                            fd.L1.EditionFeatures = od.L1.EditionFeatures;
                            od.L1.Fields.List = append(od.L1.Fields.List, (protoreflect.FieldDescriptor)(new filedesc.FieldжFieldDescriptor(fd)));
                        }
                    }
                }
            }
        }
    }

    return new filedesc.MessageжMessageDescriptor(md);
}

internal partial interface aberrantDeriveMessageName_type /*dyn*/ {
    @string XXX_MessageName();
}

internal static protoreflect.FullName aberrantDeriveMessageName(reflect.Type t, protoreflect.FullName name) {
    if (name.IsValid()) {
        return name;
    }
    func([GoFunc("aberrantDeriveMessageName.func1")] () => { GoFrame ᒐ = default; try {
        defer([GoFunc("aberrantDeriveMessageName.func1.1")] () => {
            recover();
        }, ref ᒐ);
        var (m, ok) = reflect.Zero(t).Interface()._<aberrantDeriveMessageName_type>(ᐧ); if (ok) {
            name = (protoreflect.FullName)m.XXX_MessageName();
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();
    if (name.IsValid()) {
        return name;
    }
    if (t.Kind() == reflect.Ptr) {
        t = t.Elem();
    }
    return AberrantDeriveFullName(t);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly @string packedˢ = "packed"u8;
internal static readonly @string mapEntryˢ = "map_entry"u8;

internal static void aberrantAppendField(ж<filedesc.Message> Ꮡmd, reflect.Type goType, @string tag, @string tagKey, @string tagVal) {
    ref var md = ref Ꮡmd.DerefOrNull();

    var t = goType;
    var isOptional = t.Kind() == reflect.Ptr && t.Elem().Kind() != reflect.Struct;
    var isRepeated = t.Kind() == reflect.Slice && t.Elem().Kind() != reflect.Uint8;
    if (isOptional || isRepeated) {
        t = t.Elem();
    }
    var fd = ptag.Unmarshal(tag, t, new placeholderEnumValues())._<ж<filedesc.Field>>();

    nint n = len(md.L2.Fields.List);
    md.L2.Fields.List = append(md.L2.Fields.List, fd.Value);
    fd = Ꮡ(md.L2.Fields.List, n);
    var evalᴛ1 = Ꮡmd.of(filedesc.Message.ᏑBase).FullName();
    var evalᴛ2 = fd.of(filedesc.Field.ᏑBase).Name();
    var evalᴛ3 = evalᴛ1.Append(evalᴛ2);
    fd.L0.FullName = evalᴛ3;
    fd.L0.ParentFile = md.L0.ParentFile;
    fd.L0.Parent = new filedesc.MessageжDescriptor(Ꮡmd);
    fd.L0.Index = n;

    if (fd.L1.EditionFeatures.IsPacked) {
        var fdʗ1 = fd;
        fd.L1.Options = [GoFunc("aberrantAppendField.func1")] () => {
            var opts = descopts.Field.ProtoReflect().New();
            if (fdʗ1.L1.EditionFeatures.IsPacked) {
                opts.Set(opts.Descriptor().Fields().ByName(packedˢ), protoreflect.ValueOfBool(fdʗ1.L1.EditionFeatures.IsPacked));
            }
            return opts.Interface();
        };
    }

    if (fd.Enum() == nil && fd.Kind() == protoreflect.EnumKind) {
        var switchᴛ1 = reflect.Zero(t).Interface();
        switch (switchᴛ1.type()) {
        case {} Δv when Δv._<protoreflect.Enum>(out var v): {
            var evalᴛ4 = v.Descriptor();
            fd.L1.Enum = evalᴛ4;
            break;
        }
        default: {
            var v = switchᴛ1;
            var evalᴛ5 = LegacyLoadEnumDesc(t);
            fd.L1.Enum = evalᴛ5;
            break;
        }}
    }
    if (fd.Message() == nil && (fd.Kind() == protoreflect.MessageKind || fd.Kind() == protoreflect.GroupKind)) {
        var switchᴛ2 = reflect.Zero(t).Interface();
        switch (switchᴛ2.type()) {
        case {} Δv when Δv._<protoreflect.ProtoMessage>(out var v): {
            var evalᴛ6 = v.ProtoReflect();
            var evalᴛ7 = evalᴛ6.Descriptor();
            fd.L1.Message = evalᴛ7;
            break;
        }
        case {} Δv when Δv._<messageV1>(out var v): {
            var evalᴛ8 = LegacyLoadMessageDesc(t);
            fd.L1.Message = evalᴛ8;
            break;
        }
        default: {
            var v = switchᴛ2;
            if (t.Kind() == reflect.Map) {
                nint nΔ1 = len(md.L1.Messages.List);
                md.L1.Messages.List = append(md.L1.Messages.List, new filedesc.Message(L2: @new<filedesc.MessageL2>()));
                var md2 = Ꮡ(md.L1.Messages.List, nΔ1);
                md2.L0.FullName = Ꮡmd.of(filedesc.Message.ᏑBase).FullName().Append((protoreflect.Name)strs.MapEntryName((@string)fd.of(filedesc.Field.ᏑBase).Name()));
                md2.L0.ParentFile = md.L0.ParentFile;
                md2.L0.Parent = new filedesc.MessageжDescriptor(Ꮡmd);
                md2.L0.Index = nΔ1;
                md2.L1.EditionFeatures = md.L1.EditionFeatures;

                md2.L1.IsMapEntry = true;
                md2.L2.Options = [GoFunc("aberrantAppendField.func2")] () => {
                    var opts = descopts.Message.ProtoReflect().New();
                    opts.Set(opts.Descriptor().Fields().ByName(mapEntryˢ), protoreflect.ValueOfBool(true));
                    return opts.Interface();
                };

                aberrantAppendField(md2, t.Key(), tagKey, "", "");
                aberrantAppendField(md2, t.Elem(), tagVal, "", "");

                fd.L1.Message = new filedesc.MessageжMessageDescriptor(md2);
                break;
            }
            var evalᴛ9 = aberrantLoadMessageDescReentrant(t, ""u8);
            fd.L1.Message = evalᴛ9;
            break;
        }}
    }
}

partial struct placeholderEnumValues {
    /*embed*/ public global::go.google.golang.org.protobuf.reflect.protoreflect_package.EnumValueDescriptors EnumValueDescriptors;
}

internal static protoreflect.EnumValueDescriptor ByNumber⁔(/*this*/ placeholderEnumValues _, protoreflect.EnumNumber n) {
    return ((filedesc.PlaceholderEnumValue)(@string)((protoreflect.FullName)fmt.Sprintf("UNKNOWN_%d"u8, n)));
}

partial interface legacyMarshaler {
    (slice<byte>, error) Marshal();
}

partial interface legacyUnmarshaler {
    error Unmarshal(slice<byte> _);
}

partial interface legacyMerger {
    void Merge(protoiface.MessageV1 _);
}

internal static ж<protoifaceꓸMethods> aberrantProtoMethods = Ꮡ(new protoifaceꓸMethods(
    Marshal: legacyMarshal,
    Unmarshal: legacyUnmarshal,
    Merge: legacyMerge,

    Flags: protoiface.SupportMarshalDeterministic
));

internal static partial (protoifaceꓸMarshalOutput, error) legacyMarshal(protoifaceꓸMarshalInput @in) {
    var v = @in.Message._<unwrapper>().protoUnwrap();
    var (marshaler, ok) = v._<legacyMarshaler>(ᐧ);
    if (!ok) {
        return (new protoifaceꓸMarshalOutput(), errors.New("%T does not implement Marshal", v));
    }
    var (@out, err) = marshaler.Marshal();
    if (@in.Buf != nil) {
        @out = appendꓸꓸꓸ(@in.Buf, @out);
    }
    return (new protoifaceꓸMarshalOutput(
        Buf: @out
    ), err);
}

internal static partial (protoifaceꓸUnmarshalOutput, error) legacyUnmarshal(protoifaceꓸUnmarshalInput @in) {
    var v = @in.Message._<unwrapper>().protoUnwrap();
    var (unmarshaler, ok) = v._<legacyUnmarshaler>(ᐧ);
    if (!ok) {
        return (new protoifaceꓸUnmarshalOutput(), errors.New("%T does not implement Unmarshal", v));
    }
    return (new protoifaceꓸUnmarshalOutput(), unmarshaler.Unmarshal(@in.Buf));
}

internal static partial protoifaceꓸMergeOutput legacyMerge(protoifaceꓸMergeInput @in) {
    var dstv = @in.Destination._<unwrapper>().protoUnwrap();
    var (merger, ok) = dstv._<legacyMerger>(ᐧ);
    if (ok) {
        merger.Merge(new Export().ProtoMessageV1Of(@in.Source));
        return new protoifaceꓸMergeOutput(Flags: protoiface.MergeComplete);
    }

    var srcv = @in.Source._<unwrapper>().protoUnwrap();
    (var marshaler, ok) = srcv._<legacyMarshaler>(ᐧ);
    if (!ok) {
        return new protoifaceꓸMergeOutput();
    }
    dstv = @in.Destination._<unwrapper>().protoUnwrap();
    (var unmarshaler, ok) = dstv._<legacyUnmarshaler>(ᐧ);
    if (!ok) {
        return new protoifaceꓸMergeOutput();
    }
    if (!@in.Source.IsValid()) {
        return new protoifaceꓸMergeOutput(Flags: protoiface.MergeComplete);
    }
    var (b, err) = marshaler.Marshal();
    if (err != nil) {
        return new protoifaceꓸMergeOutput();
    }
    err = unmarshaler.Unmarshal(b);
    if (err != nil) {
        return new protoifaceꓸMergeOutput();
    }
    return new protoifaceꓸMergeOutput(Flags: protoiface.MergeComplete);
}

partial struct aberrantMessageType {
    internal reflect.Type t;
}

internal static partial protoreflect.Message New⁔(/*this*/ aberrantMessageType mt) {
    if (mt.t.Kind() == reflect.Ptr) {
        return new aberrantMessage(reflect.New(mt.t.Elem()));
    }
    return new aberrantMessage(reflect.Zero(mt.t));
}
internal static protoreflect.Message Zero⁔(/*this*/ aberrantMessageType mt) {
    return new aberrantMessage(reflect.Zero(mt.t));
}
internal static reflect.Type ΔGoType⁔(/*this*/ aberrantMessageType mt) {
    return mt.t;
}
internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ aberrantMessageType mt) {
    return LegacyLoadMessageDesc(mt.t);
}

partial struct aberrantMessage {
    internal reflect.Value v;
}

internal partial interface Reset_type /*dyn*/ {
    void Reset();
}

internal static partial void Reset⁔(/*this*/ aberrantMessage m) {
    var (mr, ok) = m.v.Interface()._<Reset_type>(ᐧ); if (ok) {
        mr.Reset();
        return;
    }
    if (m.v.Kind() == reflect.Ptr && !m.v.IsNil()) {
        m.v.Elem().Set(reflect.Zero(m.v.Type().Elem()));
    }
}

internal static protoreflect.Message ProtoReflect⁔(/*this*/ aberrantMessage m) {
    return m;
}

internal static protoreflect.MessageDescriptor Descriptor⁔(/*this*/ aberrantMessage m) {
    return LegacyLoadMessageDesc(m.v.Type());
}
internal static protoreflect.MessageType Type⁔(/*this*/ aberrantMessage m) {
    return new aberrantMessageType(m.v.Type());
}
internal static partial protoreflect.Message New⁔(/*this*/ aberrantMessage m) {
    if (m.v.Type().Kind() == reflect.Ptr) {
        return new aberrantMessage(reflect.New(m.v.Type().Elem()));
    }
    return new aberrantMessage(reflect.Zero(m.v.Type()));
}
internal static protoreflect.ProtoMessage Interface⁔(/*this*/ aberrantMessage m) {
    return m;
}
internal static void Range⁔(/*this*/ aberrantMessage m, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) {
    return;
}
internal static bool Has⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor _) {
    return false;
}
internal static partial void Clear⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor _) {
    throw panic("invalid Message.Clear on " + ((@string)m.Descriptor().FullName()));
}
internal static partial protoreflect.Value Get⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor fd) {
    if (fd.Default().IsValid()) {
        return fd.Default();
    }
    throw panic("invalid Message.Get on " + ((@string)m.Descriptor().FullName()));
}
internal static partial void Set⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor _Δp1, protoreflect.Value _Δp2) {
    throw panic("invalid Message.Set on " + ((@string)m.Descriptor().FullName()));
}
internal static partial protoreflect.Value Mutable⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor _) {
    throw panic("invalid Message.Mutable on " + ((@string)m.Descriptor().FullName()));
}
internal static partial protoreflect.Value NewField⁔(/*this*/ aberrantMessage m, protoreflect.FieldDescriptor _) {
    throw panic("invalid Message.NewField on " + ((@string)m.Descriptor().FullName()));
}
internal static partial protoreflect.FieldDescriptor WhichOneof⁔(/*this*/ aberrantMessage m, protoreflect.OneofDescriptor _) {
    throw panic("invalid Message.WhichOneof descriptor on " + ((@string)m.Descriptor().FullName()));
}
internal static protoreflect.RawFields GetUnknown⁔(/*this*/ aberrantMessage m) {
    return default;
}
internal static void SetUnknown⁔(/*this*/ aberrantMessage m, protoreflect.RawFields _) {
}
internal static bool IsValid⁔(/*this*/ aberrantMessage m) {
    if (m.v.Kind() == reflect.Ptr) {
        return !m.v.IsNil();
    }
    return false;
}
internal static ж<protoifaceꓸMethods> ProtoMethods⁔(/*this*/ aberrantMessage m) {
    return aberrantProtoMethods;
}
internal static any protoUnwrap⁔(/*this*/ aberrantMessage m) {
    return m.v.Interface();
}

} // end impl_package
