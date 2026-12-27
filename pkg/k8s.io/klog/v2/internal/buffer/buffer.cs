// Copyright 2013 Google Inc. All Rights Reserved.
// Copyright 2022 The Kubernetes Authors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.klog.v2.@internal;

using bytes = bytes_package;
using os = os_package;
using sync = sync_package;
using time = time_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using go.k8s.io.klog.v2.@internal;

partial class buffer_package {

public static readonly ж<nint> ᏑPid = new StaticBox<nint>(os.Getpid());
public static ref nint Pid => ref ((StaticBox<nint>)ᏑPid).ValueSlot;
public static ж<time.Time> Time;

partial struct Buffer {
    /*embed*/ public bytes_package.Buffer ΔBuffer;
    public array<byte> Tmp = new(64);
}

internal static readonly ж<sync.Pool> Ꮡbuffers = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func1")] () => @new<Buffer>()
));
internal static ref sync.Pool buffers => ref ((StaticBox<sync.Pool>)Ꮡbuffers).ValueSlot;

public static ж<Buffer> GetBuffer() {
    var b = Ꮡbuffers.Get()._<ж<Buffer>>();
    b.of(Buffer.ᏑΔBuffer).Reset();
    return b;
}

public static void PutBuffer(ж<Buffer> b) {
    if (b.of(Buffer.ᏑΔBuffer).Len() >= 256) {
        return;
    }

    Ꮡbuffers.Put(b.OrTypedNil());
}

internal static readonly @string digits = "0123456789"u8;

internal static void twoDigits⁔(/*this*/ ref Buffer buf, nint i, nint d) {
    buf.Tmp[i + 1] = digits[d % 10];
    d /= 10;
    buf.Tmp[i] = digits[d % 10];
}

internal static void nDigits⁔(/*this*/ ref Buffer buf, nint n, nint i, nint d, byte pad) {
    nint j = n - 1;
    for (; j >= 0 && d > 0; j--) {
        buf.Tmp[i + j] = digits[d % 10];
        d /= 10;
    }
    for (; j >= 0; j--) {
        buf.Tmp[i + j] = pad;
    }
}

internal static nint someDigits⁔(/*this*/ ref Buffer buf, nint i, nint d) {
    nint j = /* len(buf.Tmp) */ 64;
    for (;;) {
        j--;
        buf.Tmp[j] = digits[d % 10];
        d /= 10;
        if (d == 0) {
            break;
        }
    }
    return copy(buf.Tmp.slice(i), buf.Tmp.slice(j));
}

internal static void FormatHeader⁔(/*this*/ ref Buffer buf, severity.Severity s, @string @file, nint line, time.Time now) {
    if (line < 0) {
        line = 0;
    }
    if (s > severity.FatalLog) {
        s = severity.InfoLog;
    }

    if (Time != nil) {
        now = Time.Value;
    }
    var (_, month, day) = now.Date();
    var (hour, minute, second) = now.Clock();
    buf.Tmp[0] = severity.Char[s];
    buf.twoDigits(1, (nint)month);
    buf.twoDigits(3, day);
    buf.Tmp[5] = (byte)' ';
    buf.twoDigits(6, hour);
    buf.Tmp[8] = (byte)':';
    buf.twoDigits(9, minute);
    buf.Tmp[11] = (byte)':';
    buf.twoDigits(12, second);
    buf.Tmp[14] = (byte)'.';
    buf.nDigits(6, 15, now.Nanosecond() / 1000, (byte)'0');
    buf.Tmp[21] = (byte)' ';
    buf.nDigits(7, 22, Pid, (byte)' ');
    buf.Tmp[29] = (byte)' ';
    buf.ΔBuffer.Write(buf.Tmp[..30]);
    buf.ΔBuffer.WriteString(@file);
    buf.Tmp[0] = (byte)':';
    nint n = buf.someDigits(1, line);
    buf.Tmp[n + 1] = (byte)']';
    buf.Tmp[n + 2] = (byte)' ';
    buf.ΔBuffer.Write(buf.Tmp.slice(0, n + 3));
}

internal static @string SprintHeader⁔(/*this*/ ref Buffer buf, severity.Severity s, time.Time now) {
    if (s > severity.FatalLog) {
        s = severity.InfoLog;
    }

    if (Time != nil) {
        now = Time.Value;
    }
    var (_, month, day) = now.Date();
    var (hour, minute, second) = now.Clock();
    buf.Tmp[0] = severity.Char[s];
    buf.twoDigits(1, (nint)month);
    buf.twoDigits(3, day);
    buf.Tmp[5] = (byte)' ';
    buf.twoDigits(6, hour);
    buf.Tmp[8] = (byte)':';
    buf.twoDigits(9, minute);
    buf.Tmp[11] = (byte)':';
    buf.twoDigits(12, second);
    buf.Tmp[14] = (byte)'.';
    buf.nDigits(6, 15, now.Nanosecond() / 1000, (byte)'0');
    buf.Tmp[21] = (byte)']';
    return (@string)(buf.Tmp[..22]);
}

} // end buffer_package
