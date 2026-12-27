// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using bytes = bytes_package;
using gzip = compress.gzip_package;
using io = io_package;
using sync = sync_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using compress;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial interface enumV1 {
    (slice<byte>, slice<nint>) EnumDescriptor();
}

partial interface messageV1 {
    (slice<byte>, slice<nint>) Descriptor();
}

internal static readonly ж<sync.Map> ᏑlegacyFileDescCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map legacyFileDescCache => ref ((StaticBox<sync.Map>)ᏑlegacyFileDescCache).ValueSlot;

internal static protoreflect.FileDescriptor legacyLoadFileDesc(slice<byte> b) {
    {
        var (fdΔ1, ok) = ᏑlegacyFileDescCache.Load(Ꮡ(b, 0)); if (ok) {
            return fdΔ1._<protoreflect.FileDescriptor>();
        }
    }

    var (zr, err) = gzip.NewReader(new bytes_ReaderжReader(bytes.NewReader(b)));
    if (err != nil) {
        throw panic(err);
    }
    (var b2, err) = io.ReadAll(new gzip_ReaderжReader(zr));
    if (err != nil) {
        throw panic(err);
    }

    var fd = new filedesc.Builder(
        RawDescriptor: b2,
        FileRegistry: new resolverOnly(protoregistry.GlobalFiles)
    ).Build().File;
    {
        var (fdΔ2, ok) = ᏑlegacyFileDescCache.LoadOrStore(Ꮡ(b, 0), fd); if (ok) {
            return fdΔ2._<protoreflect.FileDescriptor>();
        }
    }
    return fd;
}

partial struct resolverOnly {
    internal ж<protoregistry.Files> reg;
}

internal static (protoreflect.FileDescriptor, error) FindFileByPath⁔(/*this*/ resolverOnly r, @string path) {
    return r.reg.FindFileByPath(path);
}
internal static (protoreflect.Descriptor, error) FindDescriptorByName⁔(/*this*/ resolverOnly r, protoreflect.FullName name) {
    return r.reg.FindDescriptorByName(name);
}
internal static error RegisterFile⁔(/*this*/ resolverOnly _Δp0, protoreflect.FileDescriptor _Δp1) {
    return default;
}

} // end impl_package
