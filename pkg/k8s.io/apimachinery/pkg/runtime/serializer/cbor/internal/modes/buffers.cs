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

using bytes = bytes_package;
using sync = sync_package;

partial class modes_package {

internal static readonly ж<BufferProvider> Ꮡbuffers = new StaticBox<BufferProvider>(new BufferProvider(p: new sync_Poolжpool(@new<sync.Pool>())));
internal static ref BufferProvider buffers => ref ((StaticBox<BufferProvider>)Ꮡbuffers).ValueSlot;

public partial struct buffer {
    /*embed*/ public bytes_package.Buffer Buffer;
}

partial interface pool {
    any Get();
    void Put(any _);
}

partial struct BufferProvider {
    internal pool p;
}

internal static partial ж<buffer> Get⁔(/*this*/ ref BufferProvider b) {
    var (buf, ok) = b.p.Get()._<ж<buffer>>(ᐧ); if (ok) {
        return buf;
    }
    return Ꮡ(new buffer());
}

internal static partial void Put⁔(/*this*/ ref BufferProvider b, ж<buffer> buf) {
    if (buf.of(buffer.ᏑBuffer).Cap() > 3 * 1024 * 1024) {
        return;
    }
    buf.of(buffer.ᏑBuffer).Reset();
    b.p.Put(buf.OrTypedNil());
}

} // end modes_package
