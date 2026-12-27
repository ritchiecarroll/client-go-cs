// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static partial @string legacyEnumName(protoreflect.EnumDescriptor ed) {
    @string protoPkg = default;
    @string enumName = (@string)ed.FullName();
    var fd = ed.ParentFile(); if (fd != nil) {
        protoPkg = (@string)fd.Package();
        enumName = strings.TrimPrefix(enumName, protoPkg + "."u8);
    }
    if (protoPkg == ""u8) {
        return strs.GoCamelCase(enumName);
    }
    return protoPkg + "."u8 + strs.GoCamelCase(enumName);
}

internal static partial protoreflect.Enum legacyWrapEnum(reflect.Value v) {
    var et = legacyLoadEnumType(v.Type());
    return et.New((protoreflect.EnumNumber)(int32)v.Int());
}

internal static readonly ж<sync.Map> ᏑlegacyEnumTypeCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map legacyEnumTypeCache => ref ((StaticBox<sync.Map>)ᏑlegacyEnumTypeCache).ValueSlot;

internal static protoreflect.EnumType legacyLoadEnumType(reflect.Type t) {
    {
        var (etΔ1, ok) = ᏑlegacyEnumTypeCache.Load(t); if (ok) {
            return etΔ1._<protoreflect.EnumType>();
        }
    }

    protoreflect.EnumType et = default;
    var ed = LegacyLoadEnumDesc(t);
    et = new legacyEnumTypeжEnumType(Ꮡ(new legacyEnumType(
        desc: ed,
        goType: t
    )));
    {
        var (etΔ2, ok) = ᏑlegacyEnumTypeCache.LoadOrStore(t, et); if (ok) {
            return etΔ2._<protoreflect.EnumType>();
        }
    }
    return et;
}

partial struct legacyEnumType {
    internal protoreflect.EnumDescriptor desc;
    internal reflect.Type goType;
    internal sync.Map m;
}

internal static protoreflect.Enum New⁔(/*this*/ ж<legacyEnumType> Ꮡt, protoreflect.EnumNumber n) {
    ref var t = ref Ꮡt.DerefOrNull();

    var (eΔ1, ok) = Ꮡt.Ꮡm.Load(n); if (ok) {
        return eΔ1._<protoreflect.Enum>();
    }
    var e = Ꮡ(new legacyEnumWrapper(num: n, pbTyp: new legacyEnumTypeжEnumType(Ꮡt), goTyp: t.goType));
    Ꮡt.Ꮡm.Store(n, e.OrTypedNil());
    return new legacyEnumWrapperжEnum(e);
}
internal static protoreflect.EnumDescriptor Descriptor⁔(/*this*/ ref legacyEnumType t) {
    return t.desc;
}

partial struct legacyEnumWrapper {
    internal protoreflect.EnumNumber num;
    internal protoreflect.EnumType pbTyp;
    internal reflect.Type goTyp;
}

internal static partial protoreflect.EnumDescriptor Descriptor⁔(/*this*/ ref legacyEnumWrapper e) {
    return e.pbTyp.Descriptor();
}
internal static protoreflect.EnumType Type⁔(/*this*/ ref legacyEnumWrapper e) {
    return e.pbTyp;
}
internal static protoreflect.EnumNumber Number⁔(/*this*/ ref legacyEnumWrapper e) {
    return e.num;
}
internal static protoreflect.Enum ProtoReflect⁔(/*this*/ ж<legacyEnumWrapper> Ꮡe) {
    return new legacyEnumWrapperжEnum(Ꮡe);
}
internal static any protoUnwrap⁔(/*this*/ ref legacyEnumWrapper e) {
    var v = reflect.New(e.goTyp).Elem();
    v.SetInt((int64)e.num);
    return v.Interface();
}

internal static protoreflect.Enum _ᴛ1ʗ = new legacyEnumWrapperжEnum(((ж<legacyEnumWrapper>)nil));
internal static unwrapper _ᴛ2ʗ = new legacyEnumWrapperжunwrapper(((ж<legacyEnumWrapper>)nil));

internal static readonly ж<sync.Map> ᏑlegacyEnumDescCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map legacyEnumDescCache => ref ((StaticBox<sync.Map>)ᏑlegacyEnumDescCache).ValueSlot;

public static protoreflect.EnumDescriptor LegacyLoadEnumDesc(reflect.Type t) {
    var (edΔ1, okΔ1) = ᏑlegacyEnumDescCache.Load(t); if (okΔ1) {
        return edΔ1._<protoreflect.EnumDescriptor>();
    }

    var ev = reflect.Zero(t).Interface();
    var (_, okΔ2) = ev._<protoreflect.Enum>(ᐧ); if (okΔ2) {
        throw panic(fmt.Sprintf("%v already implements proto.Enum"u8, t));
    }
    var (edV1, ok) = ev._<enumV1>(ᐧ);
    if (!ok) {
        return aberrantLoadEnumDesc(t);
    }
    var (b, idxs) = edV1.EnumDescriptor();

    protoreflect.EnumDescriptor ed = default;
    if (len(idxs) == 1) {
        ed = legacyLoadFileDesc(b).Enums().Get(idxs[0]);
    } else {
        var md = legacyLoadFileDesc(b).Messages().Get(idxs[0]);
        foreach (var (_, i) in range(idxs.slice(1, len(idxs) - 1))) {
            md = md.Messages().Get(i);
        }
        ed = md.Enums().Get(idxs[len(idxs) - 1]);
    }
    var (edΔ2, okΔ3) = ᏑlegacyEnumDescCache.LoadOrStore(t, ed); if (okΔ3) {
        return edΔ2._<protoreflect.EnumDescriptor>();
    }
    return ed;
}

internal static readonly ж<sync.Map> ᏑaberrantEnumDescCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map aberrantEnumDescCache => ref ((StaticBox<sync.Map>)ᏑaberrantEnumDescCache).ValueSlot;

internal static protoreflect.EnumDescriptor aberrantLoadEnumDesc(reflect.Type t) {
    {
        var (edΔ1, ok) = ᏑaberrantEnumDescCache.Load(t); if (ok) {
            return edΔ1._<protoreflect.EnumDescriptor>();
        }
    }

    var ed = Ꮡ(new filedesc.Enum(L2: @new<filedesc.EnumL2>()));
    ed.L0.FullName = AberrantDeriveFullName(t);
    ed.L0.ParentFile = filedesc.SurrogateProto3;
    ed.L1.EditionFeatures = ed.L0.ParentFile.L1.EditionFeatures;
    ed.L2.Values.List = append(ed.L2.Values.List, new filedesc.EnumValue());

    var vd = Ꮡ(ed.L2.Values.List, 0);
    vd.L0.FullName = ed.L0.FullName + "_UNKNOWN"u8;
    vd.L0.ParentFile = ed.L0.ParentFile;
    vd.L0.Parent = new filedesc.EnumжDescriptor(ed);

    {
        var (edΔ2, ok) = ᏑaberrantEnumDescCache.LoadOrStore(t, ed.OrTypedNil()); if (ok) {
            return edΔ2._<protoreflect.EnumDescriptor>();
        }
    }
    return new filedesc.EnumжEnumDescriptor(ed);
}

public static protoreflect.FullName AberrantDeriveFullName(reflect.Type t) {
    var sanitize = [GoFunc("AberrantDeriveFullName.func1")] (rune r) => {
        switch (ᐧ) {
        case {} when r is '/': {
            return (rune)'.';
        }
        case {} when ('a' <= r && r <= 'z') || ('A' <= r && r <= 'Z') || ('0' <= r && r <= '9'): {
            return r;
        }
        default: {
            return (rune)'_';
        }}

    };
    @string prefix = strings.Map(sanitize, t.PkgPath());
    @string suffix = strings.Map(sanitize, t.Name());
    if (suffix == ""u8) {
        suffix = fmt.Sprintf("UnknownX%X"u8, reflect.ValueOf(t).Pointer());
    }

    var ss = append(strings.Split(prefix, "."), suffix);
    foreach (var (i, s) in range(ss)) {
        if (s == ""u8 || ('0' <= s[0] && s[0] <= '9')) {
            ss[i] = "x"u8 + s;
        }
    }
    return (protoreflect.FullName)strings.Join(ss, ".");
}

} // end impl_package
