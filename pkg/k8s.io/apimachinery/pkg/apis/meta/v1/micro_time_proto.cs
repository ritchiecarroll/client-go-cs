/*
Copyright 2016 The Kubernetes Authors.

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

internal static ж<Timestamp> ProtoMicroTime⁔(/*this*/ ж<MicroTime> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return Ꮡ(new Timestamp());
    }

    var truncatedNanoseconds = ((time.Duration)(int64)m.Time.Nanosecond()).Truncate(time.Microsecond);
    return Ꮡ(new Timestamp(
        Seconds: m.Time.Unix(),
        Nanos: (int32)truncatedNanoseconds
    ));
}

internal static nint /*n*/ Size⁔(/*this*/ ж<MicroTime> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.Time.IsZero()) {
        return 0;
    }
    return Ꮡm.ProtoMicroTime().Size();
}

internal static error Unmarshal⁔(/*this*/ ref MicroTime m, slice<byte> data) {
    if (len(data) == 0) {
        m.Time = new time.Time();
        return default;
    }
    var p = new Timestamp();
    var err = p.Unmarshal(data); if (err != nil) {
        return err;
    }

    var truncatedNanoseconds = ((time.Duration)(int64)p.Nanos).Truncate(time.Microsecond);
    m.Time = time.Unix(p.Seconds, (int64)truncatedNanoseconds).Local();
    return default;
}

internal static (slice<byte> data, error err) Marshal⁔(/*this*/ ж<MicroTime> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.Time.IsZero()) {
        return (default, default);
    }
    return Ꮡm.ProtoMicroTime().Marshal();
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<MicroTime> Ꮡm, slice<byte> data) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.Time.IsZero()) {
        return (0, default);
    }
    return Ꮡm.ProtoMicroTime().MarshalTo(data);
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<MicroTime> Ꮡm, slice<byte> data) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil || m.Time.IsZero()) {
        return (0, default);
    }
    return Ꮡm.ProtoMicroTime().MarshalToSizedBuffer(data);
}

} // end v1_package
