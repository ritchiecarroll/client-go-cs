// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using atomic = sync.atomic_package;
using @unsafe = unsafe_package;
using sync;

partial class protolazy_package {

internal static ж<slice<IndexEntry>> atomicLoadIndex(ж<ж<slice<IndexEntry>>> p) {
    return @unsafe.Pointer.To<slice<IndexEntry>>(atomic.LoadPointer(Ꮡ(@unsafe.Pointer.FromPinnedBox(~p))));
}
internal static void atomicStoreIndex(ж<ж<slice<IndexEntry>>> p, ж<slice<IndexEntry>> v) {
    atomic.StorePointer(p, v);
}

} // end protolazy_package
