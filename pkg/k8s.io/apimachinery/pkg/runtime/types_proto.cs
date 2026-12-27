/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using io = io_package;

partial class runtime_package {

partial interface ProtobufMarshaller {
    nint Size();
    (nint, error) MarshalTo(slice<byte> data);
}

partial interface ProtobufReverseMarshaller {
    nint Size();
    (nint, error) MarshalToSizedBuffer(slice<byte> data);
}

internal static UntypedInt typeMetaTag => 0xa;
internal static UntypedInt rawTag => 0x12;
internal static UntypedInt contentEncodingTag => 0x1a;
internal static UntypedInt contentTypeTag => 0x22;
internal static UntypedInt maxUint64VarIntLength => 10;

internal static (nint, error) MarshalToWriter⁔(/*this*/ ж<Unknown> Ꮡm, io.Writer w, nint rawSize, Func<io.Writer, (nint, error)> writeRaw) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = 0;

    var varintBuffer = new slice<byte>(maxUint64VarIntLength);
    var varintBufferʗ1 = varintBuffer;
    [GoFunc("(*Unknown).MarshalToWriter.func1")] (nint, error) writeVarint(nint i) {
        nint offset = encodeVarintGenerated(varintBufferʗ1, len(varintBufferʗ1), (uint64)i);
        return w.Write(varintBufferʗ1.slice(offset));
    }

    {
        var (n, err) = w.Write([typeMetaTag]);
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (var typeMetaBytes, err) = Ꮡm.ᏑTypeMeta.Marshal();
        if (err != nil) {
            return (size, err);
        }

        (n, err) = writeVarint(len(typeMetaBytes));
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = w.Write(typeMetaBytes);
        size += n;
        if (err != nil) {
            return (size, err);
        }
    }

    {
        var (n, err) = w.Write([rawTag]);
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = writeVarint(rawSize);
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = writeRaw(w);
        size += n;
        if (err != nil) {
            return (size, err);
        }
        if (n != (nint)rawSize) {
            return (size, fmt.Errorf("the size value was %d, but encoding wrote %d bytes to data"u8, rawSize, n));
        }
    }

    {
        var (n, err) = w.Write([contentEncodingTag]);
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = writeVarint(len(m.ContentEncoding));
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = w.Write(slice<byte>(m.ContentEncoding));
        size += n;
        if (err != nil) {
            return (size, err);
        }
    }

    {
        var (n, err) = w.Write([contentTypeTag]);
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = writeVarint(len(m.ContentType));
        size += n;
        if (err != nil) {
            return (size, err);
        }

        (n, err) = w.Write(slice<byte>(m.ContentType));
        size += n;
        if (err != nil) {
            return (size, err);
        }
    }
    return (size, default);
}

internal static partial (nint, error) NestedMarshalTo⁔(/*this*/ ж<Unknown> Ꮡm, slice<byte> data, ProtobufMarshaller b, uint64 size) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint msgSize = Ꮡm.Size();
    if (b != nil) {
        msgSize += (nint)size + sovGenerated(size) + 1;
    }

    nint i = msgSize;
    i -= len(m.ContentType);
    copy(data.slice(i), m.ContentType);
    i = encodeVarintGenerated(data, i, (uint64)len(m.ContentType));
    i--;
    data[i] = contentTypeTag;
    i -= len(m.ContentEncoding);
    copy(data.slice(i), m.ContentEncoding);
    i = encodeVarintGenerated(data, i, (uint64)len(m.ContentEncoding));
    i--;
    data[i] = contentEncodingTag;
    if (b != nil) {
        var (r, ok) = b._<ProtobufReverseMarshaller>(ᐧ); if (ok) {
            var (n1, errΔ1) = r.MarshalToSizedBuffer(data.slice(0, i));
            if (errΔ1 != nil) {
                return (0, errΔ1);
            }
            i -= (nint)size;
            if ((uint64)n1 != size) {
                return (0, fmt.Errorf("the Size() value of %T was %d, but NestedMarshalTo wrote %d bytes to data"u8, b, size, n1));
            }
        } else {
            i -= (nint)size;
            var (n1, errΔ2) = b.MarshalTo(data.slice(i));
            if (errΔ2 != nil) {
                return (0, errΔ2);
            }
            if ((uint64)n1 != size) {
                return (0, fmt.Errorf("the Size() value of %T was %d, but NestedMarshalTo wrote %d bytes to data"u8, b, size, n1));
            }
        }
        i = encodeVarintGenerated(data, i, size);
        i--;
        data[i] = rawTag;
    }
    var (n2, err) = m.TypeMeta.MarshalToSizedBuffer(data.slice(0, i));
    if (err != nil) {
        return (0, err);
    }
    i -= n2;
    i = encodeVarintGenerated(data, i, (uint64)n2);
    i--;
    data[i] = typeMetaTag;
    return (msgSize - i, default);
}

} // end runtime_package
