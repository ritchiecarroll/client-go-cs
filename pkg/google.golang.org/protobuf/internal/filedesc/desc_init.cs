// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using sync = sync_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

partial struct fileRaw {
    internal Builder builder;
    internal slice<Enum> allEnums;
    internal slice<Message> allMessages;
    internal slice<Extension> allExtensions;
    internal slice<Service> allServices;
}

internal static ж<File> newRawFile(Builder db) {
    var fd = Ꮡ(new File(fileRaw: new fileRaw(builder: db)));
    fd.initDecls(db.NumEnums, db.NumMessages, db.NumExtensions, db.NumServices);
    fd.unmarshalSeed(db.RawDescriptor);

    foreach (var i in range(len(fd.allExtensions))) {
        var xd = Ꮡ(fd.allExtensions, i);
        xd.L1.Extendee = fd.resolveMessageDependency(xd.L1.Extendee, listExtTargets, (int32)i);
    }

    fd.checkDecls();
    return fd;
}

internal static void initDecls⁔(/*this*/ ref File fd, int32 numEnums, int32 numMessages, int32 numExtensions, int32 numServices) {
    fd.allEnums = new slice<Enum>(0, () => new(nil), numEnums);
    fd.allMessages = new slice<Message>(0, () => new(nil), numMessages);
    fd.allExtensions = new slice<Extension>(0, () => new(nil), numExtensions);
    fd.allServices = new slice<Service>(0, () => new(nil), numServices);
}

internal static slice<Enum> allocEnums⁔(/*this*/ ref File fd, nint n) {
    nint total = len(fd.allEnums);
    var es = fd.allEnums.slice(total, total + n);
    fd.allEnums = fd.allEnums.slice(0, total + n);
    return es;
}
internal static slice<Message> allocMessages⁔(/*this*/ ref File fd, nint n) {
    nint total = len(fd.allMessages);
    var ms = fd.allMessages.slice(total, total + n);
    fd.allMessages = fd.allMessages.slice(0, total + n);
    return ms;
}
internal static slice<Extension> allocExtensions⁔(/*this*/ ref File fd, nint n) {
    nint total = len(fd.allExtensions);
    var xs = fd.allExtensions.slice(total, total + n);
    fd.allExtensions = fd.allExtensions.slice(0, total + n);
    return xs;
}
internal static slice<Service> allocServices⁔(/*this*/ ref File fd, nint n) {
    nint total = len(fd.allServices);
    var xs = fd.allServices.slice(total, total + n);
    fd.allServices = fd.allServices.slice(0, total + n);
    return xs;
}

internal static void checkDecls⁔(/*this*/ ref File fd) {
    switch (ᐧ) {
    case {} when len(fd.allEnums) != cap(fd.allEnums): {
        break;
    }
    case {} when len(fd.allMessages) != cap(fd.allMessages): {
        break;
    }
    case {} when len(fd.allExtensions) != cap(fd.allExtensions): {
        break;
    }
    case {} when len(fd.allServices) != cap(fd.allServices): {
        break;
    }
    default: {
        return;
    }}

    throw panic("mismatching cardinality");
}

internal static void unmarshalSeed⁔(/*this*/ ж<File> Ꮡfd, slice<byte> b) { GoFrame ᒐ = default; try {
    ref var fd = ref Ꮡfd.DerefOrNull();

    var sb = getBuilder();
    defer(putBuilder, sb, ref ᒐ);

    protowire.Number prevField = default;
    nint numEnums = default, numMessages = default, numExtensions = default, numServices = default;
    nint posEnums = default, posMessages = default, posExtensions = default, posServices = default;
    slice<byte> options = default;
    var b0 = b;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Syntax_field_number: {
                var exprᴛ3 = ((sstring)v);
                switch (ᐧ) {
                case {} when exprᴛ3 == "proto2"u8: {
                    fd.L1.Syntax = protoreflect.Proto2;
                    fd.L1.Edition = EditionProto2;
                    break;
                }
                case {} when exprᴛ3 == "proto3"u8: {
                    fd.L1.Syntax = protoreflect.Proto3;
                    fd.L1.Edition = EditionProto3;
                    break;
                }
                case {} when exprᴛ3 == "editions"u8: {
                    fd.L1.Syntax = protoreflect.Editions;
                    break;
                }
                default: {
                    throw panic("invalid syntax");
                    break;
                }}

                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Name_field_number: {
                fd.L1.Path = sb.MakeString(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Package_field_number: {
                fd.L1.Package = (protoreflect.FullName)sb.MakeString(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Options_field_number: {
                options = v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_EnumType_field_number: {
                if (prevField != genid.FileDescriptorProto_EnumType_field_number) {
                    if (numEnums > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posEnums = len(b0) - len(b) - n - m;
                }
                numEnums++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_MessageType_field_number: {
                if (prevField != genid.FileDescriptorProto_MessageType_field_number) {
                    if (numMessages > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posMessages = len(b0) - len(b) - n - m;
                }
                numMessages++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Extension_field_number: {
                if (prevField != genid.FileDescriptorProto_Extension_field_number) {
                    if (numExtensions > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posExtensions = len(b0) - len(b) - n - m;
                }
                numExtensions++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Service_field_number: {
                if (prevField != genid.FileDescriptorProto_Service_field_number) {
                    if (numServices > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posServices = len(b0) - len(b) - n - m;
                }
                numServices++;
                break;
            }}

            prevField = num;
            break;
        }
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Edition_field_number: {
                fd.L1.Edition = (Edition)(int32)v;
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            prevField = -1;
            break;
        }}

    }

    if (fd.L1.Syntax == 0) {
        fd.L1.Syntax = protoreflect.Proto2;
        fd.L1.Edition = EditionProto2;
    }

    fd.L1.EditionFeatures = getFeaturesFor(fd.L1.Edition);

    if (options != nil) {
        fd.unmarshalSeedOptions(options);
    }

    if (numEnums > 0) {
        fd.L1.Enums.List = fd.allocEnums(numEnums);
    }
    if (numMessages > 0) {
        fd.L1.Messages.List = fd.allocMessages(numMessages);
    }
    if (numExtensions > 0) {
        fd.L1.Extensions.List = fd.allocExtensions(numExtensions);
    }
    if (numServices > 0) {
        fd.L1.Services.List = fd.allocServices(numServices);
    }

    if (numEnums > 0) {
        var bΔ1 = b0.slice(posEnums);
        foreach (var i in range(len(fd.L1.Enums.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ1);
            var (v, m) = protowire.ConsumeBytes(bΔ1.slice(n));
            Ꮡ(fd.L1.Enums.List, i).unmarshalSeed(v, sb, Ꮡfd, new FileжDescriptor(Ꮡfd), i);
            bΔ1 = bΔ1.slice(n + m);
        }
    }
    if (numMessages > 0) {
        var bΔ2 = b0.slice(posMessages);
        foreach (var i in range(len(fd.L1.Messages.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ2);
            var (v, m) = protowire.ConsumeBytes(bΔ2.slice(n));
            Ꮡ(fd.L1.Messages.List, i).unmarshalSeed(v, sb, Ꮡfd, new FileжDescriptor(Ꮡfd), i);
            bΔ2 = bΔ2.slice(n + m);
        }
    }
    if (numExtensions > 0) {
        var bΔ3 = b0.slice(posExtensions);
        foreach (var i in range(len(fd.L1.Extensions.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ3);
            var (v, m) = protowire.ConsumeBytes(bΔ3.slice(n));
            fd.L1.Extensions.List[i].unmarshalSeed(v, sb, Ꮡfd, new FileжDescriptor(Ꮡfd), i);
            bΔ3 = bΔ3.slice(n + m);
        }
    }
    if (numServices > 0) {
        var bΔ4 = b0.slice(posServices);
        foreach (var i in range(len(fd.L1.Services.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ4);
            var (v, m) = protowire.ConsumeBytes(bΔ4.slice(n));
            fd.L1.Services.List[i].unmarshalSeed(v, sb, Ꮡfd, new FileжDescriptor(Ꮡfd), i);
            bΔ4 = bΔ4.slice(n + m);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void unmarshalSeedOptions⁔(/*this*/ ref File fd, slice<byte> b) {
    for (var bΔ1 = b; len(bΔ1) > 0; ) {
        var (num, typ, n) = protowire.ConsumeTag(bΔ1);
        bΔ1 = bΔ1.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(bΔ1);
            bΔ1 = bΔ1.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FileOptions_Features_field_number: {
                if (fd.Syntax() != protoreflect.Editions) {
                    throw panic(fmt.Sprintf("invalid descriptor: using edition features in a proto with syntax %s"u8, fd.Syntax()));
                }
                fd.L1.EditionFeatures = unmarshalFeatureSet(v, fd.L1.EditionFeatures);
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, bΔ1);
            bΔ1 = bΔ1.slice(m);
            break;
        }}

    }
}

internal static void unmarshalSeed⁔(/*this*/ ж<Enum> Ꮡed, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    ref var ed = ref Ꮡed.DerefOrNull();

    ed.L0.ParentFile = pf;
    ed.L0.Parent = pd;
    ed.L0.Index = i;
    ed.L1.EditionFeatures = featuresFromParentDesc(Ꮡed.of(Enum.ᏑBase).Parent());

    nint numValues = default;
    for (var bΔ1 = b; len(bΔ1) > 0; ) {
        var (num, typ, n) = protowire.ConsumeTag(bΔ1);
        bΔ1 = bΔ1.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(bΔ1);
            bΔ1 = bΔ1.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Name_field_number: {
                ed.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Value_field_number: {
                numValues++;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(bΔ1);
            bΔ1 = bΔ1.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Visibility_field_number: {
                ed.L1.Visibility = (int32)v;
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, bΔ1);
            bΔ1 = bΔ1.slice(m);
            break;
        }}

    }

    if (!AreEqual(pd, pf)) {
        return;
    }
    ed.L1.eagerValues = true;
    ed.L2 = @new<EnumL2>();
    ed.L2.Values.List = new slice<EnumValue>(numValues, () => new(nil));
    for (nint iΔ1 = 0; len(b) > 0; ) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Value_field_number: {
                ed.L2.Values.List[iΔ1].unmarshalFull(v, sb, pf, new EnumжDescriptor(Ꮡed), iΔ1);
                iΔ1++;
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }
}

internal static void unmarshalSeed⁔(/*this*/ ж<Message> Ꮡmd, slice<byte> b, ж<strs.Builder> sb, ж<File> Ꮡpf, protoreflect.Descriptor pd, nint i) {
    ref var md = ref Ꮡmd.DerefOrNull();
    ref var pf = ref Ꮡpf.DerefOrNull();

    md.L0.ParentFile = Ꮡpf;
    md.L0.Parent = pd;
    md.L0.Index = i;
    md.L1.EditionFeatures = featuresFromParentDesc(Ꮡmd.of(Message.ᏑBase).Parent());

    protowire.Number prevField = default;
    nint numEnums = default, numMessages = default, numExtensions = default;
    nint posEnums = default, posMessages = default, posExtensions = default;
    var b0 = b;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Name_field_number: {
                md.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_EnumType_field_number: {
                if (prevField != genid.DescriptorProto_EnumType_field_number) {
                    if (numEnums > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posEnums = len(b0) - len(b) - n - m;
                }
                numEnums++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_NestedType_field_number: {
                if (prevField != genid.DescriptorProto_NestedType_field_number) {
                    if (numMessages > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posMessages = len(b0) - len(b) - n - m;
                }
                numMessages++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Extension_field_number: {
                if (prevField != genid.DescriptorProto_Extension_field_number) {
                    if (numExtensions > 0) {
                        throw panic("non-contiguous repeated field");
                    }
                    posExtensions = len(b0) - len(b) - n - m;
                }
                numExtensions++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Options_field_number: {
                md.unmarshalSeedOptions(v);
                break;
            }}

            prevField = num;
            break;
        }
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Visibility_field_number: {
                md.L1.Visibility = (int32)v;
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            prevField = -1;
            break;
        }}

    }

    if (numEnums > 0) {
        md.L1.Enums.List = pf.allocEnums(numEnums);
    }
    if (numMessages > 0) {
        md.L1.Messages.List = pf.allocMessages(numMessages);
    }
    if (numExtensions > 0) {
        md.L1.Extensions.List = pf.allocExtensions(numExtensions);
    }

    if (numEnums > 0) {
        var bΔ1 = b0.slice(posEnums);
        foreach (var iΔ1 in range(len(md.L1.Enums.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ1);
            var (v, m) = protowire.ConsumeBytes(bΔ1.slice(n));
            Ꮡ(md.L1.Enums.List, iΔ1).unmarshalSeed(v, sb, Ꮡpf, new MessageжDescriptor(Ꮡmd), iΔ1);
            bΔ1 = bΔ1.slice(n + m);
        }
    }
    if (numMessages > 0) {
        var bΔ2 = b0.slice(posMessages);
        foreach (var iΔ2 in range(len(md.L1.Messages.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ2);
            var (v, m) = protowire.ConsumeBytes(bΔ2.slice(n));
            Ꮡ(md.L1.Messages.List, iΔ2).unmarshalSeed(v, sb, Ꮡpf, new MessageжDescriptor(Ꮡmd), iΔ2);
            bΔ2 = bΔ2.slice(n + m);
        }
    }
    if (numExtensions > 0) {
        var bΔ3 = b0.slice(posExtensions);
        foreach (var iΔ3 in range(len(md.L1.Extensions.List))) {
            var (_, n) = protowire.ConsumeVarint(bΔ3);
            var (v, m) = protowire.ConsumeBytes(bΔ3.slice(n));
            md.L1.Extensions.List[iΔ3].unmarshalSeed(v, sb, Ꮡpf, new MessageжDescriptor(Ꮡmd), iΔ3);
            bΔ3 = bΔ3.slice(n + m);
        }
    }
}

internal static void unmarshalSeedOptions⁔(/*this*/ ref Message md, slice<byte> b) {
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.MessageOptions_MapEntry_field_number: {
                md.L1.IsMapEntry = protowire.DecodeBool(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.MessageOptions_MessageSetWireFormat_field_number: {
                md.L1.IsMessageSet = protowire.DecodeBool(v);
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.MessageOptions_Features_field_number: {
                md.L1.EditionFeatures = unmarshalFeatureSet(v, md.L1.EditionFeatures);
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }
}

internal static void unmarshalSeed⁔(/*this*/ ref Extension xd, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    xd.L0.ParentFile = pf;
    xd.L0.Parent = pd;
    xd.L0.Index = i;
    xd.L1.EditionFeatures = featuresFromParentDesc(pd);

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Number_field_number: {
                xd.L1.Number = (protowire.Number)(int32)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Label_field_number: {
                xd.L1.Cardinality = (protoreflect.Cardinality)(int8)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Type_field_number: {
                xd.L1.Kind = (protoreflect.Kind)(int8)v;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Name_field_number: {
                xd.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Extendee_field_number: {
                xd.L1.Extendee = ((PlaceholderMessage)(@string)makeFullName(sb, v));
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Options_field_number: {
                xd.unmarshalOptions(v);
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }

    if (xd.L1.Kind == protoreflect.MessageKind && xd.L1.EditionFeatures.IsDelimitedEncoded) {
        xd.L1.Kind = protoreflect.GroupKind;
    }
}

internal static void unmarshalOptions⁔(/*this*/ ref Extension xd, slice<byte> b) {
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Packed_field_number: {
                xd.L1.EditionFeatures.IsPacked = protowire.DecodeBool(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Lazy_field_number: {
                xd.L1.IsLazy = protowire.DecodeBool(v);
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Features_field_number: {
                xd.L1.EditionFeatures = unmarshalFeatureSet(v, xd.L1.EditionFeatures);
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }
}

internal static void unmarshalSeed⁔(/*this*/ ref Service sd, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    sd.L0.ParentFile = pf;
    sd.L0.Parent = pd;
    sd.L0.Index = i;

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.ServiceDescriptorProto_Name_field_number: {
                sd.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }}

            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }
}

internal static readonly ж<sync.Pool> ᏑnameBuilderPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func1")] () => @new<strs.Builder>()
));
internal static ref sync.Pool nameBuilderPool => ref ((StaticBox<sync.Pool>)ᏑnameBuilderPool).ValueSlot;

internal static ж<strs.Builder> getBuilder() {
    return ᏑnameBuilderPool.Get()._<ж<strs.Builder>>();
}
internal static void putBuilder(ж<strs.Builder> b) {
    ᏑnameBuilderPool.Put(b.OrTypedNil());
}

internal static protoreflect.FullName makeFullName(ж<strs.Builder> Ꮡsb, slice<byte> b) {
    ref var sb = ref Ꮡsb.DerefOrNull();

    if (len(b) == 0 || b[0] != '.') {
        throw panic("name reference must be fully qualified");
    }
    return (protoreflect.FullName)sb.MakeString(b[1..]);
}

internal static protoreflect.FullName appendFullName(ж<strs.Builder> Ꮡsb, protoreflect.FullName prefix, slice<byte> suffix) {
    ref var sb = ref Ꮡsb.DerefOrNull();

    return sb.AppendFullName(prefix, (protoreflect.Name)strs.UnsafeString(suffix));
}

} // end filedesc_package
