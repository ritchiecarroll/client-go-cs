/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;

using io = io_package;
using cbor = github.com.fxamacker.cbor.v2.cbor_package;
using bytes = bytes_package;
using github.com.fxamacker.cbor.v2;

partial class modes_package {

internal static EncMode encode;
internal static void initᴛencode() { encode = new EncMode(
    @delegate: func([GoFunc("init.func6")] cbor.UserBufferEncMode () => {
        var (encode, err) = new cbor.EncOptions(
            Sort: cbor.SortBytewiseLexical,

            ShortestFloat: cbor.ShortestFloat16,

            NaNConvert: cbor.NaNConvertReject,
            InfConvert: cbor.InfConvertReject,

            BigIntConvert: cbor.BigIntConvertReject,

            Time: cbor.TimeRFC3339Nano,

            TimeTag: cbor.EncTagNone,

            IndefLength: cbor.IndefLengthForbidden,

            NilContainers: cbor.NilContainerAsNull,

            TagsMd: cbor.TagsAllowed,

            OmitEmpty: cbor.OmitEmptyGoValue,

            String: cbor.StringToByteString,

            FieldName: cbor.FieldNameToByteString,

            ByteArray: cbor.ByteArrayToArray,

            ByteSliceLaterFormat: cbor.ByteSliceLaterFormatBase64,

            BinaryMarshaler: cbor.BinaryMarshalerNone,

            TextMarshaler: cbor.TextMarshalerTextString
        ).UserBufferEncMode();
        if (err != nil) {
            throw panic(err);
        }
        return encode;
    })(),
    deterministic: true
); }

public static readonly ж<EncMode> ᏑEncode = new StaticBox<EncMode>(default(EncMode));
public static ref EncMode Encode => ref ((StaticBox<EncMode>)ᏑEncode).ValueSlot;
internal static void initᴛEncode() { Encode = new EncMode(
    @delegate: func([GoFunc("init.func7")] cbor.UserBufferEncMode () => {
        var opts = encode.options();
        opts.JSONMarshalerTranscoder = new TranscodeFuncᴠTranscoder(new TranscodeFunc(TranscodeFromJSON));
        var (em, err) = opts.UserBufferEncMode();
        if (err != nil) {
            throw panic(err);
        }
        return em;
    })(),
    deterministic: true
); }

public static readonly ж<EncMode> ᏑEncodeNondeterministic = new StaticBox<EncMode>(default(EncMode));
public static ref EncMode EncodeNondeterministic => ref ((StaticBox<EncMode>)ᏑEncodeNondeterministic).ValueSlot;
internal static void initᴛEncodeNondeterministic() { EncodeNondeterministic = new EncMode(
    @delegate: func([GoFunc("init.func8")] cbor.UserBufferEncMode () => {
        var opts = Encode.options();
        opts.Sort = cbor.SortFastShuffle;
        var (em, err) = opts.UserBufferEncMode();
        if (err != nil) {
            throw panic(err);
        }
        return em;
    })(),
    deterministic: false
); }

partial struct EncMode {
    internal cbor.UserBufferEncMode @delegate;
    internal bool deterministic;
}

internal static partial cbor.EncOptions options⁔(/*this*/ EncMode em) {
    return em.@delegate.EncOptions();
}

internal static bool IsDeterministic⁔(/*this*/ EncMode em) {
    return em.deterministic;
}

internal static error MarshalTo⁔(/*this*/ EncMode em, any v, io.Writer w) { GoFrame ᒐ = default; try {
    var (bufΔ1, ok) = w._<ж<buffer>>(ᐧ); if (ok) {
        return em.@delegate.MarshalToBuffer(v, bufΔ1.ᏑBuffer);
    }

    var buf = buffers.Get();
    defer(Ꮡbuffers.Put, buf, ref ᒐ);
    {
        var err = em.@delegate.MarshalToBuffer(v, buf.ᏑBuffer); if (err != nil) {
            return err;
        }
    }

    {
        var (_, err) = io.Copy(w, new bufferжReader(buf)); if (err != nil) {
            return err;
        }
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, error) Marshal⁔(/*this*/ EncMode em, any v) { GoFrame ᒐ = default; try {
    var buf = buffers.Get();
    defer(Ꮡbuffers.Put, buf, ref ᒐ);

    var err = em.MarshalTo(v, new bytes_BufferжWriter(buf.ᏑBuffer)); if (err != nil) {
        return (default, err);
    }

    var clone = new slice<byte>(buf.of(buffer.ᏑBuffer).Len());
    copy(clone, buf.of(buffer.ᏑBuffer).Bytes());

    return (clone, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end modes_package
