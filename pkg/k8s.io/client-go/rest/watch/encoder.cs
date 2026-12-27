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

using json = encoding.json_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using streaming = global::go.k8s.io.apimachinery.pkg.runtime.serializer.streaming_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class watch_package {

partial struct Encoder {
    internal streaming.Encoder encoder;
    internal runtime.Encoder embeddedEncoder;
}

public static ж<Encoder> NewEncoder(streaming.Encoder encoder, runtime.Encoder embeddedEncoder) {
    return Ꮡ(new Encoder(
        encoder: encoder,
        embeddedEncoder: embeddedEncoder
    ));
}

internal static partial error Encode⁔(/*this*/ ref Encoder e, ж<watch.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    var (data, err) = runtime.Encode(e.embeddedEncoder, @event.Object);
    if (err != nil) {
        return err;
    }
    return e.encoder.Encode(new metav1.WatchEventжObject(Ꮡ(new metav1.WatchEvent(
        Type: ((@string)@event.Type),
        Object: new runtime.RawExtension(Raw: ((json.RawMessage)data))
    ))));
}

} // end watch_package
