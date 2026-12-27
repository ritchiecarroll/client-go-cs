// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using binary = global::go.encoding.binary_package;
using json = global::go.encoding.json_package;
using crc32 = hash.crc32_package;
using math = math_package;
using reflect = reflect_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.encoding;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using hash;

partial class impl_package {

internal static partial @string LegacyEnumName⁔(/*this*/ Export _, protoreflect.EnumDescriptor ed) {
    return legacyEnumName(ed);
}

internal static partial protoreflect.MessageType LegacyMessageTypeOf⁔(/*this*/ Export _, protoiface.MessageV1 m, protoreflect.FullName name) {
    var mv = (new Export()).protoMessageV2Of(m); if (mv != nil) {
        return mv.ProtoReflect().Type();
    }
    return legacyLoadMessageType(reflect.TypeOf(m), name);
}

internal static partial (protoreflect.EnumNumber, error) UnmarshalJSONEnum⁔(/*this*/ Export _, protoreflect.EnumDescriptor ed, slice<byte> b) {
    if (b[0] == '"') {
        ref var name = ref heap(new protoreflect.Name(), out var Ꮡname);
        var err = json.Unmarshal(b, Ꮡname); if (err != nil) {
            return (0, errors.New("invalid input for enum %v: %s", ed.FullName(), b));
        }
        var ev = ed.Values().ByName(name);
        if (ev == nil) {
            return (0, errors.New("invalid value for enum %v: %s", ed.FullName(), name));
        }
        return (ev.Number(), default);
    } else {
        ref var num = ref heap(new protoreflect.EnumNumber(), out var Ꮡnum);
        var err = json.Unmarshal(b, Ꮡnum); if (err != nil) {
            return (0, errors.New("invalid input for enum %v: %s", ed.FullName(), b));
        }
        return (num, default);
    }
}

internal static slice<byte> /*out*/ CompressGZIP⁔(/*this*/ Export _, slice<byte> @in) {
    slice<byte> @out = default;

    array<byte> gzipHeader = array<byte>([0x1f, 0x8b, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xff]);

    array<byte> blockHeader = new(5);
    const nint maxBlockSize = /* math.MaxUint16 */ 65535;
    nint numBlocks = 1 + len(@in) / maxBlockSize;

    array<byte> gzipFooter = new(8);
    var evalᴛ1 = gzipFooter[0..4];
    var evalᴛ2 = crc32.ChecksumIEEE(@in);
    binary.LittleEndian.PutUint32(evalᴛ1, evalᴛ2);
    binary.LittleEndian.PutUint32(gzipFooter[4..8], (uint32)len(@in));

    @out = new slice<byte>(0, len(gzipHeader) + len(blockHeader) * numBlocks + len(@in) + len(gzipFooter));
    @out = appendꓸꓸꓸ(@out, gzipHeader[..]);
    while (blockHeader[0] == 0) {
        nint blockSize = maxBlockSize;
        if (blockSize > len(@in)) {
            blockHeader[0] = 0x01;
            blockSize = len(@in);
        }
        binary.LittleEndian.PutUint16(blockHeader[1..3], (uint16)blockSize);
        binary.LittleEndian.PutUint16(blockHeader[3..5], (uint16)((uint16)(~(uint16)blockSize)));
        @out = appendꓸꓸꓸ(@out, blockHeader[..]);
        @out = appendꓸꓸꓸ(@out, @in.slice(0, blockSize));
        @in = @in.slice(blockSize);
    }
    @out = appendꓸꓸꓸ(@out, gzipFooter[..]);
    return @out;
}

} // end impl_package
