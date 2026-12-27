// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using sync = sync_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

internal static (protoifaceꓸCheckInitializedOutput, error) checkInitialized⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoifaceꓸCheckInitializedInput @in) {
    pointer p = default;
    var (ms, ok) = @in.Message._<ж<messageState>>(ᐧ); if (ok) {
        p = ms.pointer();
    } else {
        p = @in.Message._<ж<messageReflectWrapper>>().pointer();
    }
    return (new protoifaceꓸCheckInitializedOutput(), Ꮡmi.checkInitializedPointer(p));
}

internal static error checkInitializedPointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, pointer p) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    if (!mi.needsInitCheck) {
        return default;
    }
    if (p.IsNil()) {
        foreach (var (_, f) in range(mi.orderedCoderFields)) {
            if (f.isRequired) {
                return errors.RequiredNotSet((@string)mi.Desc.Fields().ByNumber(f.num).FullName());
            }
        }
        return default;
    }

    presence presence = default;
    if (mi.presenceOffset.IsValid()) {
        presence = p.Apply(mi.presenceOffset).PresenceInfo();
    }

    if (mi.extensionOffset.IsValid()) {
        var e = p.Apply(mi.extensionOffset).Extensions();
        var err = mi.isInitExtensions(e); if (err != nil) {
            return err;
        }
    }
    foreach (var (_, f) in range(mi.orderedCoderFields)) {
        if (!f.isRequired && f.funcs.isInit == nil) {
            continue;
        }

        if (f.presenceIndex != noPresence) {
            if (!presence.Present(f.presenceIndex)) {
                if (f.isRequired) {
                    return errors.RequiredNotSet((@string)mi.Desc.Fields().ByNumber(f.num).FullName());
                }
                continue;
            }
            if (f.funcs.isInit != nil) {
                f.mi.init();
                if (f.mi.needsInitCheck) {
                    if (f.isLazy && p.Apply(f.offset).AtomicGetPointer().IsNil()) {
                        var lazy = p.Apply(mi.lazyOffset).LazyInfoPtr().ValueSlot;
                        if (!lazy.AllowedPartial()) {
                            continue;
                        }
                        mi.lazyUnmarshal(p, f.num);
                    }
                    var evalᴛ1 = p.Apply(f.offset);
                    var err = f.funcs.isInit(evalᴛ1, f); if (err != nil) {
                        return err;
                    }
                }
            }
            continue;
        }

        var fptr = p.Apply(f.offset);
        if (f.isPointer && fptr.Elem().IsNil()) {
            if (f.isRequired) {
                return errors.RequiredNotSet((@string)mi.Desc.Fields().ByNumber(f.num).FullName());
            }
            continue;
        }
        if (f.funcs.isInit == nil) {
            continue;
        }
        {
            var err = f.funcs.isInit(fptr, f); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static error isInitExtensions⁔(/*this*/ ref MessageInfo mi, ж<map<int32, ExtensionField>> Ꮡext) {
    ref var ext = ref Ꮡext.DerefOrNull();

    if (Ꮡext == nil) {
        return default;
    }
    foreach (var (_, vᴛ1) in ext) {
        ref var x = ref heap(new ExtensionField(), out var Ꮡx);
        x = vᴛ1;

        var ei = getExtensionFieldInfo(x.Type());
        if (ei.funcs.isInit == nil || x.isUnexpandedLazy()) {
            continue;
        }
        var v = Ꮡx.Value();
        if (!v.IsValid()) {
            continue;
        }
        var err = ei.funcs.isInit(v); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static readonly ж<sync.Mutex> ᏑneedsInitCheckMu = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex needsInitCheckMu => ref ((StaticBox<sync.Mutex>)ᏑneedsInitCheckMu).ValueSlot;
internal static readonly ж<sync.Map> ᏑneedsInitCheckMap = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map needsInitCheckMap => ref ((StaticBox<sync.Map>)ᏑneedsInitCheckMap).ValueSlot;

internal static bool needsInitCheck(protoreflect.MessageDescriptor md) { GoFrame ᒐ = default; try {
    var (v, ok) = ᏑneedsInitCheckMap.Load(md); if (ok) {
        var (has, okΔ1) = v._<bool>(ᐧ); if (okΔ1) {
            return has;
        }
    }
    ᏑneedsInitCheckMu.Lock();
    defer(ᏑneedsInitCheckMu.Unlock, ref ᒐ);
    return needsInitCheckLocked(md);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool /*has*/ needsInitCheckLocked(protoreflect.MessageDescriptor md) { bool has = default; GoFrame ᒐ = default; try {
    var (v, ok) = ᏑneedsInitCheckMap.Load(md); if (ok) {
        var (hasΔ1, okΔ1) = v._<bool>(ᐧ);
        has = okΔ1 && hasΔ1; goto ᒐdone;
    }
    ᏑneedsInitCheckMap.Store(md, new EmptyStruct());
    defer([GoFunc("needsInitCheckLocked.func1")] () => {
        ᏑneedsInitCheckMap.Store(md, has);
    }, ref ᒐ);
    if (md.RequiredNumbers().Len() > 0) {
        has = true; goto ᒐdone;
    }
    if (md.ExtensionRanges().Len() > 0) {
        has = true; goto ᒐdone;
    }
    for (nint i = 0; i < md.Fields().Len(); i++) {
        var fd = md.Fields().Get(i);
        if (fd.IsMap()) {
            fd = fd.MapValue();
        }
        var fmd = fd.Message();
        if (fmd != nil && needsInitCheckLocked(fmd)) {
            has = true; goto ᒐdone;
        }
    }
    has = false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return has; }

} // end impl_package
