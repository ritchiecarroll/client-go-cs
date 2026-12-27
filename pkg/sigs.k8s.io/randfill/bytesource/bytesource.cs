/*
Copyright 2014 Google Inc. All rights reserved.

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

namespace go.sigs.k8s.io.randfill;

using bytes = bytes_package;
using binary = encoding.binary_package;
using io = io_package;
using rand = math.rand_package;
using encoding;
using math;

partial class bytesource_package {

partial struct ByteSource {
    /*embed*/ public ж<bytes_package.Reader> Reader;
    internal rand.Source fallback;
}

public static ж<ByteSource> New(slice<byte> input) {
    var s = Ꮡ(new ByteSource(
        Reader: bytes.NewReader(input),
        fallback: rand.NewSource(0)
    ));
    if (len(input) > 0) {
        s.fallback = rand.NewSource((int64)s.consumeUint64());
    }
    return s;
}

internal static partial uint64 Uint64⁔(/*this*/ ref ByteSource s) {
    if (s.Reader.Len() > 0) {
        return s.consumeUint64();
    }

    var (s64, ok) = s.fallback._<rand.Source64>(ᐧ); if (ok) {
        return s64.Uint64();
    }
    return (uint64)s.fallback.Int63();
}

internal static int64 Int63⁔(/*this*/ ref ByteSource s) {
    return (int64)(s.Uint64() >> 1);
}

internal static void Seed⁔(/*this*/ ref ByteSource s, int64 seed) {
    s.fallback = rand.NewSource(seed);
    s.Reader = bytes.NewReader(default);
}

internal static uint64 consumeUint64⁔(/*this*/ ref ByteSource s) {
    array<byte> bytes = new(8);
    var (_, err) = s.Reader.Read(bytes[..]);
    if (err != nil && !AreEqual(err, io.EOF)) {
        throw panic("failed reading source");
    }
    return binary.BigEndian.Uint64(bytes[..]);
}

} // end bytesource_package
