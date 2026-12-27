// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {


partial interface Builder_FileRegistry /*dyn*/ {
    (protoreflect.FileDescriptor, error) FindFileByPath(@string _);
    (protoreflect.Descriptor, error) FindDescriptorByName(protoreflect.FullName _);
    error RegisterFile(protoreflect.FileDescriptor _);
}

partial struct Builder {
    public @string GoPackagePath;
    public slice<byte> RawDescriptor;
    public int32 NumEnums;
    public int32 NumMessages;
    public int32 NumExtensions;
    public int32 NumServices;
    public google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver TypeResolver;
    public Builder_FileRegistry FileRegistry;
}

partial interface resolverByIndex {
    protoreflect.EnumDescriptor FindEnumByIndex(int32 _Δp0, int32 _Δp1, slice<Enum> _Δp2, slice<Message> _Δp3);
    protoreflect.MessageDescriptor FindMessageByIndex(int32 _Δp0, int32 _Δp1, slice<Enum> _Δp2, slice<Message> _Δp3);
}

internal const int32 listFieldDeps = /* iota */ 0;
internal const int32 listExtTargets = 1;
internal const int32 listExtDeps = 2;
internal const int32 listMethInDeps = 3;
internal const int32 listMethOutDeps = 4;

partial struct Out {
    public protoreflect.FileDescriptor File;
    public slice<Enum> Enums;
    public slice<Message> Messages;
    public slice<Extension> Extensions;
    public slice<Service> Services;
}

internal static partial Out /*out*/ Build⁔(/*this*/ Builder db) {
    Out @out = default;

    if (db.NumEnums + db.NumMessages + db.NumExtensions + db.NumServices == 0) {
        db.unmarshalCounts(db.RawDescriptor, true);
    }

    if (db.TypeResolver == nil) {
        db.TypeResolver = new protoregistry_TypesжunmarshalInputᴛ1_Resolver(protoregistry.GlobalTypes);
    }
    if (db.FileRegistry == nil) {
        db.FileRegistry = new protoregistry_FilesжBuilder_FileRegistry(protoregistry.GlobalFiles);
    }

    var fd = newRawFile(db);
    @out.File = new FileжFileDescriptor(fd);
    @out.Enums = fd.allEnums;
    @out.Messages = fd.allMessages;
    @out.Extensions = fd.allExtensions;
    @out.Services = fd.allServices;

    var err = db.FileRegistry.RegisterFile(new FileжFileDescriptor(fd)); if (err != nil) {
        throw panic(err);
    }
    return @out;
}

internal static void unmarshalCounts⁔(/*this*/ ref Builder db, slice<byte> b, bool isFile) {
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            if (isFile) {
                switch (num) {
                case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_EnumType_field_number: {
                    db.NumEnums++;
                    break;
                }
                case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_MessageType_field_number: {
                    db.unmarshalCounts(v, false);
                    db.NumMessages++;
                    break;
                }
                case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Extension_field_number: {
                    db.NumExtensions++;
                    break;
                }
                case var ᴛ2 when ᴛ2 == genid.FileDescriptorProto_Service_field_number: {
                    db.NumServices++;
                    break;
                }}

            } else {
                switch (num) {
                case var ᴛ2 when ᴛ2 == genid.DescriptorProto_EnumType_field_number: {
                    db.NumEnums++;
                    break;
                }
                case var ᴛ2 when ᴛ2 == genid.DescriptorProto_NestedType_field_number: {
                    db.unmarshalCounts(v, false);
                    db.NumMessages++;
                    break;
                }
                case var ᴛ2 when ᴛ2 == genid.DescriptorProto_Extension_field_number: {
                    db.NumExtensions++;
                    break;
                }}

            }
            break;
        }
        default: {
            nint m = protowire.ConsumeFieldValue(num, typ, b);
            b = b.slice(m);
            break;
        }}

    }
}

} // end filedesc_package
