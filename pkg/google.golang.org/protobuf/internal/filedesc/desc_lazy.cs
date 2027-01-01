// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using sync = sync_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

internal static void lazyRawInit⁔(/*this*/ ж<File> Ꮡfd) {
    ref var fd = ref Ꮡfd.DerefOrNull();

    Ꮡfd.unmarshalFull(fd.builder.RawDescriptor);
    Ꮡfd.resolveMessages();
    Ꮡfd.resolveExtensions();
    fd.resolveServices();
}

internal static void resolveMessages⁔(/*this*/ ж<File> Ꮡfile) {
    ref var @file = ref Ꮡfile.DerefOrNull();

    int32 depIdx = default;
    foreach (var i in range(len(@file.allMessages))) {
        var md = Ꮡ(@file.allMessages, i);

        foreach (var j in range(len(md.L2.Fields.List))) {
            var fd = Ꮡ(md.L2.Fields.List, j);

            switch (fd.L1.Kind) {
            case var ᴛ when ᴛ == protoreflect.EnumKind: {
                fd.L1.Enum = @file.resolveEnumDependency(fd.L1.Enum, listFieldDeps, depIdx);
                depIdx++;
                break;
            }
            case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
                fd.L1.Message = @file.resolveMessageDependency(fd.L1.Message, listFieldDeps, depIdx);
                depIdx++;
                if (fd.L1.Kind == protoreflect.GroupKind && (fd.IsMap() || fd.IsMapEntry())) {
                    fd.L1.Kind = protoreflect.MessageKind;
                }
                break;
            }}

            var v = fd.L1.Default.val; if (v.IsValid()) {
                fd.L1.Default = unmarshalDefault(v.Bytes(), fd.L1.Kind, Ꮡfile, fd.L1.Enum);
            }
        }
    }
}

internal static void resolveExtensions⁔(/*this*/ ж<File> Ꮡfile) {
    ref var @file = ref Ꮡfile.DerefOrNull();

    int32 depIdx = default;
    foreach (var i in range(len(@file.allExtensions))) {
        var xd = Ꮡ(@file.allExtensions, i);

        switch (xd.L1.Kind) {
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            var evalᴛ1 = @file.resolveEnumDependency(xd.L2.Enum, listExtDeps, depIdx);
            xd.L2.Enum = evalᴛ1;
            depIdx++;
            break;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
            var evalᴛ2 = @file.resolveMessageDependency(xd.L2.Message, listExtDeps, depIdx);
            xd.L2.Message = evalᴛ2;
            depIdx++;
            break;
        }}

        var v = xd.L2.Default.val; if (v.IsValid()) {
            var evalᴛ3 = v.Bytes();
            var evalᴛ4 = unmarshalDefault(evalᴛ3, xd.L1.Kind, Ꮡfile, xd.L2.Enum);
            xd.L2.Default = evalᴛ4;
        }
    }
}

internal static void resolveServices⁔(/*this*/ ref File @file) {
    int32 depIdx = default;
    foreach (var i in range(len(@file.allServices))) {
        var sd = Ꮡ(@file.allServices, i);

        foreach (var j in range(len(sd.L2.Methods.List))) {
            var md = Ꮡ(sd.L2.Methods.List, j);
            md.L1.Input = @file.resolveMessageDependency(md.L1.Input, listMethInDeps, depIdx);
            md.L1.Output = @file.resolveMessageDependency(md.L1.Output, listMethOutDeps, depIdx);
            depIdx++;
        }
    }
}

internal static protoreflect.EnumDescriptor resolveEnumDependency⁔(/*this*/ ref File @file, protoreflect.EnumDescriptor ed, int32 i, int32 j) {
    var r = @file.builder.FileRegistry;
    var (rΔ1, ok) = r._<resolverByIndex>(ᐧ); if (ok) {
        var ed2 = rΔ1.FindEnumByIndex(i, j, @file.allEnums, @file.allMessages); if (ed2 != nil) {
            return ed2;
        }
    }
    foreach (var iΔ1 in range(len(@file.allEnums))) {
        var ed2 = Ꮡ(@file.allEnums, iΔ1);
        var evalᴛ1 = ed.FullName();
        if (ed2.L0.FullName == evalᴛ1) {
            return new EnumжEnumDescriptor(ed2);
        }
    }
    var (d, _) = r.FindDescriptorByName(ed.FullName()); if (d != nil) {
        return d._<protoreflect.EnumDescriptor>();
    }
    return ed;
}

internal static protoreflect.MessageDescriptor resolveMessageDependency⁔(/*this*/ ref File @file, protoreflect.MessageDescriptor md, int32 i, int32 j) {
    var r = @file.builder.FileRegistry;
    var (rΔ1, ok) = r._<resolverByIndex>(ᐧ); if (ok) {
        var md2 = rΔ1.FindMessageByIndex(i, j, @file.allEnums, @file.allMessages); if (md2 != nil) {
            return md2;
        }
    }
    foreach (var iΔ1 in range(len(@file.allMessages))) {
        var md2 = Ꮡ(@file.allMessages, iΔ1);
        var evalᴛ1 = md.FullName();
        if (md2.L0.FullName == evalᴛ1) {
            return new MessageжMessageDescriptor(md2);
        }
    }
    var (d, _) = r.FindDescriptorByName(md.FullName()); if (d != nil) {
        return d._<protoreflect.MessageDescriptor>();
    }
    return md;
}

internal static void unmarshalFull⁔(/*this*/ ж<File> Ꮡfd, slice<byte> b) { GoFrame ᒐ = default; try {
    ref var fd = ref Ꮡfd.DerefOrNull();

    var sb = getBuilder();
    defer(putBuilder, sb, ref ᒐ);

    nint enumIdx = default, messageIdx = default, extensionIdx = default, serviceIdx = default;
    slice<byte> rawOptions = default;
    slice<@string> optionImports = default;
    fd.L2 = @new<FileL2>();
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_PublicDependency_field_number: {
                fd.L2.Imports[v].IsPublic = true;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Dependency_field_number: {
                @string path = sb.MakeString(v);
                var (imp, _) = fd.builder.FileRegistry.FindFileByPath(path);
                if (imp == nil) {
                    imp = ((PlaceholderFile)path);
                }
                fd.L2.Imports = append(fd.L2.Imports, new protoreflect.FileImport(FileDescriptor: imp));
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_OptionDependency_field_number: {
                var evalᴛ1 = sb.MakeString(v);
                optionImports = append(optionImports, evalᴛ1);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_EnumType_field_number: {
                Ꮡ(fd.L1.Enums.List, enumIdx).unmarshalFull(v, sb);
                enumIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_MessageType_field_number: {
                Ꮡ(fd.L1.Messages.List, messageIdx).unmarshalFull(v, sb);
                messageIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Extension_field_number: {
                fd.L1.Extensions.List[extensionIdx].unmarshalFull(v, sb);
                extensionIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Service_field_number: {
                Ꮡ(fd.L1.Services.List, serviceIdx).unmarshalFull(v, sb);
                serviceIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    var evalᴛ2 = Ꮡfd.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.File), rawOptions);
    fd.L2.Options = evalᴛ2;
    if (len(optionImports) > 0) {
        ref var imps = ref heap<FileImports>(out var Ꮡimps);
        ref var once = ref heap(new sync.Once(), out var Ꮡonce);
        var optionImportsʗ1 = optionImports;
        fd.L2.OptionImports = [GoFunc("(*File).unmarshalFull.func1")] () => {
            var optionImportsʗ2 = optionImportsʗ1;
            Ꮡonce.Do([GoFunc("(*File).unmarshalFull.func1.1")] () => {
                Ꮡimps.ValueSlot = new FileImports(new slice<protoreflect.FileImport>(len(optionImportsʗ2), () => new(nil)));
                foreach (var (i, path) in range(optionImportsʗ2)) {
                    var (imp, _) = Ꮡfd.Value.builder.FileRegistry.FindFileByPath(path);
                    if (imp == nil) {
                        imp = ((PlaceholderFile)path);
                    }
                    Ꮡimps.ValueSlot[i] = new protoreflect.FileImport(FileDescriptor: imp);
                }
            });
            return new FileImportsжFileImports(Ꮡimps);
        };
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void unmarshalFull⁔(/*this*/ ж<Enum> Ꮡed, slice<byte> b, ж<strs.Builder> Ꮡsb) {
    ref var ed = ref Ꮡed.DerefOrNull();
    ref var sb = ref Ꮡsb.DerefOrNull();

    slice<slice<byte>> rawValues = default;
    slice<byte> rawOptions = default;
    if (!ed.L1.eagerValues) {
        ed.L2 = @new<EnumL2>();
    }
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Value_field_number: {
                rawValues = append(rawValues, v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_ReservedName_field_number: {
                var evalᴛ1 = sb.MakeString(v);
                ed.L2.ReservedNames.List = append(ed.L2.ReservedNames.List, (protoreflect.Name)evalᴛ1);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_ReservedRange_field_number: {
                var evalᴛ2 = unmarshalEnumReservedRange(v);
                ed.L2.ReservedRanges.List = append(ed.L2.ReservedRanges.List, evalᴛ2);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    if (!ed.L1.eagerValues && len(rawValues) > 0) {
        ed.L2.Values.List = new slice<EnumValue>(len(rawValues), () => new(nil));
        foreach (var (i, bΔ1) in range(rawValues)) {
            ed.L2.Values.List[i].unmarshalFull(bΔ1, Ꮡsb, ed.L0.ParentFile, new EnumжDescriptor(Ꮡed), i);
        }
    }
    var evalᴛ3 = ed.L0.ParentFile.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Enum), rawOptions);
    ed.L2.Options = evalᴛ3;
}

internal static /*[2]*/ array<protoreflect.EnumNumber> /*r*/ unmarshalEnumReservedRange(slice<byte> b) {
    array<protoreflect.EnumNumber> r = new(2);

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_EnumReservedRange_Start_field_number: {
                r[0] = (protoreflect.EnumNumber)(int32)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumDescriptorProto_EnumReservedRange_End_field_number: {
                r[1] = (protoreflect.EnumNumber)(int32)v;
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
    return r.Clone();
}

internal static void unmarshalFull⁔(/*this*/ ref EnumValue vd, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    vd.L0.ParentFile = pf;
    vd.L0.Parent = pd;
    vd.L0.Index = i;

    slice<byte> rawOptions = default;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumValueDescriptorProto_Number_field_number: {
                vd.L1.Number = (protoreflect.EnumNumber)(int32)v;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.EnumValueDescriptorProto_Name_field_number: {
                vd.L0.FullName = appendFullName(sb, pd.Parent().FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.EnumValueDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    vd.L1.Options = pf.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.EnumValue), rawOptions);
}

internal static void unmarshalFull⁔(/*this*/ ж<Message> Ꮡmd, slice<byte> b, ж<strs.Builder> Ꮡsb) {
    ref var md = ref Ꮡmd.DerefOrNull();
    ref var sb = ref Ꮡsb.DerefOrNull();

    slice<slice<byte>> rawFields = default, rawOneofs = default;
    nint enumIdx = default, messageIdx = default, extensionIdx = default;
    slice<byte> rawOptions = default;
    md.L2 = @new<MessageL2>();
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Field_field_number: {
                rawFields = append(rawFields, v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_OneofDecl_field_number: {
                rawOneofs = append(rawOneofs, v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ReservedName_field_number: {
                var evalᴛ1 = sb.MakeString(v);
                md.L2.ReservedNames.List = append(md.L2.ReservedNames.List, (protoreflect.Name)evalᴛ1);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ReservedRange_field_number: {
                var evalᴛ2 = unmarshalMessageReservedRange(v);
                md.L2.ReservedRanges.List = append(md.L2.ReservedRanges.List, evalᴛ2);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ExtensionRange_field_number: {
                var (r, rawOptionsΔ4) = unmarshalMessageExtensionRange(v);
                var opts = md.L0.ParentFile.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.ExtensionRange), rawOptionsΔ4);
                md.L2.ExtensionRanges.List = append(md.L2.ExtensionRanges.List, r.Clone());
                md.L2.ExtensionRangeOptions = append(md.L2.ExtensionRangeOptions, opts);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_EnumType_field_number: {
                Ꮡ(md.L1.Enums.List, enumIdx).unmarshalFull(v, Ꮡsb);
                enumIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_NestedType_field_number: {
                Ꮡ(md.L1.Messages.List, messageIdx).unmarshalFull(v, Ꮡsb);
                messageIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Extension_field_number: {
                md.L1.Extensions.List[extensionIdx].unmarshalFull(v, Ꮡsb);
                extensionIdx++;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    if (len(rawFields) > 0 || len(rawOneofs) > 0) {
        md.L2.Fields.List = new slice<Field>(len(rawFields), () => new(nil));
        md.L2.Oneofs.List = new slice<Oneof>(len(rawOneofs), () => new(nil));
        foreach (var (i, bΔ1) in range(rawFields)) {
            var fd = Ꮡ(md.L2.Fields.List, i);
            fd.unmarshalFull(bΔ1, Ꮡsb, md.L0.ParentFile, new MessageжDescriptor(Ꮡmd), i);
            if (fd.L1.Cardinality == protoreflect.Required) {
                md.L2.RequiredNumbers.List = append(md.L2.RequiredNumbers.List, fd.L1.Number);
            }
        }
        foreach (var (i, bΔ2) in range(rawOneofs)) {
            var od = Ꮡ(md.L2.Oneofs.List, i);
            od.unmarshalFull(bΔ2, Ꮡsb, md.L0.ParentFile, new MessageжDescriptor(Ꮡmd), i);
        }
    }
    var evalᴛ3 = md.L0.ParentFile.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Message), rawOptions);
    md.L2.Options = evalᴛ3;
}

internal static /*[2]*/ array<protowire.Number> /*r*/ unmarshalMessageReservedRange(slice<byte> b) {
    array<protowire.Number> r = new(2);

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ReservedRange_Start_field_number: {
                r[0] = (protowire.Number)(int32)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ReservedRange_End_field_number: {
                r[1] = (protowire.Number)(int32)v;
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
    return r.Clone();
}

internal static (/*[2]*/ array<protowire.Number> r, slice<byte> rawOptions) unmarshalMessageExtensionRange(slice<byte> b) {
    array<protowire.Number> r = new(2);
    slice<byte> rawOptions = default;

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ExtensionRange_Start_field_number: {
                r[0] = (protowire.Number)(int32)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ExtensionRange_End_field_number: {
                r[1] = (protowire.Number)(int32)v;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.DescriptorProto_ExtensionRange_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    return (r.Clone(), rawOptions);
}

internal static void unmarshalFull⁔(/*this*/ ж<Field> Ꮡfd, slice<byte> b, ж<strs.Builder> Ꮡsb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    ref var fd = ref Ꮡfd.DerefOrNull();
    ref var sb = ref Ꮡsb.DerefOrNull();

    fd.L0.ParentFile = pf;
    fd.L0.Parent = pd;
    fd.L0.Index = i;
    fd.L1.EditionFeatures = featuresFromParentDesc(Ꮡfd.of(Field.ᏑBase).Parent());

    slice<byte> rawTypeName = default;
    slice<byte> rawOptions = default;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Number_field_number: {
                fd.L1.Number = (protowire.Number)(int32)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Label_field_number: {
                fd.L1.Cardinality = (protoreflect.Cardinality)(int8)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Type_field_number: {
                fd.L1.Kind = (protoreflect.Kind)(int8)v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_OneofIndex_field_number: {
                var od = Ꮡ(pd._<ж<Message>>().L2.Oneofs.List, v);
                od.L1.Fields.List = append(od.L1.Fields.List, (protoreflect.FieldDescriptor)(new FieldжFieldDescriptor(Ꮡfd)));
                if (fd.L1.ContainingOneof != nil) {
                    throw panic("oneof type already set");
                }
                fd.L1.ContainingOneof = new OneofжOneofDescriptor(od);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Proto3Optional_field_number: {
                fd.L1.IsProto3Optional = protowire.DecodeBool(v);
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Name_field_number: {
                fd.L0.FullName = appendFullName(Ꮡsb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_JsonName_field_number: {
                fd.L1.StringName.InitJSON(sb.MakeString(v));
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_DefaultValue_field_number: {
                fd.L1.Default.val = protoreflect.ValueOfBytes(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_TypeName_field_number: {
                rawTypeName = v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Options_field_number: {
                fd.unmarshalOptions(v);
                rawOptions = appendOptions(rawOptions, v);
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
    if (fd.L1.Kind == protoreflect.MessageKind && fd.L1.EditionFeatures.IsDelimitedEncoded) {
        fd.L1.Kind = protoreflect.GroupKind;
    }
    if (fd.L1.EditionFeatures.IsLegacyRequired) {
        fd.L1.Cardinality = protoreflect.Required;
    }
    if (rawTypeName != nil) {
        protoreflect.FullName name = makeFullName(Ꮡsb, rawTypeName);
        switch (fd.L1.Kind) {
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            fd.L1.Enum = ((PlaceholderEnum)(@string)name);
            break;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
            fd.L1.Message = ((PlaceholderMessage)(@string)name);
            break;
        }}

    }
    fd.L1.Options = pf.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Field), rawOptions);
}

internal static void unmarshalOptions⁔(/*this*/ ref Field fd, slice<byte> b) {
    UntypedInt FieldOptions_EnforceUTF8 = 13;

    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Packed_field_number: {
                fd.L1.EditionFeatures.IsPacked = protowire.DecodeBool(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Lazy_field_number: {
                fd.L1.IsLazy = protowire.DecodeBool(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == FieldOptions_EnforceUTF8: {
                fd.L1.EditionFeatures.IsUTF8Validated = protowire.DecodeBool(v);
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldOptions_Features_field_number: {
                fd.L1.EditionFeatures = unmarshalFeatureSet(v, fd.L1.EditionFeatures);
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

internal static void unmarshalFull⁔(/*this*/ ref Oneof od, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    od.L0.ParentFile = pf;
    od.L0.Parent = pd;
    od.L0.Index = i;

    slice<byte> rawOptions = default;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.OneofDescriptorProto_Name_field_number: {
                od.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.OneofDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    od.L1.Options = pf.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Oneof), rawOptions);
}

internal static void unmarshalFull⁔(/*this*/ ref Extension xd, slice<byte> b, ж<strs.Builder> Ꮡsb) {
    ref var sb = ref Ꮡsb.DerefOrNull();

    slice<byte> rawTypeName = default;
    slice<byte> rawOptions = default;
    xd.L2 = @new<ExtensionL2>();
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Proto3Optional_field_number: {
                var evalᴛ1 = protowire.DecodeBool(v);
                xd.L2.IsProto3Optional = evalᴛ1;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_JsonName_field_number: {
                var evalᴛ2 = sb.MakeString(v);
                xd.L2.ᏑStringName.InitJSON(evalᴛ2);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_DefaultValue_field_number: {
                var evalᴛ3 = protoreflect.ValueOfBytes(v);
                xd.L2.Default.val = evalᴛ3;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_TypeName_field_number: {
                rawTypeName = v;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FieldDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    if (rawTypeName != nil) {
        protoreflect.FullName name = makeFullName(Ꮡsb, rawTypeName);
        switch (xd.L1.Kind) {
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            xd.L2.Enum = ((PlaceholderEnum)(@string)name);
            break;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
            xd.L2.Message = ((PlaceholderMessage)(@string)name);
            break;
        }}

    }
    var evalᴛ4 = xd.L0.ParentFile.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Field), rawOptions);
    xd.L2.Options = evalᴛ4;
}

internal static void unmarshalFull⁔(/*this*/ ж<Service> Ꮡsd, slice<byte> b, ж<strs.Builder> sb) {
    ref var sd = ref Ꮡsd.DerefOrNull();

    slice<slice<byte>> rawMethods = default;
    slice<byte> rawOptions = default;
    sd.L2 = @new<ServiceL2>();
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.ServiceDescriptorProto_Method_field_number: {
                rawMethods = append(rawMethods, v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.ServiceDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    if (len(rawMethods) > 0) {
        sd.L2.Methods.List = new slice<Method>(len(rawMethods), () => new(nil));
        foreach (var (i, bΔ1) in range(rawMethods)) {
            sd.L2.Methods.List[i].unmarshalFull(bΔ1, sb, sd.L0.ParentFile, new ServiceжDescriptor(Ꮡsd), i);
        }
    }
    var evalᴛ1 = sd.L0.ParentFile.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Service), rawOptions);
    sd.L2.Options = evalᴛ1;
}

internal static void unmarshalFull⁔(/*this*/ ref Method md, slice<byte> b, ж<strs.Builder> sb, ж<File> pf, protoreflect.Descriptor pd, nint i) {
    md.L0.ParentFile = pf;
    md.L0.Parent = pd;
    md.L0.Index = i;

    slice<byte> rawOptions = default;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_ClientStreaming_field_number: {
                md.L1.IsStreamingClient = protowire.DecodeBool(v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_ServerStreaming_field_number: {
                md.L1.IsStreamingServer = protowire.DecodeBool(v);
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_Name_field_number: {
                md.L0.FullName = appendFullName(sb, pd.FullName(), v);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_InputType_field_number: {
                md.L1.Input = ((PlaceholderMessage)(@string)makeFullName(sb, v));
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_OutputType_field_number: {
                md.L1.Output = ((PlaceholderMessage)(@string)makeFullName(sb, v));
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.MethodDescriptorProto_Options_field_number: {
                rawOptions = appendOptions(rawOptions, v);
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
    md.L1.Options = pf.of(File.Ꮡbuilder).optionsUnmarshaler(Ꮡvar(static () => ref descopts.Method), rawOptions);
}

internal static slice<byte> appendOptions(slice<byte> dst, slice<byte> src) {
    if (dst == nil) {
        dst = [];
    }
    return appendꓸꓸꓸ(dst, src);
}

internal static Func<protoreflect.ProtoMessage> optionsUnmarshaler⁔(/*this*/ ж<Builder> Ꮡdb, ж<protoreflect.ProtoMessage> p, slice<byte> b) {
    if (b == nil) {
        return default;
    }
    ref var opts = ref heap<protoreflect.ProtoMessage>(out var Ꮡopts);
    ref var once = ref heap(new sync.Once(), out var Ꮡonce);
    var bʗ1 = b;
    return [GoFunc("(*Builder).optionsUnmarshaler.func1")] () => {
        var bʗ2 = bʗ1;
        Ꮡonce.Do([GoFunc("(*Builder).optionsUnmarshaler.func1.1")] () => {
            if (p.ValueSlot == nil) {
                throw panic("Descriptor.Options called without importing the descriptor package");
            }
            Ꮡopts.ValueSlot = reflect.New(reflect.TypeOf(p.ValueSlot).Elem()).Interface()._<protoreflect.ProtoMessage>();
            var err = (new proto.UnmarshalOptions(
                AllowPartial: true,
                Resolver: Ꮡdb.Value.TypeResolver
            )).Unmarshal(bʗ2, Ꮡopts.ValueSlot); if (err != nil) {
                throw panic(err);
            }
        });
        return Ꮡopts.ValueSlot;
    };
}

} // end filedesc_package
