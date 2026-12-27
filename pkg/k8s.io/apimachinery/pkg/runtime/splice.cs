/*
Copyright 2023 The Kubernetes Authors.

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

using bytes = bytes_package;
using io = io_package;

partial class runtime_package {

partial interface Splice :
    io.Writer
{
    void Splice(slice<byte> _);
    void Reset();
    slice<byte> Bytes();
}

partial struct spliceBuffer {
    internal slice<byte> raw;
    internal ж<bytes.Buffer> buf;
}

public static Splice NewSpliceBuffer() {
    return new spliceBufferжSplice(Ꮡ(new spliceBuffer()));
}

internal static void Splice⁔(/*this*/ ref spliceBuffer sb, slice<byte> raw) {
    sb.raw = raw;
}

internal static (nint n, error err) Write⁔(/*this*/ ref spliceBuffer sb, slice<byte> p) {
    if (sb.buf == nil) {
        sb.buf = Ꮡ(new bytes.Buffer());
    }
    return sb.buf.Write(p);
}

internal static void Reset⁔(/*this*/ ref spliceBuffer sb) {
    if (sb.buf != nil) {
        sb.buf.Reset();
    }
    sb.raw = default;
}

internal static slice<byte> Bytes⁔(/*this*/ ref spliceBuffer sb) {
    if (sb.buf != nil && len(sb.buf.Bytes()) > 0) {
        return sb.buf.Bytes();
    }
    if (sb.raw != nil) {
        return sb.raw;
    }
    return [];
}

} // end runtime_package
