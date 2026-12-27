// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using fmt = fmt_package;
using os = os_package;
using strings = strings_package;
using sync = sync_package;
using messageset = go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using errors = go.google.golang.org.protobuf.@internal.errors_package;
using flags = go.google.golang.org.protobuf.@internal.flags_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.@internal;
using go.google.golang.org.protobuf.@internal.encoding;
using go.google.golang.org.protobuf.reflect;
using io = io_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class protoregistry_package {

internal static @string conflictPolicy = "panic";

[GoLazy] partial class lazyᴛignoreConflict { internal static Func<protoreflect.Descriptor, error, bool> ignoreConflict = [GoFunc("init.func1")] (protoreflect.Descriptor d, error err) => {
    @string env = "GOLANG_PROTOBUF_REGISTRATION_CONFLICT"u8;
    @string faq = "https://protobuf.dev/reference/go/faq#namespace-conflict"u8;
    @string policy = conflictPolicy;
    @string v = os.Getenv(env); if (v != ""u8) {
        policy = v;
    }
    var policyᴛ1 = policy;
    switch (ᐧ) {
    case {} when policyᴛ1 == "panic"u8: {
        throw panic(fmt.Sprintf("%v\nSee %v\n"u8, err, faq));
        break;
    }
    case {} when policyᴛ1 == "warn"u8: {
        fmt.Fprintf(new os.FileжWriter(os.Stderr), "WARNING: %v\nSee %v\n\n"u8, err, faq);
        return true;
    }
    case {} when policyᴛ1 == "ignore"u8: {
        return true;
    }
    default: {
        throw panic("invalid " + env + " value: " + os.Getenv(env));
        break;
    }}

}; }

internal static readonly ж<sync.RWMutex> ᏑglobalMutex = new StaticBox<sync.RWMutex>(default(sync.RWMutex));
internal static ref sync.RWMutex globalMutex => ref ((StaticBox<sync.RWMutex>)ᏑglobalMutex).ValueSlot;

public static ж<Files> GlobalFiles = @new<Files>();

public static ж<Types> GlobalTypes = @new<Types>();

public static error NotFound = errors.New("not found");

partial struct Files {
    internal map<protoreflect.FullName, any> descsByName;
    internal map<@string, slice<protoreflect.FileDescriptor>> filesByPath;
    internal nint numFiles;
}

partial struct packageDescriptor {
    internal slice<protoreflect.FileDescriptor> files;
}

internal static error RegisterFile⁔(/*this*/ ж<Files> Ꮡr, protoreflect.FileDescriptor @file) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.Lock();
        defer(ᏑglobalMutex.Unlock, ref ᒐ);
    }
    if (r.descsByName == nil) {
        r.descsByName = new map<protoreflect.FullName, any>{
            [""u8] = Ꮡ(new packageDescriptor())
        };
        r.filesByPath = new map<@string, slice<protoreflect.FileDescriptor>>();
    }
    @string path = @file.Path();
    {
        var prev = r.filesByPath[path]; if (len(prev) > 0) {
            Ꮡr.checkGenProtoConflict(path);
            var errΔ1 = errors.New("file %q is already registered", @file.Path());
            errΔ1 = amendErrorWithCaller(errΔ1, prev[0], @file);
            if (!(Ꮡr == GlobalFiles && ignoreConflict(@file, errΔ1))) {
                return errΔ1;
            }
        }
    }

    for (protoreflect.FullName name = @file.Package(); name != ""u8; name = name.Parent()) {
        var prev = r.descsByName[name];
        switch (prev.type()) {
        case null:
        case ж<packageDescriptor> _: {
            break;
        }
        default: {
            var errΔ2 = errors.New("file %q has a package name conflict over %v", @file.Path(), name);
            errΔ2 = amendErrorWithCaller(errΔ2, prev, @file);
            if (Ꮡr == GlobalFiles && ignoreConflict(@file, errΔ2)) {
                errΔ2 = default;
            }
            return errΔ2;
        }}

    }
    ref var err = ref heap<error>(out var Ꮡerr);
    bool hasConflict = default;
    rangeTopLevelDescriptors(@file, [GoFunc("(*Files).RegisterFile.func1")] (protoreflect.Descriptor d) => {
        var evalᴛ1 = d.FullName();
        var prev = Ꮡr.Value.descsByName[evalᴛ1]; if (prev != nil) {
            hasConflict = true;
            Ꮡerr.ValueSlot = errors.New("file %q has a name conflict over %v", @file.Path(), d.FullName());
            Ꮡerr.ValueSlot = amendErrorWithCaller(Ꮡerr.ValueSlot, prev, @file);
            if (Ꮡr == GlobalFiles && ignoreConflict(d, Ꮡerr.ValueSlot)) {
                Ꮡerr.ValueSlot = default;
            }
        }
    });
    if (hasConflict) {
        return err;
    }

    for (protoreflect.FullName name = @file.Package(); name != ""u8; name = name.Parent()) {
        if (r.descsByName[name] == nil) {
            r.descsByName[name] = Ꮡ(new packageDescriptor());
        }
    }
    var evalᴛ2 = @file.Package();
    var p = r.descsByName[evalᴛ2]._<ж<packageDescriptor>>();
    p.files = append(p.files, @file);
    rangeTopLevelDescriptors(@file, [GoFunc("(*Files).RegisterFile.func2")] (protoreflect.Descriptor d) => {
        var evalᴛ3 = d.FullName();
        Ꮡr.Value.descsByName[evalᴛ3] = d;
    });
    r.filesByPath[path] = append(r.filesByPath[path], @file);
    r.numFiles++;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void checkGenProtoConflict⁔(/*this*/ ж<Files> Ꮡr, @string path) {
    if (Ꮡr != GlobalFiles) {
        return;
    }
    @string prevPath = default;
    @string prevModule = "google.golang.org/genproto";
    @string prevVersion = "cb27e3aa (May 26th, 2020)";
    switch (ᐧ) {
    case {} when path == "google/protobuf/field_mask.proto"u8: {
        prevPath = prevModule + "/protobuf/field_mask";
        break;
    }
    case {} when path == "google/protobuf/api.proto"u8: {
        prevPath = prevModule + "/protobuf/api";
        break;
    }
    case {} when path == "google/protobuf/type.proto"u8: {
        prevPath = prevModule + "/protobuf/ptype";
        break;
    }
    case {} when path == "google/protobuf/source_context.proto"u8: {
        prevPath = prevModule + "/protobuf/source_context";
        break;
    }
    default: {
        return;
    }}

    @string pkgName = strings.TrimSuffix(strings.TrimPrefix(path, "google/protobuf/"), ".proto");
    pkgName = strings.Replace(pkgName, "_", "", -1) + "pb"u8;
    @string currPath = "google.golang.org/protobuf/types/known/"u8 + pkgName;
    throw panic(fmt.Sprintf(""u8 + "duplicate registration of %q\n"u8 + "\n"u8 + "The generated definition for this file has moved:\n"u8 + "\tfrom: %q\n"u8 + "\tto:   %q\n"u8 + "A dependency on the %q module must\n"u8 + "be at version %v or higher.\n"u8 + "\n"u8 + "Upgrade the dependency by running:\n"u8 + "\tgo get -u %v\n"u8,
        path, prevPath, currPath, prevModule, prevVersion, prevPath));
}

internal static (protoreflect.Descriptor, error) FindDescriptorByName⁔(/*this*/ ж<Files> Ꮡr, protoreflect.FullName name) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    protoreflect.FullName prefix = name;
    nameSuffix suffix = (nameSuffix)(@string)""u8;
    while (prefix != ""u8) {
        var (d, ok) = r.descsByName[prefix, ꟷ]; if (ok) {
            switch (d.type()) {
            case {} ΔdΔ1 when ΔdΔ1._<protoreflect.EnumDescriptor>(out var dΔ1): {
                if (dΔ1.FullName() == name) {
                    return (dΔ1, default);
                }
                break;
            }
            case {} ΔdΔ1 when ΔdΔ1._<protoreflect.EnumValueDescriptor>(out var dΔ1): {
                if (dΔ1.FullName() == name) {
                    return (dΔ1, default);
                }
                break;
            }
            case {} ΔdΔ1 when ΔdΔ1._<protoreflect.MessageDescriptor>(out var dΔ1): {
                if (dΔ1.FullName() == name) {
                    return (dΔ1, default);
                }
                var dΔ2 = findDescriptorInMessage(dΔ1, suffix); if (dΔ2 != nil && dΔ2.FullName() == name) {
                    return (dΔ2, default);
                }
                break;
            }
            case {} ΔdΔ1 when ΔdΔ1._<protoreflectꓸExtensionDescriptor>(out var dΔ1): {
                if (dΔ1.FullName() == name) {
                    return (dΔ1, default);
                }
                break;
            }
            case {} ΔdΔ1 when ΔdΔ1._<protoreflect.ServiceDescriptor>(out var dΔ1): {
                if (dΔ1.FullName() == name) {
                    return (dΔ1, default);
                }
                var dΔ3 = dΔ1.Methods().ByName(suffix.Pop()); if (dΔ3 != nil && dΔ3.FullName() == name) {
                    return (dΔ3, default);
                }
                break;
            }}
            return (default, NotFound);
        }
        prefix = prefix.Parent();
        suffix = (nameSuffix)(@string)(name.slice(len(prefix) + len(".")));
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static protoreflect.Descriptor findDescriptorInMessage(protoreflect.MessageDescriptor md, nameSuffix suffix) {
    protoreflect.Name name = suffix.Pop();
    if (suffix == ""u8) {
        var ed = md.Enums().ByName(name); if (ed != nil) {
            return ed;
        }
        for (nint i = md.Enums().Len() - 1; i >= 0; i--) {
            var vd = md.Enums().Get(i).Values().ByName(name); if (vd != nil) {
                return vd;
            }
        }
        var xd = md.Extensions().ByName(name); if (xd != nil) {
            return xd;
        }
        var fd = md.Fields().ByName(name); if (fd != nil) {
            return fd;
        }
        var od = md.Oneofs().ByName(name); if (od != nil) {
            return od;
        }
    }
    var mdΔ1 = md.Messages().ByName(name); if (mdΔ1 != nil) {
        if (suffix == ""u8) {
            return mdΔ1;
        }
        return findDescriptorInMessage(mdΔ1, suffix);
    }
    return default;
}

partial struct nameSuffix /*@string*/;

internal static protoreflect.Name /*name*/ Pop⁔(/*this*/ ref nameSuffix s) {
    protoreflect.Name name = default;

    nint i = strings.IndexByte((@string)(s), (byte)'.'); if (i >= 0) {
        (name, s) = ((protoreflect.Name)(@string)((s).slice(0, i)), (s).slice(i + 1));
    } else {
        (name, s) = ((protoreflect.Name)(@string)(s), (@string)"");
    }
    return name;
}

internal static (protoreflect.FileDescriptor, error) FindFileByPath⁔(/*this*/ ж<Files> Ꮡr, @string path) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var fds = r.filesByPath[path];
    switch (len(fds)) {
    case 0: {
        return (default, NotFound);
    }
    case 1: {
        return (fds[0], default);
    }
    default: {
        return (default, errors.New("multiple files named %q", path));
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint NumFiles⁔(/*this*/ ж<Files> Ꮡr) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    return r.numFiles;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeFiles⁔(/*this*/ ж<Files> Ꮡr, Func<protoreflect.FileDescriptor, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    foreach (var (_, files) in r.filesByPath) {
        foreach (var (_, @file) in range(files)) {
            if (!f(@file)) {
                return;
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint NumFilesByPackage⁔(/*this*/ ж<Files> Ꮡr, protoreflect.FullName name) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var (p, ok) = r.descsByName[name]._<ж<packageDescriptor>>(ᐧ);
    if (!ok) {
        return 0;
    }
    return len(p.files);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeFilesByPackage⁔(/*this*/ ж<Files> Ꮡr, protoreflect.FullName name, Func<protoreflect.FileDescriptor, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalFiles) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var (p, ok) = r.descsByName[name]._<ж<packageDescriptor>>(ᐧ);
    if (!ok) {
        return;
    }
    foreach (var (_, @file) in range(p.files)) {
        if (!f(@file)) {
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void rangeTopLevelDescriptors(protoreflect.FileDescriptor fd, Action<protoreflect.Descriptor> f) {
    var eds = fd.Enums();
    for (nint i = eds.Len() - 1; i >= 0; i--) {
        f(eds.Get(i));
        var vds = eds.Get(i).Values();
        for (nint iΔ1 = vds.Len() - 1; iΔ1 >= 0; iΔ1--) {
            f(vds.Get(iΔ1));
        }
    }
    var mds = fd.Messages();
    for (nint i = mds.Len() - 1; i >= 0; i--) {
        f(mds.Get(i));
    }
    var xds = fd.Extensions();
    for (nint i = xds.Len() - 1; i >= 0; i--) {
        f(xds.Get(i));
    }
    var sds = fd.Services();
    for (nint i = sds.Len() - 1; i >= 0; i--) {
        f(sds.Get(i));
    }
}

partial interface MessageTypeResolver {
    (protoreflect.MessageType, error) FindMessageByName(protoreflect.FullName message);
    (protoreflect.MessageType, error) FindMessageByURL(@string url);
}

partial interface ExtensionTypeResolver {
    (protoreflect.ExtensionType, error) FindExtensionByName(protoreflect.FullName field);
    (protoreflect.ExtensionType, error) FindExtensionByNumber(protoreflect.FullName message, protowire.Number field);
}

internal static MessageTypeResolver _ᴛ1ʗ = new TypesжMessageTypeResolver(((ж<Types>)nil));
internal static ExtensionTypeResolver _ᴛ2ʗ = new TypesжExtensionTypeResolver(((ж<Types>)nil));

partial struct Types {
    internal typesByName typesByName;
    internal extensionsByMessage extensionsByMessage;
    internal nint numEnums;
    internal nint numMessages;
    internal nint numExtensions;
}

partial struct typesByName /*map[protoreflect.FullName, any]*/;

partial struct extensionsByMessage /*map[protoreflect.FullName, extensionsByNumber]*/;

partial struct extensionsByNumber /*map[protowire.Number, protoreflect.ExtensionType]*/;

internal static error RegisterMessage⁔(/*this*/ ж<Types> Ꮡr, protoreflect.MessageType mt) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var md = mt.Descriptor();

    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.Lock();
        defer(ᏑglobalMutex.Unlock, ref ᒐ);
    }

    var err = Ꮡr.register("message", md, mt); if (err != nil) {
        return err;
    }
    r.numMessages++;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error RegisterEnum⁔(/*this*/ ж<Types> Ꮡr, protoreflect.EnumType et) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var ed = et.Descriptor();

    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.Lock();
        defer(ᏑglobalMutex.Unlock, ref ᒐ);
    }

    var err = Ꮡr.register("enum", ed, et); if (err != nil) {
        return err;
    }
    r.numEnums++;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error RegisterExtension⁔(/*this*/ ж<Types> Ꮡr, protoreflect.ExtensionType xt) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var xd = xt.TypeDescriptor();

    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.Lock();
        defer(ᏑglobalMutex.Unlock, ref ᒐ);
    }

    var field = xd.Number();
    protoreflect.FullName message = xd.ContainingMessage().FullName();
    var prev = r.extensionsByMessage[message][field]; if (prev != nil) {
        var err = errors.New("extension number %d is already registered on message %v", field, message);
        err = amendErrorWithCaller(err, prev, xt);
        if (!(Ꮡr == GlobalTypes && ignoreConflict(xd, err))) {
            return err;
        }
    }

    {
        var err = Ꮡr.register("extension", xd, xt); if (err != nil) {
            return err;
        }
    }
    if (r.extensionsByMessage == nil) {
        r.extensionsByMessage = new extensionsByMessage(0);
    }
    if (r.extensionsByMessage[message] == nil) {
        r.extensionsByMessage[message] = new extensionsByNumber(0);
    }
    r.extensionsByMessage[message].Set(field, xt);
    r.numExtensions++;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error register⁔(/*this*/ ж<Types> Ꮡr, @string kind, protoreflect.Descriptor desc, any typ) {
    ref var r = ref Ꮡr.DerefOrNull();

    protoreflect.FullName name = desc.FullName();
    var prev = r.typesByName[name];
    if (prev != nil) {
        var err = errors.New("%v %v is already registered", kind, name);
        err = amendErrorWithCaller(err, prev, typ);
        if (!(Ꮡr == GlobalTypes && ignoreConflict(desc, err))) {
            return err;
        }
    }
    if (r.typesByName == nil) {
        r.typesByName = new typesByName(0);
    }
    r.typesByName[name] = typ;
    return default;
}

internal static (protoreflect.EnumType, error) FindEnumByName⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName @enum) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var v = r.typesByName[@enum]; if (v != nil) {
        var (et, _) = v._<protoreflect.EnumType>(ᐧ); if (et != nil) {
            return (et, default);
        }
        return (default, errors.New("found wrong type: got %v, want enum", typeName(v)));
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (protoreflect.MessageType, error) FindMessageByName⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName message) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var v = r.typesByName[message]; if (v != nil) {
        var (mt, _) = v._<protoreflect.MessageType>(ᐧ); if (mt != nil) {
            return (mt, default);
        }
        return (default, errors.New("found wrong type: got %v, want message", typeName(v)));
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (protoreflect.MessageType, error) FindMessageByURL⁔(/*this*/ ж<Types> Ꮡr, @string url) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    protoreflect.FullName message = (protoreflect.FullName)url;
    nint i = strings.LastIndexByte(url, (byte)'/'); if (i >= 0) {
        message = message.slice(i + len("/"));
    }

    var v = r.typesByName[message]; if (v != nil) {
        var (mt, _) = v._<protoreflect.MessageType>(ᐧ); if (mt != nil) {
            return (mt, default);
        }
        return (default, errors.New("found wrong type: got %v, want message", typeName(v)));
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (protoreflect.ExtensionType, error) FindExtensionByName⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName field) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var v = r.typesByName[field]; if (v != nil) {
        {
            var (xt, _) = v._<protoreflect.ExtensionType>(ᐧ); if (xt != nil) {
                return (xt, default);
            }
        }

        if (flags.ProtoLegacy) {
            var (_, ok) = v._<protoreflect.MessageType>(ᐧ); if (ok) {
                protoreflect.FullName fieldΔ1 = field.Append(messageset.ExtensionName);
                var vΔ1 = r.typesByName[fieldΔ1]; if (vΔ1 != nil) {
                    var (xt, _) = vΔ1._<protoreflect.ExtensionType>(ᐧ); if (xt != nil) {
                        if (messageset.IsMessageSetExtension(xt.TypeDescriptor())) {
                            return (xt, default);
                        }
                    }
                }
            }
        }

        return (default, errors.New("found wrong type: got %v, want extension", typeName(v)));
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (protoreflect.ExtensionType, error) FindExtensionByNumber⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName message, protowire.Number field) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return (default, NotFound);
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    var (xt, ok) = r.extensionsByMessage[message][field, ꟷ]; if (ok) {
        return (xt, default);
    }
    return (default, NotFound);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint NumEnums⁔(/*this*/ ж<Types> Ꮡr) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    return r.numEnums;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeEnums⁔(/*this*/ ж<Types> Ꮡr, Func<protoreflect.EnumType, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    foreach (var (_, typ) in r.typesByName) {
        var (et, ok) = typ._<protoreflect.EnumType>(ᐧ); if (ok) {
            if (!f(et)) {
                return;
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint NumMessages⁔(/*this*/ ж<Types> Ꮡr) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    return r.numMessages;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeMessages⁔(/*this*/ ж<Types> Ꮡr, Func<protoreflect.MessageType, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    foreach (var (_, typ) in r.typesByName) {
        var (mt, ok) = typ._<protoreflect.MessageType>(ᐧ); if (ok) {
            if (!f(mt)) {
                return;
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint NumExtensions⁔(/*this*/ ж<Types> Ꮡr) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    return r.numExtensions;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeExtensions⁔(/*this*/ ж<Types> Ꮡr, Func<protoreflect.ExtensionType, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    foreach (var (_, typ) in r.typesByName) {
        var (xt, ok) = typ._<protoreflect.ExtensionType>(ᐧ); if (ok) {
            if (!f(xt)) {
                return;
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint NumExtensionsByMessage⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName message) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return 0;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    return len(r.extensionsByMessage[message]);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RangeExtensionsByMessage⁔(/*this*/ ж<Types> Ꮡr, protoreflect.FullName message, Func<protoreflect.ExtensionType, bool> f) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    if (Ꮡr == nil) {
        return;
    }
    if (Ꮡr == GlobalTypes) {
        ᏑglobalMutex.RLock();
        defer(ᏑglobalMutex.RUnlock, ref ᒐ);
    }
    foreach (var (_, xt) in r.extensionsByMessage[message]) {
        if (!f(xt)) {
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static @string typeName(any t) {
    switch (t.type()) {
    case {} ᴛ0 when ᴛ0._<protoreflect.EnumType>(out var _): {
        return "enum";
    }
    case {} ᴛ0 when ᴛ0._<protoreflect.MessageType>(out var _): {
        return "message";
    }
    case {} ᴛ0 when ᴛ0._<protoreflect.ExtensionType>(out var _): {
        return "extension";
    }
    default: {
        return fmt.Sprintf("%T"u8, t);
    }}

}

internal static error amendErrorWithCaller(error err, any prev, any curr) {
    @string prevPkg = goPackage(prev);
    @string currPkg = goPackage(curr);
    if (prevPkg == ""u8 || currPkg == ""u8 || prevPkg == currPkg) {
        return err;
    }
    return errors.New("%s\n\tpreviously from: %q\n\tcurrently from:  %q", err, prevPkg, currPkg);
}

internal partial interface goPackage_type /*dyn*/ {
    @string GoPackagePath();
}

internal static @string goPackage(any v) {
    switch (v.type()) {
    case {} Δd when Δd._<protoreflect.EnumType>(out var d): {
        v = d.Descriptor();
        break;
    }
    case {} Δd when Δd._<protoreflect.MessageType>(out var d): {
        v = d.Descriptor();
        break;
    }
    case {} Δd when Δd._<protoreflect.ExtensionType>(out var d): {
        v = d.TypeDescriptor();
        break;
    }}
    {
        var (d, ok) = v._<protoreflect.Descriptor>(ᐧ); if (ok) {
            v = d.ParentFile();
        }
    }
    {
        var (d, ok) = v._<goPackage_type>(ᐧ); if (ok) {
            return d.GoPackagePath();
        }
    }
    return "";
}

} // end protoregistry_package
