// Copyright 2026 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

partial class http2_package {

partial interface WriteScheduler {
    void OpenStream(uint32 streamID, OpenStreamOptions options);
    void CloseStream(uint32 streamID);
    void AdjustStream(uint32 streamID, PriorityParam priority);
    void Push(FrameWriteRequest wr);
    (FrameWriteRequest wr, bool ok) Pop();
}

partial struct OpenStreamOptions {
    public uint32 PusherID;
    internal PriorityParam priority;
}

partial struct PriorityWriteSchedulerConfig {
    public nint MaxClosedNodesInTree;
    public nint MaxIdleNodesInTree;
    public bool ThrottleOutOfOrderWrites;
}

} // end http2_package
