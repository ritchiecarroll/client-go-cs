// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using global::go.sync;

partial class impl_package {

partial struct ExtensionInfo {
    internal uint32 init;
    internal sync.Mutex mu;
    internal reflect.Type goType;
    internal extensionTypeDescriptor desc;
    internal Converter conv;
    internal ж<extensionFieldInfo> info;
    public protoiface.MessageV1 ExtendedType;
    public any ExtensionType;
    public int32 Field;
    public @string Name;
    public @string Tag;
    public @string Filename;
}

internal static UntypedInt extensionInfoUninitialized => 0;
internal static UntypedInt extensionInfoDescInit => 1;
internal static UntypedInt extensionInfoFullInit => 2;

public static void InitExtensionInfo(ж<ExtensionInfo> Ꮡxi, protoreflectꓸExtensionDescriptor xd, reflect.Type goType) {
    ref var xi = ref Ꮡxi.DerefOrNull();

    xi.goType = goType;
    xi.desc = new extensionTypeDescriptor(xd, Ꮡxi);
    xi.init = extensionInfoDescInit;
}

internal static partial protoreflect.Value New⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) {
    return Ꮡxi.lazyInit().New();
}
internal static partial protoreflect.Value Zero⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) {
    return Ꮡxi.lazyInit().Zero();
}
internal static partial protoreflect.Value ValueOf⁔(/*this*/ ж<ExtensionInfo> Ꮡxi, any v) {
    return Ꮡxi.lazyInit().PBValueOf(reflect.ValueOf(v));
}
internal static partial any InterfaceOf⁔(/*this*/ ж<ExtensionInfo> Ꮡxi, protoreflect.Value v) {
    return Ꮡxi.lazyInit().GoValueOf(v).Interface();
}
internal static partial bool IsValidValue⁔(/*this*/ ж<ExtensionInfo> Ꮡxi, protoreflect.Value v) {
    return Ꮡxi.lazyInit().IsValidPB(v);
}
internal static partial bool IsValidInterface⁔(/*this*/ ж<ExtensionInfo> Ꮡxi, any v) {
    return Ꮡxi.lazyInit().IsValidGo(reflect.ValueOf(v));
}
internal static protoreflect.ExtensionTypeDescriptor TypeDescriptor⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) {
    if (atomic.LoadUint32(Ꮡxi.Ꮡinit) < extensionInfoDescInit) {
        Ꮡxi.lazyInitSlow();
    }
    return new extensionTypeDescriptorжExtensionTypeDescriptor(Ꮡxi.Ꮡdesc);
}

internal static Converter lazyInit⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) {
    ref var xi = ref Ꮡxi.DerefOrNull();

    if (atomic.LoadUint32(Ꮡxi.Ꮡinit) < extensionInfoFullInit) {
        Ꮡxi.lazyInitSlow();
    }
    return xi.conv;
}

internal static void lazyInitSlow⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) { GoFrame ᒐ = default; try {
    ref var xi = ref Ꮡxi.DerefOrNull();

    xi.mu.Lock();
    defer(Ꮡxi.Ꮡmu.Unlock, ref ᒐ);

    if (xi.init == extensionInfoFullInit) {
        return;
    }
    defer(ᴛ1 => atomic.StoreUint32(ᴛ1, extensionInfoFullInit), Ꮡxi.Ꮡinit, ref ᒐ);

    if (xi.desc.ExtensionDescriptor == nil) {
        Ꮡxi.initFromLegacy();
    }
    if (!xi.desc.ExtensionDescriptor.IsPlaceholder()) {
        if (xi.ExtensionType == nil) {
            xi.initToLegacy();
        }
        xi.conv = NewConverter(xi.goType, xi.desc.ExtensionDescriptor);
        xi.info = makeExtensionFieldInfo(xi.desc.ExtensionDescriptor);
        var evalᴛ1 = newValidationInfo(xi.desc.ExtensionDescriptor, xi.goType);
        xi.info.validation = evalᴛ1;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct extensionTypeDescriptor {
    /*embed*/ public protoreflectꓸExtensionDescriptor ExtensionDescriptor;
    internal ж<ExtensionInfo> xi;
}

internal static protoreflect.ExtensionType Type⁔(/*this*/ ref extensionTypeDescriptor xtd) {
    return new ExtensionInfoжExtensionType(xtd.xi);
}
internal static protoreflectꓸExtensionDescriptor Descriptor⁔(/*this*/ ref extensionTypeDescriptor xtd) {
    return xtd.ExtensionDescriptor;
}

} // end impl_package
