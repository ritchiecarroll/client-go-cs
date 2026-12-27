// Protocol Buffers - Google's data interchange format
// Copyright 2008 Google Inc.  All rights reserved.
// https://developers.google.com/protocol-buffers/
//
// Redistribution and use in source and binary forms, with or without
// modification, are permitted provided that the following conditions are
// met:
//
//     * Redistributions of source code must retain the above copyright
// notice, this list of conditions and the following disclaimer.
//     * Redistributions in binary form must reproduce the above
// copyright notice, this list of conditions and the following disclaimer
// in the documentation and/or other materials provided with the
// distribution.
//     * Neither the name of Google Inc. nor the names of its
// contributors may be used to endorse or promote products derived from
// this software without specific prior written permission.
//
// THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
// "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
// LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
// A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
// OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
// SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
// LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
// DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
// THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
// (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
// OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

namespace go.google.golang.org.protobuf.types.known;

using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoimpl = global::go.google.golang.org.protobuf.runtime.protoimpl_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using @unsafe = unsafe_package;
using System.Runtime.CompilerServices;
using filetype = global::go.google.golang.org.protobuf.@internal.filetype_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using impl = global::go.google.golang.org.protobuf.@internal.impl_package;

partial class anypb_package {

partial struct Any {
    internal impl.MessageState state; /*`protogen:"open.v1"`*/
    public @string TypeUrl; /*`protobuf:"bytes,1,opt,name=type_url,json=typeUrl,proto3" json:"type_url,omitempty"`*/
    public slice<byte> Value; /*`protobuf:"bytes,2,opt,name=value,proto3" json:"value,omitempty"`*/
    internal protoimplꓸUnknownFields unknownFields;
    internal protoimplꓸSizeCache sizeCache;
}

public static (ж<Any>, error) New(protoreflect.ProtoMessage src) {
    var dst = @new<Any>();
    var err = dst.MarshalFrom(src); if (err != nil) {
        return (default, err);
    }
    return (dst, default);
}

public static partial error MarshalFrom(ж<Any> Ꮡdst, protoreflect.ProtoMessage src, proto.MarshalOptions opts) {
    ref var dst = ref Ꮡdst.DerefOrNull();

    @string urlPrefix = "type.googleapis.com/";
    if (src == nil) {
        return protoimpl.X.NewError("invalid nil source message");
    }
    var (b, err) = opts.Marshal(src);
    if (err != nil) {
        return err;
    }
    dst.TypeUrl = urlPrefix + ((@string)src.ProtoReflect().Descriptor().FullName());
    dst.Value = b;
    return default;
}

public static partial error UnmarshalTo(ж<Any> src, protoreflect.ProtoMessage dst, proto.UnmarshalOptions opts) {
    if (src == nil) {
        return protoimpl.X.NewError("invalid nil source message");
    }
    if (!src.MessageIs(dst)) {
        protoreflect.FullName got = dst.ProtoReflect().Descriptor().FullName();
        protoreflect.FullName want = src.MessageName();
        return protoimpl.X.NewError("mismatched message type: got %q, want %q", got, want);
    }
    return opts.Unmarshal(src.GetValue(), dst);
}

public static partial (protoreflect.ProtoMessage dst, error err) UnmarshalNew(ж<Any> src, proto.UnmarshalOptions opts) {
    protoreflect.ProtoMessage dst = default;
    error err = default;

    if (src.GetTypeUrl() == ""u8) {
        return (default, protoimpl.X.NewError("invalid empty type URL"));
    }
    if (opts.Resolver == nil) {
        opts.Resolver = new protoregistry_TypesжunmarshalInputᴛ1_Resolver(protoregistry.GlobalTypes);
    }
    var (r, ok) = opts.Resolver._<protoregistry.MessageTypeResolver>(ᐧ);
    if (!ok) {
        return (default, protoregistry.NotFound);
    }
    (var mt, err) = r.FindMessageByURL(src.GetTypeUrl());
    if (err != nil) {
        if (AreEqual(err, protoregistry.NotFound)) {
            return (default, err);
        }
        var evalᴛ1 = src.GetTypeUrl();
        return (default, protoimpl.X.NewError("could not resolve %q: %v", evalᴛ1, err));
    }
    dst = mt.New().Interface();
    return (dst, opts.Unmarshal(src.GetValue(), dst));
}

internal static partial bool MessageIs⁔(/*this*/ ж<Any> Ꮡx, protoreflect.ProtoMessage m) {
    if (m == nil) {
        return false;
    }
    @string url = Ꮡx.GetTypeUrl();
    @string name = (@string)m.ProtoReflect().Descriptor().FullName();
    if (!strings.HasSuffix(url, name)) {
        return false;
    }
    return len(url) == len(name) || url[len(url) - len(name) - 1] == '/';
}

internal static protoreflect.FullName MessageName⁔(/*this*/ ж<Any> Ꮡx) {
    @string url = Ꮡx.GetTypeUrl();
    protoreflect.FullName name = (protoreflect.FullName)url;
    nint i = strings.LastIndexByte(url, (byte)'/'); if (i >= 0) {
        name = name.slice(i + len("/"));
    }
    if (!name.IsValid()) {
        return (@string)""u8;
    }
    return name;
}

internal static partial error MarshalFrom⁔(/*this*/ ж<Any> Ꮡx, protoreflect.ProtoMessage m) {
    return MarshalFrom(Ꮡx, m, new proto.MarshalOptions());
}

internal static partial error UnmarshalTo⁔(/*this*/ ж<Any> Ꮡx, protoreflect.ProtoMessage m) {
    return UnmarshalTo(Ꮡx, m, new proto.UnmarshalOptions());
}

internal static partial (protoreflect.ProtoMessage, error) UnmarshalNew⁔(/*this*/ ж<Any> Ꮡx) {
    return UnmarshalNew(Ꮡx, new proto.UnmarshalOptions());
}

internal static void Reset⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Any();
    var mi = Ꮡ(file_google_protobuf_any_proto_msgTypes, 0);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Any> Ꮡx) {
    return protoimpl.X.MessageStringOf(new AnyжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Any _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Any> Ꮡx) {
    var mi = Ꮡ(file_google_protobuf_any_proto_msgTypes, 0);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Any _) {
    return (file_google_protobuf_any_proto_rawDescGZIP(), slice<nint>([0]));
}

internal static @string GetTypeUrl⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.TypeUrl;
    }
    return "";
}

internal static slice<byte> GetValue⁔(/*this*/ ж<Any> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

public static protoreflect.FileDescriptor File_google_protobuf_any_proto;

internal static readonly @string file_google_protobuf_any_proto_rawDesc = ((@string)(new byte[]{0x0a, 0x19, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2f, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x2f, 0x61, 0x6e, 0x79, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x12, 0x0f, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x22, 0x36, 0x0a, 0x03, 0x41, 0x6e, 0x79, 0x12, 0x19, 0x0a, 0x08, 0x74, 0x79, 0x70, 0x65, 0x5f, 0x75, 0x72, 0x6c, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x74, 0x79, 0x70, 0x65, 0x55, 0x72, 0x6c, 0x12, 0x14, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x0c, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x42, 0x76, 0x0a, 0x13, 0x63, 0x6f, 0x6d, 0x2e, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x42, 0x08, 0x41, 0x6e, 0x79, 0x50, 0x72, 0x6f, 0x74, 0x6f, 0x50, 0x01, 0x5a, 0x2c, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x67, 0x6f, 0x6c, 0x61, 0x6e, 0x67, 0x2e, 0x6f, 0x72, 0x67, 0x2f, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x2f, 0x74, 0x79, 0x70, 0x65, 0x73, 0x2f, 0x6b, 0x6e, 0x6f, 0x77, 0x6e, 0x2f, 0x61, 0x6e, 0x79, 0x70, 0x62, 0xa2, 0x02, 0x03, 0x47, 0x50, 0x42, 0xaa, 0x02, 0x1e, 0x47, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x50, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66, 0x2e, 0x57, 0x65, 0x6c, 0x6c, 0x4b, 0x6e, 0x6f, 0x77, 0x6e, 0x54, 0x79, 0x70, 0x65, 0x73, 0x62, 0x06, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x33}));

internal static readonly ж<sync.Once> Ꮡfile_google_protobuf_any_proto_rawDescOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once file_google_protobuf_any_proto_rawDescOnce => ref ((StaticBox<sync.Once>)Ꮡfile_google_protobuf_any_proto_rawDescOnce).ValueSlot;
internal static slice<byte> file_google_protobuf_any_proto_rawDescData;

internal static slice<byte> file_google_protobuf_any_proto_rawDescGZIP() {
    Ꮡfile_google_protobuf_any_proto_rawDescOnce.Do([GoFunc("file_google_protobuf_any_proto_rawDescGZIP.func1")] () => {
        file_google_protobuf_any_proto_rawDescData = protoimpl.X.CompressGZIP(@unsafe.Slice(@unsafe.StringData(file_google_protobuf_any_proto_rawDesc), len(file_google_protobuf_any_proto_rawDesc)));
    });
    return file_google_protobuf_any_proto_rawDescData;
}

internal static readonly ж<slice<impl.MessageInfo>> Ꮡfile_google_protobuf_any_proto_msgTypes = new StaticBox<slice<impl.MessageInfo>>(new slice<impl.MessageInfo>(1, () => new(nil)));
internal static ref slice<impl.MessageInfo> file_google_protobuf_any_proto_msgTypes => ref ((StaticBox<slice<impl.MessageInfo>>)Ꮡfile_google_protobuf_any_proto_msgTypes).ValueSlot;
internal static slice<any> file_google_protobuf_any_proto_goTypes = [
    (ж<Any>)nil
];
internal static slice<int32> file_google_protobuf_any_proto_depIdxs = [
    0,
    0,
    0,
    0,
    0
];

[MethodImpl(MethodImplOptions.NoInlining)] internal static void init() { file_google_protobuf_any_proto_init(); }
internal partial struct file_google_protobuf_any_proto_init_x /*dyn*/ {
}

internal static partial void file_google_protobuf_any_proto_init() {
    if (File_google_protobuf_any_proto != nil) {
        return;
    }
    var @out = new protoimplꓸTypeBuilder(
        File: new protoimplꓸDescBuilder(
            GoPackagePath: reflect.TypeOf(new file_google_protobuf_any_proto_init_x()).PkgPath(),
            RawDescriptor: @unsafe.Slice(@unsafe.StringData(file_google_protobuf_any_proto_rawDesc), len(file_google_protobuf_any_proto_rawDesc)),
            NumEnums: 0,
            NumMessages: 1,
            NumExtensions: 0,
            NumServices: 0
        ),
        GoTypes: file_google_protobuf_any_proto_goTypes,
        DependencyIndexes: file_google_protobuf_any_proto_depIdxs,
        MessageInfos: file_google_protobuf_any_proto_msgTypes
    ).Build();
    File_google_protobuf_any_proto = @out.File;
    file_google_protobuf_any_proto_goTypes = default;
    file_google_protobuf_any_proto_depIdxs = default;
}

} // end anypb_package
