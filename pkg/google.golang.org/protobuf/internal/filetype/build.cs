// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using pimpl = global::go.google.golang.org.protobuf.@internal.impl_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using impl = global::go.google.golang.org.protobuf.@internal.impl_package;

partial class filetype_package {

partial interface Builder_TypeRegistry /*dyn*/ {
    error RegisterMessage(protoreflect.MessageType _);
    error RegisterEnum(protoreflect.EnumType _);
    error RegisterExtension(protoreflect.ExtensionType _);
}

partial struct Builder {
    public filedesc.Builder File;
    public slice<any> GoTypes;
    public slice<int32> DependencyIndexes;
    public slice<pimpl.EnumInfo> EnumInfos;
    public slice<pimpl.MessageInfo> MessageInfos;
    public slice<pimpl.ExtensionInfo> ExtensionInfos;
    public Builder_TypeRegistry TypeRegistry;
}

partial struct Out {
    public protoreflect.FileDescriptor File;
}

internal static Out /*out*/ Build⁔(/*this*/ Builder tb) {
    Out @out = default;

    if (tb.File.FileRegistry == nil) {
        tb.File.FileRegistry = new protoregistry_FilesжBuilder_FileRegistry(protoregistry.GlobalFiles);
    }
    tb.File.FileRegistry = new resolverByIndexжBuilder_FileRegistry(Ꮡ(new resolverByIndex(
        goTypes: tb.GoTypes,
        depIdxs: tb.DependencyIndexes,
        fileRegistry: filedesc_Builder_FileRegistryᴠfileRegistry.ᐧFrom(tb.File.FileRegistry)
    )));

    if (tb.TypeRegistry == nil) {
        tb.TypeRegistry = new protoregistry_TypesжBuilder_TypeRegistry(protoregistry.GlobalTypes);
    }

    var fbOut = tb.File.Build();
    @out.File = fbOut.File;

    var enumGoTypes = tb.GoTypes.slice(0, len(fbOut.Enums));
    if (len(tb.EnumInfos) != len(fbOut.Enums)) {
        throw panic("mismatching enum lengths");
    }
    if (len(fbOut.Enums) > 0) {
        foreach (var i in range(len(fbOut.Enums))) {
            tb.EnumInfos[i] = new pimpl.EnumInfo(
                GoReflectType: reflect.TypeOf(enumGoTypes[i]),
                Desc: new filedesc.EnumжEnumDescriptor(Ꮡ(fbOut.Enums, i))
            );
            var err = tb.TypeRegistry.RegisterEnum(new impl_EnumInfoжEnumType(Ꮡ(tb.EnumInfos, i))); if (err != nil) {
                throw panic(err);
            }
        }
    }

    var messageGoTypes = tb.GoTypes.slice(len(fbOut.Enums)).slice(0, len(fbOut.Messages));
    if (len(tb.MessageInfos) != len(fbOut.Messages)) {
        throw panic("mismatching message lengths");
    }
    if (len(fbOut.Messages) > 0) {
        foreach (var i in range(len(fbOut.Messages))) {
            if (messageGoTypes[i] == nil) {
                continue;
            }

            tb.MessageInfos[i].GoReflectType = reflect.TypeOf(messageGoTypes[i]);
            tb.MessageInfos[i].Desc = new filedesc.MessageжMessageDescriptor(Ꮡ(fbOut.Messages, i));

            var err = tb.TypeRegistry.RegisterMessage(new pimpl.MessageInfoжMessageType(Ꮡ(tb.MessageInfos, i))); if (err != nil) {
                throw panic(err);
            }
        }

        if (@out.File.Path() == "google/protobuf/descriptor.proto"u8 && @out.File.Package() == "google.protobuf"u8) {
            foreach (var i in range(len(fbOut.Messages))) {
                var exprᴛ1 = fbOut.Messages[i].Base.Name();
                switch (ᐧ) {
                case {} when exprᴛ1 == (protoreflect.Name)("FileOptions"u8): {
                    descopts.File = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("EnumOptions"u8): {
                    descopts.Enum = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("EnumValueOptions"u8): {
                    descopts.EnumValue = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("MessageOptions"u8): {
                    descopts.Message = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("FieldOptions"u8): {
                    descopts.Field = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("OneofOptions"u8): {
                    descopts.Oneof = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("ExtensionRangeOptions"u8): {
                    descopts.ExtensionRange = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("ServiceOptions"u8): {
                    descopts.Service = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }
                case {} when exprᴛ1 == (protoreflect.Name)("MethodOptions"u8): {
                    descopts.Method = messageGoTypes[i]._<protoreflect.ProtoMessage>();
                    break;
                }}

            }
        }
    }

    if (len(tb.ExtensionInfos) != len(fbOut.Extensions)) {
        throw panic("mismatching extension lengths");
    }
    int32 depIdx = default;
    foreach (var i in range(len(fbOut.Extensions))) {
        const int32 listExtDeps = 2;
        reflect.Type goType = default;
        switch (fbOut.Extensions[i].L1.Kind) {
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            var j = ((Func<depIdxs, int32, int32, int32>)(filetype_package.Get⁔))(tb.DependencyIndexes, listExtDeps, depIdx);
            goType = reflect.TypeOf(tb.GoTypes[j]);
            depIdx++;
            break;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
            var j = ((Func<depIdxs, int32, int32, int32>)(filetype_package.Get⁔))(tb.DependencyIndexes, listExtDeps, depIdx);
            goType = reflect.TypeOf(tb.GoTypes[j]);
            depIdx++;
            break;
        }
        default: {
            goType = goTypeForPBKind[fbOut.Extensions[i].L1.Kind];
            break;
        }}

        if (fbOut.Extensions[i].IsList()) {
            goType = reflect.SliceOf(goType);
        }

        pimpl.InitExtensionInfo(Ꮡ(tb.ExtensionInfos, i), new filedesc.ExtensionжFieldDescriptor(Ꮡ(fbOut.Extensions, i)), goType);

        var err = tb.TypeRegistry.RegisterExtension(new pimpl.ExtensionInfoжExtensionType(Ꮡ(tb.ExtensionInfos, i))); if (err != nil) {
            throw panic(err);
        }
    }

    return @out;
}

internal static map<protoreflect.Kind, reflect.Type> goTypeForPBKind = new map<protoreflect.Kind, reflect.Type>{[protoreflect.BoolKind] = reflect.TypeOf((bool)false), [protoreflect.Int32Kind] = reflect.TypeOf((int32)0), [protoreflect.Sint32Kind] = reflect.TypeOf((int32)0), [protoreflect.Sfixed32Kind] = reflect.TypeOf((int32)0), [protoreflect.Int64Kind] = reflect.TypeOf((int64)0), [protoreflect.Sint64Kind] = reflect.TypeOf((int64)0), [protoreflect.Sfixed64Kind] = reflect.TypeOf((int64)0), [protoreflect.Uint32Kind] = reflect.TypeOf((uint32)0), [protoreflect.Fixed32Kind] = reflect.TypeOf((uint32)0), [protoreflect.Uint64Kind] = reflect.TypeOf((uint64)0), [protoreflect.Fixed64Kind] = reflect.TypeOf((uint64)0), [protoreflect.FloatKind] = reflect.TypeOf((float32)0F), [protoreflect.DoubleKind] = reflect.TypeOf((float64)0D), [protoreflect.StringKind] = reflect.TypeOf((@string)""u8), [protoreflect.BytesKind] = reflect.TypeOf(slice<byte>(default))
};

partial struct depIdxs /*[]int32*/;

internal static int32 Get⁔(/*this*/ depIdxs x, int32 i, int32 j) {
    return x[x[(int32)len(x) - i - 1] + j];
}

partial struct resolverByIndex {
    internal slice<any> goTypes;
    internal depIdxs depIdxs;
    /*embed*/ internal fileRegistry fileRegistry;
}

partial interface fileRegistry {
    (protoreflect.FileDescriptor, error) FindFileByPath(@string _);
    (protoreflect.Descriptor, error) FindDescriptorByName(protoreflect.FullName _);
    error RegisterFile(protoreflect.FileDescriptor _);
}

internal static protoreflect.EnumDescriptor FindEnumByIndex⁔(/*this*/ ref resolverByIndex r, int32 i, int32 j, slice<filedesc.Enum> es, slice<filedesc.Message> ms) {
    nint depIdx = (nint)r.depIdxs.Get(i, j); if ((nint)depIdx < len(es) + len(ms)) {
        return new filedesc.EnumжEnumDescriptor(Ꮡ(es, depIdx));
    } else {
        return new pimpl.Export().EnumDescriptorOf(r.goTypes[depIdx]);
    }
}

internal static protoreflect.MessageDescriptor FindMessageByIndex⁔(/*this*/ ref resolverByIndex r, int32 i, int32 j, slice<filedesc.Enum> es, slice<filedesc.Message> ms) {
    nint depIdx = (nint)r.depIdxs.Get(i, j); if (depIdx < len(es) + len(ms)) {
        return new filedesc.MessageжMessageDescriptor(Ꮡ(ms, depIdx - len(es)));
    } else {
        return new pimpl.Export().MessageDescriptorOf(r.goTypes[depIdx]);
    }
}

} // end filetype_package
