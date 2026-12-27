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

namespace go.k8s.io.api.apiserverinternal;

using fmt = fmt_package;
using io = io_package;
using math_bits = math.bits_package;
using reflect = reflect_package;
using strings = strings_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1alpha1_package {

internal static void Reset⁔(/*this*/ ref ServerStorageVersion m) { m = new ServerStorageVersion(); }

internal static void Reset⁔(/*this*/ ref StorageVersion m) { m = new StorageVersion(); }

internal static void Reset⁔(/*this*/ ref StorageVersionCondition m) { m = new StorageVersionCondition(); }

internal static void Reset⁔(/*this*/ ref StorageVersionList m) { m = new StorageVersionList(); }

internal static void Reset⁔(/*this*/ ref StorageVersionSpec m) { m = new StorageVersionSpec(); }

internal static void Reset⁔(/*this*/ ref StorageVersionStatus m) { m = new StorageVersionStatus(); }

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServerStorageVersion> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServerStorageVersion> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ServerStorageVersion m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.ServedVersions) > 0) {
        for (nint iNdEx = len(m.ServedVersions) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.ServedVersions[iNdEx]);
            copy(dAtA.slice(i), m.ServedVersions[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.ServedVersions[iNdEx]));
            i--;
            dAtA[i] = 0x22;
        }
    }
    if (len(m.DecodableVersions) > 0) {
        for (nint iNdEx = len(m.DecodableVersions) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.DecodableVersions[iNdEx]);
            copy(dAtA.slice(i), m.DecodableVersions[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.DecodableVersions[iNdEx]));
            i--;
            dAtA[i] = 0x1a;
        }
    }
    i -= len(m.EncodingVersion);
    copy(dAtA.slice(i), m.EncodingVersion);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.EncodingVersion));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.APIServerID);
    copy(dAtA.slice(i), m.APIServerID);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.APIServerID));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageVersion> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageVersion> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<StorageVersion> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = m.Status.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x1a;
    {
        var (size, err) = m.Spec.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    {
        var (size, err) = Ꮡm.ᏑObjectMeta.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageVersionCondition> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageVersionCondition> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<StorageVersionCondition> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i -= len(m.Message);
    copy(dAtA.slice(i), m.Message);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Message));
    i--;
    dAtA[i] = 0x32;
    i -= len(m.Reason);
    copy(dAtA.slice(i), m.Reason);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Reason));
    i--;
    dAtA[i] = 0x2a;
    {
        var (size, err) = Ꮡm.ᏑLastTransitionTime.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x22;
    i = encodeVarintGenerated(dAtA, i, (uint64)m.ObservedGeneration);
    i--;
    dAtA[i] = 0x18;
    i -= len(m.Status);
    copy(dAtA.slice(i), m.Status);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Status));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Type);
    copy(dAtA.slice(i), m.Type);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Type));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageVersionList> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageVersionList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref StorageVersionList m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Items) > 0) {
        for (nint iNdEx = len(m.Items) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = Ꮡ(m.Items, iNdEx).MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x12;
        }
    }
    {
        var (size, err) = m.ListMeta.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageVersionSpec> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageVersionSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref StorageVersionSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageVersionStatus> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageVersionStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref StorageVersionStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Conditions) > 0) {
        for (nint iNdEx = len(m.Conditions) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = Ꮡ(m.Conditions, iNdEx).MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x1a;
        }
    }
    if (m.CommonEncodingVersion != nil) {
        i -= len(m.CommonEncodingVersion.Value);
        copy(dAtA.slice(i), m.CommonEncodingVersion.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.CommonEncodingVersion.Value));
        i--;
        dAtA[i] = 0x12;
    }
    if (len(m.StorageVersions) > 0) {
        for (nint iNdEx = len(m.StorageVersions) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.StorageVersions[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0xa;
        }
    }
    return (len(dAtA) - i, default);
}

internal static nint encodeVarintGenerated(slice<byte> dAtA, nint offset, uint64 v) {
    offset -= sovGenerated(v);
    nint @base = offset;
    while (v >= (uint64)1 << 7) {
        dAtA[offset] = (uint8)(v & 0x7f | 0x80);
        v >>= 7;
        offset++;
    }
    dAtA[offset] = (uint8)v;
    return @base;
}
internal static nint /*n*/ Size⁔(/*this*/ ж<ServerStorageVersion> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.APIServerID);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.EncodingVersion);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.DecodableVersions) > 0) {
        foreach (var (_, s) in range(m.DecodableVersions)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.ServedVersions) > 0) {
        foreach (var (_, s) in range(m.ServedVersions)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageVersion> Ꮡm) {
    nint n = default;

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑObjectMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑSpec.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑStatus.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageVersionCondition> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Type);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Status);
    n += 1 + l + sovGenerated((uint64)l);
    n += 1 + sovGenerated((uint64)m.ObservedGeneration);
    l = Ꮡm.ᏑLastTransitionTime.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Reason);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Message);
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageVersionList> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑListMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Items) > 0) {
        foreach (var (_, vᴛ1) in range(m.Items)) {
            ref var e = ref heap(new StorageVersion(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageVersionSpec> Ꮡm) {
    nint n = default;

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageVersionStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.StorageVersions) > 0) {
        foreach (var (_, vᴛ1) in range(m.StorageVersions)) {
            ref var e = ref heap(new ServerStorageVersion(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.CommonEncodingVersion != nil) {
        l = len(m.CommonEncodingVersion.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (len(m.Conditions) > 0) {
        foreach (var (_, vᴛ2) in range(m.Conditions)) {
            ref var e = ref heap(new StorageVersionCondition(), out var Ꮡe);
            e = vᴛ2;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ sovGenerated(uint64 x) {
    return (math_bits.Len64(x | 1) + 6) / 7;
}
internal static nint /*n*/ sozGenerated(uint64 x) {
    return sovGenerated((uint64)((x << 1) ^ (uint64)((int64)x >> 63)));
}
internal static @string String⁔(/*this*/ ж<ServerStorageVersion> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&ServerStorageVersion{",
        @"APIServerID:"u8 + fmt.Sprintf("%v"u8, @this.APIServerID) + @","u8,
        @"EncodingVersion:"u8 + fmt.Sprintf("%v"u8, @this.EncodingVersion) + @","u8,
        @"DecodableVersions:"u8 + fmt.Sprintf("%v"u8, @this.DecodableVersions) + @","u8,
        @"ServedVersions:"u8 + fmt.Sprintf("%v"u8, @this.ServedVersions) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageVersion> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&StorageVersion{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "StorageVersionSpec", "StorageVersionSpec", 1), @"&", @"", 1) + @","u8,
        @"Status:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑStatus.String(), "StorageVersionStatus", "StorageVersionStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageVersionCondition> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&StorageVersionCondition{",
        @"Type:"u8 + fmt.Sprintf("%v"u8, @this.Type) + @","u8,
        @"Status:"u8 + fmt.Sprintf("%v"u8, @this.Status) + @","u8,
        @"ObservedGeneration:"u8 + fmt.Sprintf("%v"u8, @this.ObservedGeneration) + @","u8,
        @"LastTransitionTime:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.LastTransitionTime), "Time", "v1.Time", 1), @"&", @"", 1) + @","u8,
        @"Reason:"u8 + fmt.Sprintf("%v"u8, @this.Reason) + @","u8,
        @"Message:"u8 + fmt.Sprintf("%v"u8, @this.Message) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageVersionList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]StorageVersion{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new StorageVersion(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "StorageVersion", "StorageVersion", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&StorageVersionList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageVersionSpec> Ꮡthis) {
    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join([@"&StorageVersionSpec{",
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageVersionStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForStorageVersions = "[]ServerStorageVersion{";
    foreach (var (_, vᴛ1) in range(@this.StorageVersions)) {
        ref var f = ref heap(new ServerStorageVersion(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForStorageVersions += strings.Replace(strings.Replace(Ꮡf.String(), "ServerStorageVersion", "ServerStorageVersion", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForStorageVersions += "}"u8;
    @string repeatedStringForConditions = "[]StorageVersionCondition{";
    foreach (var (_, vᴛ2) in range(@this.Conditions)) {
        ref var f = ref heap(new StorageVersionCondition(), out var Ꮡf);
        f = vᴛ2;

        repeatedStringForConditions += strings.Replace(strings.Replace(Ꮡf.String(), "StorageVersionCondition", "StorageVersionCondition", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForConditions += "}"u8;
    @string s = strings.Join(slice<@string>([@"&StorageVersionStatus{",
        @"StorageVersions:"u8 + repeatedStringForStorageVersions + @","u8,
        @"CommonEncodingVersion:"u8 + valueToStringGenerated(@this.CommonEncodingVersion.OrTypedNil()) + @","u8,
        @"Conditions:"u8 + repeatedStringForConditions + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string valueToStringGenerated(any v) {
    var rv = reflect.ValueOf(v);
    if (rv.IsNil()) {
        return "nil";
    }
    var pv = reflect.Indirect(rv).Interface();
    return fmt.Sprintf("*%v"u8, pv);
}
internal static error Unmarshal⁔(/*this*/ ref ServerStorageVersion m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: ServerStorageVersion: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServerStorageVersion: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field APIServerID"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.APIServerID = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field EncodingVersion"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.EncodingVersion = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field DecodableVersions"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.DecodableVersions = append(m.DecodableVersions, (@string)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ServedVersions"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.ServedVersions = append(m.ServedVersions, (@string)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref StorageVersion m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: StorageVersion: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageVersion: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ObjectMeta"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.ObjectMeta.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Spec"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.Spec.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Status"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.Status.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref StorageVersionCondition m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: StorageVersionCondition: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageVersionCondition: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Type"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Type = (StorageVersionConditionType)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Status"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Status = (ConditionStatus)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field ObservedGeneration"u8, wireType);
            }
            m.ObservedGeneration = 0;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                m.ObservedGeneration |= (int64)(((int64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field LastTransitionTime"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.LastTransitionTime.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Reason"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Reason = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 6: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Message"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Message = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref StorageVersionList m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: StorageVersionList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageVersionList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ListMeta"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.ListMeta.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Items"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Items = append(m.Items, new StorageVersion());
            {
                var err = m.Items[len(m.Items) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref StorageVersionSpec m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: StorageVersionSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageVersionSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref StorageVersionStatus m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: StorageVersionStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageVersionStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field StorageVersions"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.StorageVersions = append(m.StorageVersions, new ServerStorageVersion());
            {
                var err = m.StorageVersions[len(m.StorageVersions) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field CommonEncodingVersion"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            ref var s = ref heap<@string>((@string)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.CommonEncodingVersion = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Conditions"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Conditions = append(m.Conditions, new StorageVersionCondition());
            {
                var err = m.Conditions[len(m.Conditions) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static (nint n, error err) skipGenerated(slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    nint depth = 0;
    while (iNdEx < l) {
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return (0, ErrIntOverflowGenerated);
            }
            if (iNdEx >= l) {
                return (0, io.ErrUnexpectedEOF);
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)b & 0x7F).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        nint wireType = (nint)(wire & 0x7);
        switch (wireType) {
        case 0: {
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return (0, ErrIntOverflowGenerated);
                }
                if (iNdEx >= l) {
                    return (0, io.ErrUnexpectedEOF);
                }
                iNdEx++;
                if (dAtA[iNdEx - 1] < 0x80) {
                    break;
                }
            }
            break;
        }
        case 1: {
            iNdEx += 8;
            break;
        }
        case 2: {
            nint length = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return (0, ErrIntOverflowGenerated);
                }
                if (iNdEx >= l) {
                    return (0, io.ErrUnexpectedEOF);
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                length |= (nint)(((nint)b & 0x7F).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (length < 0) {
                return (0, ErrInvalidLengthGenerated);
            }
            iNdEx += length;
            break;
        }
        case 3: {
            depth++;
            break;
        }
        case 4: {
            if (depth == 0) {
                return (0, ErrUnexpectedEndOfGroupGenerated);
            }
            depth--;
            break;
        }
        case 5: {
            iNdEx += 4;
            break;
        }
        default: {
            return (0, fmt.Errorf("proto: illegal wireType %d"u8, wireType));
        }}

        if (iNdEx < 0) {
            return (0, ErrInvalidLengthGenerated);
        }
        if (depth == 0) {
            return (iNdEx, default);
        }
    }
    return (0, io.ErrUnexpectedEOF);
}

public static error ErrInvalidLengthGenerated = fmt.Errorf("proto: negative length found during unmarshaling"u8);
public static error ErrIntOverflowGenerated = fmt.Errorf("proto: integer overflow"u8);
public static error ErrUnexpectedEndOfGroupGenerated = fmt.Errorf("proto: unexpected end of group"u8);

} // end v1alpha1_package
