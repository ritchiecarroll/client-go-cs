/*
Copyright 2019 The Kubernetes Authors.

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
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class runtime_package {

partial struct NegotiateError {
    public @string ContentType;
    public bool Stream;
}

internal static @string Error⁔(/*this*/ NegotiateError e) {
    if (e.Stream) {
        return fmt.Sprintf("no stream serializers registered for %s"u8, e.ContentType);
    }
    return fmt.Sprintf("no serializers registered for %s"u8, e.ContentType);
}

partial struct clientNegotiator {
    internal NegotiatedSerializer serializer;
    internal GroupVersioner encode, decode;
}

internal static partial (Encoder, error) Encoder⁔(/*this*/ ref clientNegotiator n, @string contentType, map<@string, @string> @params) {
    var mediaTypes = n.serializer.SupportedMediaTypes();
    var (info, ok) = SerializerInfoForMediaType(mediaTypes, contentType);
    if (!ok) {
        if (len(contentType) != 0 || len(mediaTypes) == 0) {
            return (default, new NegotiateError(ContentType: contentType));
        }
        info = mediaTypes[0];
    }
    return (n.serializer.EncoderForVersion(info.Serializer, n.encode), default);
}

internal static partial (Decoder, error) Decoder⁔(/*this*/ ref clientNegotiator n, @string contentType, map<@string, @string> @params) {
    var mediaTypes = n.serializer.SupportedMediaTypes();
    var (info, ok) = SerializerInfoForMediaType(mediaTypes, contentType);
    if (!ok) {
        if (len(contentType) != 0 || len(mediaTypes) == 0) {
            return (default, new NegotiateError(ContentType: contentType));
        }
        info = mediaTypes[0];
    }
    return (n.serializer.DecoderToVersion(info.Serializer, n.decode), default);
}

internal static partial (Decoder, Serializer, Framer, error) StreamDecoder⁔(/*this*/ ref clientNegotiator n, @string contentType, map<@string, @string> @params) {
    var mediaTypes = n.serializer.SupportedMediaTypes();
    var (info, ok) = SerializerInfoForMediaType(mediaTypes, contentType);
    if (!ok) {
        if (len(contentType) != 0 || len(mediaTypes) == 0) {
            return (default, default, default, new NegotiateError(ContentType: contentType, Stream: true));
        }
        info = mediaTypes[0];
    }
    if (info.StreamSerializer == nil) {
        return (default, default, default, new NegotiateError(ContentType: info.MediaType, Stream: true));
    }
    return (n.serializer.DecoderToVersion(info.Serializer, n.decode), info.StreamSerializer.Serializer, info.StreamSerializer.Framer, default);
}

public static ClientNegotiator NewClientNegotiator(NegotiatedSerializer serializer, schema.GroupVersion gv) {
    return new clientNegotiatorжClientNegotiator(Ꮡ(new clientNegotiator(
        serializer: serializer,
        encode: new schema_GroupVersionᴠGroupVersioner(gv)
    )));
}

partial struct simpleNegotiatedSerializer {
    internal SerializerInfo info;
}

public static NegotiatedSerializer NewSimpleNegotiatedSerializer(SerializerInfo info) {
    return new simpleNegotiatedSerializerжNegotiatedSerializer(Ꮡ(new simpleNegotiatedSerializer(info: info)));
}

internal static slice<SerializerInfo> SupportedMediaTypes⁔(/*this*/ ref simpleNegotiatedSerializer n) {
    return [n.info];
}

internal static Encoder EncoderForVersion⁔(/*this*/ ref simpleNegotiatedSerializer n, Encoder e, GroupVersioner _) {
    return e;
}

internal static Decoder DecoderToVersion⁔(/*this*/ ref simpleNegotiatedSerializer n, Decoder d, GroupVersioner _gv) {
    return d;
}

} // end runtime_package
