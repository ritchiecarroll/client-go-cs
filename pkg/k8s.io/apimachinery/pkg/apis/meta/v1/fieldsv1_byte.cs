/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using bytes = bytes_package;

partial class v1_package {

partial struct FieldsV1 {
    public slice<byte> Raw; /*`json:"-" protobuf:"bytes,1,opt,name=Raw"`*/
}

internal static @string String⁔(/*this*/ FieldsV1 f) {
    return (@string)f.Raw;
}

internal static bool Equal⁔(/*this*/ FieldsV1 f, FieldsV1 f2) {
    return bytes.Equal(f.Raw, f2.Raw);
}

internal static FieldsV1Reader GetRawReader⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (Ꮡf == nil || len(f.Raw) == 0) {
        return new bytes_ReaderжFieldsV1Reader(bytes.NewReader(default));
    }
    return new bytes_ReaderжFieldsV1Reader(bytes.NewReader(f.Raw));
}

internal static slice<byte> GetRawBytes⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (Ꮡf == nil) {
        return default;
    }
    return f.Raw;
}

internal static @string GetRawString⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (Ꮡf == nil) {
        return "";
    }
    return (@string)f.Raw;
}

internal static void SetRawBytes⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> b) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (Ꮡf != nil) {
        f.Raw = bytes.Clone(b);
    }
}

internal static void SetRawString⁔(/*this*/ ж<FieldsV1> Ꮡf, @string s) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (Ꮡf != nil) {
        f.Raw = slice<byte>(s);
    }
}

public static ж<FieldsV1> NewFieldsV1(@string raw) {
    return Ꮡ(new FieldsV1(Raw: slice<byte>(raw)));
}

internal static void DeepCopyInto⁔(/*this*/ ж<FieldsV1> Ꮡf, ж<FieldsV1> Ꮡout) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = f;
    if (f.Raw != nil) {
        var (@in, outΔ1) = (Ꮡf.ᏑRaw, Ꮡout.ᏑRaw);
        outΔ1.ValueSlot = new slice<byte>(len(@in.ValueSlot));
        copy(outΔ1.ValueSlot, @in.ValueSlot);
    }
}

} // end v1_package
