/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.rest;

using fmt = fmt_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using streaming = global::go.k8s.io.apimachinery.pkg.runtime.serializer.streaming_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class watch_package {

partial struct Decoder {
    internal streaming.Decoder decoder;
    internal runtime.Decoder embeddedDecoder;
}

public static ж<Decoder> NewDecoder(streaming.Decoder decoder, runtime.Decoder embeddedDecoder) {
    return Ꮡ(new Decoder(
        decoder: decoder,
        embeddedDecoder: embeddedDecoder
    ));
}

internal static (watch.EventType, runtime.Object, error) Decode⁔(/*this*/ ref Decoder d) {
    ref var got = ref heap(new metav1.WatchEvent(), out var Ꮡgot);
    var (res, _, err) = d.decoder.Decode(nil, new metav1.WatchEventжObject(Ꮡgot));
    if (err != nil) {
        return ((@string)"", default, err);
    }
    if (!AreEqual(res, Ꮡgot)) {
        return ((@string)"", default, fmt.Errorf("unable to decode to metav1.WatchEvent"u8));
    }
    var exprᴛ1 = got.Type;
    switch (ᐧ) {
    case {} when exprᴛ1 == ((@string)watch.Added) || exprᴛ1 == ((@string)watch.Modified) || exprᴛ1 == ((@string)watch.Deleted) || exprᴛ1 == ((@string)watch.Error) || exprᴛ1 == ((@string)watch.Bookmark): {
        break;
    }
    default: {
        return ((@string)"", default, fmt.Errorf("got invalid watch event type: %v"u8, got.Type));
    }}

    (var obj, err) = runtime.Decode(d.embeddedDecoder, got.Object.Raw);
    if (err != nil) {
        return ((@string)"", default, fmt.Errorf("unable to decode watch event: %v"u8, err));
    }
    return ((watch.EventType)got.Type, obj, default);
}

internal static partial void Close⁔(/*this*/ ref Decoder d) {
    d.decoder.Close();
}

} // end watch_package
