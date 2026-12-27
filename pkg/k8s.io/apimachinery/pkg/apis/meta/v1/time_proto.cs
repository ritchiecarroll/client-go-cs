/*
Copyright 2015 The Kubernetes Authors.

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

using time = time_package;

partial class v1_package {

partial struct Timestamp {
    public int64 Seconds; /*`json:"seconds" protobuf:"varint,1,opt,name=seconds"`*/
    public int32 Nanos; /*`json:"nanos" protobuf:"varint,2,opt,name=nanos"`*/
}

internal static ж<Timestamp> ProtoTime⁔(/*this*/ ж<Time> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return Ꮡ(new Timestamp());
    }
    return Ꮡ(new Timestamp(
        Seconds: m.ΔTime.Unix()
    ));
}

internal static nint /*n*/ Size⁔(/*this*/ ж<Time> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.ΔTime.IsZero()) {
        return 0;
    }
    return Ꮡm.ProtoTime().Size();
}

internal static error Unmarshal⁔(/*this*/ ref Time m, slice<byte> data) {
    if (len(data) == 0) {
        m.ΔTime = new time.Time();
        return default;
    }
    var p = new Timestamp();
    var err = p.Unmarshal(data); if (err != nil) {
        return err;
    }
    m.ΔTime = time.Unix(p.Seconds, (int64)0).Local();
    return default;
}

internal static (slice<byte> data, error err) Marshal⁔(/*this*/ ж<Time> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.ΔTime.IsZero()) {
        return (default, default);
    }
    return Ꮡm.ProtoTime().Marshal();
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<Time> Ꮡm, slice<byte> data) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.ΔTime.IsZero()) {
        return (0, default);
    }
    return Ꮡm.ProtoTime().MarshalTo(data);
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<Time> Ꮡm, slice<byte> data) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.ΔTime.IsZero()) {
        return (0, default);
    }
    return Ꮡm.ProtoTime().MarshalToSizedBuffer(data);
}

} // end v1_package
