// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using bits = global::go.math.bits_package;
using os = os_package;
using reflect = reflect_package;
using sort = sort_package;
using atomic = global::go.sync.atomic_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using preg = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using piface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.math;
using global::go.sync;

partial class impl_package {

internal static readonly ж<int32> ᏑenableLazy = new StaticBox<int32>(default(int32));
internal static ref int32 enableLazy => ref ((StaticBox<int32>)ᏑenableLazy).ValueSlot;
internal static void initᴛenableLazy() { enableLazy = func([GoFunc("init.func1")] int32 () => {
    if (os.Getenv("GOPROTODEBUG") == "nolazy"u8) {
        return 0;
    }
    return 1;
})(); }

public static void EnableLazyUnmarshal(bool enable) {
    if (enable) {
        atomic.StoreInt32(ᏑenableLazy, 1);
        return;
    }
    atomic.StoreInt32(ᏑenableLazy, 0);
}

public static bool LazyEnabled() {
    return atomic.LoadInt32(ᏑenableLazy) != 0;
}

public static void UnmarshalField(any m, protowire.Number num) {
    switch (m.type()) {
    case ж<messageState> mΔ1: {
        mΔ1.messageInfo().lazyUnmarshal(mΔ1.pointer(), num);
        break;
    }
    case ж<messageReflectWrapper> mΔ1: {
        mΔ1.messageInfo().lazyUnmarshal(mΔ1.pointer(), num);
        break;
    }
    default: {
        var mΔ1 = m;
        throw panic(fmt.Sprintf("unsupported wrapper type %T"u8, mΔ1));
        break;
    }}
}

internal static void lazyUnmarshal⁔(/*this*/ ref MessageInfo mi, pointer p, protowire.Number num) {
    ж<coderFieldInfo> f = default;
    if ((nint)num < len(mi.denseCoderFields)) {
        f = mi.denseCoderFields[num];
    } else {
        f = mi.coderFields[num];
    }
    if (f == nil) {
        throw panic(fmt.Sprintf("lazyUnmarshal: field info for %v.%v"u8, mi.Desc.FullName(), num));
    }
    var lazy = p.Apply(mi.lazyOffset).LazyInfoPtr().ValueSlot;
    var (start, end, found, _, multipleEntries) = lazy.FindFieldInProto((uint32)num);
    if (!found && multipleEntries == nil) {
        throw panic(fmt.Sprintf("lazyUnmarshal: can't find field data for %v.%v"u8, mi.Desc.FullName(), num));
    }
    var fp = pointerOfValue(reflect.New(f.ft));
    if (multipleEntries != nil) {
        foreach (var (_, entry) in range(multipleEntries)) {
            mi.unmarshalField(lazy.Buffer().slice((nint)(entry.Start), (nint)(entry.End)), fp, f, lazy, lazy.UnmarshalFlags());
        }
    } else {
        mi.unmarshalField(lazy.Buffer().slice((nint)(start), (nint)(end)), fp, f, lazy, lazy.UnmarshalFlags());
    }
    p.Apply(f.offset).AtomicSetPointerIfNil(fp.Elem());
}

internal static error unmarshalField⁔(/*this*/ ref MessageInfo mi, slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, ж<protolazy.XXX_lazyUnmarshalInfo> lazyInfo, protoifaceꓸUnmarshalInputFlags flags) {
    ref var f = ref Ꮡf.DerefOrNull();

    var opts = lazyUnmarshalOptions;
    opts.flags |= (protoifaceꓸUnmarshalInputFlags)(flags);
    while (len(b) > 0) {
        uint64 tag = default;
        if (b[0] < 0x80) {
            tag = (uint64)b[0];
            b = b[1..];
        } else if (len(b) >= 2 && b[1] < 128) {
            tag = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
            b = b[2..];
        } else {
            nint nΔ1 = default;
            (tag, nΔ1) = protowire.ConsumeVarint(b);
            if (nΔ1 < 0) {
                return errors.New("invalid wire data");
            }
            b = b.slice(nΔ1);
        }
        protowire.Number num = default;
        var nΔ2 = tag >> 3; if (nΔ2 < (uint64)protowire.MinValidNumber || nΔ2 > (uint64)protowire.MaxValidNumber) {
            return errors.New("invalid wire data");
        } else {
            num = (protowire.Number)(int32)nΔ2;
        }
        var wtyp = (protowire.Type)(int8)((tag & 7));
        if (num == f.num) {
            var (o, err) = f.funcs.unmarshal(b, p, wtyp, Ꮡf, opts);
            if (err == nil) {
                b = b.slice(o.n);
                continue;
            }
            if (!AreEqual(err, errUnknown)) {
                return err;
            }
        }
        nint n = protowire.ConsumeFieldValue(num, wtyp, b);
        if (n < 0) {
            return errors.New("invalid wire data");
        }
        b = b.slice(n);
    }
    return default;
}

internal static (unmarshalOutput @out, ValidationStatus) skipField⁔(/*this*/ ref MessageInfo mi, slice<byte> b, ж<coderFieldInfo> Ꮡf, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var fmi = f.validation.mi;
    if (fmi == nil) {
        var fd = mi.Desc.Fields().ByNumber(f.num);
        if (fd == nil) {
            return (@out, ValidationUnknown);
        }
        protoreflect.FullName messageName = fd.Message().FullName();
        var (messageType, err) = preg.GlobalTypes.FindMessageByName(messageName);
        if (err != nil) {
            return (@out, ValidationUnknown);
        }
        bool ok = default;
        (fmi, ok) = messageType._<ж<MessageInfo>>(ᐧ);
        if (!ok) {
            return (@out, ValidationUnknown);
        }
    }
    fmi.init();
    switch (f.validation.typ) {
    case var ᴛ when ᴛ == validationTypeMessage: {
        if (wtyp != protowire.BytesType) {
            return (@out, ValidationWrongWireType);
        }
        var (v, n) = protowire.ConsumeBytes(b);
        if (n < 0) {
            return (@out, ValidationInvalid);
        }
        var (outΔ2, st) = fmi.validate(v, 0, opts);
        outΔ2.n = n;
        return (outΔ2, st);
    }
    case var ᴛ when ᴛ == validationTypeGroup: {
        if (wtyp != protowire.StartGroupType) {
            return (@out, ValidationWrongWireType);
        }
        var (outΔ3, st) = fmi.validate(b, f.num, opts);
        return (outΔ3, st);
    }
    default: {
        return (@out, ValidationUnknown);
    }}

}

internal partial struct unmarshalPointerLazy_lazyAction /*num:uint8*/;

internal static (unmarshalOutput @out, error err) unmarshalPointerLazy⁔(/*this*/ ref MessageInfo mi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var initialized = true;
    uint64 requiredMask = default;
    ж<ж<protolazy.XXX_lazyUnmarshalInfo>> lazy = default;
    presence presence = default;
    slice<protolazy.IndexEntry> lazyIndex = default;
    protowire.Number lastNum = default;
    var outOfOrder = false;
    var lazyDecode = false;
    presence = p.Apply(mi.presenceOffset).PresenceInfo();
    lazy = p.Apply(mi.lazyOffset).LazyInfoPtr();
    if (!presence.AnyPresent(mi.presenceSize)) {
        if (opts.CanBeLazy()) {
            lazyDecode = true;
            if (lazy.ValueSlot == nil) {
                global::go.golib.HeaderStore.StoreSlot(lazy, Ꮡ(new protolazy.XXX_lazyUnmarshalInfo()));
            }
            (lazy.ValueSlot).SetUnmarshalFlags(opts.flags);
            if (!opts.AliasBuffer()) {
                b = appendꓸꓸꓸ(slice<byte>([]), b);
                opts.flags |= (protoifaceꓸUnmarshalInputFlags)(piface.UnmarshalAliasBuffer);
            }
            (lazy.ValueSlot).SetBuffer(b);
        }
    }
    unmarshalPointerLazy_lazyAction lazyValidateOnly = /* iota */ 0;
    unmarshalPointerLazy_lazyAction lazyUnmarshalNow = 1;
    unmarshalPointerLazy_lazyAction lazyUnmarshalLater = 2;
    map<ж<coderFieldInfo>, unmarshalPointerLazy_lazyAction> lazyFields = default;
    ж<map<int32, ExtensionField>> exts = default;
    nint start = len(b);
    nint pos = 0;
    while (len(b) > 0) {
        uint64 tag = default;
        if (b[0] < 0x80) {
            tag = (uint64)b[0];
            b = b[1..];
        } else if (len(b) >= 2 && b[1] < 128) {
            tag = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
            b = b[2..];
        } else {
            nint nΔ1 = default;
            (tag, nΔ1) = protowire.ConsumeVarint(b);
            if (nΔ1 < 0) {
                return (@out, errDecode);
            }
            b = b.slice(nΔ1);
        }
        protowire.Number num = default;
        var nΔ2 = tag >> 3; if (nΔ2 < (uint64)protowire.MinValidNumber || nΔ2 > (uint64)protowire.MaxValidNumber) {
            return (@out, errors.New("invalid field number"));
        } else {
            num = (protowire.Number)(int32)nΔ2;
        }
        var wtyp = (protowire.Type)(int8)((tag & 7));

        if (wtyp == protowire.EndGroupType) {
            if (num != groupTag) {
                return (@out, errors.New("mismatching end group marker"));
            }
            groupTag = 0;
            break;
        }

        ж<coderFieldInfo> f = default;
        if ((nint)num < len(mi.denseCoderFields)) {
            f = mi.denseCoderFields[num];
        } else {
            f = mi.coderFields[num];
        }
        nint n = default;
        var errΔ1 = errUnknown;
        var discardUnknown = false;
Field:
        switch (ᐧ) {
        case {} when f != nil: {
            if (f.funcs.unmarshal == nil) {
                break;
            }
            if (f.isLazy && lazyDecode) {
                switch (ᐧ) {
                case {} when lazyFields == nil || lazyFields[f] == lazyValidateOnly: {
                    var (oΔ2, valid) = mi.skipField(b, f, wtyp, opts);
                    switch (valid) {
                    case var ᴛ when ᴛ == ValidationValid: {
                        errΔ1 = default;
                        presence.SetPresentUnatomic(f.presenceIndex, mi.presenceSize);
                        requiredMask |= (uint64)(f.validation.requiredBit);
                        if (!oΔ2.initialized) {
                            initialized = false;
                        }
                        n = oΔ2.n;
                        goto break_Field;
                        break;
                    }
                    case var ᴛ when ᴛ == ValidationInvalid: {
                        return (@out, errors.New("invalid proto wire format"));
                    }
                    case var ᴛ when ᴛ == ValidationWrongWireType: {
                        goto break_Field;
                        break;
                    }
                    case var ᴛ when ᴛ == ValidationUnknown: {
                        if (lazyFields == nil) {
                            lazyFields = new map<ж<coderFieldInfo>, unmarshalPointerLazy_lazyAction>();
                        }
                        if (presence.Present(f.presenceIndex)) {
                            presence.ClearPresent(f.presenceIndex);
                            lazyFields[f] = lazyUnmarshalLater;
                            discardUnknown = true;
                            goto break_Field;
                        } else {
                            lazyFields[f] = lazyUnmarshalNow;
                        }
                        break;
                    }}

                    break;
                }
                case {} when lazyFields[f] == lazyUnmarshalLater: {
                    discardUnknown = true;
                    goto break_Field;
                    break;
                }
                default: {
                    break;
                }}

            }
            if (f.isLazy && !lazyDecode && presence.Present(f.presenceIndex)) {
                if (p.Apply(f.offset).AtomicGetPointer().IsNil()) {
                    mi.lazyUnmarshal(p, f.num);
                }
            }
            unmarshalOutput o = default;
            var evalᴛ1 = p.Apply(f.offset);
            (o, errΔ1) = f.funcs.unmarshal(b, evalᴛ1, wtyp, f, opts);
            n = o.n;
            if (errΔ1 != nil) {
                break;
            }
            requiredMask |= (uint64)(f.validation.requiredBit);
            if (f.funcs.isInit != nil && !o.initialized) {
                initialized = false;
            }
            if (f.presenceIndex != noPresence) {
                presence.SetPresentUnatomic(f.presenceIndex, mi.presenceSize);
            }
            break;
        }
        default: {
            if (exts == nil && mi.extensionOffset.IsValid()) {
                exts = p.Apply(mi.extensionOffset).Extensions();
                if (exts.ValueSlot == nil) {
                    exts.ValueSlot = new map<int32, ExtensionField>();
                }
            }
            if (exts == nil) {
                break;
            }
            unmarshalOutput o = default;
            (o, errΔ1) = mi.unmarshalExtension(b, num, wtyp, exts.ValueSlot, opts);
            if (errΔ1 != nil) {
                break;
            }
            n = o.n;
            if (!o.initialized) {
                initialized = false;
            }
            break;
        }}

        break_Field:;
        if (errΔ1 != nil) {
            if (!AreEqual(errΔ1, errUnknown)) {
                return (@out, errΔ1);
            }
            n = protowire.ConsumeFieldValue(num, wtyp, b);
            if (n < 0) {
                return (@out, errDecode);
            }
            if (!discardUnknown && !opts.DiscardUnknown() && mi.unknownOffset.IsValid()) {
                var u = mi.mutableUnknownBytes(p);
                u.ValueSlot = protowire.AppendTag(u.ValueSlot, num, wtyp);
                u.ValueSlot = appendꓸꓸꓸ(u.ValueSlot, b.slice(0, n));
            }
        }
        b = b.slice(n);
        nint end = start - len(b);
        if (lazyDecode && f != nil && f.isLazy) {
            if (num != lastNum) {
                lazyIndex = append(lazyIndex, new protolazy.IndexEntry(
                    FieldNum: (uint32)num,
                    Start: (uint32)pos,
                    End: (uint32)end
                ));
            } else {
                nint i = len(lazyIndex) - 1;
                lazyIndex[i].End = (uint32)end;
                lazyIndex[i].MultipleContiguous = true;
            }
        }
        if (num < lastNum) {
            outOfOrder = true;
        }
        pos = end;
        lastNum = num;
    }
    if (groupTag != 0) {
        return (@out, errors.New("missing end group marker"));
    }
    if (lazyFields != nil) {
        foreach (var (f, action) in lazyFields) {
            if (action != lazyUnmarshalLater) {
                continue;
            }
            initialized = false;
            if (lazy.ValueSlot == nil) {
                global::go.golib.HeaderStore.StoreSlot(lazy, Ꮡ(new protolazy.XXX_lazyUnmarshalInfo()));
            }
            var errΔ2 = mi.unmarshalField((lazy.ValueSlot).Buffer(), p.Apply(f.offset), f, lazy.ValueSlot, opts.flags); if (errΔ2 != nil) {
                return (@out, errΔ2);
            }
            presence.SetPresentUnatomic(f.presenceIndex, mi.presenceSize);
        }
    }
    if (lazyDecode) {
        if (outOfOrder) {
            var lazyIndexʗ1 = lazyIndex;
            sort.Slice(lazyIndex, [GoFunc("(*MessageInfo).unmarshalPointerLazy.func1")] (nint i, nint j) => lazyIndexʗ1[i].FieldNum < lazyIndexʗ1[j].FieldNum || (lazyIndexʗ1[i].FieldNum == lazyIndexʗ1[j].FieldNum && lazyIndexʗ1[i].Start < lazyIndexʗ1[j].Start));
        }
        if (lazy.ValueSlot == nil) {
            global::go.golib.HeaderStore.StoreSlot(lazy, Ꮡ(new protolazy.XXX_lazyUnmarshalInfo()));
        }

        (lazy.ValueSlot).SetIndex(lazyIndex);
    }
    if (mi.numRequiredFields > 0 && bits.OnesCount64(requiredMask) != (nint)mi.numRequiredFields) {
        initialized = false;
    }
    if (initialized) {
        @out.initialized = true;
    }
    @out.n = start - len(b);
    return (@out, default);
}

} // end impl_package
