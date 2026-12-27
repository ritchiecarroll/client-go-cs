// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using math = math_package;
using Δhttp = go.net.http_package;
using time = time_package;
using go.net;

partial class http2_package {

partial struct http2Config {
    public uint32 MaxConcurrentStreams;
    public bool StrictMaxConcurrentRequests;
    public uint32 MaxDecoderHeaderTableSize;
    public uint32 MaxEncoderHeaderTableSize;
    public uint32 MaxReadFrameSize;
    public int32 MaxUploadBufferPerConnection;
    public int32 MaxUploadBufferPerStream;
    public time.Duration SendPingTimeout;
    public time.Duration PingTimeout;
    public time.Duration WriteByteTimeout;
    public bool PermitProhibitedCipherSuites;
    public Action<@string> CountError;
}

internal static http2Config configFromServer(ref Δhttp.Server h1, ref Server h2) {
    var conf = new http2Config(
        MaxConcurrentStreams: h2.MaxConcurrentStreams,
        MaxEncoderHeaderTableSize: h2.MaxEncoderHeaderTableSize,
        MaxDecoderHeaderTableSize: h2.MaxDecoderHeaderTableSize,
        MaxReadFrameSize: h2.MaxReadFrameSize,
        MaxUploadBufferPerConnection: h2.MaxUploadBufferPerConnection,
        MaxUploadBufferPerStream: h2.MaxUploadBufferPerStream,
        SendPingTimeout: h2.ReadIdleTimeout,
        PingTimeout: h2.PingTimeout,
        WriteByteTimeout: h2.WriteByteTimeout,
        PermitProhibitedCipherSuites: h2.PermitProhibitedCipherSuites,
        CountError: h2.CountError
    );
    fillNetHTTPConfig(ref conf, h1.HTTP2);
    setConfigDefaults(ref conf, true);
    return conf;
}

internal static http2Config configFromTransport(ref Transport h2) {
    var conf = new http2Config(
        StrictMaxConcurrentRequests: h2.StrictMaxConcurrentStreams,
        MaxEncoderHeaderTableSize: h2.MaxEncoderHeaderTableSize,
        MaxDecoderHeaderTableSize: h2.MaxDecoderHeaderTableSize,
        MaxReadFrameSize: h2.MaxReadFrameSize,
        SendPingTimeout: h2.ReadIdleTimeout,
        PingTimeout: h2.PingTimeout,
        WriteByteTimeout: h2.WriteByteTimeout
    );

    if (conf.MaxReadFrameSize < minMaxFrameSize) {
        conf.MaxReadFrameSize = minMaxFrameSize;
    } else if (conf.MaxReadFrameSize > maxFrameSize) {
        conf.MaxReadFrameSize = maxFrameSize;
    }

    if (h2.t1 != nil) {
        fillNetHTTPConfig(ref conf, h2.t1.HTTP2);
    }
    setConfigDefaults(ref conf, false);
    return conf;
}

internal static void setDefault<T>(ref T v, T minval, T maxval, T defval)
    where T : /* ~int | ~int32 | ~uint32 | ~int64 */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    if (v < minval || v > maxval) {
        v = defval;
    }
}

internal static void setConfigDefaults(ref http2Config conf, bool server) {
    setDefault<uint32>(ref builtin.nonnil(ref conf).MaxConcurrentStreams, (uint32)1, (uint32)(math.MaxUint32), (uint32)(defaultMaxStreams));
    setDefault<uint32>(ref builtin.nonnil(ref conf).MaxEncoderHeaderTableSize, (uint32)1, (uint32)(math.MaxUint32), (uint32)(initialHeaderTableSize));
    setDefault<uint32>(ref builtin.nonnil(ref conf).MaxDecoderHeaderTableSize, (uint32)1, (uint32)(math.MaxUint32), (uint32)(initialHeaderTableSize));
    if (server) {
        setDefault<int32>(ref builtin.nonnil(ref conf).MaxUploadBufferPerConnection, (int32)(initialWindowSize), (int32)(math.MaxInt32), (int32)(1 << 20));
    } else {
        setDefault<int32>(ref builtin.nonnil(ref conf).MaxUploadBufferPerConnection, (int32)(initialWindowSize), (int32)(math.MaxInt32), (int32)(transportDefaultConnFlow));
    }
    if (server) {
        setDefault<int32>(ref builtin.nonnil(ref conf).MaxUploadBufferPerStream, (int32)1, (int32)(math.MaxInt32), (int32)(1 << 20));
    } else {
        setDefault<int32>(ref builtin.nonnil(ref conf).MaxUploadBufferPerStream, (int32)1, (int32)(math.MaxInt32), (int32)(transportDefaultStreamFlow));
    }
    setDefault<uint32>(ref builtin.nonnil(ref conf).MaxReadFrameSize, (uint32)(minMaxFrameSize), (uint32)(maxFrameSize), (uint32)(defaultMaxReadFrameSize));
    setDefault<time.Duration>(ref builtin.nonnil(ref conf).PingTimeout, (time.Duration)1, (time.Duration)(math.MaxInt64), (time.Duration)(15000000000L));
}

internal static int64 adjustHTTP1MaxHeaderSize(int64 n) {
    UntypedInt perFieldOverhead = 32;
    UntypedInt typicalHeaders = 10;
    return n + (int64)(typicalHeaders * perFieldOverhead);
}

internal static void fillNetHTTPConfig(ref http2Config conf, ж<Δhttp.HTTP2Config> Ꮡh2) {
    ref var h2 = ref Ꮡh2.DerefOrNull();

    if (Ꮡh2 == nil) {
        return;
    }
    if (h2.MaxConcurrentStreams != 0) {
        conf.MaxConcurrentStreams = (uint32)h2.MaxConcurrentStreams;
    }
    if (http2ConfigStrictMaxConcurrentRequests(ref (Ꮡh2).DerefOrNull())) {
        conf.StrictMaxConcurrentRequests = true;
    }
    if (h2.MaxEncoderHeaderTableSize != 0) {
        conf.MaxEncoderHeaderTableSize = (uint32)h2.MaxEncoderHeaderTableSize;
    }
    if (h2.MaxDecoderHeaderTableSize != 0) {
        conf.MaxDecoderHeaderTableSize = (uint32)h2.MaxDecoderHeaderTableSize;
    }
    if (h2.MaxConcurrentStreams != 0) {
        conf.MaxConcurrentStreams = (uint32)h2.MaxConcurrentStreams;
    }
    if (h2.MaxReadFrameSize != 0) {
        conf.MaxReadFrameSize = (uint32)h2.MaxReadFrameSize;
    }
    if (h2.MaxReceiveBufferPerConnection != 0) {
        conf.MaxUploadBufferPerConnection = (int32)h2.MaxReceiveBufferPerConnection;
    }
    if (h2.MaxReceiveBufferPerStream != 0) {
        conf.MaxUploadBufferPerStream = (int32)h2.MaxReceiveBufferPerStream;
    }
    if (h2.SendPingTimeout != 0) {
        conf.SendPingTimeout = h2.SendPingTimeout;
    }
    if (h2.PingTimeout != 0) {
        conf.PingTimeout = h2.PingTimeout;
    }
    if (h2.WriteByteTimeout != 0) {
        conf.WriteByteTimeout = h2.WriteByteTimeout;
    }
    if (h2.PermitProhibitedCipherSuites) {
        conf.PermitProhibitedCipherSuites = true;
    }
    if (h2.CountError != nil) {
        conf.CountError = h2.CountError;
    }
}

} // end http2_package
