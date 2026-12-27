/*
Copyright 2022 The Kubernetes Authors.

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

using sync = sync_package;

partial class runtime_package {

public static readonly ж<sync.Pool> ᏑAllocatorPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func1")] () => Ꮡ(new Allocator())
));
public static ref sync.Pool AllocatorPool => ref ((StaticBox<sync.Pool>)ᏑAllocatorPool).ValueSlot;

partial struct Allocator {
    internal slice<byte> buf;
}

internal static MemoryAllocator _ᴛ1ʗ = new AllocatorжMemoryAllocator(Ꮡ(new Allocator()));

internal static slice<byte> Allocate⁔(/*this*/ ref Allocator a, uint64 n) {
    if ((uint64)cap(a.buf) >= n) {
        a.buf = a.buf.slice(0, (nint)(n));
        return a.buf;
    }
    var size = (uint64)(2 * cap(a.buf)) + n;
    a.buf = new slice<byte>((nint)(size));
    a.buf = a.buf.slice(0, (nint)(n));
    return a.buf;
}

partial struct SimpleAllocator {
}

internal static MemoryAllocator _ᴛ2ʗ = new SimpleAllocatorжMemoryAllocator(Ꮡ(new SimpleAllocator()));

internal static slice<byte> Allocate⁔(/*this*/ ref SimpleAllocator sa, uint64 n) {
    return new slice<byte>((nint)(n));
}

} // end runtime_package
