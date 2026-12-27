// Copyright 2017 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models.extensions;

using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoimpl = global::go.google.golang.org.protobuf.runtime.protoimpl_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using reflect = reflect_package;
using sync = sync_package;
using @unsafe = unsafe_package;
using System.Runtime.CompilerServices;
using filetype = global::go.google.golang.org.protobuf.@internal.filetype_package;
using global::go.google.golang.org.protobuf.@internal;
using impl = global::go.google.golang.org.protobuf.@internal.impl_package;

partial class gnostic_extension_v1_package {

internal static protoimpl.EnforceVersion _ᴛ1ʗ => /* protoimpl.EnforceVersion(20 - protoimpl.MinVersion) */ 20;
internal static protoimpl.EnforceVersion _ᴛ2ʗ => /* protoimpl.EnforceVersion(protoimpl.MaxVersion - 20) */ 16;

partial struct Version {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public int32 Major; /*`protobuf:"varint,1,opt,name=major,proto3" json:"major,omitempty"`*/
    public int32 Minor; /*`protobuf:"varint,2,opt,name=minor,proto3" json:"minor,omitempty"`*/
    public int32 Patch; /*`protobuf:"varint,3,opt,name=patch,proto3" json:"patch,omitempty"`*/
    public @string Suffix; /*`protobuf:"bytes,4,opt,name=suffix,proto3" json:"suffix,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Version> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Version();
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 0);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Version> Ꮡx) {
    return protoimpl.X.MessageStringOf(new VersionжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Version _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Version> Ꮡx) {
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 0);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Version _) {
    return (file_extensions_extension_proto_rawDescGZIP(), slice<nint>([0]));
}

internal static int32 GetMajor⁔(/*this*/ ж<Version> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Major;
    }
    return 0;
}

internal static int32 GetMinor⁔(/*this*/ ж<Version> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Minor;
    }
    return 0;
}

internal static int32 GetPatch⁔(/*this*/ ж<Version> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Patch;
    }
    return 0;
}

internal static @string GetSuffix⁔(/*this*/ ж<Version> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Suffix;
    }
    return "";
}

partial struct ExtensionHandlerRequest {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public ж<Wrapper> Wrapper; /*`protobuf:"bytes,1,opt,name=wrapper,proto3" json:"wrapper,omitempty"`*/
    public ж<Version> CompilerVersion; /*`protobuf:"bytes,2,opt,name=compiler_version,json=compilerVersion,proto3" json:"compiler_version,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ExtensionHandlerRequest> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ExtensionHandlerRequest();
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 1);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ExtensionHandlerRequest> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExtensionHandlerRequestжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ExtensionHandlerRequest _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ExtensionHandlerRequest> Ꮡx) {
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 1);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ExtensionHandlerRequest _) {
    return (file_extensions_extension_proto_rawDescGZIP(), slice<nint>([1]));
}

internal static ж<Wrapper> GetWrapper⁔(/*this*/ ж<ExtensionHandlerRequest> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Wrapper;
    }
    return default;
}

internal static ж<Version> GetCompilerVersion⁔(/*this*/ ж<ExtensionHandlerRequest> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.CompilerVersion;
    }
    return default;
}

partial struct ExtensionHandlerResponse {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public bool Handled; /*`protobuf:"varint,1,opt,name=handled,proto3" json:"handled,omitempty"`*/
    public slice<@string> Errors; /*`protobuf:"bytes,2,rep,name=errors,proto3" json:"errors,omitempty"`*/
    public ж<anypb.Any> Value; /*`protobuf:"bytes,3,opt,name=value,proto3" json:"value,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new ExtensionHandlerResponse();
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 2);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    return protoimpl.X.MessageStringOf(new ExtensionHandlerResponseжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref ExtensionHandlerResponse _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 2);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref ExtensionHandlerResponse _) {
    return (file_extensions_extension_proto_rawDescGZIP(), slice<nint>([2]));
}

internal static bool GetHandled⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Handled;
    }
    return false;
}

internal static slice<@string> GetErrors⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Errors;
    }
    return default;
}

internal static ж<anypb.Any> GetValue⁔(/*this*/ ж<ExtensionHandlerResponse> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Value;
    }
    return default;
}

partial struct Wrapper {
    internal impl.MessageState state;
    internal protoimplꓸSizeCache sizeCache;
    internal protoimplꓸUnknownFields unknownFields;
    public @string Version; /*`protobuf:"bytes,1,opt,name=version,proto3" json:"version,omitempty"`*/
    public @string ExtensionName; /*`protobuf:"bytes,2,opt,name=extension_name,json=extensionName,proto3" json:"extension_name,omitempty"`*/
    public @string Yaml; /*`protobuf:"bytes,3,opt,name=yaml,proto3" json:"yaml,omitempty"`*/
}

internal static void Reset⁔(/*this*/ ж<Wrapper> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = new Wrapper();
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 3);
    var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
    ms.StoreMessageInfo(mi);
}

internal static @string String⁔(/*this*/ ж<Wrapper> Ꮡx) {
    return protoimpl.X.MessageStringOf(new WrapperжProtoMessage(Ꮡx));
}

internal static void ProtoMessage⁔(/*this*/ ref Wrapper _) { }

internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<Wrapper> Ꮡx) {
    var mi = Ꮡ(file_extensions_extension_proto_msgTypes, 3);
    if (Ꮡx != nil) {
        var ms = protoimpl.X.MessageStateOf(new protoimplꓸPointer(@unsafe.Pointer.FromPinnedBox(Ꮡx)));
        if (ms.LoadMessageInfo() == nil) {
            ms.StoreMessageInfo(mi);
        }
        return new impl_messageStateжMessage(ms);
    }
    return mi.MessageOf(Ꮡx.OrTypedNil());
}

internal static (slice<byte>, slice<nint>) Descriptor⁔(/*this*/ ref Wrapper _) {
    return (file_extensions_extension_proto_rawDescGZIP(), slice<nint>([3]));
}

internal static @string GetVersion⁔(/*this*/ ж<Wrapper> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Version;
    }
    return "";
}

internal static @string GetExtensionName⁔(/*this*/ ж<Wrapper> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.ExtensionName;
    }
    return "";
}

internal static @string GetYaml⁔(/*this*/ ж<Wrapper> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx != nil) {
        return x.Yaml;
    }
    return "";
}

public static protoreflect.FileDescriptor File_extensions_extension_proto;

[GoLazy] partial class lazyᴛfile_extensions_extension_proto_rawDesc { internal static slice<byte> file_extensions_extension_proto_rawDesc = [
    0x0a, 0x1a, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x73, 0x2f, 0x65, 0x78, 0x74,
    0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x12, 0x14, 0x67, 0x6e,
    0x6f, 0x73, 0x74, 0x69, 0x63, 0x2e, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x2e,
    0x76, 0x31, 0x1a, 0x19, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2f, 0x70, 0x72, 0x6f, 0x74, 0x6f,
    0x62, 0x75, 0x66, 0x2f, 0x61, 0x6e, 0x79, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x22, 0x63, 0x0a,
    0x07, 0x56, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e, 0x12, 0x14, 0x0a, 0x05, 0x6d, 0x61, 0x6a, 0x6f,
    0x72, 0x18, 0x01, 0x20, 0x01, 0x28, 0x05, 0x52, 0x05, 0x6d, 0x61, 0x6a, 0x6f, 0x72, 0x12, 0x14,
    0x0a, 0x05, 0x6d, 0x69, 0x6e, 0x6f, 0x72, 0x18, 0x02, 0x20, 0x01, 0x28, 0x05, 0x52, 0x05, 0x6d,
    0x69, 0x6e, 0x6f, 0x72, 0x12, 0x14, 0x0a, 0x05, 0x70, 0x61, 0x74, 0x63, 0x68, 0x18, 0x03, 0x20,
    0x01, 0x28, 0x05, 0x52, 0x05, 0x70, 0x61, 0x74, 0x63, 0x68, 0x12, 0x16, 0x0a, 0x06, 0x73, 0x75,
    0x66, 0x66, 0x69, 0x78, 0x18, 0x04, 0x20, 0x01, 0x28, 0x09, 0x52, 0x06, 0x73, 0x75, 0x66, 0x66,
    0x69, 0x78, 0x22, 0x9c, 0x01, 0x0a, 0x17, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e,
    0x48, 0x61, 0x6e, 0x64, 0x6c, 0x65, 0x72, 0x52, 0x65, 0x71, 0x75, 0x65, 0x73, 0x74, 0x12, 0x37,
    0x0a, 0x07, 0x77, 0x72, 0x61, 0x70, 0x70, 0x65, 0x72, 0x18, 0x01, 0x20, 0x01, 0x28, 0x0b, 0x32,
    0x1d, 0x2e, 0x67, 0x6e, 0x6f, 0x73, 0x74, 0x69, 0x63, 0x2e, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73,
    0x69, 0x6f, 0x6e, 0x2e, 0x76, 0x31, 0x2e, 0x57, 0x72, 0x61, 0x70, 0x70, 0x65, 0x72, 0x52, 0x07,
    0x77, 0x72, 0x61, 0x70, 0x70, 0x65, 0x72, 0x12, 0x48, 0x0a, 0x10, 0x63, 0x6f, 0x6d, 0x70, 0x69,
    0x6c, 0x65, 0x72, 0x5f, 0x76, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e, 0x18, 0x02, 0x20, 0x01, 0x28,
    0x0b, 0x32, 0x1d, 0x2e, 0x67, 0x6e, 0x6f, 0x73, 0x74, 0x69, 0x63, 0x2e, 0x65, 0x78, 0x74, 0x65,
    0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x2e, 0x76, 0x31, 0x2e, 0x56, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e,
    0x52, 0x0f, 0x63, 0x6f, 0x6d, 0x70, 0x69, 0x6c, 0x65, 0x72, 0x56, 0x65, 0x72, 0x73, 0x69, 0x6f,
    0x6e, 0x22, 0x78, 0x0a, 0x18, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x48, 0x61,
    0x6e, 0x64, 0x6c, 0x65, 0x72, 0x52, 0x65, 0x73, 0x70, 0x6f, 0x6e, 0x73, 0x65, 0x12, 0x18, 0x0a,
    0x07, 0x68, 0x61, 0x6e, 0x64, 0x6c, 0x65, 0x64, 0x18, 0x01, 0x20, 0x01, 0x28, 0x08, 0x52, 0x07,
    0x68, 0x61, 0x6e, 0x64, 0x6c, 0x65, 0x64, 0x12, 0x16, 0x0a, 0x06, 0x65, 0x72, 0x72, 0x6f, 0x72,
    0x73, 0x18, 0x02, 0x20, 0x03, 0x28, 0x09, 0x52, 0x06, 0x65, 0x72, 0x72, 0x6f, 0x72, 0x73, 0x12,
    0x2a, 0x0a, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x18, 0x03, 0x20, 0x01, 0x28, 0x0b, 0x32, 0x14,
    0x2e, 0x67, 0x6f, 0x6f, 0x67, 0x6c, 0x65, 0x2e, 0x70, 0x72, 0x6f, 0x74, 0x6f, 0x62, 0x75, 0x66,
    0x2e, 0x41, 0x6e, 0x79, 0x52, 0x05, 0x76, 0x61, 0x6c, 0x75, 0x65, 0x22, 0x5e, 0x0a, 0x07, 0x57,
    0x72, 0x61, 0x70, 0x70, 0x65, 0x72, 0x12, 0x18, 0x0a, 0x07, 0x76, 0x65, 0x72, 0x73, 0x69, 0x6f,
    0x6e, 0x18, 0x01, 0x20, 0x01, 0x28, 0x09, 0x52, 0x07, 0x76, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e,
    0x12, 0x25, 0x0a, 0x0e, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x5f, 0x6e, 0x61,
    0x6d, 0x65, 0x18, 0x02, 0x20, 0x01, 0x28, 0x09, 0x52, 0x0d, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73,
    0x69, 0x6f, 0x6e, 0x4e, 0x61, 0x6d, 0x65, 0x12, 0x12, 0x0a, 0x04, 0x79, 0x61, 0x6d, 0x6c, 0x18,
    0x03, 0x20, 0x01, 0x28, 0x09, 0x52, 0x04, 0x79, 0x61, 0x6d, 0x6c, 0x42, 0x4d, 0x0a, 0x0e, 0x6f,
    0x72, 0x67, 0x2e, 0x67, 0x6e, 0x6f, 0x73, 0x74, 0x69, 0x63, 0x2e, 0x76, 0x31, 0x42, 0x10, 0x47,
    0x6e, 0x6f, 0x73, 0x74, 0x69, 0x63, 0x45, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x50,
    0x01, 0x5a, 0x21, 0x2e, 0x2f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f, 0x6e, 0x73, 0x3b,
    0x67, 0x6e, 0x6f, 0x73, 0x74, 0x69, 0x63, 0x5f, 0x65, 0x78, 0x74, 0x65, 0x6e, 0x73, 0x69, 0x6f,
    0x6e, 0x5f, 0x76, 0x31, 0xa2, 0x02, 0x03, 0x47, 0x4e, 0x58, 0x62, 0x06, 0x70, 0x72, 0x6f, 0x74,
    0x6f, 0x33
]; }

internal static readonly ж<sync.Once> Ꮡfile_extensions_extension_proto_rawDescOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once file_extensions_extension_proto_rawDescOnce => ref ((StaticBox<sync.Once>)Ꮡfile_extensions_extension_proto_rawDescOnce).ValueSlot;
internal static slice<byte> file_extensions_extension_proto_rawDescData = file_extensions_extension_proto_rawDesc;

internal static slice<byte> file_extensions_extension_proto_rawDescGZIP() {
    Ꮡfile_extensions_extension_proto_rawDescOnce.Do([GoFunc("file_extensions_extension_proto_rawDescGZIP.func1")] () => {
        file_extensions_extension_proto_rawDescData = protoimpl.X.CompressGZIP(file_extensions_extension_proto_rawDescData);
    });
    return file_extensions_extension_proto_rawDescData;
}

internal static readonly ж<slice<impl.MessageInfo>> Ꮡfile_extensions_extension_proto_msgTypes = new StaticBox<slice<impl.MessageInfo>>(new slice<impl.MessageInfo>(4, () => new(nil)));
internal static ref slice<impl.MessageInfo> file_extensions_extension_proto_msgTypes => ref ((StaticBox<slice<impl.MessageInfo>>)Ꮡfile_extensions_extension_proto_msgTypes).ValueSlot;
[GoLazy] partial class lazyᴛfile_extensions_extension_proto_goTypes { internal static slice<any> file_extensions_extension_proto_goTypes = [
    (ж<Version>)nil,
    (ж<ExtensionHandlerRequest>)nil,
    (ж<ExtensionHandlerResponse>)nil,
    (ж<Wrapper>)nil,
    (ж<anypb.Any>)nil
]; }
internal static slice<int32> file_extensions_extension_proto_depIdxs = [
    3,
    0,
    4,
    3,
    3,
    3,
    3,
    0
];

[MethodImpl(MethodImplOptions.NoInlining)] internal static void init() { file_extensions_extension_proto_init(); }
internal partial struct file_extensions_extension_proto_init_x /*dyn*/ {
}

internal static partial void file_extensions_extension_proto_init() {
    if (File_extensions_extension_proto != nil) {
        return;
    }
    var @out = new protoimplꓸTypeBuilder(
        File: new protoimplꓸDescBuilder(
            GoPackagePath: reflect.TypeOf(new file_extensions_extension_proto_init_x()).PkgPath(),
            RawDescriptor: file_extensions_extension_proto_rawDesc,
            NumEnums: 0,
            NumMessages: 4,
            NumExtensions: 0,
            NumServices: 0
        ),
        GoTypes: file_extensions_extension_proto_goTypes,
        DependencyIndexes: file_extensions_extension_proto_depIdxs,
        MessageInfos: file_extensions_extension_proto_msgTypes
    ).Build();
    File_extensions_extension_proto = @out.File;
    file_extensions_extension_proto_rawDesc = default;
    file_extensions_extension_proto_goTypes = default;
    file_extensions_extension_proto_depIdxs = default;
}

} // end gnostic_extension_v1_package
