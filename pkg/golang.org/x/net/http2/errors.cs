// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using errors = errors_package;
using fmt = fmt_package;

partial class http2_package {

partial struct ErrCode /*num:uint32*/;

public static ErrCode ErrCodeNo => 0x0;
public static ErrCode ErrCodeProtocol => 0x1;
public static ErrCode ErrCodeInternal => 0x2;
public static ErrCode ErrCodeFlowControl => 0x3;
public static ErrCode ErrCodeSettingsTimeout => 0x4;
public static ErrCode ErrCodeStreamClosed => 0x5;
public static ErrCode ErrCodeFrameSize => 0x6;
public static ErrCode ErrCodeRefusedStream => 0x7;
public static ErrCode ErrCodeCancel => 0x8;
public static ErrCode ErrCodeCompression => 0x9;
public static ErrCode ErrCodeConnect => 0xa;
public static ErrCode ErrCodeEnhanceYourCalm => 0xb;
public static ErrCode ErrCodeInadequateSecurity => 0xc;
public static ErrCode ErrCodeHTTP11Required => 0xd;

[GoLazy] partial class lazyᴛerrCodeName { internal static map<ErrCode, @string> errCodeName = new map<ErrCode, @string>{
    [ErrCodeNo] = "NO_ERROR",
    [ErrCodeProtocol] = "PROTOCOL_ERROR",
    [ErrCodeInternal] = "INTERNAL_ERROR",
    [ErrCodeFlowControl] = "FLOW_CONTROL_ERROR",
    [ErrCodeSettingsTimeout] = "SETTINGS_TIMEOUT",
    [ErrCodeStreamClosed] = "STREAM_CLOSED",
    [ErrCodeFrameSize] = "FRAME_SIZE_ERROR",
    [ErrCodeRefusedStream] = "REFUSED_STREAM",
    [ErrCodeCancel] = "CANCEL",
    [ErrCodeCompression] = "COMPRESSION_ERROR",
    [ErrCodeConnect] = "CONNECT_ERROR",
    [ErrCodeEnhanceYourCalm] = "ENHANCE_YOUR_CALM",
    [ErrCodeInadequateSecurity] = "INADEQUATE_SECURITY",
    [ErrCodeHTTP11Required] = "HTTP_1_1_REQUIRED"
}; }

internal static @string String⁔(/*this*/ ErrCode e) {
    var (s, ok) = errCodeName[e, ꟷ]; if (ok) {
        return s;
    }
    return fmt.Sprintf("unknown error code 0x%x"u8, (uint32)e);
}

internal static @string stringToken⁔(/*this*/ ErrCode e) {
    var (s, ok) = errCodeName[e, ꟷ]; if (ok) {
        return s;
    }
    return fmt.Sprintf("ERR_UNKNOWN_%d"u8, (uint32)e);
}

partial struct ConnectionError /*num:uint32*/;

internal static @string Error⁔(/*this*/ ConnectionError e) { return fmt.Sprintf("connection error: %s"u8, (ErrCode)(uint32)e); }

partial struct StreamError {
    public uint32 StreamID;
    public ErrCode Code;
    public error Cause;
}

internal static error errFromPeer = errors.New("received from peer");

internal static StreamError streamError(uint32 id, ErrCode code) {
    return new StreamError(StreamID: id, Code: code);
}

internal static @string Error⁔(/*this*/ StreamError e) {
    if (e.Cause != nil) {
        return fmt.Sprintf("stream error: stream ID %d; %v; %v"u8, e.StreamID, e.Code, e.Cause);
    }
    return fmt.Sprintf("stream error: stream ID %d; %v"u8, e.StreamID, e.Code);
}

partial struct goAwayFlowError {
}

internal static @string Error⁔(/*this*/ goAwayFlowError _) { return "connection exceeded flow control window size"; }

partial struct connError {
    public ErrCode Code;
    public @string Reason;
}

internal static @string Error⁔(/*this*/ connError e) {
    return fmt.Sprintf("http2: connection error: %v: %v"u8, e.Code, e.Reason);
}

partial struct pseudoHeaderError /*@string*/;

internal static @string Error⁔(/*this*/ pseudoHeaderError e) {
    return fmt.Sprintf("invalid pseudo-header %q"u8, (@string)e);
}

partial struct duplicatePseudoHeaderError /*@string*/;

internal static @string Error⁔(/*this*/ duplicatePseudoHeaderError e) {
    return fmt.Sprintf("duplicate pseudo-header %q"u8, (@string)e);
}

partial struct headerFieldNameError /*@string*/;

internal static @string Error⁔(/*this*/ headerFieldNameError e) {
    return fmt.Sprintf("invalid header field name %q"u8, (@string)e);
}

partial struct headerFieldValueError /*@string*/;

internal static @string Error⁔(/*this*/ headerFieldValueError e) {
    return fmt.Sprintf("invalid header field value for %q"u8, (@string)e);
}

internal static error errMixPseudoHeaderTypes = errors.New("mix of request and response pseudo headers");
internal static error errPseudoAfterRegular = errors.New("pseudo header field after regular");

} // end http2_package
