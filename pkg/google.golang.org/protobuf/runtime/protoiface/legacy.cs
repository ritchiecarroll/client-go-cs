// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.runtime;

partial class protoiface_package {

partial interface MessageV1 {
    void Reset();
    @string String();
    void ProtoMessage();
}

partial struct ExtensionRangeV1 {
    public int32 Start, End;
}

} // end protoiface_package
